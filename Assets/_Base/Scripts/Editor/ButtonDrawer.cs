#if UNITY_EDITOR
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Base
{
    [CustomEditor(typeof(MonoBehaviour), true)]
    public class ButtonDrawer : Editor
    {
        public override void OnInspectorGUI()
        {
            // Vẽ Inspector bình thường
            DrawDefaultInspector();

            // Thêm khoảng cách
            EditorGUILayout.Space(10);

            // Tìm tất cả methods có [Button]
            var methods = target.GetType()
                .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            foreach (var method in methods)
            {
                // Kiểm tra có [Button] attribute không
                var buttonAttr = method.GetCustomAttribute<ButtonAttribute>();
                if (buttonAttr != null)
                {
                    // Tên button: dùng custom name hoặc tên method
                    string buttonName = string.IsNullOrEmpty(buttonAttr.ButtonName)
                        ? method.Name
                        : buttonAttr.ButtonName;

                    // Vẽ button
                    if (GUILayout.Button(buttonName))
                    {
                        // Gọi method khi click
                        method.Invoke(target, null);
                    }
                }
            }
        }
    }
}
#endif