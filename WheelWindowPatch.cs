using System;
using HarmonyLib;
using UnityEngine;

namespace UIOverflowPatches
{
    [HarmonyPatch(typeof(SpinnerWheel), "Start")]
    internal static class WheelWindowStartPatch
    {
        private static void Postfix(SpinnerWheel __instance)
        {
            WheelCornerFix.Apply(__instance);
        }
    }

    internal static class WheelCornerFix
    {
        private const string FillerName = "UIOverflowPatches_CornerFill";
        private const float PatchSize = 0.14f;

        private static readonly int[] SkipBottomLeftPositions = { 1, 2, 4 };

        internal static void Apply(SpinnerWheel instance)
        {
            try
            {
                Transform wheels = instance.transform.parent;
                if (wheels == null)
                {
                    return;
                }

                SpriteRenderer metal = FindMetal(wheels);
                if (metal == null)
                {
                    Plugin.Log.LogWarning("Wheel metal surface not found, skipping");
                    return;
                }

                FillCorners(instance, wheels, metal);
            }
            catch (Exception e)
            {
                Plugin.Log.LogError("Wheel corner patch failed: " + e);
            }
        }

        private static SpriteRenderer FindMetal(Transform wheels)
        {
            for (int i = 0; i < wheels.childCount; i++)
            {
                Transform child = wheels.GetChild(i);
                if (!child.name.StartsWith("Metal Surface", StringComparison.Ordinal))
                {
                    continue;
                }

                SpriteRenderer renderer = child.GetComponent<SpriteRenderer>();
                if (renderer != null && renderer.sprite != null)
                {
                    return renderer;
                }
            }

            return null;
        }

        private static void FillCorners(SpinnerWheel instance, Transform wheels, SpriteRenderer metal)
        {
            Transform maskTransform = instance.transform.Find("Mask");
            Renderer mask = maskTransform == null ? null : maskTransform.GetComponent<Renderer>();
            if (mask == null)
            {
                return;
            }

            for (int i = 0; i < wheels.childCount; i++)
            {
                WheelCornerMarker marker = wheels.GetChild(i).GetComponent<WheelCornerMarker>();
                if (marker != null && marker.Owner == instance)
                {
                    return;
                }
            }

            Vector3 spriteSize = metal.sprite.bounds.size;
            Vector3 parentScale = wheels.lossyScale;
            if (spriteSize.x <= 0f || spriteSize.y <= 0f || Mathf.Approximately(parentScale.x, 0f) || Mathf.Approximately(parentScale.y, 0f))
            {
                return;
            }

            Bounds bounds = mask.bounds;
            float horizontalShift = PatchSize / 4f;
            float verticalShift = PatchSize / 8f;
            Vector2[] corners =
            {
                new Vector2(bounds.min.x + horizontalShift, bounds.min.y - verticalShift),
                new Vector2(bounds.max.x - horizontalShift, bounds.min.y - verticalShift),
                new Vector2(bounds.min.x + horizontalShift, bounds.max.y + verticalShift),
                new Vector2(bounds.max.x - horizontalShift, bounds.max.y + verticalShift)
            };

            bool skipBottomLeft = Array.IndexOf(SkipBottomLeftPositions, GetPosition(instance, wheels)) >= 0;

            for (int cornerIndex = 0; cornerIndex < corners.Length; cornerIndex++)
            {
                if (cornerIndex == 0 && skipBottomLeft)
                {
                    continue;
                }

                Vector2 corner = corners[cornerIndex];
                GameObject filler = new GameObject(FillerName);
                filler.layer = metal.gameObject.layer;
                filler.transform.SetParent(wheels, false);
                filler.AddComponent<WheelCornerMarker>().Owner = instance;

                SpriteRenderer renderer = filler.AddComponent<SpriteRenderer>();
                renderer.sprite = metal.sprite;
                renderer.color = metal.color;
                renderer.sharedMaterial = metal.sharedMaterial;
                renderer.sortingLayerID = metal.sortingLayerID;
                renderer.sortingOrder = metal.sortingOrder;
                renderer.maskInteraction = metal.maskInteraction;
                renderer.drawMode = SpriteDrawMode.Simple;

                filler.transform.localScale = new Vector3(PatchSize / (spriteSize.x * Mathf.Abs(parentScale.x)), PatchSize / (spriteSize.y * Mathf.Abs(parentScale.y)), 1f);
                filler.transform.position = new Vector3(corner.x, corner.y, metal.transform.position.z);

                Bounds placed = renderer.bounds;
                filler.transform.position += new Vector3(corner.x - placed.center.x, corner.y - placed.center.y, 0f);
            }
        }

        private static int GetPosition(SpinnerWheel instance, Transform wheels)
        {
            int position = 1;
            for (int i = 0; i < wheels.childCount; i++)
            {
                SpinnerWheel other = wheels.GetChild(i).GetComponent<SpinnerWheel>();
                if (other != null && other != instance && other.transform.position.x < instance.transform.position.x)
                {
                    position++;
                }
            }

            return position;
        }
    }

    internal class WheelCornerMarker : MonoBehaviour
    {
        internal SpinnerWheel Owner;
    }
}
