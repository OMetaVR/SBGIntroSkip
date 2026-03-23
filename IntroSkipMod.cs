using System;
using System.Reflection;
using HarmonyLib;
using MelonLoader;
using UnityEngine;
using UnityEngine.Playables;

[assembly: MelonInfo(typeof(SBGIntroSkip.IntroSkipMod), "SBG Intro Skip", "0.1.0", "OpenAI")]
[assembly: MelonGame(null, "Super Battle Golf")]

namespace SBGIntroSkip;

public sealed class IntroSkipMod : MelonMod
{
    private static readonly FieldInfo StartupPlayableDirectorField =
        AccessTools.Field(typeof(MainMenu), "startupPlayableDirector");
    private static readonly FieldInfo IntroOverlayField =
        AccessTools.Field(typeof(MainMenu), "introOverlay");
    private static MelonPreferences_Category preferencesCategory;
    private static MelonPreferences_Entry<bool> skipIntroPreference;

    public override void OnInitializeMelon()
    {
        preferencesCategory = MelonPreferences.CreateCategory("SBGIntroSkip");
        skipIntroPreference = preferencesCategory.CreateEntry("SkipIntro", true);

        HarmonyInstance.PatchAll(typeof(IntroSkipMod).Assembly);
        MelonLogger.Msg($"Skip intro enabled: {skipIntroPreference.Value}");
    }

    private static bool IsEnabled()
    {
        return skipIntroPreference?.Value ?? true;
    }

    private static bool HasPendingLobbyJoin()
    {
        return !string.IsNullOrEmpty(BNetworkManager.SteamLobbyIdToConnectToFromMainMenu);
    }

    private static void HideIntroPresentation(MainMenu mainMenu)
    {
        PlayableDirector startupPlayableDirector = StartupPlayableDirectorField?.GetValue(mainMenu) as PlayableDirector;
        if (startupPlayableDirector != null)
        {
            startupPlayableDirector.Stop();
            startupPlayableDirector.gameObject.SetActive(false);
        }

        GameObject introOverlay = IntroOverlayField?.GetValue(mainMenu) as GameObject;
        if (introOverlay != null)
        {
            introOverlay.SetActive(false);
        }
    }

    [HarmonyPatch(typeof(MainMenu), "Start")]
    private static class MainMenuStartPatch
    {
        private static void Postfix(MainMenu __instance)
        {
            if (!IsEnabled())
            {
                return;
            }

            if (__instance == null)
            {
                return;
            }

            if (HasPendingLobbyJoin())
            {
                MelonLogger.Msg("Skipping intro patch for menu load with pending Steam lobby join.");
                return;
            }

            __instance.OnIntroMenuShown();
            HideIntroPresentation(__instance);
            MelonLogger.Msg("Skipped main menu intro.");
        }
    }
}
