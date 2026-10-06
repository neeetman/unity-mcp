#if UNITY_2019_1_OR_NEWER && !UNITY_2021_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor.UIElements;

// Part of MCP for Unity's compat-shim family (see UnityCompatShims.cs in Runtime/Helpers).
// UnityEngine.UIElements.DropdownField was added in Unity 2021.1. Older editors only have the
// editor-only PopupField<T>, which has no public "choices" property and cannot be created from UXML.
// This shim provides a DropdownField with the same surface the package uses (choices, index, value,
// the (choices, defaultIndex, formatSelected, formatListItem) constructor, and the UXML
// <ui:DropdownField choices="a,b" index="0" label="..."/> element) so the window code and UXML files
// stay identical across Unity versions.
// HelpBox / HelpBoxMessageType (UnityEngine.UIElements, 2021.1+) get a minimal equivalent for the same reason.
namespace UnityEngine.UIElements
{
    public enum HelpBoxMessageType
    {
        None,
        Info,
        Warning,
        Error,
    }

    public class HelpBox : VisualElement
    {
        private readonly Label _label = new Label();

        public string text
        {
            get { return _label.text; }
            set { _label.text = value; }
        }

        public HelpBox() : this(string.Empty, HelpBoxMessageType.None)
        {
        }

        public HelpBox(string text, HelpBoxMessageType messageType)
        {
            AddToClassList("unity-help-box");
            style.flexDirection = FlexDirection.Row;
            style.paddingTop = 4;
            style.paddingBottom = 4;
            style.paddingLeft = 6;
            style.paddingRight = 6;
            style.borderTopLeftRadius = 3;
            style.borderTopRightRadius = 3;
            style.borderBottomLeftRadius = 3;
            style.borderBottomRightRadius = 3;
            style.backgroundColor = new Color(0.5f, 0.5f, 0.5f, 0.15f);

            if (messageType == HelpBoxMessageType.Warning)
                style.backgroundColor = new Color(1f, 0.75f, 0.1f, 0.18f);
            else if (messageType == HelpBoxMessageType.Error)
                style.backgroundColor = new Color(0.9f, 0.2f, 0.2f, 0.2f);

            _label.text = text;
            _label.style.whiteSpace = WhiteSpace.Normal;
            _label.style.flexShrink = 1;
            Add(_label);
        }
    }

    public class DropdownField : PopupField<string>
    {
        private static readonly PropertyInfo ChoicesProperty =
            typeof(BasePopupField<string, string>).GetProperty(
                "choices", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        public new class UxmlFactory : UxmlFactory<DropdownField, UxmlTraits> { }

        public new class UxmlTraits : BaseField<string>.UxmlTraits
        {
            private readonly UxmlStringAttributeDescription _choices =
                new UxmlStringAttributeDescription { name = "choices" };
            private readonly UxmlIntAttributeDescription _index =
                new UxmlIntAttributeDescription { name = "index", defaultValue = -1 };

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var field = (DropdownField)ve;
                string raw = _choices.GetValueFromBag(bag, cc);
                var list = new List<string>();
                if (!string.IsNullOrEmpty(raw))
                {
                    foreach (string part in raw.Split(','))
                        list.Add(part.Trim());
                }
                field.choices = list;
                int index = _index.GetValueFromBag(bag, cc);
                if (index >= 0 && index < list.Count)
                    field.index = index;
            }
        }

        public DropdownField()
        {
            choices = new List<string>();
        }

        public DropdownField(string label) : base(label)
        {
            choices = new List<string>();
        }

        public DropdownField(List<string> choices, int defaultIndex,
            Func<string, string> formatSelectedValueCallback = null,
            Func<string, string> formatListItemCallback = null)
            : base(choices, defaultIndex, formatSelectedValueCallback, formatListItemCallback)
        {
        }

        public List<string> choices
        {
            get { return (List<string>)ChoicesProperty.GetValue(this, null); }
            set { ChoicesProperty.SetValue(this, value ?? new List<string>(), null); }
        }
    }
}
#endif
