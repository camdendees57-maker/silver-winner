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
        public static new HarmonyLib.Harmony HarmonyInstance;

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
            if (sceneName.Contains("Level") || sceneName.Contains("BONELAB") || Player.RigManager != null)
            {
                OnBonelabLevelLoaded();
            }
        }

        private void OnBonelabLevelLoaded()
        {
            if (Player.RigManager != null)
            {
                Menu3D.AttachToPlayer(Player.RigManager);
            }
        }

        public static void ToggleFly(bool enabled)
        {
            var rig = Player.RigManager;
            if (rig == null) return;

            if (enabled && rig.physicsRig != null)
            {
                // Zero out velocity on the physics rig torso if available
                var torso = rig.physicsRig.torso;
                if (torso != null)
                    torso.velocity = Vector3.zero;
            }
        }
    }

    public static class GameRefs
    {
        public static RigManager LocalRig => Player.RigManager;
        public static Transform LocalHead => Player.Head;
        public static Vector3 LocalPosition => Player.PhysicsRig?.feet?.transform.position ?? Vector3.zero;
        public static bool IsLocalPlayer() => Player.RigManager != null;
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
