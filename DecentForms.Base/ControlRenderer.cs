using GR.Math;
using System.Data;
using System.Runtime.CompilerServices;
using static System.Net.Mime.MediaTypeNames;

namespace DecentForms
{
  public abstract class ControlRenderer : IControlRenderer
  {
    protected Control?      _Control = null;

    protected int           _DisplayOffsetX = 0;
    protected int           _DisplayOffsetY = 0;

    protected Rectangle     _internalClipRect = Rectangle.Empty;
    protected bool          _nothingIsVisible = false;



    static ControlRenderer()
    {
    }



    public ControlRenderer()
    {
    }



    static public uint      ColorControlInActiveBackground { get; set; }  = 0xfff0f0f0;
    static public uint      ColorControlActiveBackground { get; set; }    = 0xffffffff;
    static public uint      ColorControlBackground { get; set; }          = 0xffc0c0c0;
    static public uint      ColorControlBackgroundMouseOver { get; set; } = 0xff8080ff;
    static public uint      ColorControlBackgroundSelected { get; set; }  = 0xff80ff80;
    static public uint      ColorControlText { get; set; }                = 0xff000000;
    static public uint      ColorControlTextMouseOver { get; set; }       = 0xff000000;
    static public uint      ColorControlTextSelected { get; set; }        = 0xffffffff;



    public uint DarkenColor( uint OrigColor )
    {
      float   darkFactor = 0.85f;
      return ( OrigColor & 0xff000000 ) 
           | ( (uint)( ( ( OrigColor & 0xff0000 ) >> 16 ) * darkFactor ) << 16 )
           | ( (uint)( ( ( OrigColor & 0x00ff00 ) >>  8 ) * darkFactor ) <<  8 )
           | ( (uint)( ( ( OrigColor & 0x0000ff ) >>  0 ) * darkFactor ) <<  0 );
    }



    public uint Lighten( uint Value, float Factor )
    {
      Value = (uint)( Value * Factor );
      if ( Value > 255 )
      {
        Value = 255;
      }
      return Value;
    }



    public uint LightenColor( uint OrigColor )
    {
      float   lightFactor = 1.25f;
      return ( OrigColor & 0xff000000 )
           | ( Lighten( ( OrigColor & 0xff0000 ) >> 16, lightFactor ) << 16 )
           | ( Lighten( ( OrigColor & 0x00ff00 ) >>  8, lightFactor ) <<  8 )
           | ( Lighten( ( OrigColor & 0x0000ff ) >>  0, lightFactor ) <<  0 );
    }



    public void DrawRaisedRectangle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      var   regularPen    = BaseColor;
      var   highlightPen  = LightenColor( BaseColor );
      var   darkPen       = DarkenColor( BaseColor );
      var   darkShadowPen = DarkenColor( DarkenColor( BaseColor ) );

      DrawLine( X, Y, X + Width - 2, Y, regularPen );
      DrawLine( X, Y, X, Y + Height - 2, regularPen );
      DrawLine( X, Y + Height - 1, X + 1, Y + Height - 2, regularPen );
      DrawLine( X + Width - 2, Y + 1, X + Width - 1, Y, regularPen );

      DrawLine( X + 1, Y + 1, X + Width - 3, Y + 1, highlightPen );
      DrawLine( X + 1, Y + 1, X + 1, Y + Height - 3, highlightPen );
      DrawLine( X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2, darkPen );
      DrawLine( X + 2, Y + Height - 2, X + Width - 3, Y + Height - 2, darkPen );
      DrawLine( X + Width - 1, Y + 1, X + Width - 1, Y + Height - 1, darkShadowPen );
      DrawLine( X + 1, Y + Height - 1, X + Width - 2, Y + Height - 1, darkShadowPen );
    }



    public void FillRaisedRectangle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      var   highlightPen  = LightenColor( BaseColor );
      var   darkPen       = DarkenColor( BaseColor );
      var   darkShadowPen = DarkenColor( DarkenColor( BaseColor ) );
      var   fillBrush     = BaseColor;

      FillRectangle( X, Y, Width, Height, fillBrush );
      DrawLine( X + 1, Y + 1, X + Width - 3, Y + 1, highlightPen );
      DrawLine( X + 1, Y + 1, X + 1, Y + Height - 3, highlightPen );
      DrawLine( X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2, darkPen );
      DrawLine( X + 2, Y + Height - 2, X + Width - 3, Y + Height - 2, darkPen );
      DrawLine( X + Width - 1, Y + 1, X + Width - 1, Y + Height - 1, darkShadowPen );
      DrawLine( X + 1, Y + Height - 1, X + Width - 2, Y + Height - 1, darkShadowPen );
    }



    public void DrawSunkenRectangle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      var   regularPen    = BaseColor;
      var   highlightPen  = LightenColor( BaseColor );
      var   darkPen       = DarkenColor( BaseColor );
      var   darkShadowPen = DarkenColor( DarkenColor( BaseColor ) );

      DrawLine( X, Y + Height - 1, X + Width - 2, Y + Height - 1, highlightPen );
      DrawLine( X + Width - 1, Y, X + Width - 1, Y + Height - 1, highlightPen );
      DrawLine( X, Y + Height - 1, X + 1, Y + Height - 2, regularPen );
      DrawLine( X + Width - 2, Y + 1, X + Width - 1, Y, regularPen );
                
      DrawLine( X, Y, X + Width - 2, Y, darkShadowPen );
      DrawLine( X, Y, X, Y + Height - 2, darkShadowPen );
      DrawLine( X + 1, Y + 1, X + Width - 3, Y + 1, darkPen );
      DrawLine( X + 1, Y + 1, X + 1, Y + Height - 3, darkPen );
      DrawLine( X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2, regularPen );
      DrawLine( X + 2, Y + Height - 2, X + Width - 3, Y + Height - 2, regularPen );
    }



    public virtual void DrawEdgePart( DecentForms.VisualFlagType EdgeType, DecentForms.SectionType section, GR.Math.Rectangle rect )
    {
      if ( _Control == null )
      {
        return;
      }

      int   x1 = rect.Left,
            y1 = rect.Top,
            x2 = rect.Right,
            y2 = rect.Bottom;

      bool UseSectionsIfAvailable = true;

      if ( ( EdgeType & DecentForms.VisualFlagType.RAISED_BORDER ) != 0 )
      {
        if ( ( !UseSectionsIfAvailable )
        ||  ( _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT ) == null )
        ||  ( _Control.Section( DecentForms.SectionType.EDGE_TOP ) == null )
        ||  ( _Control.Section( DecentForms.SectionType.EDGE_TOP_RIGHT ) == null )
        ||  ( _Control.Section( DecentForms.SectionType.EDGE_LEFT ) == null )
        ||  ( _Control.Section( DecentForms.SectionType.EDGE_RIGHT ) == null )
        ||  ( _Control.Section( DecentForms.SectionType.EDGE_BOTTOM_LEFT ) == null )
        ||  ( _Control.Section( DecentForms.SectionType.EDGE_BOTTOM ) == null )
        ||  ( _Control.Section( DecentForms.SectionType.EDGE_BOTTOM_RIGHT ) == null ) )
        {
          // per Hand zeichnen
          switch ( section )
          {
            case DecentForms.SectionType.EDGE_TOP_LEFT:
              FillRectangle( x1, y1, 2, 1, _Control.Color( DecentForms.ColorIndex.THREEDDLIGHT ) );
              FillRectangle( x1, y1, 1, 2, _Control.Color( DecentForms.ColorIndex.THREEDDLIGHT ) );
              FillRectangle( x1 + 1, y1 + 1, 1, 1, _Control.Color( DecentForms.ColorIndex.BTNHIGHLIGHT ) );
              break;
            case DecentForms.SectionType.EDGE_LEFT:
              FillRectangle( x1, y1 + 2, 1, y2 - y1 - 4, _Control.Color( DecentForms.ColorIndex.THREEDDLIGHT ) );
              FillRectangle( x1 + 1, y1 + 2, 1, y2 - y1 - 4, _Control.Color( DecentForms.ColorIndex.BTNHIGHLIGHT ) );
              break;
            case DecentForms.SectionType.EDGE_BOTTOM_LEFT:
              FillRectangle( x1, y2 - 2, 1, 2, _Control.Color( DecentForms.ColorIndex.THREEDDLIGHT ) );
              FillRectangle( x1 + 1, y2 - 2, 1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDLIGHT ) );
              FillRectangle( x1 + 1, y2 - 1, 1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
              break;
            case DecentForms.SectionType.EDGE_TOP:
              FillRectangle( x1, y1, x2 - x1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDLIGHT ) );
              FillRectangle( x1, y1 + 1, x2 - x1, 1, _Control.Color( DecentForms.ColorIndex.BTNHIGHLIGHT ) );
              break;
            case DecentForms.SectionType.EDGE_TOP_RIGHT:
              FillRectangle( x2 - 2, y1, 2, 1, _Control.Color( DecentForms.ColorIndex.THREEDDLIGHT ) );
              FillRectangle( x2 - 2, y1 + 1, 1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDLIGHT ) );
              FillRectangle( x2 - 1, y1 + 1, 1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
              break;
            case DecentForms.SectionType.EDGE_RIGHT:
              FillRectangle( x2 - 2, y1 + 2, 1, y2 - y1 - 4, _Control.Color( DecentForms.ColorIndex.BTNSHADOW ) );
              FillRectangle( x2 - 1, y1 + 2, 1, y2 - y1 - 4, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
              break;
            case DecentForms.SectionType.EDGE_BOTTOM:
              FillRectangle( x1 + 2, y2 - 2, x2 - x1 - 4, 1, _Control.Color( DecentForms.ColorIndex.BTNSHADOW ) );
              FillRectangle( x1 + 2, y2 - 1, x2 - x1 - 4, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
              break;
            case DecentForms.SectionType.EDGE_BOTTOM_RIGHT:
              FillRectangle( x2 - 2, y2 - 2, 1, 1, _Control.Color( DecentForms.ColorIndex.BTNSHADOW ) );
              FillRectangle( x2 - 1, y2 - 2, 1, 2, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
              FillRectangle( x2 - 2, y2 - 1, 1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
              break;
          }
          /*
          Renderer.RenderQuad2d( x1, y1, x2 - x1 - 1, 1, Color( DecentForms.ColorIndex.THREEDDLIGHT ) );
          Renderer.RenderQuad2d( x1, y1, 1, y2 - y1 - 1, Color( DecentForms.ColorIndex.THREEDDLIGHT ) );

          Renderer.RenderQuad2d( x1 + 1, y1 + 1, x2 - x1 - 2, 1, Color( DecentForms.ColorIndex.BTNHIGHLIGHT ) );
          Renderer.RenderQuad2d( x1 + 1, y1 + 1, 1, y2 - y1 - 2, Color( DecentForms.ColorIndex.BTNHIGHLIGHT ) );

          Renderer.RenderQuad2d( x2 - 2, y1 + 2, 1, y2 - y1 - 2, Color( DecentForms.ColorIndex.BTNSHADOW ) );
          Renderer.RenderQuad2d( x1 + 2, y2 - 2, x2 - x1 - 2, 1, Color( DecentForms.ColorIndex.BTNSHADOW ) );

          Renderer.RenderQuad2d( x2 - 1, y1 + 1, 1, y2 - y1 - 1, Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
          Renderer.RenderQuad2d( x1 + 1, y2 - 1, x2 - x1 - 1, 1, Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
          */
        }
        /*
        else
        {
          System.UInt32     dwNCColor = Color( DecentForms.ColorIndex.NC_AREA );

          Renderer.RenderTextureSection2d( x1, y1, Section( DecentForms.SectionType.EDGE_TOP_LEFT ), dwNCColor );
          if ( ( VisualFlags & DecentForms.VisualFlagType.REPEAT_BORDER ) == DecentForms.VisualFlagType.REPEAT_BORDER )
          {
            RenderRepeatH( Renderer,
                           x1 + Section( DecentForms.SectionType.EDGE_TOP_LEFT ).Width,
                           y1,
                           rect.Width - Section( DecentForms.SectionType.EDGE_TOP_LEFT ).Width - Section( DecentForms.SectionType.EDGE_TOP_RIGHT ).Width,
                           Section( DecentForms.SectionType.EDGE_TOP ),
                           dwNCColor );
          }
          else
          {
            Renderer.RenderTextureSection2d( x1 + Section( DecentForms.SectionType.EDGE_TOP_LEFT ).Width, y1, Section( DecentForms.SectionType.EDGE_TOP ), dwNCColor, rect.Width - Section( DecentForms.SectionType.EDGE_TOP_LEFT ).Width - Section( DecentForms.SectionType.EDGE_TOP_RIGHT ).Width, -1 );
          }
          Renderer.RenderTextureSection2d( x2 - Section( DecentForms.SectionType.EDGE_TOP_RIGHT ).Width, y1, Section( DecentForms.SectionType.EDGE_TOP_RIGHT ), dwNCColor );
          if ( ( VisualFlags & DecentForms.VisualFlagType.REPEAT_BORDER ) == DecentForms.VisualFlagType.REPEAT_BORDER )
          {
            RenderRepeatV( Renderer,
                           x1,
                           y1 + Section( DecentForms.SectionType.EDGE_TOP_LEFT ).Height,
                           rect.Height - 2 * Section( DecentForms.SectionType.EDGE_TOP ).Height,
                           Section( DecentForms.SectionType.EDGE_LEFT ),
                           dwNCColor );
          }
          else
          {
            Renderer.RenderTextureSection2d( x1, y1 + Section( DecentForms.SectionType.EDGE_TOP_LEFT ).Height, Section( DecentForms.SectionType.EDGE_LEFT ), dwNCColor, -1, rect.Height - 2 * Section( DecentForms.SectionType.EDGE_TOP ).Height );
          }
          if ( ( VisualFlags & DecentForms.VisualFlagType.REPEAT_BORDER ) == DecentForms.VisualFlagType.REPEAT_BORDER )
          {
            RenderRepeatV( Renderer,
                           x2 - Section( DecentForms.SectionType.EDGE_RIGHT ).Width,
                           y1 + Section( DecentForms.SectionType.EDGE_TOP_LEFT ).Height,
                           rect.Height - 2 * Section( DecentForms.SectionType.EDGE_TOP ).Height,
                           Section( DecentForms.SectionType.EDGE_RIGHT ),
                           dwNCColor );
          }
          else
          {
            Renderer.RenderTextureSection2d( x2 - Section( DecentForms.SectionType.EDGE_RIGHT ).Width, y1 + Section( DecentForms.SectionType.EDGE_TOP_LEFT ).Height, Section( DecentForms.SectionType.EDGE_RIGHT ), dwNCColor, -1, rect.Height - 2 * Section( DecentForms.SectionType.EDGE_TOP ).Height );
          }
          Renderer.RenderTextureSection2d( x1, y2 - Section( DecentForms.SectionType.EDGE_BOTTOM_LEFT ).Height, Section( DecentForms.SectionType.EDGE_BOTTOM_LEFT ), dwNCColor );
          if ( ( VisualFlags & DecentForms.VisualFlagType.REPEAT_BORDER ) == DecentForms.VisualFlagType.REPEAT_BORDER )
          {
            RenderRepeatH( Renderer,
                           x1 + Section( DecentForms.SectionType.EDGE_TOP_LEFT ).Width,
                           y2 - Section( DecentForms.SectionType.EDGE_BOTTOM ).Height,
                           rect.Width - Section( DecentForms.SectionType.EDGE_TOP_LEFT ).Width - Section( DecentForms.SectionType.EDGE_TOP_RIGHT ).Width,
                           Section( DecentForms.SectionType.EDGE_BOTTOM ),
                           dwNCColor );
          }
          else
          {
            Renderer.RenderTextureSection2d( x1 + Section( DecentForms.SectionType.EDGE_TOP_LEFT ).Width, y2 - Section( DecentForms.SectionType.EDGE_BOTTOM ).Height, Section( DecentForms.SectionType.EDGE_BOTTOM ), dwNCColor, rect.Width - Section( DecentForms.SectionType.EDGE_BOTTOM_LEFT ).Width - Section( DecentForms.SectionType.EDGE_BOTTOM_RIGHT ).Width, -1 );
          }
          Renderer.RenderTextureSection2d( x2 - Section( DecentForms.SectionType.EDGE_BOTTOM_RIGHT ).Width, y2 - Section( DecentForms.SectionType.EDGE_BOTTOM_RIGHT ).Height, Section( DecentForms.SectionType.EDGE_BOTTOM_RIGHT ), dwNCColor );
        }
        */
      }
      else if ( ( EdgeType & DecentForms.VisualFlagType.SUNKEN_BORDER ) != 0 )
      {
        /*
        if ( ( !UseSectionsIfAvailable )
        || ( Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT ) == null )
        || ( Section( DecentForms.SectionType.SUNKEN_EDGE_TOP ) == null )
        || ( Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT ) == null )
        || ( Section( DecentForms.SectionType.SUNKEN_EDGE_LEFT ) == null )
        || ( Section( DecentForms.SectionType.SUNKEN_EDGE_RIGHT ) == null )
        || ( Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ) == null )
        || ( Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM ) == null )
        || ( Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ) == null ) )
        {
          // per Hand zeichnen
          Renderer.SetTexture( 0, null );

          Renderer.RenderQuad2d( x1, y1, x2 - x1 - 1, 1, Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
          Renderer.RenderQuad2d( x1, y1, 1, y2 - y1 - 1, Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );

          Renderer.RenderQuad2d( x1 + 1, y1 + 1, x2 - x1 - 2, 1, Color( DecentForms.ColorIndex.BTNSHADOW ) );
          Renderer.RenderQuad2d( x1 + 1, y1 + 1, 1, y2 - y1 - 2, Color( DecentForms.ColorIndex.BTNSHADOW ) );

          Renderer.RenderQuad2d( x2 - 2, y1 + 2, 1, y2 - y1 - 2, Color( DecentForms.ColorIndex.THREEDDLIGHT ) );
          Renderer.RenderQuad2d( x1 + 2, y2 - 2, x2 - x1 - 2, 1, Color( DecentForms.ColorIndex.THREEDDLIGHT ) );

          Renderer.RenderQuad2d( x2 - 1, y1 + 1, 1, y2 - y1 - 1, Color( DecentForms.ColorIndex.BTNHIGHLIGHT ) );
          Renderer.RenderQuad2d( x1 + 1, y2 - 1, x2 - x1 - 1, 1, Color( DecentForms.ColorIndex.BTNHIGHLIGHT ) );
        }
        else
        {
          System.UInt32     dwNCColor = Color( DecentForms.ColorIndex.NC_AREA );
          Renderer.RenderTextureSection2d( x1, y1, Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT ), dwNCColor );
          Renderer.RenderTextureSection2d( x1 + Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT ).Width, y1, Section( DecentForms.SectionType.SUNKEN_EDGE_TOP ), dwNCColor, rect.Width - Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT ).Width - Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT ).Width, -1 );
          Renderer.RenderTextureSection2d( x2 - Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT ).Width, y1, Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT ), dwNCColor );
          Renderer.RenderTextureSection2d( x1, y1 + Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT ).Height, Section( DecentForms.SectionType.SUNKEN_EDGE_LEFT ), dwNCColor, -1, rect.Height - 2 * Section( DecentForms.SectionType.SUNKEN_EDGE_TOP ).Height );
          Renderer.RenderTextureSection2d( x2 - Section( DecentForms.SectionType.SUNKEN_EDGE_RIGHT ).Width, y1 + Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT ).Height, Section( DecentForms.SectionType.SUNKEN_EDGE_RIGHT ), dwNCColor, -1, rect.Height - 2 * Section( DecentForms.SectionType.SUNKEN_EDGE_TOP ).Height );
          Renderer.RenderTextureSection2d( x1, y2 - Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ).Height, Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ), dwNCColor );
          Renderer.RenderTextureSection2d( x1 + Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT ).Width, y2 - Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM ).Height, Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM ), dwNCColor, rect.Width - Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ).Width - Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ).Width, -1 );
          Renderer.RenderTextureSection2d( x2 - Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ).Width, y2 - Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ).Height, Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ), dwNCColor );
        }
        */
      }
      else if ( ( EdgeType & DecentForms.VisualFlagType.FLAT_BORDER ) != 0 )
      {
        // per Hand zeichnen
        switch ( section )
        {
          case DecentForms.SectionType.EDGE_TOP_LEFT:
            FillRectangle( x1, y1, 1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
            break;
          case DecentForms.SectionType.EDGE_LEFT:
            FillRectangle( x1, y1, 1, y2 - y1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
            break;
          case DecentForms.SectionType.EDGE_BOTTOM_LEFT:
            FillRectangle( x1, y1, 1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
            break;
          case DecentForms.SectionType.EDGE_TOP:
            FillRectangle( x1, y1, x2 - x1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
            break;
          case DecentForms.SectionType.EDGE_TOP_RIGHT:
            FillRectangle( x2 - 1, y1, 1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
            break;
          case DecentForms.SectionType.EDGE_RIGHT:
            FillRectangle( x2 - 1, y1, 1, y2 - y1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
            break;
          case DecentForms.SectionType.EDGE_BOTTOM:
            FillRectangle( x1, y2 - 1, x2 - x1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
            break;
          case DecentForms.SectionType.EDGE_BOTTOM_RIGHT:
            FillRectangle( x2 - 1, y2 - 1, 1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
            break;
        }
      }
    }



    public virtual void DrawEdge( DecentForms.VisualFlagType EdgeType, GR.Math.Rectangle rect, bool UseSectionsIfAvailable = false )
    {
      if ( _Control == null )
      {
        return;
      }

      int   iX1 = rect.Left,
            iY1 = rect.Top,
            iX2 = rect.Right,
            iY2 = rect.Bottom;

      if ( ( EdgeType & DecentForms.VisualFlagType.RAISED_BORDER ) != 0 )
      {
        if ( ( !UseSectionsIfAvailable )
        ||   ( _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT ) == null )
        ||   ( _Control.Section( DecentForms.SectionType.EDGE_TOP ) == null )
        ||   ( _Control.Section( DecentForms.SectionType.EDGE_TOP_RIGHT ) == null )
        ||   ( _Control.Section( DecentForms.SectionType.EDGE_LEFT ) == null )
        ||   ( _Control.Section( DecentForms.SectionType.EDGE_RIGHT ) == null )
        ||   ( _Control.Section( DecentForms.SectionType.EDGE_BOTTOM_LEFT ) == null )
        ||   ( _Control.Section( DecentForms.SectionType.EDGE_BOTTOM ) == null )
        ||   ( _Control.Section( DecentForms.SectionType.EDGE_BOTTOM_RIGHT ) == null ) )
        {
          // per Hand zeichnen
          FillRectangle( iX1, iY1, iX2 - iX1 - 1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDLIGHT ) );
          FillRectangle( iX1, iY1, 1, iY2 - iY1 - 1, _Control.Color( DecentForms.ColorIndex.THREEDDLIGHT ) );

          FillRectangle( iX1 + 1, iY1 + 1, iX2 - iX1 - 2, 1, _Control.Color( DecentForms.ColorIndex.BTNHIGHLIGHT ) );
          FillRectangle( iX1 + 1, iY1 + 1, 1, iY2 - iY1 - 2, _Control.Color( DecentForms.ColorIndex.BTNHIGHLIGHT ) );

          FillRectangle( iX2 - 2, iY1 + 2, 1, iY2 - iY1 - 2, _Control.Color( DecentForms.ColorIndex.BTNSHADOW ) );
          FillRectangle( iX1 + 2, iY2 - 2, iX2 - iX1 - 2, 1, _Control.Color( DecentForms.ColorIndex.BTNSHADOW ) );

          FillRectangle( iX2 - 1, iY1 + 1, 1, iY2 - iY1 - 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
          FillRectangle( iX1 + 1, iY2 - 1, iX2 - iX1 - 1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
        }
        else
        {
          System.UInt32     dwNCColor = _Control.Color( DecentForms.ColorIndex.NC_AREA );

          DrawImage( _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT )!, iX1, iY1, dwNCColor );
          if ( ( _Control.VisualFlags & DecentForms.VisualFlagType.REPEAT_BORDER ) == DecentForms.VisualFlagType.REPEAT_BORDER )
          {
            DrawRepeatH( iX1 + _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT )!.Width,
                         iY1,
                         rect.Width - _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT )!.Width - _Control.Section( DecentForms.SectionType.EDGE_TOP_RIGHT )!.Width,
                         _Control.Section( DecentForms.SectionType.EDGE_TOP ),
                         dwNCColor );
          }
          else
          {
            DrawImage( _Control.Section( DecentForms.SectionType.EDGE_TOP )!,
                       iX1 + _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT )!.Width,
                       iY1,
                       rect.Width - _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT )!.Width - _Control.Section( DecentForms.SectionType.EDGE_TOP_RIGHT )!.Width,
                       -1,
                       dwNCColor );
          }
          DrawImage( _Control.Section( DecentForms.SectionType.EDGE_TOP_RIGHT )!, iX2 - _Control.Section( DecentForms.SectionType.EDGE_TOP_RIGHT )!.Width, iY1, dwNCColor );
          if ( ( _Control.VisualFlags & DecentForms.VisualFlagType.REPEAT_BORDER ) == DecentForms.VisualFlagType.REPEAT_BORDER )
          {
            DrawRepeatV( iX1,
                         iY1 + _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT )!.Height,
                         rect.Height - 2 * _Control.Section( DecentForms.SectionType.EDGE_TOP )!.Height,
                         _Control.Section( DecentForms.SectionType.EDGE_LEFT ),
                         dwNCColor );
          }
          else
          {
            DrawImageSection( _Control.Section( DecentForms.SectionType.EDGE_LEFT )!,
                              iX1, iY1 + _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT )!.Height,
                              0, 0,
                              -1, rect.Height - 2 * _Control.Section( DecentForms.SectionType.EDGE_TOP )!.Height,
                              dwNCColor );
          }
          if ( ( _Control.VisualFlags & DecentForms.VisualFlagType.REPEAT_BORDER ) == DecentForms.VisualFlagType.REPEAT_BORDER )
          {
            DrawRepeatV( iX2 - _Control.Section( DecentForms.SectionType.EDGE_RIGHT )!.Width,
                         iY1 + _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT )!.Height,
                         rect.Height - 2 * _Control.Section( DecentForms.SectionType.EDGE_TOP )!.Height,
                         _Control.Section( DecentForms.SectionType.EDGE_RIGHT ),
                         dwNCColor );
          }
          else
          {
            DrawImageSection( _Control.Section( DecentForms.SectionType.EDGE_RIGHT )!,
                              iX2 - _Control.Section( DecentForms.SectionType.EDGE_RIGHT )!.Width,
                              iY1 + _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT )!.Height,
                              0, 0,
                              -1, rect.Height - 2 * _Control.Section( DecentForms.SectionType.EDGE_TOP )!.Height,
                              dwNCColor );
          }
          DrawImage( _Control.Section( DecentForms.SectionType.EDGE_BOTTOM_LEFT )!,
                     iX1, iY2 - _Control.Section( DecentForms.SectionType.EDGE_BOTTOM_LEFT )!.Height,
                     dwNCColor );
          if ( ( _Control.VisualFlags & DecentForms.VisualFlagType.REPEAT_BORDER ) == DecentForms.VisualFlagType.REPEAT_BORDER )
          {
            DrawRepeatH( iX1 + _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT )!.Width,
                         iY2 - _Control.Section( DecentForms.SectionType.EDGE_BOTTOM )!.Height,
                         rect.Width - _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT )!.Width - _Control.Section( DecentForms.SectionType.EDGE_TOP_RIGHT )!.Width,
                         _Control.Section( DecentForms.SectionType.EDGE_BOTTOM ),
                         dwNCColor );
          }
          else
          {
            DrawImageSection( _Control.Section( DecentForms.SectionType.EDGE_BOTTOM )!,
                              iX1 + _Control.Section( DecentForms.SectionType.EDGE_TOP_LEFT )!.Width,
                              iY2 - _Control.Section( DecentForms.SectionType.EDGE_BOTTOM )!.Height,
                              0, 0,
                              rect.Width - _Control.Section( DecentForms.SectionType.EDGE_BOTTOM_LEFT )!.Width - _Control.Section( DecentForms.SectionType.EDGE_BOTTOM_RIGHT )!.Width,
                              -1,
                              dwNCColor );
          }
          DrawImage( _Control.Section( DecentForms.SectionType.EDGE_BOTTOM_RIGHT )!,
                     iX2 - _Control.Section( DecentForms.SectionType.EDGE_BOTTOM_RIGHT )!.Width,
                     iY2 - _Control.Section( DecentForms.SectionType.EDGE_BOTTOM_RIGHT )!.Height,
                     dwNCColor );
        }
      }
      else if ( ( EdgeType & DecentForms.VisualFlagType.SUNKEN_BORDER ) != 0 )
      {
        if ( ( !UseSectionsIfAvailable )
        || ( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT ) == null )
        || ( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP ) == null )
        || ( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT ) == null )
        || ( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_LEFT ) == null )
        || ( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_RIGHT ) == null )
        || ( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ) == null )
        || ( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM ) == null )
        || ( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ) == null ) )
        {
          // per Hand zeichnen
          FillRectangle( iX1, iY1, iX2 - iX1 - 1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
          FillRectangle( iX1, iY1, 1, iY2 - iY1 - 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );

          FillRectangle( iX1 + 1, iY1 + 1, iX2 - iX1 - 2, 1, _Control.Color( DecentForms.ColorIndex.BTNSHADOW ) );
          FillRectangle( iX1 + 1, iY1 + 1, 1, iY2 - iY1 - 2, _Control.Color( DecentForms.ColorIndex.BTNSHADOW ) );

          FillRectangle( iX2 - 2, iY1 + 2, 1, iY2 - iY1 - 2, _Control.Color( DecentForms.ColorIndex.THREEDDLIGHT ) );
          FillRectangle( iX1 + 2, iY2 - 2, iX2 - iX1 - 2, 1, _Control.Color( DecentForms.ColorIndex.THREEDDLIGHT ) );

          FillRectangle( iX2 - 1, iY1 + 1, 1, iY2 - iY1 - 1, _Control.Color( DecentForms.ColorIndex.BTNHIGHLIGHT ) );
          FillRectangle( iX1 + 1, iY2 - 1, iX2 - iX1 - 1, 1, _Control.Color( DecentForms.ColorIndex.BTNHIGHLIGHT ) );
        }
        else
        {
          System.UInt32     dwNCColor = _Control.Color( DecentForms.ColorIndex.NC_AREA );
          DrawImage( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT )!, iX1, iY1, dwNCColor );
          DrawImageSection( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP )!,
                            iX1 + _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT )!.Width,
                            iY1,
                            0, 0,
                            rect.Width - _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT )!.Width - _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT )!.Width,
                            -1,
                            dwNCColor );
          DrawImage( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT )!,
                     iX2 - _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT )!.Width, iY1,
                     dwNCColor );
          DrawImageSection( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_LEFT )!,
                            iX1,
                            iY1 + _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT )!.Height,
                            0, 0,
                            -1, rect.Height - 2 * _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP )!.Height,
                            dwNCColor );
          DrawImageSection( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_RIGHT )!,
                            iX2 - _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_RIGHT )!.Width,
                            iY1 + _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT )!.Height,
                            0, 0,
                            -1, rect.Height - 2 * _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP )!.Height,
                            dwNCColor );
          DrawImage( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT )!,
                     iX1,
                     iY2 - _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT )!.Height,
                     dwNCColor );
          DrawImageSection( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM )!,
                            iX1 + _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT )!.Width,
                            iY2 - _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM )!.Height,
                            0, 0,
                            rect.Width - _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT )!.Width - _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT )!.Width,
                            -1,
                            dwNCColor );
          DrawImage( _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT )!,
                     iX2 - _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT )!.Width,
                     iY2 - _Control.Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT )!.Height,
                     dwNCColor );
        }
      }
      else if ( ( EdgeType & DecentForms.VisualFlagType.FLAT_BORDER ) != 0 )
      {
        // per Hand zeichnen
        FillRectangle( iX1, iY1, iX2 - iX1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
        FillRectangle( iX1, iY1 + 1, 1, iY2 - iY1 - 2, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );

        FillRectangle( iX2 - 1, iY1 + 1, 1, iY2 - iY1 - 2, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
        FillRectangle( iX1, iY2 - 1, iX2 - iX1, 1, _Control.Color( DecentForms.ColorIndex.THREEDDKSHADOW ) );
      }
    }



    public void DrawEdge( DecentForms.VisualFlagType EdgeType, GR.Math.Rectangle rect )
    {
      DrawEdge( EdgeType, rect, true );
    }



    public virtual void DrawBackground( Rectangle area, DecentForms.ColorIndex colorIndex = DecentForms.ColorIndex.BACKGROUND )
    {
      if ( _Control == null )
      {
        return;
      }

      if ( ( _Control.VisualFlags & DecentForms.VisualFlagType.TRANSPARENT_BKGND ) == 0 )
      {
        if ( _Control.Section( DecentForms.SectionType.BACKGROUND ) != null )
        {
          if ( ( _Control.VisualFlags & DecentForms.VisualFlagType.REPEAT_BKGND ) != 0 )
          {
            DrawTiled( area, _Control.Section( DecentForms.SectionType.BACKGROUND ), _Control.Color( colorIndex ) );
          }
          else
          {
            var image = _Control.Section( DecentForms.SectionType.BACKGROUND );
            if ( image != null )
            {
              DrawImage( image,
                         area.Left,
                         area.Top,
                         area.Width, area.Height,
                         _Control.Color( colorIndex ) );
            }
            else
            {
              FillRectangle( area.Left, area.Top, area.Width, area.Height, _Control.Color( colorIndex ) );
            }
          }
        }
        else
        {
          FillRectangle( area.Left, area.Top, area.Width, area.Height, _Control.Color( colorIndex ) );
        }
      }
    }



    public void DrawRepeatH( int x, int y, int width, IImage? image, uint color )
    {
      if ( image == null )
      {
        return;
      }
      while ( width > 0 )
      {
        if ( image.Width <= width )
        {
          DrawImage( image, x, y, color );
          width -= image.Width;
          x     += image.Width;
        }
        else
        {
          // only need part of the section
          DrawImageSection( image, x, y, 0, 0, width, image.Height, color );
          return;
        }
      }
    }



    public void DrawRepeatV( int x, int y, int height, IImage? image, uint color )
    {
      if ( image == null )
      {
        return;
      }
      while ( height > 0 )
      {
        if ( image.Height <= height )
        {
          DrawImage( image, x, y, color );
          height -= image.Height;
          y += image.Height;
        }
        else
        {
          // only need part of the section
          DrawImageSection( image, x, y, 0, 0, image.Width, height, color );
          return;
        }
      }
    }



    public void DrawTiled( Rectangle area, IImage? image, uint color )
    {
      if ( image == null )
      {
        return;
      }
      int     xRest = area.Width % image.Width;
      int     yRest = area.Height % image.Height;

      for ( int i = 0; i < area.Width / image.Width; ++i )
      {
        for ( int j = 0; j < area.Height / image.Height; ++j )
        {
          DrawImage( image,
                     area.Left + i * image.Width,
                     area.Top + j * image.Height,
                     color );
        }
        if ( yRest != 0 )
        {
          DrawImageSection( image,
                            area.Left + i * image.Width,
                            area.Top + ( area.Height / image.Height ) * image.Height,
                            0, 0,
                            image.Width, yRest,
                            color );
        }
      }
      if ( xRest != 0 )
      {
        for ( int j = 0; j < area.Height / image.Height; ++j )
        {
          DrawImageSection( image,
                            area.Left + ( area.Width / image.Width ) * image.Width,
                            area.Top + j * image.Height,
                            0, 0,
                            xRest, image.Height,
                            color );
        }
      }
      if ( ( xRest != 0 )
      &&   ( yRest != 0 ) )
      {
        DrawImageSection( image,
                          area.Left + ( area.Width / image.Width ) * image.Width,
                          area.Top + ( area.Height / image.Height ) * image.Height,
                          0, 0,
                          xRest, yRest,
                          color );
      }
    }

    public void FillSunkenRectangle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      var   highlightPen  = LightenColor( BaseColor );
      var   darkPen       = DarkenColor( BaseColor );
      var   darkShadowPen = DarkenColor( DarkenColor( BaseColor ) );
      var   fillBrush     = BaseColor;

      FillRectangle( X, Y, Width, Height, fillBrush );
      DrawLine( X, Y, X + Width - 2, Y, darkShadowPen );
      DrawLine( X, Y, X, Y + Height - 2, darkShadowPen );
      DrawLine( X + 1, Y + 1, X + Width - 3, Y + 1, darkPen );
      DrawLine( X + 1, Y + 1, X + 1, Y + Height - 3, darkPen );
      DrawLine( X, Y + Height - 1, X + Width - 2, Y + Height - 1, highlightPen );
      DrawLine( X + Width - 1, Y, X + Width - 1, Y + Height - 1, highlightPen );
    }



    public abstract void DrawLine( int X1, int Y1, int X2, int Y2, uint BaseColor );

    public abstract void DrawRectangle( int X, int Y, int Width, int Height, uint BaseColor );


    public abstract void FillRectangle( int X, int Y, int Width, int Height, uint BaseColor );

    public static float DPIX { get; set; }
    public static float DPIY { get; set; }
    public abstract IImage? GetImageStretchedDPI( IImage? imageIn );
    public abstract IImage? CreateImage( string imageDataHex, int width, int height, GR.Image.ImageFormat format );



    public void DrawDisabledText( string Text, int BoundsX, int BoundsY, int Width, int Height, TextAlignment Alignment, int DX = 0, int DY = 0 )
    {
      if ( ( _Control == null )
      ||   ( _Control?.Font == null ) )
      {
        return;
      }
      DrawText( Text, BoundsX, BoundsY, Width, Height, Alignment, DarkenColor( DarkenColor( ColorControlBackground ) ), DX, DY );
    }



    public void DrawText( string Text, int BoundsX, int BoundsY, int Width, int Height, TextAlignment Alignment, uint Color = 0, int DX = 0, int DY = 0 )
    {
      if ( Color == 0 )
      {
        Color = ColorControlText;
      }
      DrawText( _Control?.Font, Text, BoundsX, BoundsY, Width, Height, Alignment, Color, DX, DY );
    }



    public abstract void DrawFocusRect( int X, int Y, int Width, int Height, uint Color );



    protected void WrapText( string strText, ref GR.Math.Rectangle rectText, List<string> lines, bool bCalcRect )
    {
      lines.Clear();

      if ( _Control?.Font == null )
      {
        return;
      }

      // jetzt Text schnippeln
      string        strDummy = strText;

      int           iPos = -1;
      var    rcResult = new GR.Math.Rectangle();

      do
      {
        ++iPos;
        if ( iPos >= (int)strDummy.Length )
        {
          lines.Add( strDummy );
          if ( bCalcRect )
          {
            int   iPixelLength = _Control.Font.MeasureText( strDummy ).Width;
            if ( iPixelLength > rcResult.Width )
            {
              rcResult.Width = iPixelLength;
            }
          }
          break;
        }
        if ( strDummy[iPos] < 32 )
        {
          if ( strDummy[iPos] == 10 )
          {
            // Linebreak
            lines.Add( strDummy.Substring( 0, iPos ) );
            strDummy = strDummy.Substring( iPos + 1 );
            iPos = -1;
            continue;
          }

          strDummy.Remove( iPos, 1 );
          --iPos;
          continue;
        }
        if ( ( strDummy[iPos] == '\\' )   // erzwungener Umbruch
        &&   ( iPos < (int)strDummy.Length )
        &&   ( strDummy[iPos + 1] == 'n' ) )
        {
          if ( bCalcRect )
          {
            int   iPixelLength = _Control.Font.MeasureText( strDummy.Substring( 0, iPos ) ).Width;
            if ( iPixelLength > rcResult.Width )
            {
              rcResult.Width = iPixelLength;
            }
          }
          lines.Add( strDummy.Substring( 0, iPos ) );
          strDummy = strDummy.Substring( iPos + 2 );
          iPos = -1;
        }
        else if ( _Control.Font.MeasureText( strDummy.Substring( 0, iPos ) ).Width >= rectText.Width )
        {
          if ( strDummy[iPos] != '\n' )
          {
            // hier muß noch eine passende Stelle (Leerzeichen) gefunden werden
            int   iNewPos = iPos;
            do
            {
              iNewPos--;
              if ( iNewPos <= 0 )
              {
                iNewPos = iPos;
                break;
              }
            }
            while ( strDummy[iNewPos] != ' ' );
            iPos = iNewPos;
          }
          if ( bCalcRect )
          {
            int   iPixelLength = _Control.Font.MeasureText( strDummy.Substring( 0, iPos ) ).Width;
            if ( iPixelLength > rcResult.Width )
            {
              rcResult.Width = iPixelLength;
            }
          }
          lines.Add( strDummy.Substring( 0, iPos ) );
          strDummy = strDummy.Substring( iPos + 1 );
          iPos = -1;
        }
      }
      while ( strDummy.Length > 0 );

      if ( bCalcRect )
      {
        rcResult.Height = lines.Count * _Control.Font.MeasureText( "" ).Height;
        rectText = rcResult;
      }
    }



    protected void BreakText( string strText, ref GR.Math.Rectangle rectResult, List<string> vectText, bool bCalcRect )
    {
      vectText.Clear();

      if ( _Control?.Font == null )
      {
        return;
      }

      // jetzt Text schnippeln
      string        strDummy = strText;

      int   iPos = -1;
      var   rcResult = new GR.Math.Rectangle();

      do
      {
        ++iPos;
        if ( iPos >= strDummy.Length )
        {
          vectText.Add( strDummy );
          if ( bCalcRect )
          {
            int   iPixelLength = _Control.Font.MeasureText( strDummy ).Width;
            if ( iPixelLength > rcResult.Width )
            {
              rcResult.Width = iPixelLength;
            }
          }
          break;
        }
        if ( (int)strDummy[iPos] < 32 )
        {
          if ( strDummy[iPos] == 10 )
          {
            // Linebreak
            vectText.Add( strDummy.Substring( 0, iPos ) );
            strDummy = strDummy.Substring( iPos + 1 );
            iPos = -1;
            continue;
          }

          strDummy.Remove( iPos, 1 );
          --iPos;
          continue;
        }
        if ( ( strDummy[iPos] == '\\' )   // erzwungener Umbruch
        && ( iPos < strDummy.Length )
        && ( strDummy[iPos + 1] == 'n' ) )
        {
          if ( bCalcRect )
          {
            int   iPixelLength = _Control.Font.MeasureText( strDummy.Substring( 0, iPos ) ).Width;
            if ( iPixelLength > rcResult.Width )
            {
              rcResult.Width = iPixelLength;
            }
          }
          vectText.Add( strDummy.Substring( 0, iPos ) );
          strDummy = strDummy.Substring( iPos + 2 );
          iPos = -1;
        }
      }
      while ( strDummy.Length > 0 );

      if ( bCalcRect )
      {
        rcResult.Height = vectText.Count * _Control.Font.MeasureText( "" ).Height;
        rectResult = rcResult;
      }
    }



    public void DrawText( IFont? font, string text, int x, int y, int width, int height, TextAlignment alignment, uint Color, int DX = 0, int DY = 0 )
    {
      if ( font == null )
      {
        if ( _Control?.Font == null )
        {
          return;
        }
        font = _Control.Font;
      }
      bool needsMeasure = false;
      if ( ( ( alignment & TextAlignment.CENTERED_H ) == TextAlignment.CENTERED_H )
      ||   ( ( alignment & TextAlignment.CENTERED_H ) == TextAlignment.RIGHT ) )
      {
        needsMeasure = true;
      }
      if ( ( ( alignment & TextAlignment.CENTERED_V ) == TextAlignment.CENTERED_V )
      ||   ( ( alignment & TextAlignment.CENTERED_V ) == TextAlignment.BOTTOM ) )
      {
        needsMeasure = true;
      }

      var lines = new List<string>();
      var rectText = new Rectangle( 0, 0, width, height );

      if ( ( alignment & TextAlignment.AUTOWRAP ) != 0 )
      {
        WrapText( text, ref rectText, lines, false );
      }
      else
      {
        var rectTemp = new GR.Math.Rectangle();
        BreakText( text, ref rectTemp, lines, false );
      }

      int textHeight = 0;
      if ( needsMeasure )
      {
        var measure = font.MeasureText( text );
        textHeight  = measure.Height;
      }

      x += DX;
      y += DY;
      if ( ( alignment & TextAlignment.CENTERED_V ) == TextAlignment.CENTERED_V )
      {
        y += ( height - textHeight * lines.Count ) / 2;
      }
      if ( ( alignment & TextAlignment.CENTERED_V ) == TextAlignment.BOTTOM )
      {
        y += height - textHeight * lines.Count;
      }
      for ( int i = 0; i < lines.Count; i++ )
      {
        var line = lines[i];

        int xx = x;
        int yy = y + i * textHeight;
        int w = 0;
        int h = 0;
        if ( needsMeasure )
        {
          var measure = font.MeasureText( line );
          w = measure.Width;
          h = measure.Height;
        }

        if ( ( alignment & TextAlignment.CENTERED_H ) == TextAlignment.CENTERED_H )
        {
          xx += ( width - w ) / 2;
        }
        if ( ( alignment & TextAlignment.CENTERED_H ) == TextAlignment.RIGHT )
        {
          xx += width - w;
        }

        xx += _DisplayOffsetX;
        yy += _DisplayOffsetY;

        InternalDrawText( font, xx, yy, line, Color );
      }
    }



    public abstract void InternalDrawText( IFont font, int xx, int yy, string line, uint color );



    public void RenderButton()
    {
      if ( _Control is Button )
      {
        var button = (Button)_Control;
        RenderButton( button.MouseOver, button.Pushed, button.IsDefault, button.ButtonBorder );
      }
    }



    public void RenderButton( bool MouseOver, bool Pushed, bool IsDefault, Button.ButtonStyle Style )
    {
      if ( _Control == null )
      {
        return;
      }
      RenderButton( MouseOver, Pushed, IsDefault, Style, new GR.Math.Rectangle( 0, 0, _Control.Width, _Control.Height ) );
    }



    internal void RenderButton( bool MouseOver, bool Pushed, bool IsDefault, Button.ButtonStyle Style, GR.Math.Rectangle Rect )
    {
      if ( _Control == null )
      {
        return;
      }

      IImage?   imageToDraw = null;
      if ( _Control is Button )
      {
        imageToDraw = _Control.CustomSection( CustomTextureSections.BUTTON );
      }
      else if ( _Control is RadioButton )
      {
        imageToDraw = ( (RadioButton)_Control ).Image;
      }
      else if ( _Control is Checkbox )
      {
        imageToDraw = ( (Checkbox)_Control ).Image;
      }
      if ( ( imageToDraw != null ) 
      &&   ( !_Control.Enabled ) )
      {
        imageToDraw = GetGrayScaleBitmap( imageToDraw );
      }

      switch ( Style )
      {
        case Button.ButtonStyle.RAISED:
          if ( !_Control.Enabled )
          {
            if ( Pushed )
            {
              FillSunkenRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackgroundSelected );
            }
            else
            {
              FillRaisedRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackground );
            }
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawDisabledText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED );
          }
          else if ( Pushed )
          {
            FillSunkenRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackgroundSelected );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect, 0, 1 );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED, _Control.Color( ColorIndex.BTNTEXT ), 0, 1 );
          }
          else if ( MouseOver )
          {
            DrawRaisedRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackground );
            FillRectangle( Rect.Left + 2, Rect.Top + 2, Rect.Width - 4, Rect.Height - 4, ColorControlBackgroundMouseOver );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED, _Control.Color( ColorIndex.BTNTEXT ) );
          }
          else
          {
            FillRaisedRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackground );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED, _Control.Color( ColorIndex.BTNTEXT ) );
          }
          if ( IsDefault )
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, LightenColor( ColorControlText ) );
          }
          break;
        case Button.ButtonStyle.FLAT:
          if ( !_Control.Enabled )
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, DarkenColor( ColorControlBackground ) );
            FillRectangle( Rect.Left + 1, Rect.Top + 1, _Control.Width - 2, _Control.Height - 2, ColorControlBackground );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawDisabledText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED );
          }
          else if ( Pushed )
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, DarkenColor( ColorControlBackgroundSelected ) );
            FillRectangle( Rect.Left + 1, Rect.Top + 1, Rect.Width - 2, Rect.Height - 2, ColorControlBackgroundSelected );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect, 0, 1 );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED, _Control.Color( ColorIndex.BTNTEXT ), 0, 1 );
          }
          else if ( MouseOver )
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, DarkenColor( ColorControlBackgroundMouseOver ) );
            FillRectangle( Rect.Left + 1, Rect.Top + 1, Rect.Width - 2, Rect.Height - 2, ColorControlBackgroundMouseOver );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED, _Control.Color( ColorIndex.BTNTEXT ) );
          }
          else
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, DarkenColor( ColorControlBackground ) );
            FillRectangle( Rect.Left + 1, Rect.Top + 1, Rect.Width - 2, Rect.Height - 2, ColorControlBackground );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED, _Control.Color( ColorIndex.BTNTEXT ) );
          }
          if ( IsDefault )
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, LightenColor( ColorControlText ) );
          }
          break;
      }

      if ( _Control.Focused )
      {
        DrawFocusRect( Rect.Left + 3, Rect.Top + 3, Rect.Width - 6, Rect.Height - 6, ColorControlText );
      }
    }



    public void RenderCheckBox( string Text, ContentAlignment Alignment, bool MouseOver, bool Pushed, bool Checked )
    {
      if ( _Control == null )
      {
        return;
      }

      var checkBox = (Checkbox)_Control;

      if ( checkBox.Appearance == Appearance.Normal )
      {
        var checkRect = checkBox.GetCheckRect();
        DrawCheckBox( checkRect, MouseOver, Checked );

        var textRect = checkBox.GetTextRect();
        SetClip( textRect );
        DrawText( Text, textRect.Left, textRect.Top, textRect.Width, textRect.Height, TextAlignment.CENTERED_H, checkBox.Color( ColorIndex.WINDOWTEXT ) );
      }
      else
      {
        RenderButton( MouseOver, Checked, false, Button.ButtonStyle.RAISED );
      }
    }



    public void SetClip( Rectangle clipRect )
    {
      SetClip( clipRect.Left, clipRect.Top, clipRect.Width, clipRect.Height );
    }



    public void SetClip( int x, int y, int width, int height )
    {
      x += _DisplayOffsetX;
      y += _DisplayOffsetY;

      if ( ( x + width <= _internalClipRect.Left )
      ||   ( x >= _internalClipRect.Right )
      ||   ( y + height <= _internalClipRect.Top )
      ||   ( y >= _internalClipRect.Bottom ) )
      {
        _nothingIsVisible = true;
        width = 0;
        height = 0;
        return;
      }
      if ( x < _internalClipRect.Left )
      {
        width -= _internalClipRect.Left - x;
        x = _internalClipRect.Left;
      }
      if ( x + width >= _internalClipRect.Right )
      {
        width = _internalClipRect.Right - x;
      }
      if ( y < _internalClipRect.Top )
      {
        width -= _internalClipRect.Top - y;
        y = _internalClipRect.Top;
      }
      if ( y + height >= _internalClipRect.Bottom )
      {
        height = _internalClipRect.Bottom - y;
      }
      if ( ( width <= 0 )
      ||   ( height <= 0 ) )
      {
        _nothingIsVisible = true;
      }
      else
      {
        _nothingIsVisible = false;
        PerformSetClip( x, y, width, height );
      }
    }



    public void RestoreClipping()
    {
      PerformSetClip( _internalClipRect.Left - _DisplayOffsetX, _internalClipRect.Top - _DisplayOffsetY,
                      _internalClipRect.Width, _internalClipRect.Height );
    }



    public abstract void PerformSetClip( int x, int y, int width, int height );

    public abstract Rectangle GetClipRect();

    public abstract IImage? GetGrayScaleBitmap( IImage Image );



    public void RenderRadioButton( string Text, ContentAlignment Alignment, bool MouseOver, bool Pushed, bool Checked )
    {
      if ( _Control == null )
      {
        return;
      }

      var checkBox = (RadioButton)_Control;

      var checkRect = checkBox.GetRadioRect();
      DrawRadioButton( checkRect, MouseOver, Checked );

      var textRect = checkBox.GetTextRect();
      SetClip( textRect );
      DrawText( Text, textRect.Left, textRect.Top, textRect.Width, textRect.Height, checkBox.TextAlignment, _Control.Color( ColorIndex.WINDOWTEXT ) );
    }



    private void DrawRadioButton( GR.Math.Rectangle CheckRect, bool MouseOver, bool Checked )
    {
      if ( _Control == null )
      {
        return;
      }

      uint    color = ( MouseOver ? ColorControlBackgroundMouseOver : _Control.Color( ColorIndex.THIN_BORDER ) );
      DrawCircle( CheckRect.Left, CheckRect.Top, CheckRect.Width, CheckRect.Height, color );
      if ( Checked )
      {
        FillCircle( CheckRect.Left + 2, CheckRect.Top + 2, CheckRect.Width - 5, CheckRect.Height - 5, color );
      }
    }



    public void RenderScrollbarSlider( int X, int Y, int Width, int Height, bool MouseOver, bool Pushed )
    {
      if ( Pushed )
      {
        FillSunkenRectangle( X, Y, Width, Height, ColorControlBackgroundSelected );
      }
      else if ( MouseOver )
      {
        FillRaisedRectangle( X, Y, Width, Height, ColorControlBackgroundMouseOver );
      }
      else
      {
        FillRaisedRectangle( X, Y, Width, Height, ColorControlBackground );
      }
    }



    public abstract void DrawImage( IImage Image, int X, int Y, uint color = 0xffffffff );
    public abstract void DrawImage( IImage Image, int X, int Y, int Width, int Height, uint color = 0xffffffff );
    public abstract void DrawImage( IImage Image, GR.Math.Rectangle ImageRect, uint color = 0xffffffff );
    public abstract void DrawImageCentered( IImage Image, GR.Math.Rectangle ImageRect, int DX = 0, int DY = 0 );

    public abstract void DrawImageSection( IImage image, int x, int y, int xOffset, int yOffset, int width, int height, uint color = 0xffffffff ); 



    public void RenderTreeViewExpansionToggle( bool IsExpanded, GR.Math.Rectangle Rect )
    {
      if ( _Control == null )
      {
        return;
      }

      int     rectSize = Rect.Height;

      DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, _Control.Color( ColorIndex.THIN_BORDER ) );
      DrawLine( Rect.Left + 2, Rect.Top + rectSize / 2, Rect.Right - 3, Rect.Top + rectSize / 2, _Control.Color( ColorIndex.THIN_BORDER ) );

      if ( !IsExpanded )
      {
        DrawLine( Rect.Left + Rect.Width / 2, Rect.Top + 2, Rect.Left + Rect.Width / 2, Rect.Bottom - 3, _Control.Color( ColorIndex.THIN_BORDER ) );
      }
    }



    internal void RenderBorder()
    {
      if ( _Control == null )
      {
        return;
      }
      switch ( _Control.BorderStyle )
      {
        case BorderStyle.RAISED:
          DrawRaisedRectangle( 0, 0, _Control.Width, _Control.Height, ColorControlBackground );
          break;
        case BorderStyle.SUNKEN:
          DrawSunkenRectangle( 0, 0, _Control.Width, _Control.Height, ColorControlBackground );
          break;
        case BorderStyle.FLAT:
          DrawRectangle( 0, 0, _Control.Width, _Control.Height, _Control.Color( ColorIndex.THIN_BORDER ) );
          break;
      }
    }



    /*
    internal void RenderTabControl()
    {
      var tabControl = (TabControl)_Control;

      int   X = 0;
      int   Y = tabControl._TabHeight;
      int   Width = tabControl.ClientSize.Width;
      int   Height = tabControl.ClientSize.Height - tabControl._TabHeight;

      // bottom, left, right border
      uint BaseColor = ColorControlActiveBackground;
      var   regularPen    = ColoredPen( BaseColor );
      var   highlightPen  = ColoredPen( LightenColor( BaseColor ) );
      var   darkPen       = ColoredPen( DarkenColor( BaseColor ) );
      var   darkShadowPen = ColoredPen( DarkenColor( DarkenColor( BaseColor ) ) );

      _G.DrawLine( regularPen, X, Y, X, Y + Height - 2 );
      _G.DrawLine( regularPen, X, Y + Height - 1, X + 1, Y + Height - 2 );

      _G.DrawLine( highlightPen, X + 1, Y + 1, X + 1, Y + Height - 3 );
      _G.DrawLine( darkPen, X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2 );
      _G.DrawLine( darkPen, X + 2, Y + Height - 2, X + Width - 3, Y + Height - 2 );
      _G.DrawLine( darkShadowPen, X + Width - 1, Y + 1, X + Width - 1, Y + Height - 1 );
      _G.DrawLine( darkShadowPen, X + 1, Y + Height - 1, X + Width - 2, Y + Height - 1 );

      int     rightestX = 0;
      for ( int i = 0; i < tabControl.TabPages.Count; ++i )
      {
        var rect = tabControl.GetTabRect( i );
        rightestX = rect.Right;

        RenderTabControlTab( rect, tabControl.TabPages[i].Text, tabControl.MouseOverItem == i, tabControl.SelectedIndex == i );
      }

      // top border of tab control body to the right of tabs
      if ( rightestX < tabControl.ClientSize.Width )
      {
        _G.DrawLine( highlightPen, rightestX + 1, Y - 1, tabControl.ClientSize.Width, Y - 1 );
      }
    }
    */



    /*
    internal void RenderTabControl()
    {
      var tabControl = (TabControl)_Control;

      int   X = 0;
      int   Y = tabControl._TabHeight;
      int   Width = tabControl.ClientSize.Width;
      int   Height = tabControl.ClientSize.Height - tabControl._TabHeight;

      // bottom, left, right border
      uint BaseColor = ColorControlActiveBackground;
      var   regularPen    = ColoredPen( BaseColor );
      var   highlightPen  = ColoredPen( LightenColor( BaseColor ) );
      var   darkPen       = ColoredPen( DarkenColor( BaseColor ) );
      var   darkShadowPen = ColoredPen( DarkenColor( DarkenColor( BaseColor ) ) );

      X += _DisplayOffsetX;
      Y += _DisplayOffsetY;

      _G.DrawLine( regularPen, X, Y, X, Y + Height - 2 );
      _G.DrawLine( regularPen, X, Y + Height - 1, X + 1, Y + Height - 2 );

      _G.DrawLine( highlightPen, X + 1, Y + 1, X + 1, Y + Height - 3 );
      _G.DrawLine( darkPen, X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2 );
      _G.DrawLine( darkPen, X + 2, Y + Height - 2, X + Width - 3, Y + Height - 2 );
      _G.DrawLine( darkShadowPen, X + Width - 1, Y + 1, X + Width - 1, Y + Height - 1 );
      _G.DrawLine( darkShadowPen, X + 1, Y + Height - 1, X + Width - 2, Y + Height - 1 );

      int     rightestX = 0;
      for ( int i = 0; i < tabControl.TabPages.Count; ++i )
      {
        var rect = tabControl.GetTabRect( i );
        rightestX = rect.Right;

        RenderTabControlTab( rect, tabControl.TabPages[i].Text, tabControl.MouseOverItem == i, tabControl.SelectedIndex == i );
      }

      // top border of tab control body to the right of tabs
      if ( rightestX < tabControl.ClientSize.Width )
      {
        _G.DrawLine( highlightPen, rightestX + 1, Y - 1, tabControl.ClientSize.Width, Y - 1 );
      }
    }
    */
    
    
    
    private void RenderTabControlTab( GR.Math.Rectangle Rect, string Text, bool MouseOver, bool Selected )
    {
      if ( Selected )
      {
        int   X = Rect.Left;
        int   Y = Rect.Top;
        int   Width = Rect.Width;
        int   Height = Rect.Height;

        uint baseColor      = ColorControlActiveBackground;
        var   regularPen    = baseColor;
        var   highlightPen  = LightenColor( baseColor );
        var   darkPen       = DarkenColor( baseColor );
        var   darkShadowPen = DarkenColor( DarkenColor( baseColor ) );

        FillRectangle( X, Y, Width, Height, baseColor );

        DrawLine( X, Y, X + Width - 2, Y, regularPen );
        DrawLine( X, Y, X, Y + Height - 2, regularPen );
        DrawLine( X, Y + Height - 1, X + 1, Y + Height - 2, regularPen );
        DrawLine( X + Width - 2, Y + 1, X + Width - 1, Y, regularPen );

        DrawLine( X + 1, Y + 1, X + Width - 3, Y + 1, highlightPen );
        DrawLine( X + 1, Y + 1, X + 1, Y + Height - 3, highlightPen );
        DrawLine( X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2, darkPen );
        DrawLine( X + Width - 1, Y + 1, X + Width - 1, Y + Height - 1, darkShadowPen );

        DrawText( Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED_H );
      }
      else
      {
        int   X = Rect.Left;
        int   Y = Rect.Top;
        int   Width = Rect.Width;
        int   Height = Rect.Height;

        uint baseColor      = ColorControlActiveBackground;
        var   regularPen    = baseColor;
        var   highlightPen  = LightenColor( baseColor );
        var   darkPen       = DarkenColor( baseColor );
        var   darkShadowPen = DarkenColor( DarkenColor( baseColor ) );

        if ( MouseOver )
        {
          FillRectangle( X, Y, Width, Height, ColorControlBackgroundMouseOver );
        }
        else
        {
          FillRectangle( X, Y, Width, Height, DarkenColor( baseColor ) );
        }

        DrawLine( X, Y, X + Width - 2, Y, regularPen );
        DrawLine( X, Y, X, Y + Height - 2, regularPen );
        DrawLine( X, Y + Height - 1, X + 1, Y + Height - 2, regularPen );
        DrawLine( X + Width - 2, Y + 1, X + Width - 1, Y, regularPen );

        DrawLine( X + 1, Y + 1, X + Width - 3, Y + 1, highlightPen );
        DrawLine( X + 1, Y + 1, X + 1, Y + Height - 3, highlightPen );
        DrawLine( X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2, darkPen );
        DrawLine( X + Width - 1, Y + 1, X + Width - 1, Y + Height - 1, darkShadowPen );

        DrawText( Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED_H, 0, 2 );
      }
    }



    /*
    internal void RenderCheckBox( string Text, ContentAlignment Alignment, bool MouseOver, bool Pushed, bool Checked )
    {
      var checkBox = (CheckBox)_Control;

      var checkRect = checkBox.GetCheckRect();
      DrawCheckBox( checkRect, MouseOver, Checked );

      var textRect = checkBox.GetTextRect();
      _G.SetClip( textRect );
      DrawText( Text, textRect.Left, textRect.Top, textRect.Width, textRect.Height, TextAlignment.CENTERED, ColorControlText );
    }
    */



    private void DrawCheckBox( GR.Math.Rectangle CheckRect, bool MouseOver, bool Checked )
    {
      if ( _Control == null )
      {
        return;
      }

      uint    color = _Control.Color( ColorIndex.THIN_BORDER );
      uint    bgColor = ( MouseOver ? ColorControlBackgroundMouseOver: ColorControlActiveBackground );
      DrawRectangle( CheckRect.Left, CheckRect.Top, CheckRect.Width, CheckRect.Height, color );
      FillRectangle( CheckRect.Left + 1, CheckRect.Top + 1, CheckRect.Width - 2, CheckRect.Height - 2, bgColor );
      if ( Checked )
      {
        DrawLine( CheckRect.Left, CheckRect.Top, CheckRect.Right - 1, CheckRect.Bottom - 1, color );
        DrawLine( CheckRect.Left, CheckRect.Bottom - 1, CheckRect.Right - 1, CheckRect.Top, color );
      }
    }



    public abstract void DrawCircle( int X, int Y, int Width, int Height, uint BaseColor );
    public abstract void FillCircle( int X, int Y, int Width, int Height, uint BaseColor );



    public abstract IImage? GetStateBitmap( IImage? Bitmap, bool Enabled );



    public void DrawTreeViewNodeImage( TreeView.TreeNode Node )
    {
      if ( _Control == null )
      {
        return;
      }

      var treeView = (TreeView)_Control;
      if ( ( treeView.ImageList == null )
      ||   ( treeView.ImageList.Images.Count == 0 ) )
      {
        return;
      }

      var imageRect = treeView.GetImageRect( Node );
      int imageIndex = Node.ImageIndex;
      if ( ( imageIndex < 0 )
      ||   ( imageIndex >= treeView.ImageList.Images.Count ) )
      {
        imageIndex = 0;
      }

      DrawImageCentered( treeView.ImageList.Images[imageIndex], imageRect );
    }



    public void DrawTreeViewNode( TreeView.TreeNode Node )
    {
      if ( _Control == null )
      {
        return;
      }

      var treeView = (TreeView)_Control;

      var rect = Node.Bounds;

      // expand toggle
      if ( Node.Nodes.Count > 0 )
      {
        var toggleRect = treeView.GetToggleRect( Node );

        RenderTreeViewExpansionToggle( Node.IsExpanded, toggleRect );
      }
      if ( ( treeView.ImageList != null )
      &&   ( treeView.ImageList.Images.Count > 0 ) )
      {
        treeView.RenderNodeImage( this, Node );
      }

      RenderTreeViewNodeText( Node, rect );
    }



    public void RenderTreeView()
    {
      if ( _Control == null )
      {
        return;
      }

      var treeView = (TreeView)_Control;

      FillRectangle( 0, 0, _Control.ClientSize.Width, _Control.ClientSize.Height, ColorControlActiveBackground );

      SetClip( new Rectangle( 0, 0, _Control.ActualWorkWidth, _Control.ActualWorkHeight ) );

      var node = treeView.FirstVisibleNode;

      for ( int i = 0; i <= treeView.VisibleItemCount; ++i )
      {
        if ( node == null )
        {
          break;
        }

        treeView.RenderNode( this, node );

        node = TreeView.GetNextVisibleNode( node );
      }
    }



    public void RenderTreeViewNodeText( TreeView.TreeNode Node, GR.Math.Rectangle Rect )
    {
      if ( _Control == null )
      {
        return;
      }
      var treeView = (TreeView)_Control;

      var fontToUse = treeView.Font;
      if ( Node.NodeFont != null )
      {
        fontToUse = Node.NodeFont;
      }

      if ( Node == treeView.SelectedNode )
      {
        FillRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackgroundSelected );

        DrawText( fontToUse, Node.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.LEFT | TextAlignment.CENTERED_V, ColorControlTextSelected );
        DrawFocusRect( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlText );
      }
      else if ( Node == treeView.MouseOverNode )
      {
        FillRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackgroundMouseOver );
        DrawText( fontToUse, Node.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.LEFT | TextAlignment.CENTERED_V, ColorControlTextMouseOver );
      }
      else
      {
        DrawText( fontToUse, Node.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.LEFT | TextAlignment.CENTERED_V, ColorControlText );
      }

      /*
      // If the node has focus, draw the focus rectangle large, making
      // it large enough to include the text of the node tag, if present.
      if ( e.State & TreeNodeStates.Focused ) != 0 )
      {
        using ( Pen focusPen = new Pen( GR.Color.Helper.FromARGB( Core.Settings.FGColor( ColorableElement.CONTROL_TEXT ) ) ) )
        {
          focusPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
          bounds.Size = new Size( bgBounds.Width - 1, bgBounds.Height - 1 );
          bounds.Offset( -3, 0 );
          e.Graphics.DrawRectangle( focusPen, bounds );
        }
      }*/
    }



    public void RenderListBox()
    {
      if ( _Control == null )
      {
        return;
      }

      var listBox = (ListBox)_Control;

      FillRectangle( 0, 0, _Control.ClientSize.Width, _Control.ClientSize.Height, ColorControlActiveBackground );

      SetClip( new Rectangle( 0, 0, _Control.ActualWorkWidth, _Control.ActualWorkHeight ) );

      int   firstItem = listBox.FirstVisibleItemIndex;

      for ( int i = 0; i <= listBox.VisibleItemCount; ++i )
      {
        int   realIndex = firstItem + i;
        if ( realIndex >= listBox.Items.Count )
        {
          break;
        }
        var item = listBox.Items[realIndex];
        var rect = listBox.GetItemRect( realIndex );

        if ( realIndex == listBox.SelectedIndex )
        {
          FillRectangle( rect.Left, rect.Top, rect.Width, rect.Height, ColorControlBackgroundSelected );

          DrawText( item.Text, rect.Left, rect.Top, rect.Width, rect.Height, TextAlignment.LEFT, ColorControlTextSelected );
          DrawFocusRect( rect.Left, rect.Top, rect.Width, rect.Height, ColorControlText );
        }
        else if ( realIndex == listBox.MouseOverItem )
        {
          FillRectangle( rect.Left, rect.Top, rect.Width, rect.Height, ColorControlBackgroundMouseOver );
          DrawText( item.Text, rect.Left, rect.Top, rect.Width, rect.Height, TextAlignment.LEFT, ColorControlTextMouseOver );
        }
        else
        {
          DrawText( item.Text, rect.Left, rect.Top, rect.Width, rect.Height, TextAlignment.LEFT );
        }

      }
    }



    /*
    internal void RenderGroupBox( string Text )
    {
      var groupBox = (GroupBox)_Control;

      var clientRect = groupBox.ClientRectangle;
      clientRect.Inflate( -8, -8 );

      DrawRectangle( clientRect.Left, clientRect.Top, clientRect.Width, clientRect.Height, ColorControlBackground );

      if ( !groupBox.HasCheckBox )
      {
        var textRect = groupBox.GetTextRect();
        FillRectangle( textRect.Left, textRect.Top, textRect.Width, textRect.Height, ColorControlInActiveBackground );
        DrawText( Text, textRect.Left, textRect.Top, textRect.Width, textRect.Height, TextAlignment.CENTERED_H, ColorControlText );
      }
    }
    */



    public void RenderFullControl( Control control )
    {
      if ( !control.Visible )
      {
        return;
      }
      _Control = control;

      _DisplayOffsetX = control.Location.X;
      _DisplayOffsetY = control.Location.Y;
      _internalClipRect.Set( _DisplayOffsetX, _DisplayOffsetY, control.Width, control.Height );
      SetClip( 0, 0, control.Width, control.Height );
      control.PaintNonClient( this );

      var client = control.ClientRectangle;
      _DisplayOffsetX = client.X + control.Location.X;
      _DisplayOffsetY = client.Y + control.Location.Y;
      _internalClipRect.Set( _DisplayOffsetX, _DisplayOffsetY, client.Width, client.Height );
      SetClip( new Rectangle( 0, 0, client.Width, client.Height ) );
      control.Paint( this );
      foreach ( var child in control.Controls )
      {
        if ( !child.Visible )
        {
          continue;
        }
        _Control = child;
        RenderFullControl( child );
      }
      _Control = control;
    }



    public void RenderSlider()
    {
      if ( _Control == null )
      {
        return;
      }

      var slider = (Slider)_Control;

      var sliderRect = slider.GetSliderRect();

      RenderSliderHandle( sliderRect.Left, sliderRect.Top, sliderRect.Width, sliderRect.Height, slider.MouseOverSlider, slider.SliderPushed );
    }



    public void RenderSliderHandle( int x, int y, int width, int height, bool mouseOverSlider, bool sliderPushed )
    {
      if ( sliderPushed )
      {
        DrawSunkenRectangle( x, y, width, height, ColorControlBackground );
        FillRectangle( x + 2, y + 2, width - 4, height - 4, ColorControlBackgroundSelected );
      }
      else if ( mouseOverSlider )
      {
        DrawRaisedRectangle( x, y, width, height, ColorControlBackground );
        FillRectangle( x + 2, y + 2, width - 4, height - 4, ColorControlBackgroundMouseOver );
      }
      else
      {
        DrawRaisedRectangle( x, y, width, height, ColorControlBackground );
        FillRectangle( x + 2, y + 2, width - 4, height - 4, ColorControlBackground );
      }
    }



  }
}
