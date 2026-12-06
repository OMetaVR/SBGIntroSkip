using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace SBGIntroSkip;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class IntroSkipPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "com.ometavr.sbgintroskip";
    public const string PluginName = "SBG Intro Skip";
    public const string PluginVersion = "0.2.0";

    internal static ManualLogSource Log;
    internal static ConfigEntry<bool> SkipIntro;

    private void Awake()
    {
        Log = Logger;
        SkipIntro = Config.Bind("General", "SkipIntro", true,
            "Skip the animated intro that plays before the main menu on startup.");
        if (!SkipIntro.Value)
        {
            Log.LogInfo("SkipIntro is off.");
            return;
        }

        if (!IntroPatches.TryPatch(new Harmony(PluginGuid)))
        {
            Log.LogError("MainMenu intro hooks not found; this game version is not supported. Intro skip disabled.");
            return;
        }

        Log.LogInfo("Loaded.");
    }
}

internal static class IntroPatches
{
    // MainMenu.Start (async) runs the startup intro like this:
    //   while (!SplashScreen.isFinished) { show intro background colour; yield; }
    //   activate director + intro player + overlay; TimeOutIntro(timeout);
    // TimeOutIntro is a local function that yields a frame, then each frame asks
    // ShouldSkipIntroInstantly() whether to cancel. Local functions get compiler-generated
    // names like "<Start>g__TimeOutIntro|38_2"; the number can change between builds,
    // so they are matched on the stable prefix.
    private static readonly AccessTools.FieldRef<MainMenu, PlayableDirector> StartupPlayableDirector =
        AccessTools.FieldRefAccess<MainMenu, PlayableDirector>("startupPlayableDirector");
    private static readonly AccessTools.FieldRef<MainMenu, GameObject> IntroOverlay =
        AccessTools.FieldRefAccess<MainMenu, GameObject>("introOverlay");
    private static readonly AccessTools.FieldRef<MainMenu, GameObject> SkipProgress =
        AccessTools.FieldRefAccess<MainMenu, GameObject>("skipProgress");

    // Safety valve so a settings load that never finishes can't hang startup.
    private const float MaxSettingsWaitSeconds = 15f;
    private static float settingsWaitStarted = -1f;
    private static bool skipped;

    internal static bool TryPatch(Harmony harmony)
    {
        MethodInfo[] methods = AccessTools.GetDeclaredMethods(typeof(MainMenu)).ToArray();
        MethodInfo timeOutIntro = methods.FirstOrDefault(m => m.Name.StartsWith("<Start>g__TimeOutIntro|"));
        MethodInfo shouldSkipIntroInstantly = methods.FirstOrDefault(m =>
            m.Name.StartsWith("<Start>g__ShouldSkipIntroInstantly|") && m.ReturnType == typeof(bool));
        MethodInfo splashFinishedGetter = AccessTools.PropertyGetter(typeof(SplashScreen), nameof(SplashScreen.isFinished));

        if (timeOutIntro == null || shouldSkipIntroInstantly == null || splashFinishedGetter == null)
        {
            return false;
        }

        harmony.Patch(splashFinishedGetter, postfix: new HarmonyMethod(typeof(IntroPatches), nameof(SplashFinishedPostfix)));
        harmony.Patch(timeOutIntro, prefix: new HarmonyMethod(typeof(IntroPatches), nameof(TimeOutIntroPrefix)));
        harmony.Patch(shouldSkipIntroInstantly, prefix: new HarmonyMethod(typeof(IntroPatches), nameof(ShouldSkipIntroInstantlyPrefix)));
        return true;
    }

    // Skipping marks the intro as watched in GameSettings, which only exists once the async
    // settings load finishes. Keep MainMenu.Start in its "waiting for splash" loop (which shows
    // the plain intro background colour) until settings are ready, so the intro never has to
    // appear while we wait. Nothing else in the game reads SplashScreen.isFinished.
    private static void SplashFinishedPostfix(ref bool __result)
    {
        if (!__result || skipped || GameSettings.IsInitialized)
        {
            return;
        }

        if (settingsWaitStarted < 0f)
        {
            settingsWaitStarted = Time.realtimeSinceStartup;
        }

        if (Time.realtimeSinceStartup - settingsWaitStarted < MaxSettingsWaitSeconds)
        {
            __result = false;
        }
    }

    // TimeOutIntro is called in the same frame the intro objects are switched on, before anything
    // renders. Cancel the intro right here, doing what the game's own skip does, and don't run the
    // original (it would only wait a frame and then do the same thing).
    private static bool TimeOutIntroPrefix(MainMenu __instance)
    {
        if (skipped || !GameSettings.IsInitialized || __instance == null)
        {
            return true;
        }

        skipped = true;
        __instance.OnIntroMenuShown();
        StartupPlayableDirector(__instance)?.gameObject.SetActive(false);
        IntroOverlay(__instance)?.SetActive(false);
        SkipProgress(__instance)?.SetActive(false);
        IntroSkipPlugin.Log.LogInfo("Skipped main menu intro.");
        return false;
    }

    // Fallback if the settings wait timed out: let the game's own per-frame check cancel the
    // intro as soon as settings are ready (the path it uses when booting straight into a lobby).
    private static bool ShouldSkipIntroInstantlyPrefix(ref bool __result)
    {
        if (!GameSettings.IsInitialized)
        {
            return true;
        }

        if (!skipped)
        {
            skipped = true;
            IntroSkipPlugin.Log.LogInfo("Skipped main menu intro (fallback).");
        }

        __result = true;
        return false;
    }
}
