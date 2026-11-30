using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace UIOverflowPatches
{
    [HarmonyPatch(typeof(SkillCheckManager), "Start")]
    internal static class SkillCheckButtonPatch
    {
        private static readonly (string Frame, string[] Backgrounds, float Margin)[] Groups =
        {
            ("Frame B", new[] { "Surface C" }, 0.11f),
            ("Frame A", new[] { "Square WhiteA", "Ornament E" }, 0.05f)
        };

        private static void Postfix(SkillCheckManager __instance)
        {
            Transform buttonParent = AccessTools.Field(typeof(SkillCheckManager), "skillCheckButtonParent").GetValue(__instance) as Transform;
            if (buttonParent == null)
            {
                return;
            }

            Dictionary<string, SpriteRenderer> bySprite = new Dictionary<string, SpriteRenderer>();
            foreach (SpriteRenderer renderer in buttonParent.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (renderer.sprite != null && !bySprite.ContainsKey(renderer.sprite.name))
                {
                    bySprite.Add(renderer.sprite.name, renderer);
                }
            }

            foreach ((string frameName, string[] backgroundNames, float margin) in Groups)
            {
                if (!bySprite.TryGetValue(frameName, out SpriteRenderer frame))
                {
                    Plugin.Log.LogWarning("Sprite " + frameName + " not found, skipping");
                    continue;
                }

                foreach (string backgroundName in backgroundNames)
                {
                    if (bySprite.TryGetValue(backgroundName, out SpriteRenderer background))
                    {
                        BackgroundFitter.Inset(frame, background, margin);
                    }
                    else
                    {
                        Plugin.Log.LogWarning("Sprite " + backgroundName + " not found, skipping");
                    }
                }
            }
        }
    }
}
