#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Base
{
    [CustomPropertyDrawer(typeof(ShowIfAttribute))]
    public class ShowIfDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            ShowIfAttribute showIf = (ShowIfAttribute)attribute;
            bool shouldShow = CheckCondition(property, showIf);

            if (shouldShow)
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            ShowIfAttribute showIf = (ShowIfAttribute)attribute;
            bool shouldShow = CheckCondition(property, showIf);

            if (!shouldShow)
            {
                return 0f;
            }

            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        /// <summary>
        /// Kiểm tra điều kiện (hỗ trợ nested fields)
        /// </summary>
        private bool CheckCondition(SerializedProperty property, ShowIfAttribute showIf)
        {
            // Lấy property path để tìm parent
            string propertyPath = property.propertyPath;

            // Tìm condition field trong cùng parent
            SerializedProperty conditionProperty = FindConditionProperty(property, showIf.ConditionFieldName);

            if (conditionProperty == null)
            {
                // Debug.LogWarning($"[ShowIf] Không tìm thấy field: {showIf.ConditionFieldName}");
                return true; // Hiện field để dễ debug
            }

            // Kiểm tra có phải bool không
            if (conditionProperty.propertyType == SerializedPropertyType.Boolean)
            {
                return conditionProperty.boolValue == showIf.ExpectedValue;
            }

            Debug.LogWarning($"[ShowIf] Field {showIf.ConditionFieldName} không phải kiểu bool!");
            return true;
        }

        /// <summary>
        /// Tìm condition property trong cùng parent object
        /// </summary>
        private SerializedProperty FindConditionProperty(SerializedProperty property, string conditionFieldName)
        {
            // Lấy path của property hiện tại
            string propertyPath = property.propertyPath;

            // Nếu property nằm trong nested object (VD: "enterMoveConfig.duration")
            if (propertyPath.Contains("."))
            {
                // Lấy parent path (VD: "enterMoveConfig")
                string parentPath = propertyPath.Substring(0, propertyPath.LastIndexOf('.'));

                // Tìm condition field trong parent (VD: "enterMoveConfig.enabled")
                string conditionPath = parentPath + "." + conditionFieldName;

                SerializedProperty conditionProperty = property.serializedObject.FindProperty(conditionPath);

                if (conditionProperty != null)
                {
                    return conditionProperty;
                }
            }

            // Nếu không tìm thấy trong parent, tìm ở root level
            return property.serializedObject.FindProperty(conditionFieldName);
        }
    }
}
#endif