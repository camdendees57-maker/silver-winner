using MelonLoader;
using HarmonyLib;
using UnityEngine;
using BoneLib;
using Il2CppSLZ.Marrow;

// Thin BONELAB adapter — original full menu lives in the referenced DexysMods.dll
[assembly: MelonInfo(typeof(DexysModsBONELAB.BonelabAdapter), "DexysMods BONELAB", "1.0.0", "Dexy")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace DexysModsBONELAB
{
    public class BonelabAdapter : MelonMod
    {
        public override void OnEarlyInitializeMelon()
        {
            LoggerInstance.Msg("DexysMods BONELAB adapter loaded — original menu DLL referenced");
        }

        public override void OnInitializeMelon()
        {
            // Original menu classes are inside the referenced DexysMods.dll
            // Call whatever public entry points exist there, or let Harmony from the original run
            LoggerInstance.Msg("Original DexysMods menu available via reference");
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            if (Player.RigManager != null)
            {
                LoggerInstance.Msg($"BONELAB level loaded: {sceneName}");
                // Original menu attachment logic lives in the referenced DLL
            }
        }
    }
}
