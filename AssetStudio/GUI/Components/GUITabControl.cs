using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Media.Animation;
using Xtreme;

namespace AssetStudio.GUI.Components
{
  public class GUITabControl : Component
  {
    public List<Component>    Tabs = new List<Component>();



    private int       _FirstVisibleTab = 0;
    private int       _SelectedTabIndex = -1;

    private int       _TabHeight = 20;
    private int       _SelectedTabTextOffsetY = 2;



    public int SelectedTabIndex
    {
      get
      {
        return _SelectedTabIndex;
      }
      set
      {
        if ( ( value < 0 )
        ||   ( value >= Tabs.Count ) )
        {
          return;
        }
        if ( _SelectedTabIndex != -1 )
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



    public GUITabControl()
    {
      VisualFlags = GUI.GUIConstants.VisualFlagType.RAISED_BORDER;
    }



    // override to disallow manually adding children
    public override void AddChild( Component Child )
    {
      if ( !( Child is GUIScreen ) )
      {
        Debug.Log( "GUITabControl: Only GUIScreen can be added as child" );
        return;
      }
      Tabs.Add( Child );

      Child.Width = ClientRect.Width;
      Child.Height = ClientRect.Height;

      base.AddChild( Child );
      if ( _SelectedTabIndex == -1 )
      {
        _SelectedTabIndex = 0;
      }
    }



    // override to disallow manually adding children
    public override void RemoveChild( Component Child )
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



    public int AddTab( string name )
    {
      Tabs.Add( new GUIScreen() );

      var screen = Tabs.Last();
      screen.Name     = name;
      screen.Width    = ClientRect.Width;
      screen.Height   = ClientRect.Height;

      base.AddChild( screen );
      if ( _SelectedTabIndex == -1 )
      {
        _SelectedTabIndex = 0;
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

      base.RemoveChild( Tabs[tabIndex] );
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



    public override Component ComponentAt( int X, int Y )
    {
      if ( !IsInsideComponent( X, Y ) )
      {
        return null;
      }
      if ( _SelectedTabIndex == -1 )
      {
        return this;
      }

      var child = Childs[_SelectedTabIndex];
      Component childHit = child.ComponentAt( X - ClientRect.X - child.X, Y - ClientRect.Y - child.Y );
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
        int tabWidth = Font.TextLength( Tabs[tabNo].Name ) 
                      + 2 * EdgeWidth( GUIConstants.VisualFlagType.RAISED_BORDER ) 
                      + 2 * 2;    // padding left/right
        if ( x + tabWidth >= ClientRect.Width )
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




    public override void DrawNonClient()
    {
      var borderAboutClient = new Rectangle( ClientRect.Left - 2, ClientRect.Top - 2, ClientRect.Width + 4, ClientRect.Height + 4 );
      if ( !Tabs.Any() )
      {
        var areaAboveClient = new Rectangle( 0, 0, Width, _TabHeight );
        var clientInScreenCoords = new Rectangle( ClientRect.Left, ClientRect.Top, ClientRect.Width, ClientRect.Height );

        DrawBackground( areaAboveClient );
        DrawBackground( clientInScreenCoords );
        DrawEdge( VisualFlags, borderAboutClient );
        return;
      }

      var selectedTabRect = Rectangle.Empty;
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
          DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_TOP_LEFT, rect );
          DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_TOP, rect );
          DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_TOP_RIGHT, rect );
          DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_LEFT, Bounds );
          DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_BOTTOM_LEFT, Bounds );
          DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_RIGHT, rect );
        }
        else
        {
          DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_TOP_LEFT, rect );
          DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_TOP, rect );
          DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_TOP_RIGHT, rect );
          DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_LEFT, rect );
          DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_RIGHT, rect );
        }
        int dy = 0;
        if ( i != _SelectedTabIndex )
        {
          DrawBackground( rect, GUIConstants.ColorIndex.ACTIVECAPTION );
          dy = _SelectedTabTextOffsetY;
        }

        DisplayText( Tabs[i].Name, GUIConstants.AlignmentFlagType.CENTER | GUIConstants.AlignmentFlagType.VCENTER, Color( GUIConstants.ColorIndex.WINDOWTEXT ), rect, 0, dy );
        if ( i == _SelectedTabIndex )
        {
          selectedTabRect = rect;
        }
      }
      if ( _FirstVisibleTab != _SelectedTabIndex )
      {
        DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_TOP_LEFT, borderAboutClient );
        DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_LEFT, borderAboutClient );
        DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_BOTTOM_LEFT, borderAboutClient );

        DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_TOP, 
                      new Rectangle( borderAboutClient.X, borderAboutClient.Y, selectedTabRect.X - borderAboutClient.X, borderAboutClient.Height ) );
      }
      if ( selectedTabRect.Right < borderAboutClient.Right )
      {
        DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_TOP,
                      new Rectangle( selectedTabRect.Right, borderAboutClient.Y, borderAboutClient.Right - selectedTabRect.Right, borderAboutClient.Height ) );
      }
      DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_RIGHT, borderAboutClient );
      DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_BOTTOM, Bounds );
      DrawEdgePart( GUIConstants.VisualFlagType.RAISED_BORDER, GUIConstants.SectionType.EDGE_BOTTOM_RIGHT, Bounds );

      /*
      var areaAboveClient = new Rectangle( Offset.X, Offset.Y, Width, _TabHeight );
      var borderAboutClient = new Rectangle( Offset.X + ClientRect.Left - 2, Offset.Y + ClientRect.Top - 2, ClientRect.Width + 4, ClientRect.Height + 4 );
      DrawBackground( Renderer, areaAboveClient );
      DrawBackground( Renderer, clientInScreenCoords );
      DrawEdge( Renderer, VisualFlags, borderAboutClient );*/

      //var clientArea = new Rectangle( Offset.X + ClientRect.Left, Offset.Y + ClientRect.Top, ClientRect.Width, ClientRect.Height );
      //DrawBackground( Renderer, clientArea );
    }



    public override void Draw()
    {
    }



    public override void RecalcClientRect()
    {
      base.RecalcClientRect();

      ClientRect.Offset( 0, _TabHeight );
      ClientRect.Height -= _TabHeight;
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      if ( !base.ParseFromXML( elementAsset ) )
      {
        return false;
      }
      /*
      if ( elementAsset.HasAttribute( "ItemWidth" ) )
      {
        ItemWidth = GR.Convert.ToI32( elementAsset.Attribute( "ItemWidth" ) );
      }
      if ( elementAsset.HasAttribute( "ItemHeight" ) )
      {
        ItemHeight = GR.Convert.ToI32( elementAsset.Attribute( "ItemHeight" ) );
      }*/
      return true;
    }



  }
}
