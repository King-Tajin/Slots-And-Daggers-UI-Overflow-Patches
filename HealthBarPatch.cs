using HarmonyLib;
using UnityEngine;

namespace UIOverflowPatches
{
    [HarmonyPatch(typeof(EncounterManager), "OnEnable")]
    internal static class HealthBarPatch
    {
        private const string FrameName = "Frame (1)";
        private const string BackgroundName = "Surface";
        private const float Margin = 0.11f;

        private static bool warned;

        private static void Postfix(EncounterManager __instance)
        {
            RectTransform parent = __instance.bossHealthBarParent;
            if (parent == null)
            {
                return;
            }

            Transform frameTransform = parent.Find(FrameName);
            Transform backgroundTransform = parent.Find(BackgroundName);

            SpriteRenderer frame = frameTransform == null ? null : frameTransform.GetComponent<SpriteRenderer>();
            SpriteRenderer background = backgroundTransform == null ? null : backgroundTransform.GetComponent<SpriteRenderer>();

            if (frame == null || background == null)
            {
                if (!warned)
                {
                    warned = true;
                    Plugin.Log.LogWarning("Health bar sprites not found, skipping");
                }

                return;
            }

            BackgroundFitter.Inset(frame, background, Margin);
        }
    }
}
