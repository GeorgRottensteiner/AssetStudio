using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;

namespace DecentForms
{
    public class PropertyGridControl : Control
    {
        private object? _selectedObject;
        private List<PropertyDescriptor> _properties = new();
        private int _selectedIndex = -1;
        private int _rowHeight = 20;
        private int _categoryHeaderHeight = 24;
        private Dictionary<string, List<PropertyDescriptor>> _categories = new();
        private List<string> _categoryOrder = new();

        public PropertyGridControl(GUIManager manager) : base(manager)
        {
            this.CanBeFocused = true;
        }

        public object? SelectedObject
        {
            get => _selectedObject;
            set
            {
                _selectedObject = value;
                RefreshProperties();
                Invalidate();
            }
        }

        private void RefreshProperties()
        {
            _properties.Clear();
            _categories.Clear();
            _categoryOrder.Clear();
            if (_selectedObject == null) return;
            var props = TypeDescriptor.GetProperties(_selectedObject);
            foreach (PropertyDescriptor prop in props)
            {
                string category = prop.Category ?? "Misc";
                if (!_categories.ContainsKey(category))
                {
                    _categories[category] = new List<PropertyDescriptor>();
                    _categoryOrder.Add(category);
                }
                _categories[category].Add(prop);
                _properties.Add(prop);
            }
        }

        protected override void OnPaint(ControlRenderer renderer)
        {
            int y = 0;
            int row = 0;
            foreach (var category in _categoryOrder)
            {
                // Draw category header
                renderer.FillRectangle(0, y, Width, _categoryHeaderHeight, 0xFFE0E0E0);
                renderer.DrawText(category, 4, y + 2, Width - 8, _categoryHeaderHeight - 4, TextAlignment.LEFT, 0xFF000000);
                y += _categoryHeaderHeight;
                foreach (var prop in _categories[category])
                {
                    bool selected = (row == _selectedIndex);
                    uint bgColor = selected ? 0xFFCCE5FF : 0xFFFFFFFF;
                    renderer.FillRectangle(0, y, Width, _rowHeight, bgColor);
                    renderer.DrawText(prop.DisplayName, 4, y + 2, Width / 2 - 8, _rowHeight - 4, TextAlignment.LEFT, 0xFF000000);
                    object? value = prop.GetValue(_selectedObject);
                    string valueStr = value?.ToString() ?? "";
                    renderer.DrawText(valueStr, Width / 2 + 4, y + 2, Width / 2 - 8, _rowHeight - 4, TextAlignment.LEFT, 0xFF000000);
                    y += _rowHeight;
                    row++;
                }
            }
        }

        // TODO: Add mouse/keyboard handling for selection and editing
    }
}
