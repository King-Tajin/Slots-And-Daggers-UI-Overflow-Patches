using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace UIOverflowPatches
{
    [HarmonyPatch(typeof(BonusManager), "Start")]
    internal static class BonusDisplayStartPatch
    {
        private static void Postfix(BonusManager __instance)
        {
            BonusDisplayFix.Apply(__instance);
        }
    }

    [HarmonyPatch(typeof(BonusManager), "OnEnable")]
    internal static class BonusDisplayEnablePatch
    {
        private static void Postfix(BonusManager __instance)
        {
            BonusDisplayFix.Apply(__instance);
        }
    }

    internal static class BonusDisplayFix
    {
        private const float Margin = 0.08f;

        private static bool warned;

        internal static void Apply(BonusManager instance)
        {
            try
            {
                Run(instance);
            }
            catch (Exception e)
            {
                Plugin.Log.LogError("Bonus display patch failed: " + e);
            }
        }

        private static void Run(BonusManager instance)
        {
            SpriteRenderer background = AccessTools.Field(typeof(BonusManager), "displayBackground").GetValue(instance) as SpriteRenderer;
            Transform parent = AccessTools.Field(typeof(BonusManager), "bonusDisplayParent").GetValue(instance) as Transform;

            HashSet<SpriteRenderer> excluded = new HashSet<SpriteRenderer>();
            if (background != null)
            {
                excluded.Add(background);
            }

            foreach (string field in new[] { "physicalIcon", "magicalIcon", "coinIcon" })
            {
                if (AccessTools.Field(typeof(BonusManager), field).GetValue(instance) is SpriteRenderer icon)
                {
                    excluded.Add(icon);
                }
            }

            Transform root = parent != null ? parent : instance.transform;
            SpriteRenderer frame = null;
            foreach (SpriteRenderer renderer in root.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (excluded.Contains(renderer) || renderer.sprite == null)
                {
                    continue;
                }

                if (renderer.sprite.name.IndexOf("Frame", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                if (frame == null || renderer.bounds.size.x > frame.bounds.size.x)
                {
                    frame = renderer;
                }
            }

            if (background == null || frame == null)
            {
                if (!warned)
                {
                    warned = true;
                    Plugin.Log.LogWarning("Bonus display sprites not found, skipping");
                }

                return;
            }

            BackgroundFitter.ExtendRight(frame, background, Margin);
        }
    }
}
