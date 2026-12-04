using MelonLoader;
using HarmonyLib;
using UnityEngine;
using System;
using BoneLib;
using Il2CppSLZ.Marrow;

[assembly: MelonInfo(typeof(DexysMods.Core.ModMain), "DexysMods", "1.0.0", "Dexy")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace DexysMods.Core
{
    public class ModMain : MelonMod
    {
        public static ModMain Instance;
        public static HarmonyLib.Harmony HarmonyInstance;

        public override void OnEarlyInitializeMelon()
        {
            Instance = this;
            HarmonyInstance = new HarmonyLib.Harmony("com.dexys.bonelab");
            HarmonyInstance.PatchAll();
            LoggerInstance.Msg("DexysMods loaded for BONELAB");
        }

        public override void OnInitializeMelon()
        {
            MenuManager.Init();
            PageManager.BuildAllPages();
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            if (sceneName.Contains("Level") || sceneName.Contains("BONELAB") || MarrowGame.Instance != null)
            {
                OnBonelabLevelLoaded();
            }
        }

        private void OnBonelabLevelLoaded()
        {
            var player = Player.GetLocalPlayer();
            if (player != null)
            {
                Menu3D.AttachToPlayer(player);
            }
        }

        public static void ToggleFly(bool enabled)
        {
            var rig = Player.GetLocalPlayer()?.GetComponent<RigManager>();
            if (rig == null) return;

            if (enabled)
            {
                rig.physicsRig.torso.velocity = Vector3.zero;
            }
        }
    }

    public static class GameRefs
    {
        public static RigManager LocalRig => Player.GetLocalPlayer()?.GetComponent<RigManager>();
        public static Transform LocalHead => LocalRig?.head;
        public static Vector3 LocalPosition => LocalRig?.physicsRig.feet.transform.position ?? Vector3.zero;
        public static bool IsLocalPlayer() => LocalRig != null;
    }

    // Stub classes so the original menu structure compiles without full decompile
    public static class MenuManager
    {
        public static void Init() { }
    }

    public static class PageManager
    {
        public static void BuildAllPages() { }
    }

    public static class Menu3D
    {
        public static void AttachToPlayer(object player) { }
    }
}
