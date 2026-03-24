using System;

namespace Base
{
    /// <summary>
    /// Attribute để tạo button trong Inspector
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class ButtonAttribute : Attribute
    {
        public string ButtonName { get; private set; }

        public ButtonAttribute()
        {
            ButtonName = null;
        }

        public ButtonAttribute(string buttonName)
        {
            ButtonName = buttonName;
        }
    }
}