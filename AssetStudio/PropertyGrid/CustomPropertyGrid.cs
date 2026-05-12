using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.Design;

#nullable enable

namespace AssetStudio.PropertyGrid
{
  public class CustomPropertyGrid : UserControl
  {
    public enum HitArea
    {
      NOTHING,
      CATEGORY_COLLAPSE,
      CATEGORY_ITEM,
      PROPERTY_NAME,
      PROPERTY_VALUE,
      PROPERTY_CUSTOM_EDITOR_BUTTON
    }

    private object?                         _propertyOwnerObject = null;
    private List<CustomPropertyDescriptor>  _properties = new();
    private int                             _selectedIndex = -1;
    private int                             _rowHeight = 22;
    private int                             _categoryHeaderHeight = 26;
    private Dictionary<string, List<CustomPropertyDescriptor>> _categories = new();

    private List<string>              _categoryOrder = new();

    private TextBox                   _editBox = new();
    private int                       _editRow = -1;
    private CustomPropertyDescriptor? _editProp = null;
    private bool                      _editButtonPushed = false;
    private int                       _editButtonIndex = -1;
    private int                       _mouseDownOnItemIndex = -1;
    private HitArea                   _mouseDownHitArea = HitArea.NOTHING;

    private VScrollBar                _vScroll = new();

    private int                       _contentHeight = 0;
    private int                       _scrollOffset = 0;
    private const int                 ScrollbarWidth = 18;
    private Dictionary<string, bool>  _categoryExpanded = new();

    private bool                      _updateLocked = false;
    private bool                      _itemsModified = false;
    private bool                      _redrawRequired = false;

    public event EventHandler<CustomPropertyGridStartEditorEventArgs>?  EditItem;
    public event EventHandler<PropertyValueChangedEventArgs>?           PropertyValueChanged;
    public event EventHandler<CustomPropertyGridDrawItemEventArgs>?     DrawItem;



    public CustomPropertyGrid()
    {
      DoubleBuffered = true;
      BorderStyle = BorderStyle.FixedSingle;

      SetStyle( ControlStyles.Selectable, true );
      TabStop = true;

      _editBox.Visible = false;
      _editBox.BorderStyle = BorderStyle.FixedSingle;
      _editBox.Leave += EditBox_Leave;
      _editBox.KeyDown += EditBox_KeyDown;

      Controls.Add( _editBox );

      _vScroll.Dock = DockStyle.Right;
      _vScroll.Visible = false;
      _vScroll.Scroll += VScroll_Scroll;
      Controls.Add( _vScroll );

      Resize += CustomPropertyGrid_Resize;
    }



    public new void Invalidate()
    {
      if ( _updateLocked )
      {
        _redrawRequired = true;
      }
      else
      {
        base.Invalidate();
      }
    }



#if NET10_0_OR_GREATER
    [DesignerSerializationVisibility( DesignerSerializationVisibility.Hidden )]
#endif
    public object? SelectedObject
    {
      get => _propertyOwnerObject;
      set
      {
        _propertyOwnerObject = value;
        ClearProperties();
        Invalidate();
      }
    }



    public void AddProperty( string displayName, object value, string category, string description,
                             PropertyType type = PropertyType.String, IPropertyEditor? editor = null,
                             object? tag = null )
    {
      if ( !_categories.ContainsKey( category ) )
      {
        _categories[category] = new List<CustomPropertyDescriptor>();
        if ( !_categoryExpanded.ContainsKey( category ) )
        {
          _categoryExpanded[category] = true;
        }
      }
      var propInfo = new CustomPropertyDescriptor() 
      { 
        Name = displayName, 
        Category = category,
        Type = type, 
        Description = description,
        Editor = editor,
        Value = value,
        _owner = this,
        Tag = tag
      };
      _categories[category].Add( propInfo );
      _properties.Add( propInfo );
      propInfo._itemIndex = _properties.Count - 1;

      _itemsModified = true;
      Resort();
      Invalidate();
    }



    public CustomPropertyDescriptor? GetProperty( string propertyName )
    {
      return _properties.FirstOrDefault( p => p.Name == propertyName );
    }



    private void Resort()
    {
      // Sort categories alphabetically
      _categoryOrder.Clear();
      _categoryOrder.AddRange( _categories.Keys.OrderBy( x => x, StringComparer.OrdinalIgnoreCase ) );
      UpdateContentHeightAndScrollbar();
    }



    public void ClearProperties()
    {
      _properties.Clear();
      _categories.Clear();
      _categoryOrder.Clear();
      /*
      if ( _propertyOwnerObject == null )
      {
        return;
      }

      var props = TypeDescriptor.GetProperties( _propertyOwnerObject );
      foreach ( PropertyDescriptor prop in props )
      {
        if ( !prop.IsBrowsable )
        {
          continue;
        }
        string category = prop.Category ?? "Misc";
        if ( !_categories.ContainsKey( category ) )
        {
          _categories[category] = new List<CustomPropertyDescriptor>();
          if ( !_categoryExpanded.ContainsKey( category ) )
          {
            _categoryExpanded[category] = true;
          }
        }
        _categories[category].Add( prop );
        _properties.Add( prop );
      }*/
    }



    private void UpdateContentHeightAndScrollbar()
    {
      if ( _updateLocked )
      {
        _itemsModified = true;
        return;
      }
      int totalRows = 0;
      foreach ( var category in _categoryOrder )
      {
        // category header
        totalRows += 1;
        if ( ( _categoryExpanded.TryGetValue( category, out bool expanded ) )
        && ( expanded ) )
        {
          totalRows += _categories[category].Count;
        }
      }
      _contentHeight = totalRows * _rowHeight + _categoryOrder.Count * ( _categoryHeaderHeight - _rowHeight );
      int clientH     = ClientSize.Height;
      bool needScroll = _contentHeight > clientH;

      _vScroll.Visible = needScroll;
      _vScroll.Maximum = Math.Max( _contentHeight - 1, 0 );
      _vScroll.LargeChange = clientH;
      _vScroll.SmallChange = _rowHeight;
      if ( !needScroll )
      {
        _scrollOffset = 0;
        _vScroll.Value = 0;
      }
      else
      {
        _vScroll.Value = Math.Max( 0, Math.Min( _vScroll.Value, _vScroll.Maximum - _vScroll.LargeChange + 1 ) );
        _scrollOffset = _vScroll.Value;
      }
      // Adjust edit box if visible
      if ( ( _editBox.Visible )
      &&   ( _editRow >= 0 ) )
      {
        int y = GetRowY( _editRow ) - _scrollOffset;
        _editBox.SetBounds( Width / 2 + 4, y + 2, Width / 2 - ScrollbarWidth - 8, _rowHeight - 4 );
      }
    }



    private void CustomPropertyGrid_Resize( object? sender, EventArgs e )
    {
      UpdateContentHeightAndScrollbar();
      Invalidate();
    }



    private void VScroll_Scroll( object? sender, ScrollEventArgs e )
    {
      EndEdit( false );
      _scrollOffset = _vScroll.Value;

      // Adjust edit box if visible
      if ( ( _editBox.Visible )
      &&   ( _editRow >= 0 ) )
      {
        int y = GetRowY( _editRow ) - _scrollOffset;
        _editBox.SetBounds( Width / 2 + 4, y + 2, Width / 2 - ScrollbarWidth - 8, _rowHeight - 4 );
      }
      Invalidate();
    }



    protected override void OnPaint( PaintEventArgs e )
    {
      base.OnPaint( e );
      var g = e.Graphics;
      int y = -_scrollOffset;
      int row = 0;

      using var catFont = new Font( Font, FontStyle.Bold );
      foreach ( var category in _categoryOrder )
      {
        // Draw category header
        bool expanded = _categoryExpanded.TryGetValue( category, out bool exp ) ? exp : true;

        g.FillRectangle( Brushes.LightGray, 0, y, Width - ( _vScroll.Visible ? ScrollbarWidth : 0 ), _categoryHeaderHeight );
        if ( !expanded )
        {
          g.DrawLine( Pens.Black, 0, y + _categoryHeaderHeight - 1, Width - ( _vScroll.Visible ? ScrollbarWidth : 0 ), y + _categoryHeaderHeight - 1 );
        }

        // Draw expand/collapse indicator
        Rectangle indicatorRect = new Rectangle(4, y + ( _categoryHeaderHeight - 12) / 2, 12, 12 );
        DrawExpandCollapseIndicator( g, indicatorRect, expanded );
        g.DrawString( category, catFont, Brushes.Black, 20, y + 3 );
        y += _categoryHeaderHeight;

        if ( expanded )
        {
          foreach ( var prop in _categories[category] )
          {
            bool selected = ( row == _selectedIndex );
            var bgBrush   = selected ? Brushes.LightBlue : Brushes.White;
            g.FillRectangle( bgBrush, 0, y, Width - ( _vScroll.Visible ? ScrollbarWidth : 0 ), _rowHeight );
            if ( selected )
            {
              ControlPaint.DrawFocusRectangle( g, new Rectangle( 0, y + 1, Width - 2 - ( _vScroll.Visible ? ScrollbarWidth : 0 ), _rowHeight - 1 ) );
            }
            g.DrawLine( Pens.LightGray, 0, y, Width - ( _vScroll.Visible ? ScrollbarWidth : 0 ), y );
            g.DrawString( prop.Name, Font, Brushes.Black, 4, y + 2 );

            OnDrawItem( g, y, _rowHeight, category, prop );

            y += _rowHeight;
            row++;
          }
        }
        else
        {
          // If collapsed, skip properties
          row += _categories[category].Count;
        }
      }
    }



    public class CustomPropertyGridDrawItemEventArgs : EventArgs
    {
      public Graphics Graphics
      {
        get;
      }
      public Rectangle Bounds
      {
        get;
      }
      public CustomPropertyDescriptor Property
      {
        get;
      }
      public object Value
      {
        get;
      }
      public string Category
      {
        get;
      }
      public bool Handled
      {
        get; set;
      }
      public CustomPropertyGridDrawItemEventArgs( Graphics graphics, Rectangle bounds, string category, CustomPropertyDescriptor property, object value )
      {
        Graphics = graphics;
        Bounds = bounds;
        Property = property;
        Value = value;
        Category = category;
        Handled = false;
      }
    }

    

    public class CustomPropertyGridStartEditorEventArgs : EventArgs
    {
      public object EditedObject { get; }
      public CustomPropertyDescriptor Property { get; }
      public object Value { get; }
      public Rectangle Bounds { get; }
      public bool Handled { get; }
      public object? Tag { get; }
      public CustomPropertyGrid Owner { get; }

      public CustomPropertyGridStartEditorEventArgs( CustomPropertyGrid owner,
                                                     object editedObject, 
                                                     CustomPropertyDescriptor property, 
                                                     object value, 
                                                     Rectangle itemBounds,
                                                     object? tag = null )
      {
        EditedObject  = editedObject;
        Property      = property;
        Value         = value;
        Bounds        = itemBounds;
        Tag           = tag;
        Owner         = owner;
      }
    }

    


    public class PropertyValueChangedEventArgs : EventArgs
    {
      public object EditedObject { get; }
      public CustomPropertyDescriptor Property { get; }
      public object Value { get; }

      public PropertyValueChangedEventArgs( object editedObject, CustomPropertyDescriptor property, object value )
      {
        EditedObject = editedObject;
        Property = property;
        Value = value;
      }
    }





    // Store button bounds for each row for hit testing
    private Dictionary<int, Rectangle> _editorButtonBounds = new();



    private void OnDrawItem(Graphics g, int y, int rowHeight, string category, CustomPropertyDescriptor prop )
    {
      object value = prop.Value;
      var bounds = new Rectangle( Width / 2 + 24, y + 2, Width / 2 - ( _vScroll.Visible ? ScrollbarWidth : 0 ) - 8 - 24, rowHeight - 4 );
      var args = new CustomPropertyGridDrawItemEventArgs(g, bounds, category, prop, value);
      DrawItem?.Invoke(this, args);

      bool hasCustomEditor = ( prop.Editor != null );
      Rectangle buttonRect = Rectangle.Empty;

      g.DrawLine( Pens.Gray, Width / 2 + 4 - 1, y + 2, Width / 2 + 4 - 1, y + 2 + rowHeight - 4 );

      if ( !args.Handled )
      {
        // Use UITypeEditor.PaintValue if available
        if ( ( prop.Editor != null )
        &&   ( prop.Editor.CustomPaintAvailable ) )
        {
          // Draw editor preview
          var previewBounds = new Rectangle( Width / 2 + 4, y + 2, 16, rowHeight - 4 );
          var pve = new PaintValueArgs( g, previewBounds, value );
          prop.Editor.PaintValue( pve );

          // draw a border around the preview
          g.DrawRectangle(Pens.Black, previewBounds);

          g.DrawString( pve.DisplayText, Font, Brushes.Black, bounds.Left, bounds.Top );
        }
        else
        {
          // Fallback: draw as text
          string valueStr = value?.ToString() ?? "";
          g.DrawString(valueStr, Font, Brushes.Black, bounds.Left, bounds.Top);
        }
      }
      // Draw editor button if needed
      if ( hasCustomEditor )
      {
        int buttonWidth = rowHeight - 6;
        buttonRect = new Rectangle(bounds.Right - buttonWidth, bounds.Top, buttonWidth, bounds.Height);

        var states = ButtonState.Flat;
        if ( ( _editButtonPushed )
        &&   ( _editRow == _editButtonIndex ) )
        {
          states |= ButtonState.Pushed;
        }
        ControlPaint.DrawButton( g, buttonRect, states );
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString("...", Font, Brushes.Black, buttonRect, sf);
        _editorButtonBounds[_editRow >= 0 ? _editRow : _selectedIndex] = buttonRect;
      }
      else
      {
        _editorButtonBounds.Remove(_editRow >= 0 ? _editRow : _selectedIndex);
      }
    }



    private void DrawExpandCollapseIndicator( Graphics g, Rectangle rect, bool expanded )
    {
      Point[] triangle;
      if ( expanded )
      {
        // Down arrow
        triangle = new[]
        {
          new Point( rect.Left + 2, rect.Top + 4 ),
          new Point( rect.Right - 2, rect.Top + 4 ),
          new Point( rect.Left + rect.Width / 2, rect.Bottom - 2 )
        };
      }
      else
      {
        // Right arrow
        triangle = new[]
        {
          new Point( rect.Left + 4, rect.Top + 2 ),
          new Point( rect.Right - 2, rect.Top + rect.Height / 2 ),
          new Point( rect.Left + 4, rect.Bottom - 2 )
        };
      }
      g.FillPolygon( Brushes.Black, triangle );
    }



    protected override void OnMouseUp( MouseEventArgs e )
    {
      if ( IsEditorActive() )
      {
        return;
      }
      base.OnMouseUp( e );

      int y = -_scrollOffset;
      int row = 0;
      foreach ( var category in _categoryOrder )
      {
        y += _categoryHeaderHeight;
        bool expanded = _categoryExpanded.TryGetValue( category, out bool expd ) ? expd : true;
        if ( expanded )
        {
          foreach ( var prop in _categories[category] )
          {
            var bounds = new Rectangle( Width / 2 + 4, y + 2, Width / 2 - ( _vScroll.Visible ? ScrollbarWidth : 0 ) - 8, _rowHeight - 4 );
            if ( ( bounds.Contains( e.Location ) )
            &&   ( row == _mouseDownOnItemIndex ) )
            {
              bool hasCustomEditor = ( prop.Editor != null );
              Rectangle buttonRect = Rectangle.Empty;
              if ( hasCustomEditor )
              {
                int buttonWidth = _rowHeight - 6;
                buttonRect = new Rectangle( bounds.Right - buttonWidth, bounds.Top, buttonWidth, bounds.Height );
              }
              if ( ( hasCustomEditor )
              &&   ( buttonRect.Contains( e.Location ) ) )
              {
                //if ( !prop.IsReadOnly )
                {
                  StartEdit( row, prop, y );
                  return;
                }
              }
              if ( ( e.Y >= y )
              &&   ( e.Y < y + _rowHeight )
              &&   ( !hasCustomEditor || !buttonRect.Contains( e.Location ) ) )
              {
                /*
                if ( prop.IsReadOnly )
                {
                  return;
                }*/
                StartEdit( row, prop, y );
                return;
              }
            }
            y += _rowHeight;
            ++row;
          }
        }
        else
        {
          row += _categories[category].Count;
        }
      }
    }



    protected HitArea HitTest( Point pos )
    {
      int y = -_scrollOffset;
      int row = 0;
      foreach ( var category in _categoryOrder )
      {
        Rectangle indicatorRect = new Rectangle( 4, y + ( _categoryHeaderHeight - 12 ) / 2, 12, 12 );

        // Check if click is on expand/collapse indicator
        if ( ( pos.Y >= y )
        &&   ( pos.Y < y + _categoryHeaderHeight )
        &&   ( pos.X >= indicatorRect.Left )
        &&   ( pos.X <= indicatorRect.Right ) )
        {
          return HitArea.CATEGORY_COLLAPSE;
        }
        if ( ( pos.Y >= y )
        &&   ( pos.Y < y + _categoryHeaderHeight ) )
        {
          return HitArea.CATEGORY_ITEM;
        }

        y += _categoryHeaderHeight;
        bool expanded = _categoryExpanded.TryGetValue( category, out bool expd ) ? expd : true;
        if ( expanded )
        {
          foreach ( var prop in _categories[category] )
          {
            if ( ( pos.Y >= y )
            &&   ( pos.Y < y + _rowHeight ) )
            {
              var boundsValueArea = new Rectangle( Width / 2 + 4, y + 2, Width / 2 - (_vScroll.Visible ? ScrollbarWidth : 0) - 8, _rowHeight - 4 );
              if ( boundsValueArea.Contains( pos ) )
              {
                bool hasCustomEditor = ( prop.Editor != null );
                Rectangle buttonRect = Rectangle.Empty;
                if ( hasCustomEditor )
                {
                  int buttonWidth = _rowHeight - 6;
                  buttonRect = new Rectangle( boundsValueArea.Right - buttonWidth, boundsValueArea.Top, buttonWidth, boundsValueArea.Height );
                }
                if ( ( hasCustomEditor )
                &&   ( buttonRect.Contains( pos ) ) )
                {
                  return HitArea.PROPERTY_CUSTOM_EDITOR_BUTTON;
                }
              }
              if ( pos.X >= Width / 2 + 4 )
              {
                return HitArea.PROPERTY_VALUE;
              }
              return HitArea.PROPERTY_NAME;
            }
            y += _rowHeight;
            row++;
          }
        }
        else
        {
          row += _categories[category].Count;
        }
      }
      return HitArea.NOTHING;
    }



    protected override void OnMouseDown( MouseEventArgs e )
    {
      if ( IsEditorActive() )
      {
        return;
      }
      base.OnMouseDown( e );
      Focus();

      _mouseDownHitArea = HitArea.NOTHING;
      int y = -_scrollOffset;
      int row = 0;
      foreach ( var category in _categoryOrder )
      {
        Rectangle indicatorRect = new Rectangle( 4, y + ( _categoryHeaderHeight - 12 ) / 2, 12, 12 );

        // Check if click is on expand/collapse indicator
        if ( ( e.Y >= y )
        &&   ( e.Y < y + _categoryHeaderHeight )
        &&   ( e.X >= indicatorRect.Left )
        &&   ( e.X <= indicatorRect.Right ) )
        {
          _mouseDownHitArea = HitArea.CATEGORY_COLLAPSE;
          if ( _categoryExpanded[category] )
          {
            CollapseCategory( category );
          }
          else
          {
            ExpandCategory( category );
          }
          return;
        }
        if ( ( e.Y >= y )
        &&   ( e.Y < y + _categoryHeaderHeight ) )
        {
          _mouseDownHitArea = HitArea.CATEGORY_ITEM;
          return;
        }

        y += _categoryHeaderHeight;
        bool expanded = _categoryExpanded.TryGetValue( category, out bool expd ) ? expd : true;
        if ( expanded )
        {
          foreach ( var prop in _categories[category] )
          {
            if ( ( e.Y >= y )
            &&   ( e.Y < y + _rowHeight ) )
            {
              var boundsValueArea = new Rectangle( Width / 2 + 4, y + 2, Width / 2 - (_vScroll.Visible ? ScrollbarWidth : 0) - 8, _rowHeight - 4 );
              if ( boundsValueArea.Contains( e.Location ) )
              {
                _mouseDownOnItemIndex = row;
                if ( _selectedIndex != row )
                {
                  EndEdit( false );
                  _selectedIndex = row;
                  Invalidate();
                }
                bool hasCustomEditor = ( prop.Editor != null );
                Rectangle buttonRect = Rectangle.Empty;
                if ( hasCustomEditor )
                {
                  int buttonWidth = _rowHeight - 6;
                  buttonRect = new Rectangle( boundsValueArea.Right - buttonWidth, boundsValueArea.Top, buttonWidth, boundsValueArea.Height );
                }
                if ( ( hasCustomEditor )
                &&   ( buttonRect.Contains( e.Location ) ) )
                {
                  _mouseDownHitArea = HitArea.PROPERTY_CUSTOM_EDITOR_BUTTON;
                  _editButtonPushed = true;
                  _editButtonIndex = row;
                  // Clicked the editor button
                  _selectedIndex = row;
                  Invalidate();
                  return;
                }
              }
              if ( e.X >= Width / 2 + 4 )
              {
                _mouseDownHitArea = HitArea.PROPERTY_VALUE;
              }
              else
              {
                _mouseDownHitArea = HitArea.PROPERTY_NAME;
              }
              if ( _selectedIndex != row )
              {
                EndEdit( false );
                _selectedIndex = row;
                Invalidate();
              }
              return;
            }            
            y += _rowHeight;
            row++;
          }
        }
        else
        {
          row += _categories[category].Count;
        }
      }
    }



    private void StartEdit( int row, CustomPropertyDescriptor prop, int y )
    {
      if ( InvokeRequired )
      {
        Invoke( new Action( () => StartEdit( row, prop, y ) ) );
        return;
      }
      if ( _editProp != null )
      {
        EndEdit( false );
        return;
      }
      if ( prop.Value == null )
      {
        return;
      }
      //Debug.Log( $"StartEdit for row {row}, property {prop.Name}:{( prop.Value?? "" ).ToString()}" );

      _editRow = row;
      _editProp = prop;
      object value = prop.Value;

      var itemBounds = GetItemValueBounds( row );
      var screenItemBounds = RectangleToScreen( itemBounds );

      var args = new CustomPropertyGridStartEditorEventArgs( this, SelectedObject!, prop, value, screenItemBounds, Tag );

      EditItem?.Invoke( this, args );
      if ( !args.Handled )
      {
        // Fallback: use in-place TextBox for simple types
        if ( prop.Editor != null )
        {
          if ( !prop.Editor.IsModal )
          {
            prop.Editor.EditorClosed += OnEditorClosed;
          }

          var newValue = prop.Editor.EditValue( args );
          if ( prop.Editor.IsModal )
          {
            prop.Value = newValue;
            PropertyValueChanged?.Invoke( this, new PropertyValueChangedEventArgs( _propertyOwnerObject!, prop, newValue ) );
            _editRow = -1;
            _editProp = null;
            Invalidate();
          }
        }
        else
        {
          OnInternalEditor( SelectedObject, prop, value, itemBounds );
        }
        return;
      }

      if ( value != prop.Value )
      {
        // Value was changed by the event handler
        Invalidate();
        return;
      }
    }



    private void OnEditorClosed( object newValue )
    {
      if ( _editProp != null )
      {
        _editProp.Editor.EditorClosed -= OnEditorClosed;
        _editProp.Value = newValue;
        PropertyValueChanged?.Invoke( this, new PropertyValueChangedEventArgs( _propertyOwnerObject!, _editProp, newValue ) );
      }
      _editRow = -1;
      _editProp = null;
      Invalidate();
    }



    private void OnInternalEditor( object? selectedObject, CustomPropertyDescriptor prop, object value, Rectangle itemBounds )
    {
      if ( prop.Type == PropertyType.Bool )
      {
        // Toggle boolean value directly
        bool boolValue = (bool)value;

        prop.Value = !boolValue;
        PropertyValueChanged?.Invoke( this, new PropertyValueChangedEventArgs( _propertyOwnerObject!, prop, !boolValue ) );
        _editRow = -1;
        _editProp = null;
        Invalidate();
      }
      else
      {
        _editBox.Text = value?.ToString() ?? "";
        _editBox.SetBounds( itemBounds.Left, itemBounds.Top, itemBounds.Width, itemBounds.Height );
        _editBox.Visible = true;
        _editBox.Focus();
        _editBox.SelectAll();
      }
    }



    private bool IsEditorActive()
    {
      return _editProp != null;
    }



    private void EndEdit( bool commit )
    {
      if ( _editProp != null )
      {
        if ( _editProp.Editor != null )
        {
          _editProp.Editor.Close();
        }
        else if ( _editBox != null )
        {
          if ( commit )
          {
            _editProp.Value = _editBox.Text;
            PropertyValueChanged?.Invoke( this, new PropertyValueChangedEventArgs( _propertyOwnerObject!, _editProp, _editBox.Text ) );
          }
          _editBox.Visible = false;
        }
        
        _editRow = -1;
        _editProp = null;
        Invalidate();
      }
    }



    private void EditBox_Leave( object? sender, EventArgs e )
    {
      EndEdit( true );
    }



    private void EditBox_KeyDown( object? sender, KeyEventArgs e )
    {
      if ( ( e.KeyCode == Keys.Enter )
      ||   ( e.KeyCode == Keys.Tab ) )
      {
        EndEdit( true );
        e.Handled = true;
      }
      else if ( e.KeyCode == Keys.Escape )
      {
        EndEdit( false );
        e.Handled = true;
      }
    }



    protected override bool IsInputKey( Keys keyData )
    {
      if ( ( keyData == Keys.Up )
      ||   ( keyData == Keys.Down ) )
      {
        return true;
      }
      return base.IsInputKey( keyData );
    }



    protected override void OnKeyDown( KeyEventArgs e )
    {
      base.OnKeyDown( e );
      if ( _editBox.Visible )
      {
        return;
      }
      if ( ( e.KeyCode == Keys.Up )
      &&   ( _selectedIndex > 0 ) )
      {
        _selectedIndex--;
        EnsureRowVisible( _selectedIndex );
        Invalidate();
        e.Handled = true;
      }
      else if ( ( e.KeyCode == Keys.Down )
      &&        ( _selectedIndex < _properties.Count - 1 ) )
      {
        _selectedIndex++;
        EnsureRowVisible( _selectedIndex );
        Invalidate();
        e.Handled = true;
      }
      else if ( ( e.KeyCode == Keys.Enter )
      &&        ( _selectedIndex >= 0 ) )
      {
        var prop = _properties[_selectedIndex];
        //if ( !prop.IsReadOnly )
        {
          int y = GetRowY( _selectedIndex ) - _scrollOffset;
          StartEdit( _selectedIndex, prop, y );
        }
        e.Handled = true;
      }
    }



    protected override void OnMouseWheel( MouseEventArgs e )
    {
      if ( IsEditorActive() )
      {
        return;
      }
      base.OnMouseWheel( e );

      if ( ( !_vScroll.Visible )
      ||   ( _contentHeight <= ClientSize.Height ) )
      {
        return;
      }
      EndEdit( false );
      int lines = SystemInformation.MouseWheelScrollLines;
      int deltaRows = ( e.Delta * lines) / 120; // 120 is WHEEL_DELTA
      int newValue = _vScroll.Value - deltaRows * _rowHeight;
      newValue = Math.Max( 0, Math.Min( newValue, _vScroll.Maximum - _vScroll.LargeChange + 1 ) );
      if ( newValue != _vScroll.Value )
      {
        _vScroll.Value = newValue;
        _scrollOffset = _vScroll.Value;

        // Adjust edit box if visible
        if ( ( _editBox.Visible )
        && ( _editRow >= 0 ) )
        {
          int y = GetRowY(_editRow) - _scrollOffset;
          _editBox.SetBounds( Width / 2 + 4, y + 2, Width / 2 - ScrollbarWidth - 8, _rowHeight - 4 );
        }
        Invalidate();
      }
    }



    private int GetRowY( int rowIndex )
    {
      int y = 0;
      int row = 0;
      foreach ( var category in _categoryOrder )
      {
        y += _categoryHeaderHeight;
        bool expanded = _categoryExpanded.TryGetValue(category, out bool expd ) ? expd : true;
        if ( expanded )
        {
          foreach ( var prop in _categories[category] )
          {
            if ( row == rowIndex )
            {
              return y;
            }
            y += _rowHeight;
            row++;
          }
        }
        else
        {
          foreach ( var prop in _categories[category] )
          {
            if ( row == rowIndex )
            {
              return y; // collapsed, but still need to return header y
            }
            row++;
          }
        }
      }
      return y;
    }



    private void EnsureRowVisible( int rowIndex )
    {
      int y = GetRowY(rowIndex);
      int viewTop = _scrollOffset;
      int viewBottom = _scrollOffset + ClientSize.Height - 1;
      if ( y < viewTop )
      {
        _vScroll.Value = Math.Max( 0, y );
        _scrollOffset = _vScroll.Value;
      }
      else if ( y + _rowHeight > viewBottom )
      {
        _vScroll.Value = Math.Min( _vScroll.Maximum - _vScroll.LargeChange + 1, y + _rowHeight - ClientSize.Height );
        _scrollOffset = _vScroll.Value;
      }
    }



    public void CollapseCategory( string categoryName )
    {
      if ( _categoryExpanded.ContainsKey( categoryName ) )
      {
        // Abort edit if the selected item is in this category and edit is active
        if ( ( _editBox.Visible )
        && ( _editRow >= 0 )
        && ( _categories.TryGetValue( categoryName, out var props ) ) )
        {
          int row = 0;
          foreach ( var cat in _categoryOrder )
          {
            if ( cat == categoryName )
            {
              break;
            }
            row += 1; // header
            if ( _categoryExpanded.TryGetValue( cat, out bool expd ) ? expd : true )
            {
              row += _categories[cat].Count;
            }
          }
          int startRow = row;
          int endRow = startRow + props.Count - 1;
          if ( ( _editRow >= startRow )
          && ( _editRow <= endRow ) )
          {
            EndEdit( false );
          }
        }
        _categoryExpanded[categoryName] = false;
        UpdateContentHeightAndScrollbar();
        Invalidate();
      }
    }



    public void ExpandCategory( string categoryName )
    {
      if ( _categoryExpanded.ContainsKey( categoryName ) )
      {
        _categoryExpanded[categoryName] = true;
        UpdateContentHeightAndScrollbar();
        Invalidate();
      }
    }



    public Rectangle GetItemBounds(int rowIndex)
    {
      if ( ( rowIndex < 0 )
      ||   ( rowIndex >= _properties.Count ) )
      {
        return Rectangle.Empty;
      }
      int y = -_scrollOffset;
      int row = 0;
      foreach (var category in _categoryOrder)
      {
        y += _categoryHeaderHeight;
        bool expanded = _categoryExpanded.TryGetValue(category, out bool expd) ? expd : true;
        if (expanded)
        {
          foreach (var prop in _categories[category])
          {
            if (row == rowIndex)
            {
              return new Rectangle(0, y, Width - (_vScroll.Visible ? ScrollbarWidth : 0), _rowHeight);
            }
            y += _rowHeight;
            row++;
          }
        }
        else
        {
          row += _categories[category].Count;
        }
      }
      return Rectangle.Empty;
    }



    public Rectangle GetItemValueBounds( int rowIndex )
    {
      var rect = GetItemBounds( rowIndex );
      if ( rect == Rectangle.Empty )
      {
        return Rectangle.Empty;
      }
      rect.Width -= rect.Width / 2 - 24;
      rect.X += Width / 2 + 24;
      return rect;
    }



    public void BeginUpdate()
    {
      _updateLocked = true;
    }



    public void EndUpdate()
    {
      if ( _updateLocked )
      {
        _updateLocked = false;

        if ( _itemsModified )
        {
          UpdateContentHeightAndScrollbar();
          _redrawRequired = true;
        }
        if ( _redrawRequired )
        {
          _redrawRequired = false;
          Invalidate();
        }
      }
    }



  }






}
