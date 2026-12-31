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

    public class HitResult
    {
      public HitArea                    Area = HitArea.NOTHING;
      public string?                    Category = null;
      public CustomPropertyDescriptor?  Property = null;
      public int                        ItemIndex = -1; 
      


      public static bool operator==(HitResult a, HitResult b)
      {
        return (a.Area == b.Area )
            && (a.Category == b.Category )
            && (a.Property == b.Property )
            && (a.ItemIndex == b.ItemIndex );
      }
      public static bool operator !=( HitResult a, HitResult b )
      {
        return ( a.Area != b.Area )
            || ( a.Category != b.Category )
            || ( a.Property != b.Property )
            || ( a.ItemIndex != b.ItemIndex );
      }

      public override bool Equals( object? obj )
      {
        if ( ReferenceEquals( this, obj ) )
        {
          return true;
        }
        if ( ReferenceEquals( obj, null ) )
        {
          return false;
        }
        return this == (HitResult)obj;
      }

      public override int GetHashCode()
      {
        throw new NotImplementedException();
      }
    }


    private object?                         _propertyOwnerObject = null;
    private List<CustomPropertyDescriptor>  _properties = new();
    private CustomPropertyDescriptor?       _selectedProperty = null;
    private int                             _selectedIndex = -1;
    private int                             _rowHeight = 22;
    private int                             _categoryHeaderHeight = 26;
    private Dictionary<string, List<CustomPropertyDescriptor>> _categories = new();

    private List<string>              _categoryOrder = new();

    private TextBox                   _editBox = new();
    private int                       _editRow = -1;
    private CustomPropertyDescriptor? _editProp = null;
    private bool                      _editButtonPushed = false;
    private HitResult                 _mouseDownHitArea = new HitResult() { Area = HitArea.NOTHING };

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
    public event EventHandler<CategoryToggledEventArgs>?                CategoryToggled;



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
        if ( ( _selectedCategoryItem == category )
        &&   ( Focused ) )
        {
            ControlPaint.DrawFocusRectangle( g, new Rectangle( 0, y, Width - ( _vScroll.Visible ? ScrollbarWidth : 0 ), _categoryHeaderHeight ) );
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
            if ( ( selected )
            &&   ( Focused ) )
            {
              ControlPaint.DrawFocusRectangle( g, new Rectangle( 0, y + 1, Width - 2 - ( _vScroll.Visible ? ScrollbarWidth : 0 ), _rowHeight - 1 ) );
            }
            g.DrawLine( Pens.LightGray, 0, y, Width - ( _vScroll.Visible ? ScrollbarWidth : 0 ), y );
            g.DrawString( prop.Name, Font, Brushes.Black, 4, y + 2 );

            OnDrawItem( g, y, _rowHeight, category, prop, row );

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




    public class CategoryToggledEventArgs : EventArgs
    {
      public string Category { get; }
      public bool Collapsed { get; }



      public CategoryToggledEventArgs( string category, bool collapsed )
      {
        Category = category;
        Collapsed = collapsed;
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
    private string? _selectedCategoryItem;

    private void OnDrawItem(Graphics g, int y, int rowHeight, string category, CustomPropertyDescriptor prop, int itemIndex )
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
          var pve = new PaintValueArgs( g, previewBounds, value, Tag );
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
        &&   ( _selectedIndex == itemIndex ) )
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

      var hitResult = HitTest( e.X, e.Y );

      if ( hitResult != _mouseDownHitArea )
      {
        return;
      }

      switch ( hitResult.Area )
      {
        case HitArea.PROPERTY_CUSTOM_EDITOR_BUTTON:
          StartEdit( hitResult.ItemIndex, hitResult.Property!, GetItemBounds( hitResult.ItemIndex ).Y );
          return;
      }
    }



    protected HitResult HitTest( int x, int y )
    {
      int curY = -_scrollOffset;
      int row = 0;
      foreach ( var category in _categoryOrder )
      {
        Rectangle indicatorRect = new Rectangle( 4, curY + ( _categoryHeaderHeight - 12 ) / 2, 12, 12 );

        // Check if click is on expand/collapse indicator
        if ( ( y >= curY )
        &&   ( y < curY + _categoryHeaderHeight )
        &&   ( x >= indicatorRect.Left )
        &&   ( x <= indicatorRect.Right ) )
        {
          return new HitResult() { Area = HitArea.CATEGORY_COLLAPSE, Category = category };
        }
        if ( ( y >= curY )
        &&   ( y < curY + _categoryHeaderHeight ) )
        {
          return new HitResult() { Area = HitArea.CATEGORY_ITEM, Category = category };
        }

        curY += _categoryHeaderHeight;
        bool expanded = _categoryExpanded.TryGetValue( category, out bool expd ) ? expd : true;
        if ( expanded )
        {
          foreach ( var prop in _categories[category] )
          {
            if ( ( y >= curY )
            &&   ( y < curY + _rowHeight ) )
            {
              var boundsValueArea = new Rectangle( Width / 2 + 4, curY + 2, Width / 2 - (_vScroll.Visible ? ScrollbarWidth : 0 ) - 8, _rowHeight - 4 );
              if ( boundsValueArea.Contains( x, y ) )
              {
                bool hasCustomEditor = ( prop.Editor != null );
                Rectangle buttonRect = Rectangle.Empty;
                if ( hasCustomEditor )
                {
                  int buttonWidth = _rowHeight - 6;
                  buttonRect = new Rectangle( boundsValueArea.Right - buttonWidth, boundsValueArea.Top, buttonWidth, boundsValueArea.Height );
                }
                if ( ( hasCustomEditor )
                &&   ( buttonRect.Contains( x, y ) ) )
                {
                  return new HitResult() { Area = HitArea.PROPERTY_CUSTOM_EDITOR_BUTTON, Category = category, Property = prop, ItemIndex = row };
                }
              }
              if ( x >= Width / 2 + 4 )
              {
                return new HitResult() { Area = HitArea.PROPERTY_VALUE, Category = category, Property = prop, ItemIndex = row };
              }
              return new HitResult() { Area = HitArea.PROPERTY_NAME, Category = category, Property = prop, ItemIndex = row };
            }
            curY += _rowHeight;
            row++;
          }
        }
        else
        {
          row += _categories[category].Count;
        }
      }
      return new HitResult() { Area = HitArea.NOTHING };
    }



    protected override void OnMouseDoubleClick( MouseEventArgs e )
    {
      var _mouseDownHitArea = HitTest( e.X, e.Y );
      if ( IsEditorActive() )
      {
        if ( _editProp != _mouseDownHitArea.Property )
        {
          EndEdit( false );
        }
      }
      base.OnMouseDown( e );
      Focus();

      if ( _mouseDownHitArea.ItemIndex != _selectedIndex )
      {
        EndEdit( false );
        _selectedIndex = _mouseDownHitArea.ItemIndex;
        _selectedProperty = _mouseDownHitArea.Property;
        Invalidate();
      }

      switch ( _mouseDownHitArea.Area )
      {
        case HitArea.PROPERTY_VALUE:
          _selectedIndex = _mouseDownHitArea.ItemIndex;
          _selectedProperty = _mouseDownHitArea.Property;
          if ( _selectedProperty != null )
          {
            StartEdit( _selectedIndex, _selectedProperty, GetRowY( _selectedIndex ) - _scrollOffset );
          }
          return;
      }
    }



    protected override void OnMouseDown( MouseEventArgs e )
    {
      _mouseDownHitArea = HitTest( e.X, e.Y );

      if ( IsEditorActive() )
      {
        if ( _mouseDownHitArea.ItemIndex != _selectedIndex )
        {
          EndEdit( false );
        }
      }
      base.OnMouseDown( e );
      Focus();

      if ( _mouseDownHitArea.ItemIndex != _selectedIndex )
      {
        EndEdit( false );
        _selectedIndex = _mouseDownHitArea.ItemIndex;
        _selectedProperty = _mouseDownHitArea.Property;
        Invalidate();
      }

      string?  newCategoryItem = null;
      if ( _mouseDownHitArea.Area == HitArea.CATEGORY_ITEM )
      {
        newCategoryItem = _mouseDownHitArea.Category;
      }
      if ( newCategoryItem != _selectedCategoryItem )
      {
        _selectedCategoryItem = newCategoryItem;
        Invalidate();
      }

      switch ( _mouseDownHitArea.Area )
      {
        case HitArea.CATEGORY_COLLAPSE:
          if ( _categoryExpanded[_mouseDownHitArea.Category!] )
          {
            CollapseCategory( _mouseDownHitArea.Category! );
          }
          else
          {
            ExpandCategory( _mouseDownHitArea.Category! );
          }
          return;
        case HitArea.PROPERTY_CUSTOM_EDITOR_BUTTON:
          _editButtonPushed = true;
          _selectedIndex    = _mouseDownHitArea.ItemIndex;
          _selectedProperty = _mouseDownHitArea.Property;
          Invalidate();
          return;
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



    private void OnEditorClosed( object newValue, bool cancelled )
    {
      if ( _editProp != null )
      {
        _editProp.Editor.EditorClosed -= OnEditorClosed;
        if ( !cancelled )
        {
          _editProp.Value = newValue;
          PropertyValueChanged?.Invoke( this, new PropertyValueChangedEventArgs( _propertyOwnerObject!, _editProp, newValue ) );
        }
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
        Focus();
      }
    }



    protected override void OnLostFocus( EventArgs e )
    {
      base.OnLostFocus( e );
      Invalidate();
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
        e.SuppressKeyPress = true;
      }
      else if ( e.KeyCode == Keys.Escape )
      {
        EndEdit( false );
        e.Handled = true;
        e.SuppressKeyPress = true;
      }
    }



    protected override bool IsInputKey( Keys keyData )
    {
      if ( ( keyData == Keys.Up )
      ||   ( keyData == Keys.Down )
      ||   ( keyData == Keys.Left )
      ||   ( keyData == Keys.Right ) )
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
      if ( e.KeyCode == Keys.Up )
      {
        int newIndex = GetPreviousVisibleItemIndex( _selectedIndex, _selectedCategoryItem, out var newCategoryItem );
        if ( ( newIndex != _selectedIndex )
        ||   ( newCategoryItem != _selectedCategoryItem ) )
        {
          _selectedCategoryItem = newCategoryItem;
          _selectedIndex = newIndex;
          _selectedProperty = GetPropertyFromIndex( _selectedIndex );
          if ( _selectedIndex != -1 )
          {
            EnsureRowVisible( _selectedIndex );
          }
          if ( _selectedCategoryItem != null )
          {
            EnsureCategoryHeaderVisible( _selectedCategoryItem );
          }
          Invalidate();
        }
        e.Handled = true;
      }
      else if ( e.KeyCode == Keys.Down )
      {
        int newIndex = GetNextVisibleItemIndex( _selectedIndex, _selectedCategoryItem, out var newCategoryItem );
        if ( ( newIndex != _selectedIndex )
        ||   ( newCategoryItem != _selectedCategoryItem ) )
        {
          _selectedCategoryItem = newCategoryItem;
          _selectedIndex = newIndex;
          _selectedProperty = GetPropertyFromIndex( _selectedIndex );
          if ( _selectedIndex != -1 )
          {
            EnsureRowVisible( _selectedIndex );
          }
          if ( _selectedCategoryItem != null )
          {
            EnsureCategoryHeaderVisible( _selectedCategoryItem );
          }
          Invalidate();
        }
        e.Handled = true;
      }
      else if ( e.KeyCode == Keys.Left )
      {
        if ( ( _selectedCategoryItem != null )
        &&   ( _categoryExpanded[_selectedCategoryItem] ) )
        {
          _categoryExpanded[_selectedCategoryItem] = false;
          Invalidate();
        }
      }
      else if ( e.KeyCode == Keys.Right )
      {
        if ( ( _selectedCategoryItem != null )
        &&   ( !_categoryExpanded[_selectedCategoryItem] ) )
        {
          _categoryExpanded[_selectedCategoryItem] = true;
          Invalidate();
        }
      }
      else if ( ( e.KeyCode == Keys.Enter )
      &&        ( _selectedIndex >= 0 ) )
      {
        var prop = GetPropertyFromIndex( _selectedIndex );
        if ( prop != null )
        {
          int y = GetRowY( _selectedIndex ) - _scrollOffset;
          StartEdit( _selectedIndex, prop, y );
        }
        e.Handled = true;
      }
    }



    private int GetPreviousVisibleItemIndex( int selectedIndex, string? categoryItem, out string? newCategoryItem )
    {
      newCategoryItem = null;
      if ( _categoryOrder.Count == 0 )
      {
        return -1;
      }

      if ( categoryItem != null )
      {
        // we're on a category header
        int categoryIndex   = _categoryOrder.IndexOf( categoryItem );
        if ( categoryIndex > 0 )
        {
          --categoryIndex;
          categoryItem = _categoryOrder[categoryIndex];
          bool expanded = _categoryExpanded.TryGetValue( _categoryOrder[categoryIndex], out bool exp ) ? exp : true;
          if ( ( expanded )
          &&   ( _categories[_categoryOrder[categoryIndex]].Count > 0 ) )
          {
            // go to last item of this category
            newCategoryItem = null;

            return GetFirstIndexOfCategory( _categoryOrder[categoryIndex] ) + _categories[_categoryOrder[categoryIndex]].Count - 1;
          }
        }
        newCategoryItem = categoryItem;
        return -1;
      }

      if ( selectedIndex == -1 )
      {
        // last entry
        var lastCategory = _categoryOrder.Last();
        bool expanded = _categoryExpanded.TryGetValue( lastCategory, out bool exp ) ? exp : true;
        if ( !expanded )
        {
          newCategoryItem = lastCategory;
          return -1;
        }
        return _categories.Sum( c => c.Value.Count ) - 1;
      }
      var indexInCategory = GetIndexInCategory( selectedIndex );
      var category        = GetCategoryFromIndex( selectedIndex );

      if ( indexInCategory == 0 )
      {
        newCategoryItem = category;
        return -1;
      }
      newCategoryItem = null;
      return ( indexInCategory - 1 ) + GetFirstIndexOfCategory( category );

      if ( category != null )
      {
        newCategoryItem = category;
      }

      /*
      int row = 0;
      int previousRow = selectedIndex;
      string? previousCategory = null;
      newCategoryItem = null;
      int categoryIndex = 0;

      foreach ( var category in _categoryOrder )
      {
        // Draw category header
        bool expanded = _categoryExpanded.TryGetValue( category, out bool exp ) ? exp : true;
        if ( ( categoryIndex + 1 < _categoryOrder.Count )
        &&   ( expanded )
        &&   ( _categoryOrder[categoryIndex + 1] == categoryItem ) )
        {
          if ( previousRow == -1 )
          {
            newCategoryItem = previousCategory;
          }
          return previousRow;
        }
        previousCategory = category;
        previousRow = -1;

        if ( expanded )
        {
          foreach ( var prop in _categories[category] )
          {
            if ( row == selectedIndex )
            {
              if ( previousRow == -1 )
              {
                newCategoryItem = previousCategory;
              }
              return previousRow;
            }
            previousRow = row;
            row++;
          }
        }
        else
        {
          // If collapsed, skip properties
          row += _categories[category].Count;
          previousCategory = category;
        }
        ++categoryIndex;
      }
      if ( selectedIndex == -1 )
      {
        return previousRow;
      }*/
      return selectedIndex;
    }



    private int GetFirstIndexOfCategory( string? category )
    {
      if ( category == null )
      {
        return -1;
      }
      int totalIndex = 0;
      foreach ( var cat in _categoryOrder )
      {
        if ( cat == category )
        {
          return totalIndex;
        }
        bool expanded = _categoryExpanded.TryGetValue( category, out bool exp ) ? exp : true;
        if ( expanded )
        {
          totalIndex += _categories[cat].Count;
        }
      }
      return totalIndex;
    }



    private int GetIndexInCategory( int selectedIndex )
    {
      foreach ( var category in _categoryOrder )
      {
        if ( selectedIndex < _categories[category].Count )
        {
          return selectedIndex;
        }
        selectedIndex -= _categories[category].Count;
      }
      return -1;
    }



    private string? GetCategoryFromIndex( int selectedIndex )
    {
      foreach ( var category in _categoryOrder )
      {
        if ( selectedIndex < _categories[category].Count )
        {
          return category;
        }
        selectedIndex -= _categories[category].Count;
      }
      return null;
    }



    private int GetNextVisibleItemIndex( int selectedIndex, string? categoryItem, out string? newCategoryItem )
    {
      int row = 0;
      bool returnNextItem = false;
      newCategoryItem = null;

      foreach ( var category in _categoryOrder )
      {
        // Draw category header
        bool expanded = _categoryExpanded.TryGetValue( category, out bool exp ) ? exp : true;
        if ( returnNextItem )
        {
          newCategoryItem = category;
          return -1;
        }
        if ( ( categoryItem != null )
        &&   ( categoryItem == category ) )
        {
          returnNextItem = true;
        }

        if ( expanded )
        {
          foreach ( var prop in _categories[category] )
          {
            if ( returnNextItem )
            {
              return row;
            }
            if ( row == selectedIndex )
            {
              returnNextItem = true;
            }
            row++;
          }
        }
        else
        {
          // If collapsed, skip properties
          row += _categories[category].Count;
        }
      }
      return selectedIndex;
    }



    protected override void OnKeyPress( KeyPressEventArgs e )
    {
      base.OnKeyPress( e );
      if ( _editBox.Visible )
      {
        return;
      }
      if ( e.KeyChar >= 32 )
      {
        var prop = GetPropertyFromIndex( _selectedIndex );
        if ( ( prop != null )
        &&   ( ( prop.Type == PropertyType.String )
        ||      ( prop.Type == PropertyType.Integer )
        ||      ( prop.Type == PropertyType.UnsignedInt )
        ||      ( prop.Type == PropertyType.Long ) ) )
        {
          // can be edited directly
          int y = GetRowY( _selectedIndex ) - _scrollOffset;
          StartEdit( _selectedIndex, prop, y );
          if ( ( prop.Editor == null )
          &&   ( _editBox.Visible ) )
          {
            _editBox.Text = "" + e.KeyChar;
            _editBox.SelectionStart = 1;
          }
          e.Handled = true;
        }
      }
    }



    private CustomPropertyDescriptor? GetPropertyFromIndex( int index )
    {
      if ( index < 0 )
      {
        return null;
      }
      int curY = -_scrollOffset;
      int row = 0;
      foreach ( var category in _categoryOrder )
      {
        curY += _categoryHeaderHeight;
        bool expanded = _categoryExpanded.TryGetValue( category, out bool expd ) ? expd : true;
        if ( expanded )
        {
          foreach ( var prop in _categories[category] )
          {
            if ( row == index )
            {
              return prop;
            }
            row++;
          }
        }
        else
        {
          row += _categories[category].Count;
          if ( row > index )
          {
            return null;
          }
        }
      }
      return null;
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



    private int GetCategoryHeaderY( string categoryName )
    {
      int y = 0;
      foreach ( var category in _categoryOrder )
      {
        if ( category == categoryName )
        {
          return y;
        }
        y += _categoryHeaderHeight;
        bool expanded = _categoryExpanded.TryGetValue(category, out bool expd ) ? expd : true;
        if ( expanded )
        {
          y += _categories[category].Count * _rowHeight;
        }
      }
      return y;
    }



    private void EnsureCategoryHeaderVisible( string categoryName )
    {
      int y = GetCategoryHeaderY( categoryName );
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



    private void EnsureRowVisible( int rowIndex )
    {
      int y = GetRowY( rowIndex );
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
          &&   ( _editRow <= endRow ) )
          {
            EndEdit( false );
          }
        }
        _categoryExpanded[categoryName] = false;
        CategoryToggled?.Invoke( this, new CategoryToggledEventArgs( categoryName, true ) );
        UpdateContentHeightAndScrollbar();
        Invalidate();
      }
    }



    public void ExpandCategory( string categoryName )
    {
      if ( _categoryExpanded.ContainsKey( categoryName ) )
      {
        _categoryExpanded[categoryName] = true;
        CategoryToggled?.Invoke( this, new CategoryToggledEventArgs( categoryName, false ) );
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
