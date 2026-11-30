using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace UIOverflowPatches
{
    [BepInPlugin("com.king_tajin.uioverflowpatches", "UI Overflow Patches", "0.3.1")]
    [BepInProcess("Slots and Daggers.exe")]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;

            Harmony harmony = new Harmony("com.king_tajin.uioverflowpatches");
            try
            {
                harmony.PatchAll(typeof(Plugin).Assembly);
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }

            Logger.LogInfo("UI Overflow Patches loaded");
        }
    }
}
