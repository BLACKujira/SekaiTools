using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SekaiTools.UI.GeneralSettingsWindow
{
    public class GSW_Item_Select : GSW_Item
    {
        [Header("Components")]
        public Text labelText;
        public Dropdown dropdown;

        public override void Initialize(ConfigUIItem configUIItem, GeneralSettingsWindow generalSettingsWindow)
        {
            ConfigUIItem_Select configUIItem_Select = configUIItem as ConfigUIItem_Select;
            if (configUIItem_Select == null) throw new ItemTypeMismatchException();

            if (labelText != null) labelText.text = configUIItem_Select.itemName;

            dropdown.ClearOptions();
            dropdown.AddOptions(new List<string>(configUIItem_Select.options));
            dropdown.value = Mathf.Clamp(configUIItem_Select.getValue(), 0, Mathf.Max(0, configUIItem_Select.options.Length - 1));
            dropdown.RefreshShownValue();

            dropdown.onValueChanged.AddListener((value) =>
            {
                configUIItem_Select.setValue(value);
            });
        }
    }
}