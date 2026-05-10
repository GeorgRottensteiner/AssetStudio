using GR.Strings;
using System.ComponentModel;

namespace DecentForms
{
  [ControlClass( "ListControl" )]
  public partial class ListControl : Control
  {
    public class Column
    {
      public string                       Name = "";
      public DecentForms.TextAlignment    Alignment = TextAlignment.LEFT | TextAlignment.CENTERED_V;
      public int                          Width = 20;
      public System.Int32                 DBTextID = -1;
      public bool                         Sizable = false;
      public bool                         Sortable = false;
    };

    public List<Column>                   Columns = new List<Column>();

    private VScrollBar    _ScrollBar;
    private HScrollBar    _ScrollBarH;
    private bool          _ScrollAlwaysVisible = false;
    private int           _MouseOverItem = -1;
    private int           _SelectedIndex = -1;

    private int           m_HorzOffset = 0;
    private int           m_VertOffset = 0;



    public int HeaderHeight 
    {
      get;
      set;
    }



    public int ItemHeight
    {
      get;
      set;
    } = 15;

    public event EventHandler?      SelectedIndexChanged;



    public ListControl( GUIManager manager ) : base( manager )
    {
      _ScrollBar          = new VScrollBar( manager );
      _ScrollBar.Anchor   = AnchorStyles.TOP | AnchorStyles.BOTTOM | AnchorStyles.RIGHT;
      _ScrollBar.IsHiddenInDesigner = true;
      _ScrollBarH         = new HScrollBar( manager );
      _ScrollBarH.Anchor  = AnchorStyles.LEFT | AnchorStyles.RIGHT | AnchorStyles.BOTTOM;
      _ScrollBarH.IsHiddenInDesigner = true;

      SelectedIndices   = new ListControlItemIndexCollection( this );
      SelectedItems     = new ListControlSelectedItemCollection( this );
      Items             = new ListControlItemCollection( this );

      BorderStyle       = BorderStyle.SUNKEN;
      Flags             = ComponentFlagType.TAB_STOP;
      Style             = ComponentStyle.LISTCONTROL_SHOW_HEADER | ComponentStyle.LISTCONTROL_AUTOHIDE_SCROLLBAR | ComponentStyle.LISTCONTROL_SINGLE_SELECT;

      Controls.Add( _ScrollBar );
      Controls.Add( _ScrollBarH );
      _ScrollBar.Scroll += _ScrollBar_Scroll;
      _ScrollBarH.Scroll += _ScrollBarH_Scroll;
      AdjustScrollbars();
    }



    private void _ScrollBar_Scroll( Control Sender )
    {
      Invalidate();
    }



    private void _ScrollBarH_Scroll( Control Sender )
    {
      _DisplayOffsetX = _ScrollBarH.Value;
      Invalidate();
    }



    public int                                ItemWidth { get; set; } = -1;
    public ListControlItemCollection          Items { get; private set; }
    public ListControlItemIndexCollection     SelectedIndices { get; private set; }
    public ListControlSelectedItemCollection  SelectedItems { get; private set; }
    public SelectionMode                      SelectionMode { get; set; }

    private List<int>                         _sortedItems = new List<int>();
    private int                               _sortColumn = -1;    
    private bool                              _sortAscending = true;



    public int SortColumn
    {
      get
      {
        return _sortColumn;
      }
      set
      {
        Sort( value, _sortAscending );
      }
    }



    public void Sort( int columnIndex, bool ascending = true )
    {
      if ( ( columnIndex < 0 )
      ||   ( columnIndex >= Columns.Count ) )
      {
        columnIndex = 0;
      }
      _sortColumn     = columnIndex;
      _sortAscending  = ascending;
      SortItems();
    }



    private void SortItems()
    {
      if ( ( _sortColumn < 0 )
      ||   ( _sortColumn >= Columns.Count ) )
      {
        return;
      }
      _sortedItems = Items.OrderBy( i => i.SubItems[_sortColumn].Text ).Select( i => i.Index ).ToList();
    }



    public bool ScrollAlwaysVisible 
    {
      get
      {
        return _ScrollAlwaysVisible;
      }
      set 
      {
        _ScrollAlwaysVisible = value;
        AdjustScrollbars();
        Invalidate(); 
      } 
    }



    public int FirstVisibleItemIndex
    {
      get
      {
        return _ScrollBar.Value;
      }
    }



    private int TotalWidth
    {
      get
      {
        return Columns.Sum( c => c.Width );
      }
    }



    private void AdjustScrollbars()
    {
      bool    needVerticalScrollbar   = VerticalScrollbarRequired();
      bool    needHorizontalScrollbar = HorizontalScrollbarRequired();

      int     potentialVScrollWidth = needVerticalScrollbar ? _ScrollBar.Width : 0;

      if ( TotalWidth > ClientSize.Width - potentialVScrollWidth )
      {
        _ScrollBarH.Visible = true;
        _ScrollBarH.Bounds = new GR.Math.Rectangle( 0, ClientSize.Height - _ScrollBarH.Height, ClientSize.Width - potentialVScrollWidth, _ScrollBarH.Height );

        _ScrollBarH.Maximum = TotalWidth - ( ClientSize.Width - potentialVScrollWidth );

        float factor = ( ClientSize.Width - potentialVScrollWidth ) / (float)TotalWidth;
        _ScrollBarH.SetSliderSize( (int)( ( _ScrollBarH.Width - 2 * 17 ) * factor ) );

      }
      else
      {
        _ScrollBarH.Visible = false;
      }

      if ( needVerticalScrollbar )
      {
        _ScrollBar.Visible  = true;

        int usableHeight = ClientSize.Height;
        if ( needHorizontalScrollbar )
        {
          usableHeight -= _ScrollBarH.Height;
        }
        _ScrollBar.Bounds = new GR.Math.Rectangle( ClientSize.Width - _ScrollBar.Width, 0, _ScrollBar.Width, usableHeight );

        int   visibleItemCount = 1;
        if ( ItemHeight == 0 )
        {
          visibleItemCount = 1;
        }
        else if ( needHorizontalScrollbar )
        {
          visibleItemCount = ( ClientSize.Height - _ScrollBarH.Height ) / ItemHeight;
        }
        else
        {
          visibleItemCount = ClientSize.Height / ItemHeight;
        }
        int     newMax = Items.Count - visibleItemCount;
        if ( Items.Count == 0 )
        {
          _ScrollBar.Maximum = 0;
          _ScrollBar.SetSliderSize( _ScrollBar.Height - 2 * 17 );
        }
        else
        {

          if ( _ScrollBar.Value > newMax )
          {
            _ScrollBar.Value = newMax;
          }
          _ScrollBar.Maximum = newMax;

          float factor = usableHeight / ( (float)Items.Count * ItemHeight );
          _ScrollBar.SetSliderSize( (int)( ( _ScrollBar.Height - 2 * 17 ) * factor ) );
        }
      }
      else
      {
        if ( !_ScrollAlwaysVisible )
        {
          _ScrollBar.Visible = false;
        }
        _ScrollBar.Value = 0;
        _ScrollBar.Maximum = 0;
      }

      _ActualWorkWidth = 0;
      _ActualWorkHeight = 0;
      if ( needVerticalScrollbar )
      {
        _ActualWorkWidth = ClientSize.Width - _ScrollBar.Width;
      }
      if ( needHorizontalScrollbar )
      {
        _ActualWorkHeight = ClientSize.Height - _ScrollBarH.Height;
      }
    }



    private bool HorizontalScrollbarRequired()
    {
      if ( VerticalScrollbarRequired() )
      {
        return TotalWidth > ClientSize.Width - _ScrollBar.Width;
      }
      return TotalWidth > ClientSize.Width;
    }



    private bool VerticalScrollbarRequired()
    {
      if ( Items == null )
      {
        return false;
      }
      return ( Items.Count > VisibleItemCount ) 
          || ( _ScrollAlwaysVisible );
    }



    public int VisibleItemCount
    {
      get
      {
        if ( ItemHeight == 0 )
        {
          return 1;
        }
        if ( _ScrollBarH.Visible )
        {
          return ( ClientSize.Height - _ScrollBarH.Height ) / ItemHeight;
        }
        return ClientSize.Height / ItemHeight;
      }
    }



    public int UsableItemWidth
    {
      get
      {
        if ( !_ScrollBar.Visible )
        {
          return Math.Max( TotalWidth, ClientSize.Width );
        }
        return Math.Max( TotalWidth, ClientSize.Width - _ScrollBar.Width );
      }
    }



    public int MouseOverItem
    {
      get
      {
        return _MouseOverItem;
      }
    }



    public ListControlItem? SelectedItem
    {
      get
      {
        if ( _SelectedIndex == -1 )
        {
          return null;
        }
        return Items[_SelectedIndex];
      }
      set
      {
        if ( value == null )
        {
          SelectedIndex = -1;
          return;
        }
        int index = Items.IndexOf( value );
        if ( index == -1 )
        {
          throw new IndexOutOfRangeException( $"SelectedItem, {value} is not in item list" );
        }
        SelectedIndex = index;
      }
    }



    public int SelectedIndex 
    {
      get
      {
        return _SelectedIndex;
      }
      set
      {
        if ( ( value < -1 )
        ||   ( value >= Items.Count ) )
        {
          throw new IndexOutOfRangeException( $"SelectedIndex {value} is invalid, only {Items.Count} items exist" );
        }
        // TODO - clear multi selection! 
        if ( _SelectedIndex != value )
        {
          SelectedItems.Clear();
          SelectedIndices.Clear();

          _SelectedIndex = value;
          if ( _SelectedIndex != -1 )
          {
            Items[_SelectedIndex]._Selected = true;
            SelectedItems.Add( Items[_SelectedIndex] );
            SelectedIndices.Add( _SelectedIndex );
          }

          SelectedIndexChanged?.Invoke( this );
          if ( _SelectedIndex == -1 )
          {
            return;
          }
          if ( _SelectedIndex < FirstVisibleItemIndex )
          {
            _ScrollBar.Value = _SelectedIndex;
            Invalidate();
          }
          else if ( _SelectedIndex >= FirstVisibleItemIndex + VisibleItemCount )
          {
            _ScrollBar.Value = Math.Max( 0, _SelectedIndex - VisibleItemCount + 1 );
            Invalidate();
          }
          else if ( _SelectedIndex != -1 )
          {
            Invalidate( GetItemRect( _SelectedIndex ) );
          }
        }
      }
    }



    protected override void OnControlEvent( ControlEvent Event )
    {
      switch ( Event.Type )
      {
        case ControlEvent.EventType.SET_CURSOR:
          {
            /*
            if ( _draggingHeader )
            {
              base.SetCursor( GUI::CURSOR_SIZE_WE );
              Event.Handled = true;
              return;
            }*/
            if ( Event.MouseY < HeaderHeight )
            {
              base.SetCursor( CursorType.SIZE_WE );
              Event.Handled = true;
              return;
            }
          }
          break;
        case ControlEvent.EventType.FOCUS_LOST:
          Invalidate();
          break;
        case ControlEvent.EventType.FOCUSED:
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_ENTER:
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_WHEEL:
          if ( ( _ScrollBarH.Visible )
          &&   ( _ScrollBarH.Bounds.Contains( Event.MouseX, Event.MouseY ) ) )
          {
            _ScrollBarH.RaiseControlEvent( Event );
          }
          else if ( _ScrollBar.Visible )
          {
            _ScrollBar.RaiseControlEvent( Event );
          }
          break;
        case ControlEvent.EventType.MOUSE_UPDATE:
          {
            int   itemBelow = ItemIndexFromPosition( Event.MouseX, Event.MouseY );
            if ( itemBelow != _MouseOverItem )
            {
              if ( _MouseOverItem != -1 )
              {
                Invalidate( GetItemRect( _MouseOverItem ) );
              }
              _MouseOverItem = itemBelow;
              if ( _MouseOverItem != -1 )
              {
                Invalidate( GetItemRect( _MouseOverItem ) );
              }
            }

          }
          break;
        case ControlEvent.EventType.MOUSE_LEAVE:
          if ( _MouseOverItem != -1 )
          {
            Invalidate( GetItemRect( _MouseOverItem ) );
            _MouseOverItem = -1;
          }
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_DOWN:
          Focus();
          if ( _MouseOverItem != SelectedIndex )
          {
            SelectedIndex = _MouseOverItem;
          }
          Capture = true;
          break;
        case ControlEvent.EventType.MOUSE_UP:
          Capture = false;
          Invalidate();
          break;
        case ControlEvent.EventType.KEY_DOWN:
          if ( Event.Key == Keys.Down )
          {
            int   newIndex = _SelectedIndex;
            if ( ( _SelectedIndex == -1 )
            &&   ( Items.Count > 0 ) )
            {
              newIndex = 0;
            }
            else if ( _SelectedIndex + 1 < Items.Count )
            {
              newIndex = _SelectedIndex + 1;
            }
            if ( newIndex != _SelectedIndex )
            {
              SelectedIndex = newIndex;
            }
          }
          else if ( Event.Key == Keys.Up )
          {
            int   newIndex = _SelectedIndex;
            if ( ( _SelectedIndex == -1 )
            &&   ( Items.Count > 0 ) )
            {
              newIndex = Items.Count - 1;
            }
            else if ( _SelectedIndex > 0 )
            {
              newIndex = _SelectedIndex - 1;
            }
            if ( newIndex != _SelectedIndex )
            {
              SelectedIndex = newIndex;
            }
          }
          else if ( Event.Key == Keys.PageUp )
          {
            int   newIndex = _SelectedIndex;
            if ( ( _SelectedIndex == -1 )
            &&   ( Items.Count > 0 ) )
            {
              newIndex = Items.Count - 1;
            }
            else
            {
              newIndex = Math.Max( 0, _SelectedIndex - VisibleItemCount + 1 );
            }
            if ( newIndex != _SelectedIndex )
            {
              SelectedIndex = newIndex;
            }
          }
          else if ( Event.Key == Keys.PageDown )
          {
            int   newIndex = _SelectedIndex;
            if ( ( _SelectedIndex == -1 )
            &&   ( Items.Count > 0 ) )
            {
              newIndex = 0;
            }
            else
            {
              newIndex = Math.Min( Items.Count - 1, _SelectedIndex + VisibleItemCount - 1 );
            }
            if ( newIndex != _SelectedIndex )
            {
              SelectedIndex = newIndex;
            }
          }
          else if ( Event.Key == Keys.Home )
          {
            if ( Items.Count > 0 )
            {
              if ( _SelectedIndex != 0 )
              {
                SelectedIndex = 0;
              }
            }
          }
          else if ( Event.Key == Keys.End )
          {
            if ( Items.Count > 0 )
            {
              if ( _SelectedIndex + 1 != Items.Count )
              {
                SelectedIndex = Items.Count - 1;
              }
            }
          }
          break;
        case ControlEvent.EventType.KEY_UP:
          if ( Focused )
          {
            if ( Event.Key == Keys.Space )
            {
            }
          }
          break;
        case ControlEvent.EventType.SIZE_CHANGED:
          base.OnControlEvent( Event );
          AdjustScrollbars();
          return;
      }
      base.OnControlEvent( Event );
    }



    public int ItemIndexFromPosition( int X, int Y )
    {
      if ( ( X < 0 )
      ||   ( X >= UsableItemWidth )
      ||   ( Y < 0 )
      ||   ( Y >= ClientSize.Height ) )
      {
        return -1;
      }
      int   itemIndex = FirstVisibleItemIndex + Y / ItemHeight;
      if ( itemIndex >= Items.Count )
      {
        return -1;
      }
      return itemIndex;
    }



    public GR.Math.Rectangle GetHeaderRect( int ColumnIndex )
    {
      if ( ColumnIndex >= Columns.Count )
      {
        return GR.Math.Rectangle.Empty;
      }
      GR.Math.Rectangle rect;

      if ( ( Style & ComponentStyle.LISTCONTROL_SHOW_HEADER ) != 0 )
      {
        rect = new GR.Math.Rectangle( 0, 0, Columns[ColumnIndex].Width, HeaderHeight );
      }
      else
      {
        rect = new GR.Math.Rectangle( 0, 0, ClientRectangle.Width, 0 ) ;
      }
      for ( int i = 0; i < ColumnIndex; ++i )
      {
        rect.Offset( Columns[i].Width, 0 );
      }
      rect.Offset( -m_HorzOffset, 0 );

      // -1 means use the rest of the list
      if ( Columns[ColumnIndex].Width == -1 )
      {
        rect.Width = ClientRectangle.Width - rect.Left;
      }
      return rect;
    }



    bool GetItemRect( int iItem, int iColumn, out GR.Math.Rectangle rectItem )
    {
      rectItem = GR.Math.Rectangle.Empty;
      if ( ( iItem >= Items.Count )
      ||   ( iItem < m_VertOffset ) )
      {
        return false;
      }
      if ( ( iColumn >= Columns.Count )
      &&   ( iColumn != -1 ) )
      {
        return false;
      }

      int     iX = 0;

      if ( iColumn != -1 )
      {
        int  iTempColumn = 0;

        while ( iTempColumn < iColumn )
        {
          iX += Columns[iTempColumn].Width;
          ++iTempColumn;
        }
        rectItem = new GR.Math.Rectangle( iX, (int)( iItem - m_VertOffset ) * ItemHeight, Columns[iTempColumn].Width, ItemHeight );
      }
      else
      {
        rectItem.Position = new GR.Math.Point( 0, (int)( iItem - m_VertOffset ) * ItemHeight );
      }

      if ( ( Style & DecentForms.ComponentStyle.LISTCONTROL_SHOW_HEADER ) != 0 )
      {
        rectItem.Offset( 0, HeaderHeight );
      }

      if ( rectItem.Bottom < 0 )
      {
        rectItem.Size     = new GR.Math.Size();
        rectItem.Position = new GR.Math.Point();
        return false;
      }
      if ( rectItem.Top >= ClientRectangle.Height )
      {
        rectItem.Size     = new GR.Math.Size();
        rectItem.Position = new GR.Math.Point();
        return false;
      }
      if ( rectItem.Top < 0 )
      {
        rectItem.Size     = new GR.Math.Size( rectItem.Width, rectItem.Height + rectItem.Top );
        rectItem.Position = new GR.Math.Point( rectItem.Left, 0 );
      }
      rectItem.Offset( -m_HorzOffset, 0 );

      return true;
    }



    protected override void OnPaint( ControlRenderer Renderer )
    {
      // show header
      if ( ( Style & DecentForms.ComponentStyle.LISTCONTROL_SHOW_HEADER ) != 0 )
      {
        for ( int i = 0; i < Columns.Count; ++i )
        {
          var rc = GetHeaderRect( i );

          Renderer.SetClip( rc );

          //Renderer.SetTexture( 0, null );
          //Renderer.RenderQuad2d( rc.Left, rc.Top, rc.Width, rc.Height, Color( GUI.GUIConstants.ColorIndex.BTNSHADOW ) );
          Renderer.DrawEdge( DecentForms.VisualFlagType.RAISED_BORDER, rc, false );

          if ( Font != null )
          {
            Renderer.DrawText( Columns[i].Name, rc.Left, rc.Top, rc.Width, rc.Height, Columns[i].Alignment | DecentForms.TextAlignment.CENTERED_V,
                               Color( DecentForms.ColorIndex.WINDOWTEXT ) );
          }
        }
        Renderer.RestoreClipping();
      }

      // Selection
      //_currentComponentRenderer.SetTexture( 0, null );
      /*
      if ( GetLineRect( m_iSelectedItem, rc ) )
      {
        pRenderer->RenderQuad2d( OffsetX + rc.Left, OffsetY + rc.Top, rc.width(), rc.height(), GetColor( GUI::COL_HIGHLIGHT ) );
      }
      if ( GetLineRect( m_iMouseOverItem, rc ) )
      {
        pRenderer->RenderQuad2d( OffsetX + rc.Left, OffsetY + rc.Top, rc.width(), rc.height(), GetColor( GUI::COL_HOTLIGHT ) );
      }
      */


      if ( Columns.Count > 0 )
      {
        int iItem = m_VertOffset;

        bool bDone = false;

        /*
        Xtreme.XMViewport vpOrig = _currentComponentRenderer.Viewport();
        Xtreme.XMViewport vpTemp = new Xtreme.XMViewport();
        vpTemp.X = vpOrig.X;
        vpTemp.Y = vpOrig.X;
        vpTemp.Width = vpOrig.Width;
        vpTemp.Height = vpOrig.Height;
        vpTemp.NearZ = vpOrig.NearZ;
        vpTemp.FarZ = vpOrig.FarZ;
        */
        GR.Math.Rectangle rcItem;

        if ( Items.Count > 0 )
        {
          do
          {
            for ( int column = 0; column < Columns.Count; ++column )
            {
              if ( GetItemRect( iItem, column, out rcItem ) )
              {
                bDone = true;
                break;
              }
              if ( Font != null )
              {
                /*
                vpTemp.X = _currentComponentRenderOffset.X + rcItem.Left;
                vpTemp.Width = rcItem.Width;

                _currentComponentRenderer.SetViewport( vpTemp );
                */
                /*
                if ( GetSelectedItem() == iItem )
                {
                  DisplayText( pRenderer, OffsetX, OffsetY, 
                              GetItemText( iItem, iColumn ).c_str(),
                              m_vectColumns[iColumn].m_TextAlignment,
                              GetColor( GUI::COL_HIGHLIGHTTEXT ),
                              &rc );
                }
                else if ( iItem == m_iMouseOverItem )
                {
                  DisplayText( pRenderer, OffsetX, OffsetY, 
                              GetItemText( iItem, iColumn ).c_str(),
                              m_vectColumns[iColumn].m_TextAlignment,
                              GetColor( GUI::COL_HOTLIGHTTEXT ),
                              &rc );
                }
                else*/
                {
                  Renderer.DrawText( Items[iItem].SubItems[column].Text, rcItem.Left, rcItem.Top, rcItem.Width, rcItem.Height,
                                     Columns[column].Alignment,
                                     Color( DecentForms.ColorIndex.WINDOWTEXT ) );
                }
              }
            }
            ++iItem;
          }
          while ( !bDone );
          //_currentComponentRenderer.SetViewport( vpOrig );
        }
      }
    }



    private int IndexOfItem( ListControlItem Item )
    {
      int     index = 0;
      foreach ( var item in Items )
      {
        if ( item == Item )
        {
          return index;
        }
        ++index;
      }
      return -1;
    }



    private void SelectItem( ListControlItem Item )
    {
      if ( !SelectedItems.Contains( Item ) )
      {
        SelectedItems.Add( Item );
      }
      if ( !SelectedIndices.Contains( Item.Index ) )
      {
        SelectedIndices.Add( Item.Index );
      }
      if ( _SelectedIndex == -1 )
      {
        _SelectedIndex = Item.Index;
      }
      Invalidate( GetItemRect( Item.Index ) );
    }



    private void UnselectItem( ListControlItem Item )
    {
      if ( SelectedItems.Contains( Item ) )
      {
        SelectedItems.Remove( Item );
      }
      if ( SelectedIndices.Contains( Item.Index ) )
      {
        SelectedIndices.Remove( Item.Index );
      }
      Invalidate( GetItemRect( Item.Index ) );
    }



    private void ItemModified( ListControlItem Item )
    {
      Invalidate( GetItemRect( Item.Index ) );
    }



    private void ItemModified( ListControlSubItem Item )
    {
      if ( Item._Owner != null )
      {
        Invalidate( GetSubItemRect( Item._Owner.Index, Item.Index ) );
      }
    }



    internal GR.Math.Rectangle GetItemRect( int ItemIndex )
    {
      if ( ( ItemIndex < FirstVisibleItemIndex )
      ||   ( ItemIndex >= Items.Count ) )
      {
        return new GR.Math.Rectangle();
      }
      // TODO - check, multi column
      return new GR.Math.Rectangle( 0, ( ItemIndex - FirstVisibleItemIndex ) * ItemHeight, UsableItemWidth, ItemHeight );
    }



    internal GR.Math.Rectangle GetSubItemRect( int ItemIndex, int subItemIndex )
    {
      if ( ( ItemIndex < FirstVisibleItemIndex )
      ||   ( ItemIndex >= Items.Count ) )
      {
        return GR.Math.Rectangle.Empty;
      }
      // TODO - check, multi column
      return new GR.Math.Rectangle( 0, ( ItemIndex - FirstVisibleItemIndex ) * ItemHeight, UsableItemWidth, ItemHeight );
    }



    private void FixItemIndices()
    {
      int   itemIndex = 0;
      foreach ( var item in Items )
      {
        item._Index = itemIndex;
        ++itemIndex;
      }
    }



    private void ItemsModified()
    {
      FixItemIndices();
      AdjustScrollbars();
      Invalidate();
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      if ( !base.ParseFromXML( elementAsset ) )
      {
        return false;
      }
      if ( elementAsset.HasAttribute( "ItemHeight" ) )
      {
        ItemHeight = GR.Convert.ToI32( elementAsset.Attribute( "ItemHeight" ) );
      }
      if ( elementAsset.HasAttribute( "HeaderHeight" ) )
      {
        HeaderHeight = GR.Convert.ToI32( elementAsset.Attribute( "HeaderHeight" ) );
      }
      foreach ( GR.Strings.XMLElement elementChild in elementAsset )
      {
        if ( elementChild.Type == "Column" )
        {
          Column column = new Column();

          if ( elementChild.HasAttribute( "ID" ) )
          {
            column.DBTextID = GR.Convert.ToI32( elementChild.Attribute( "ID" ) );
          }
          else
          {
            column.Name = elementChild.Attribute( "Name" );
          }
          column.Width      = GR.Convert.ToI32( elementChild.Attribute( "Width" ) );
          column.Alignment  = (TextAlignment)GR.Convert.ToI32( elementChild.Attribute( "TextAlignment" ) );
          column.Sizable    = ( elementChild.Attribute( "Sizable" ) == "Y" );
          column.Sortable   = ( elementChild.Attribute( "Sortable" ) == "Y" );

          Columns.Add( column );
        }
      }
      return true;
    }



    public override void PropertiesToXML( XMLElement xmlComponent )
    {
      xmlComponent.AddAttribute( "HeaderHeight", HeaderHeight.ToString() );
      xmlComponent.AddAttribute( "ItemHeight", ItemHeight.ToString() );

      foreach ( var column in Columns )
      {
        var xmlColumn = new GR.Strings.XMLElement( "Column" );
        if ( column.DBTextID != -1 )
        {
          xmlColumn.AddAttribute( "ID", column.DBTextID.ToString() );
        }
        else
        {
          xmlColumn.AddAttribute( "Name", column.Name );
        }
        xmlColumn.AddAttribute( "Width", column.Width.ToString() );
        xmlColumn.AddAttribute( "TextAlignment", ( (int)column.Alignment ).ToString() );
        if ( column.Sizable )
        {
          xmlColumn.AddAttribute( "Sizable", "Y" );
        }
        if ( column.Sortable )
        {
          xmlColumn.AddAttribute( "Sortable", "Y" );
        }

        xmlComponent.AddChild( xmlColumn );
      }

      base.PropertiesToXML( xmlComponent );
    }



  }



}