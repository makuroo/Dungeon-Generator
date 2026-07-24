using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Utils
{
    public static class Utils
    {
        public static T TryGetOrAdd<T>(this GameObject go) where T : Component
        {
            if (go.GetComponent<T>() == null)
            {
                go.AddComponent<T>();
            }
            return go.GetComponent<T>();
        }
    
        public static void ClearChildren(this Transform transform)
        {
            var transforms = transform.GetComponentsInChildren<Transform>();
            foreach (var t in transforms)
            {
                if(t == null) continue;
                if (t != transform)
                {
                    Object.DestroyImmediate(t.gameObject);
                }
            }
        }

        public static TextMesh CreateWorldText(Transform parent, Vector3 localPosition, float fontSize, string text,
             Color textColor, TextAnchor anchor = TextAnchor.MiddleCenter, TextAlignment alignment = TextAlignment.Center)
        {
            var go = new GameObject("WorldText")
            {
                transform =
                {
                    parent = parent,
                    localPosition = localPosition
                }
            };
            var textComp = go.TryGetOrAdd<TextMesh>();
            textComp.text = text;
            textComp.anchor = anchor;
            textComp.fontSize = (int)fontSize;
            textComp.alignment = alignment;
            textComp.color = textColor;
            
            
            return textComp;
        }
    }
}
