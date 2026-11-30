using UnityEngine;

namespace UIOverflowPatches
{
    internal static class BackgroundFitter
    {
        private const float Tolerance = 0.002f;

        internal static void Inset(SpriteRenderer frame, SpriteRenderer background, float margin)
        {
            float frameScale = Mathf.Abs(frame.transform.lossyScale.x);
            if (Mathf.Approximately(frameScale, 0f))
            {
                return;
            }

            float minMargin = margin * frameScale;

            Bounds frameBounds = frame.bounds;
            Bounds backgroundBounds = background.bounds;

            float leftMargin = backgroundBounds.min.x - frameBounds.min.x;
            float rightMargin = frameBounds.max.x - backgroundBounds.max.x;

            if (leftMargin >= minMargin - Tolerance && rightMargin >= minMargin - Tolerance)
            {
                return;
            }

            float width = Mathf.Min(backgroundBounds.size.x, frameBounds.size.x - 2f * minMargin);
            if (width <= 0f || backgroundBounds.size.x <= 0f)
            {
                return;
            }

            if (width < backgroundBounds.size.x)
            {
                if (background.drawMode == SpriteDrawMode.Simple)
                {
                    Vector3 scale = background.transform.localScale;
                    scale.x *= width / backgroundBounds.size.x;
                    background.transform.localScale = scale;
                }
                else
                {
                    float lossyScaleX = background.transform.lossyScale.x;
                    if (Mathf.Approximately(lossyScaleX, 0f))
                    {
                        return;
                    }

                    Vector2 size = background.size;
                    size.x = width / lossyScaleX;
                    background.size = size;
                }
            }

            float shift = frameBounds.center.x - background.bounds.center.x;
            background.transform.position += new Vector3(shift, 0f, 0f);
        }

        internal static void ExtendRight(SpriteRenderer frame, SpriteRenderer background, float margin)
        {
            float frameScale = Mathf.Abs(frame.transform.lossyScale.x);
            if (Mathf.Approximately(frameScale, 0f))
            {
                return;
            }

            Bounds frameBounds = frame.bounds;
            Bounds backgroundBounds = background.bounds;

            float targetRight = frameBounds.max.x - margin * frameScale;
            if (backgroundBounds.max.x >= targetRight - Tolerance)
            {
                return;
            }

            float oldMinX = backgroundBounds.min.x;
            float width = targetRight - oldMinX;
            if (width <= 0f || backgroundBounds.size.x <= 0f)
            {
                return;
            }

            if (background.drawMode == SpriteDrawMode.Simple)
            {
                Vector3 scale = background.transform.localScale;
                scale.x *= width / backgroundBounds.size.x;
                background.transform.localScale = scale;
            }
            else
            {
                float lossyScaleX = background.transform.lossyScale.x;
                if (Mathf.Approximately(lossyScaleX, 0f))
                {
                    return;
                }

                Vector2 size = background.size;
                size.x = width / lossyScaleX;
                background.size = size;
            }

            float shift = oldMinX - background.bounds.min.x;
            background.transform.position += new Vector3(shift, 0f, 0f);
        }
    }
}
