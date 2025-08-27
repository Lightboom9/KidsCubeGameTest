using UnityEngine;

namespace KCGT.Other
{
    public static class ScalingUtil
    {
        public static RectTransform canvasRectTransform { get; set; }

        public static float xScaling => canvasRectTransform.localScale.x;
        public static float yScaling => canvasRectTransform.localScale.y;
    }
}