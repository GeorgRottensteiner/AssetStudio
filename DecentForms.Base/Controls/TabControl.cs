using GR.Math;
using System.Reflection.Metadata.Ecma335;

namespace DecentForms
{
  [ControlClass( "TabControl" )]
  public class TabControl : Control
  {
    public List<Control>  Tabs = new List<Control>();

    private int           _FirstVisibleTab = 0;
    private int           _SelectedTabIndex = -1;

    private int           _TabHeight = 20;
    private int           _SelectedTabTextOffsetY = 2;



    public int SelectedTabIndex
    {
      get
      {
        return _SelectedTabIndex;
      }
      set
      {
        if ( ( value < -1 )
        ||   ( value >= Tabs.Count ) )
        {
          return;
        }
        // if there are tabs, one must always be visible
        if ( ( value == -1 )
        &&   ( Tabs.Count > 0 ) )
        {
          return;
        }
        if ( ( _SelectedTabIndex != -1 )
        &&   ( _SelectedTabIndex < Tabs.Count ) )  
        {
          Tabs[_SelectedTabIndex].Visible = false;
        }
        _SelectedTabIndex = value;
        if ( _SelectedTabIndex != -1 )
        {
          Tabs[_SelectedTabIndex].Visible = true;
        }
      }
    }



    public TabControl( GUIManager manager ) : base( manager )
    {
      VisualFlags = DecentForms.VisualFlagType.RAISED_BORDER;
      Flags = ComponentFlagType.TAB_STOP;
    }



    /*
    // override to disallow manually adding children
    public override void AddChild( Control Child )
    {
      if ( !( Child is Screen ) )
      {
        Debug.Log( "GUITabControl: Only Screen can be added as child" );
        return;
      }
      Tabs.Add( Child );

      Child.Width = ClientRectangle.Width;
      Child.Height = ClientRectangle.Height;

      base.AddChild( Child );
      if ( _SelectedTabIndex == -1 )
      {
        _SelectedTabIndex = 0;
      }
    }



    // override to disallow manually adding children
    public override void RemoveChild( Control Child )
    {
      for ( int i = 0; i < Tabs.Count; ++i )
      {
        if ( Tabs[i] == Child )
        {
          RemoveTab( i );
          return;
        }
      }
    }
    */



    public int AddTab( string name )
    {
      var screen = new TabPage( this  );
      screen.Name = name;
      screen.Width = ClientRectangle.Width;
      screen.Height = ClientRectangle.Height;

      // TODO - refactor to handle StackOverflow
      Controls.Add( screen );
      if ( _SelectedTabIndex == -1 )
      {
        _SelectedTabIndex = 0;
        screen.Visible = true;
      }
      else
      {
        screen.Visible = false;
      }

      return Tabs.Count - 1;
    }



    public void RemoveTab( int tabIndex )
    {
      if ( ( tabIndex < 0 )
      ||   ( tabIndex >= Tabs.Count ) )
      {
        return;
      }

      Controls.Remove( Tabs[tabIndex] );
      if ( _SelectedTabIndex >= tabIndex )
      {
        if ( _SelectedTabIndex > 0 )
        {
          SelectedTabIndex = SelectedTabIndex - 1;
          Tabs.RemoveAt( tabIndex );
        }
        else
        {
          Tabs.RemoveAt( tabIndex );
          if ( !Tabs.Any() )
          {
            SelectedTabIndex = -1;
          }
        }
      }
    }



    public override Control? ComponentAt( int X, int Y )
    {
      if ( !IsInsideComponent( X, Y ) )
      {
        return null;
      }
      if ( _SelectedTabIndex == -1 )
      {
        return this;
      }

      var child = Controls[_SelectedTabIndex];
      var childHit = child.ComponentAt( X - ClientRectangle.X - child.X, Y - ClientRectangle.Y - child.Y );
      if ( childHit != null )
      {
        return childHit;
      }
      return this;
    }



    public Rectangle GetTabButtonRect( int tabIndex )
    {
      if ( ( !Tabs.Any() )
      ||   ( tabIndex < _FirstVisibleTab ) )
      {
        return Rectangle.Empty;
      }

      int   x = 0;
      int   tabNo = 0;

      while ( tabNo < Tabs.Count )
      {
        int tabWidth = 20;
        if ( Font != null )
        {
          tabWidth = Font.MeasureText( Tabs[tabNo].Text ).Width
                      + 2 * EdgeWidth( DecentForms.VisualFlagType.RAISED_BORDER )
                      + 2 * 2;    // padding left/right
        }
        if ( x + tabWidth >= ClientRectangle.Width )
        {
          return Rectangle.Empty;
        }
        if ( tabNo == tabIndex )
        {
          return new Rectangle( x, 0, tabWidth, _TabHeight );
        }
        x += tabWidth;
        ++tabNo;
      }
      return Rectangle.Empty;
    }



    protected override void OnControlEvent( ControlEvent Event )
    {
      switch ( Event.Type )
      {
        case ControlEvent.EventType.FOCUS_LOST:
          Invalidate();
          break;
        case ControlEvent.EventType.FOCUSED:
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_ENTER:
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_LEAVE:
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_DOWN:
          if ( CanBeFocused )
          {
            Focus();
          }
          Capture = true;
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_UP:
          Capture = false;
          Invalidate();
          break;
        case ControlEvent.EventType.KEY_DOWN:
          break;
        case ControlEvent.EventType.KEY_UP:
          break;
        case ControlEvent.EventType.RECALC_CLIENT_RECT:
          _ClientRect = new Rectangle( 2, _TabHeight + 2, Width - 4, Height - 4 - _TabHeight );
          foreach ( var tab in Tabs )
          {
            tab.Width   = ClientRectangle.Width;
            tab.Height  = ClientRectangle.Height;
          }
          return;
        case ControlEvent.EventType.ADD_CHILD:
          if ( !( Event.Control is Screen ) )
          {
            Debug.Log( "GUITabControl: Only Screen can be added as child" );
            Event.Handled = false;
            return;
          }
          Tabs.Add( Event.Control );

          Event.Control.Width = ClientRectangle.Width;
          Event.Control.Height = ClientRectangle.Height;
          if ( _SelectedTabIndex == -1 )
          {
            _SelectedTabIndex = 0;
          }
          break;
        case ControlEvent.EventType.REMOVE_CHILD:
          if ( Tabs.Remove( Event.Control! ) )
          {
            if ( !Tabs.Any() )
            {
              SelectedTabIndex = -1;
            }
            else
            {
              SelectedTabIndex = Tabs.Count - 1;
            }
          }
          break;
      }
      base.OnControlEvent( Event );
    }



    protected override void OnPaintNonClient( ControlRenderer Renderer )
    {
      var borderAboutClient = new Rectangle( ClientRectangle.Left - 2, ClientRectangle.Top - 2, ClientRectangle.Width + 4, ClientRectangle.Height + 4 );
      if ( !Tabs.Any() )
      {
        var areaAboveClient = new Rectangle( 0, 0, Width, _TabHeight );
        var clientInScreenCoords = new Rectangle( ClientRectangle );

        Renderer.DrawBackground( areaAboveClient );
        Renderer.DrawBackground( clientInScreenCoords );
        Renderer.DrawEdge( VisualFlags, borderAboutClient );
        return;
      }

      var selectedTabRect = Rectangle.Empty;
      var fullNCArea = new GR.Math.Rectangle( 0, 0, Width, Height );
      for ( int i = _FirstVisibleTab; i < Tabs.Count; ++i )
      {
        var rect = GetTabButtonRect( i );
        if ( rect.IsEmpty )
        {
          break;
        }
        if ( ( i == _FirstVisibleTab )
        &&   ( i == _SelectedTabIndex ) )
        {
          // left edge is combined
          Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_TOP_LEFT, rect );
          Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_TOP, rect );
          Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_TOP_RIGHT, rect );
          Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_LEFT, fullNCArea );
          Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_BOTTOM_LEFT, fullNCArea );
          Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_RIGHT, rect );
        }
        else
        {
          Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_TOP_LEFT, rect );
          Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_TOP, rect );
          Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_TOP_RIGHT, rect );
          Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_LEFT, rect );
          Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_RIGHT, rect );
        }
        int dy = 0;
        if ( i != _SelectedTabIndex )
        {
          Renderer.DrawBackground( rect, DecentForms.ColorIndex.ACTIVECAPTION );
          dy = _SelectedTabTextOffsetY;
        }

        Renderer.DrawText( Tabs[i].Text, rect.Left, rect.Top, rect.Width, rect.Height, DecentForms.TextAlignment.CENTERED_H | DecentForms.TextAlignment.CENTERED_V, Color( DecentForms.ColorIndex.WINDOWTEXT ), 0, dy );
        if ( i == _SelectedTabIndex )
        {
          selectedTabRect = rect;
        }
      }
      if ( _FirstVisibleTab != _SelectedTabIndex )
      {
        Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_TOP_LEFT, borderAboutClient );
        Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_LEFT, borderAboutClient );
        Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_BOTTOM_LEFT, borderAboutClient );

        Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_TOP,
                      new Rectangle( borderAboutClient.X, borderAboutClient.Y, selectedTabRect.X - borderAboutClient.X, borderAboutClient.Height ) );
      }
      if ( selectedTabRect.Right < borderAboutClient.Right )
      {
        Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_TOP,
                      new Rectangle( selectedTabRect.Right, borderAboutClient.Y, borderAboutClient.Right - selectedTabRect.Right, borderAboutClient.Height ) );
      }

      Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_RIGHT, borderAboutClient );
      Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_BOTTOM, fullNCArea );
      Renderer.DrawEdgePart( DecentForms.VisualFlagType.RAISED_BORDER, DecentForms.SectionType.EDGE_BOTTOM_RIGHT, fullNCArea );

      /*
      var areaAboveClient = new Rectangle( Offset.X, Offset.Y, Width, _TabHeight );
      var borderAboutClient = new Rectangle( Offset.X + ClientRect.Left - 2, Offset.Y + ClientRect.Top - 2, ClientRect.Width + 4, ClientRect.Height + 4 );
      DrawBackground( Renderer, areaAboveClient );
      DrawBackground( Renderer, clientInScreenCoords );
      DrawEdge( Renderer, VisualFlags, borderAboutClient );*/

      //var clientArea = new Rectangle( Offset.X + ClientRect.Left, Offset.Y + ClientRect.Top, ClientRect.Width, ClientRect.Height );
      //DrawBackground( Renderer, clientArea );
    }



    protected override void  OnPaint( ControlRenderer Renderer )
    {
    }



  }
}