using System;
using UnityEngine;

/// <summary>
/// Attribute để hiện field khi điều kiện = true
/// Sử dụng: [ShowIf("tênBiến")]
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public class ShowIfAttribute : PropertyAttribute
{
    public string ConditionFieldName { get; private set; }
    public bool ExpectedValue { get; private set; }

    /// <summary>
    /// Hiện field khi condition = true
    /// </summary>
    public ShowIfAttribute(string conditionFieldName)
    {
        ConditionFieldName = conditionFieldName;
        ExpectedValue = true;
    }

    /// <summary>
    /// Hiện field khi condition = expectedValue
    /// </summary>
    public ShowIfAttribute(string conditionFieldName, bool expectedValue)
    {
        ConditionFieldName = conditionFieldName;
        ExpectedValue = expectedValue;
    }
}