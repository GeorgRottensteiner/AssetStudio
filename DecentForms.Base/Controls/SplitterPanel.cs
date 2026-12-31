using GR.Math;
using GR.Strings;
using System.Reflection.Metadata.Ecma335;

namespace DecentForms
{
  [ControlClass( "SplitterPanel" )]
  [ControlNonParent]
  public class SplitterPanel : Control
  {
    public SplitterPanelPane        Panel1;
    public SplitterPanelPane        Panel2;

    private int           _SplitterOffset = 0;
    private int           _SplitterWidth = 5;
    private bool          _VerticalSplitter = true;  // true = 1|2, false = 1/2



    public SplitterPanel( GUIManager manager ) : base( manager )
    {
      VisualFlags = DecentForms.VisualFlagType.SUNKEN_BORDER;
      Flags = ComponentFlagType.TAB_STOP;

      Panel1 = new SplitterPanelPane( manager );
      Panel1.Name = "Panel 1";
      Panel1.VisualFlags |= VisualFlagType.TRANSPARENT_BKGND;
      Panel1.Anchor = AnchorStyles.NONE;
      Panel1.Dock = DockStyle.LEFT;
      Controls.Add( Panel1 );

      Panel2 = new SplitterPanelPane( manager );
      Panel2.Name = "Panel 2";
      Panel2.VisualFlags |= VisualFlagType.TRANSPARENT_BKGND;
      Panel2.Anchor = AnchorStyles.NONE;
      Panel2.Dock = DockStyle.RIGHT;
      Controls.Add( Panel2 );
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



    public override Control? ComponentAt( int X, int Y )
    {
      if ( !IsInsideComponent( X, Y ) )
      {
        return null;
      }
      if ( _VerticalSplitter )
      {
        if ( X < _SplitterOffset )
        {
          return Panel1.ComponentAt( X - ClientRectangle.X, Y - ClientRectangle.Y );
        }
        if ( X >= _SplitterOffset + _SplitterWidth )
        {
          return Panel2.ComponentAt( X - ClientRectangle.X - _SplitterOffset - _SplitterWidth, Y - ClientRectangle.Y );
        }
      }
      else
      {
        if ( Y < _SplitterOffset )
        {
          return Panel1.ComponentAt( X - ClientRectangle.X, Y - ClientRectangle.Y );
        }
        if ( Y >= _SplitterOffset + _SplitterWidth )
        {
          return Panel2.ComponentAt( X - ClientRectangle.X, Y - ClientRectangle.Y - _SplitterOffset - _SplitterWidth );
        }
      }
      return this;
    }



    public Rectangle GetSplitterRect()
    {
      if ( _VerticalSplitter )
      {
        return new Rectangle( _SplitterOffset, 0, _SplitterWidth, ClientRectangle.Height );
      }
      return new Rectangle( 0, _SplitterOffset, ClientRectangle.Width, _SplitterWidth );
    }



    public void SetSplitterOffset( int offset )
    {
      int     maxOffset = ClientRectangle.Width - _SplitterWidth;
      if ( !_VerticalSplitter )
      {
        maxOffset = ClientRectangle.Height - _SplitterWidth;
      }
      offset = Math.Clamp( offset, 0, maxOffset );
      if ( _SplitterOffset != offset )
      {
        _SplitterOffset = offset;
        RecalcPaneSizes();
        Invalidate();
      }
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
        case ControlEvent.EventType.SIZE_CHANGED:
          _ClientRect = new Rectangle( 0, 0, Width, Height );
          RecalcPaneSizes();
          return;
        case ControlEvent.EventType.APPLY_LAYOUT:
          RecalcPaneSizes();
          break;
      }
      base.OnControlEvent( Event );
    }



    private void RecalcPaneSizes()
    {
      SuspendLayout();
      if ( _VerticalSplitter )
      {
        Panel1.Bounds = new Rectangle( 0, 0, _SplitterOffset, _ClientRect.Height );
        Panel2.Bounds = new Rectangle( _SplitterOffset + _SplitterWidth, 0, _ClientRect.Width - _SplitterOffset - _SplitterWidth, _ClientRect.Height );
      }
      else
      {
        Panel1.Bounds = new Rectangle( 0, 0, _ClientRect.Width, _SplitterOffset );
        Panel2.Bounds = new Rectangle( 0, _SplitterOffset + _SplitterWidth, _ClientRect.Width, _ClientRect.Height - _SplitterOffset - _SplitterWidth );
      }
      Panel1.UpdateAnchorOffsets();
      Panel2.UpdateAnchorOffsets();
      Panel1.RaiseControlEvent( ControlEvent.EventType.APPLY_LAYOUT );
      Panel2.RaiseControlEvent( ControlEvent.EventType.APPLY_LAYOUT );
      ResumeLayout();
    }



    protected override void OnPaintNonClient( ControlRenderer Renderer )
    {
      /*
      var splitterRect = GetSplitterRect();
      Renderer.DrawEdgePart( VisualFlagType.FLAT_BORDER, SectionType.EDGE_LEFT, splitterRect );
      Renderer.DrawEdgePart( VisualFlagType.FLAT_BORDER, SectionType.EDGE_RIGHT, splitterRect );
      */
    }



    protected override void OnPaint( ControlRenderer Renderer )
    {
      var splitterRect = GetSplitterRect();
      Renderer.DrawEdgePart( VisualFlagType.FLAT_BORDER, SectionType.EDGE_LEFT, splitterRect );
      Renderer.DrawEdgePart( VisualFlagType.FLAT_BORDER, SectionType.EDGE_RIGHT, splitterRect );
    }



    public override bool ParseFromXML( XMLElement elementAsset )
    {
      if ( !base.ParseFromXML( elementAsset ) )
      {
        return false;
      }

      _SplitterOffset = GR.Convert.ToI32( elementAsset.Attribute( "SplitterOffset" ) );
      if ( elementAsset.HasAttribute( "SplitterWidth" ) )
      {
        _SplitterWidth = GR.Convert.ToI32( elementAsset.Attribute( "SplitterWidth" ) );
      }
      RecalcPaneSizes();

      return true;
    }



    public override void PropertiesToXML( XMLElement xmlComponent )
    {
      xmlComponent.AddAttribute( "SplitterOffset", _SplitterOffset.ToString() );
      if ( _SplitterWidth != 5 )
      {
        xmlComponent.AddAttribute( "SplitterWidth", _SplitterWidth.ToString() );
      }
      base.PropertiesToXML( xmlComponent );
    }


  }
}