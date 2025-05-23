using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Media;
using Xtreme;

namespace AssetStudio.GUI
{
  public class Component
  {
    public class ColorHolder
    {
      public System.UInt32    ColorValue = 0;
      public bool             UseDefault = true;
      public GUIConstants.ColorIndex    ColorIndex = GUIConstants.ColorIndex.LAST_ENTRY;

      public static ColorHolder Default = new ColorHolder();

      public override string ToString()
      {
        if ( UseDefault )
        {
          return Constants.ASSET_DEFAULT;
        }
        return "#" + ColorValue.ToString( "X6" );
      }
    };

    public List<GUI.Component>      Childs = new List<GUI.Component>();

    public System.UInt32            ID = 0;
    public System.Int32             HotTipID = -1;
    public string                   HotTipText = "";
    public string                   Name = "";
    public string                   CustomClass = "";
    public int                      X = 0;
    public int                      Y = 0;
    private string                  _caption = "";  
    private int                     _Width = 0;
    private int                     _Height = 0;
    public bool                     Visible = true;
    public bool                     Enabled = true;
    public long                     UserData = 0;
    public string                   UserText = "";
    private Xtreme.XMFont           _Font = null;
    public string                   FontName = "";
    public string                   DefaultEventScript = "";
    public GUIConstants.AlignmentFlagType   TextAlignment = GUIConstants.AlignmentFlagType.DEFAULT;
    public GUIConstants.ComponentStyle  Style = 0;
    private GUIConstants.VisualFlagType _VisualFlags = GUIConstants.VisualFlagType.RAISED_BORDER;
    private GUI.GUIConstants.ComponentFlagType _Flags = 0;

    public System.Drawing.Rectangle     ClientRect = new System.Drawing.Rectangle();

    private Component                   _Parent = null;

    public string[]                     TextureSectionNames = new string[(int)GUIConstants.SectionType.EDGE_LAST_ENTRY];
    public Xtreme.XMTextureSection[]    TextureSection = new Xtreme.XMTextureSection[(int)GUIConstants.SectionType.EDGE_LAST_ENTRY];
    private ColorHolder[]               m_Color = new ColorHolder[(int)GUIConstants.ColorIndex.LAST_ENTRY];
    public GUI.GUIManager               Manager = null;

    public GR.Collections.Map<GUIConstants.CustomTextureSections, string> CustomTextureSectionName = new GR.Collections.Map<GUIConstants.CustomTextureSections, string>();
    public GR.Collections.Map<GUIConstants.CustomTextureSections, Xtreme.XMTextureSection> CustomTextureSection = new GR.Collections.Map<GUIConstants.CustomTextureSections, Xtreme.XMTextureSection>();

    protected XMRenderer                _currentComponentRenderer = null;
    protected System.Drawing.Point      _currentComponentRenderOffset = new Point();



    public Component Parent
    {
      get
      {
        return _Parent;
      }
      set
      {
        if ( _Parent != null )
        {
          _Parent.Childs.Remove( this );
          _Parent = null;
        }
        _Parent = value;
        if ( _Parent != null )
        {
          _Parent.Childs.Add( this );
        }
      }
    }



    public GUI.GUIConstants.VisualFlagType VisualFlags
    {
      get
      {
        return _VisualFlags;
      }
      set
      {
        _VisualFlags = value;
        RecalcClientRect();
      }
    }



    public GUI.GUIConstants.ComponentFlagType Flags
    {
      get
      {
        return _Flags;
      }
      set
      {
        _Flags = value;
      }
    }



    public int Width
    {
      get
      {
        return _Width;
      }
      set
      {
        _Width = value;
        RecalcClientRect();
      }
    }



    public int Height
    {
      get
      {
        return _Height;
      }
      set
      {
        _Height = value;
        RecalcClientRect();
      }
    }



    public string Caption
    {
      get
      {
        return _caption;
      }
      set
      {
        _caption = value;
      }
    }



    public System.Drawing.Point ScreenLocation
    {
      get
      {

        int x = X;
        int y = Y;
        if ( Parent != null )
        {
          Parent.ClientToScreen( ref x, ref y );
        }
        return new System.Drawing.Point( x, y );
      }
    }



    public System.Drawing.Point Location
    {
      get
      {
        System.Drawing.Point    curLocation = new System.Drawing.Point();

        Component               curComponent = this;

        while ( curComponent != null )
        {
          curLocation.X += curComponent.X;
          curLocation.Y += curComponent.Y;

          curComponent = curComponent.Parent;
          if ( curComponent != null )
          {
            curLocation.X += curComponent.ClientRect.Left;
            curLocation.Y += curComponent.ClientRect.Top;
          }
        }
        return curLocation;
      }
    }



    public System.Drawing.Rectangle Bounds
    {
      get
      {
        return new Rectangle( 0, 0, Width, Height );
      }
    }



    public Xtreme.XMFont Font
    {
      get
      {
        if ( _Font == null )
        {
          if ( Manager.DefaultFont != null )
          {
            return Manager.DefaultFont;
          }
          return Manager.NoFontDefinedFallbackFont;
        }
        return _Font;
      }
      set
      {
        _Font = value;
      }
    }


    public Component()
    {
      for ( int i = 0; i < m_Color.Length; ++i )
      {
        m_Color[i] = new ColorHolder();
        m_Color[i].ColorIndex = (GUIConstants.ColorIndex)i;
      }
      RecalcClientRect();
    }



    public virtual void AddChild( Component Child )
    {
      if ( Child == null )
      {
        return;
      }
      if ( Child.Parent != null )
      {
        Child.Parent.Childs.Remove( Child );
        Child._Parent = null;
      }
      Child._Parent = this;
      Childs.Add( Child );
    }



    public virtual void RemoveChild( Component Child )
    {
      if ( Child == null )
      {
        return;
      }
      if ( Child.Parent == this )
      {
        Childs.Remove( Child );
        Child._Parent = null;
      }
    }



    private void DrawTiled( System.Drawing.Rectangle Rect, Xtreme.XMTextureSection Section, uint Color )
    {
      int     xRest = Rect.Width % Section.m_Width;
      int     yRest = Rect.Height % Section.m_Height;

      for ( int i = 0; i < Rect.Width / Section.m_Width; ++i )
      {
        for ( int j = 0; j < Rect.Height / Section.m_Height; ++j )
        {
          _currentComponentRenderer.RenderTextureSection2d( _currentComponentRenderOffset.X + Rect.Left + i * Section.m_Width,
                                           _currentComponentRenderOffset.Y + Rect.Top + j * Section.m_Height,
                                           Section,
                                           Color );
          if ( xRest != 0 )
          {
            Xtreme.XMTextureSection xSection = new Xtreme.XMTextureSection( Section.m_pTexture, Section.m_XOffset, Section.m_YOffset, xRest, Section.m_Height, Section.m_Flags );
            _currentComponentRenderer.RenderTextureSection2d( _currentComponentRenderOffset.X + Rect.Left + ( Rect.Width / Section.m_Width ) * Section.m_Width,
                                             _currentComponentRenderOffset.Y + Rect.Top + i * Section.m_Height,
                                             xSection,
                                             Color );
          }
        }
        if ( yRest != 0 )
        {
          Xtreme.XMTextureSection ySection = new Xtreme.XMTextureSection( Section.m_pTexture, Section.m_XOffset, Section.m_YOffset, Section.m_Width, yRest, Section.m_Flags );
          _currentComponentRenderer.RenderTextureSection2d( _currentComponentRenderOffset.X + Rect.Left + i * Section.m_Width,
                                           _currentComponentRenderOffset.Y + Rect.Top + ( Rect.Height / Section.m_Height ) * Section.m_Height,
                                           ySection,
                                           Color );
        }
      }
      if ( ( xRest != 0 )
      &&   ( yRest != 0 ) )
      {
        Xtreme.XMTextureSection restSection = new Xtreme.XMTextureSection( Section.m_pTexture, Section.m_XOffset, Section.m_YOffset, xRest, yRest, Section.m_Flags );
        _currentComponentRenderer.RenderTextureSection2d( _currentComponentRenderOffset.X + Rect.Left + ( Rect.Width / Section.m_Width ) * Section.m_Width,
                                         _currentComponentRenderOffset.Y + Rect.Top + ( Rect.Height / Section.m_Height ) * Section.m_Height,
                                         restSection,
                                         Color );
      }
    }



    public virtual void DrawNonClient()
    {
      System.Drawing.Rectangle   rectComp = GetComponentRect();

      DrawBackground( rectComp );
      DrawEdge( VisualFlags, rectComp );
    }



    protected void DrawBackground( Rectangle area, GUIConstants.ColorIndex colorIndex = GUIConstants.ColorIndex.BTNFACE )
    {
      _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );

      if ( ( VisualFlags & GUI.GUIConstants.VisualFlagType.TRANSPARENT_BKGND ) == 0 )
      {
        if ( Section( GUIConstants.SectionType.BACKGROUND ) != null )
        {
          if ( ( VisualFlags & GUI.GUIConstants.VisualFlagType.REPEAT_BKGND ) != 0 )
          {
            DrawTiled( area, Section( GUIConstants.SectionType.BACKGROUND ), Color( colorIndex ) );
          }
          else
          {
            _currentComponentRenderer.RenderTextureSection2d( _currentComponentRenderOffset.X + area.Left,
                                                              _currentComponentRenderOffset.Y + area.Top,
                                                              Section( GUIConstants.SectionType.BACKGROUND ),
                                                              Color( colorIndex ),
                                                              area.Width,
                                                              area.Height );
          }
        }
        else
        {
          System.UInt32 color = Color( colorIndex );

          if ( ( color & 0xff000000 ) != 0xff000000 )
          {
            _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND );
            _currentComponentRenderer.SetTexture( 0, null );
          }
          else
          {
            _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
          }

          _currentComponentRenderer.RenderQuad2d( _currentComponentRenderOffset.X + area.Left,
                                                  _currentComponentRenderOffset.Y + area.Top,
                                                  area.Width, area.Height,
                                                  0.0f, 0.0f, 0.0f, 0.0f,
                                                  0.0f, 0.0f, 0.0f, 0.0f,
                                                  color );
        }
      }
    }



    public virtual void Draw()
    {
    }



    public virtual void Display( Xtreme.XMRenderer Renderer, System.Drawing.Point Offset )
    {
      System.Drawing.Point    offset = new System.Drawing.Point( Offset.X + X, Offset.Y + Y );

      Xtreme.XMViewport   viewNC = new Xtreme.XMViewport();
      viewNC.X      = Offset.X + X;
      viewNC.Y      = Offset.Y + Y;
      viewNC.Width  = Width;
      viewNC.Height = Height;

      if ( viewNC.X < 0 )
      {
        viewNC.Width += viewNC.X;
        viewNC.X = 0;
      }
      if ( viewNC.Y < 0 )
      {
        viewNC.Height += viewNC.Y;
        viewNC.Y = 0;
      }
      if ( viewNC.X + viewNC.Width >= Renderer.Width )
      {
        viewNC.Width = Renderer.Width - viewNC.X;
      }
      if ( viewNC.Y + viewNC.Height >= Renderer.Height )
      {
        viewNC.Height = Renderer.Height - viewNC.Y;
      }

      if ( ( viewNC.Width > 0 )
      &&   ( viewNC.Height > 0 ) )
      {
        Renderer.SetViewport( viewNC );

        _currentComponentRenderer     = Renderer;
        _currentComponentRenderOffset = offset;
        DrawNonClient();
        _currentComponentRenderOffset = System.Drawing.Point.Empty;

        viewNC.X = Offset.X + X;
        viewNC.Y = Offset.Y + Y;
        viewNC.Width = Width;
        viewNC.Height = Height;

        viewNC.X += ClientRect.Left;
        viewNC.Y += ClientRect.Top;
        viewNC.Width = ClientRect.Width;
        viewNC.Height = ClientRect.Height;

        if ( viewNC.X < 0 )
        {
          viewNC.Width += viewNC.X;
          viewNC.X = 0;
        }
        if ( viewNC.Y < 0 )
        {
          viewNC.Height += viewNC.Y;
          viewNC.Y = 0;
        }
        if ( viewNC.X + viewNC.Width >= Renderer.Width )
        {
          viewNC.Width = Renderer.Width - viewNC.X;
        }
        if ( viewNC.Y + viewNC.Height >= Renderer.Height )
        {
          viewNC.Height = Renderer.Height - viewNC.Y;
        }

        if ( ( viewNC.Width > 0 )
        &&   ( viewNC.Height > 0 ) )
        {
          Renderer.SetViewport( viewNC );
          _currentComponentRenderOffset = offset;
          Draw();
          _currentComponentRenderOffset = System.Drawing.Point.Empty;

          offset.Offset( ClientRect.Location );
          foreach ( GUI.Component component in Childs )
          {
            if ( component.Visible )
            {
              component.Display( Renderer, offset );
            }
          }
        }
      }
    }



    public string SectionName( GUI.GUIConstants.SectionType Type )
    {
      if ( TextureSectionNames[(int)Type] != null )
      {
        return TextureSectionNames[(int)Type];
      }
      if ( Manager == null )
      {
        return null;
      }
      return Manager.TextureSectionNames[(int)Type];
    }



    public void SetColor( GUI.GUIConstants.ColorIndex ColorIndex, uint Color )
    {
      m_Color[(int)ColorIndex].ColorValue = Color;
      m_Color[(int)ColorIndex].UseDefault = false;
    }



    public ColorHolder GetColorHolder( GUI.GUIConstants.ColorIndex ColorIndex )
    {
      return m_Color[(int)ColorIndex];
    }



    public uint Color( GUI.GUIConstants.ColorIndex ColorIndex )
    {
      if ( !m_Color[(int)ColorIndex].UseDefault )
      {
        return m_Color[(int)ColorIndex].ColorValue;
      }
      if ( Manager == null )
      {
        return 0;
      }
      return Manager.Color[(int)ColorIndex];
    }



    public Xtreme.XMTextureSection Section( GUI.GUIConstants.SectionType Type )
    {
      if ( TextureSection[(int)Type] != null )
      {
        return TextureSection[(int)Type];
      }
      if ( TextureSectionNames[(int)Type] == Constants.ASSET_NONE )
      {
        // explicit none
        return null;
      }

      if ( Manager == null )
      {
        return null;
      }
      return Manager.TextureSection[(int)Type];
    }



    public Xtreme.XMTextureSection CustomSection( GUI.GUIConstants.CustomTextureSections Section )
    {
      if ( CustomTextureSection.ContainsKey( Section ) )
      {
        return CustomTextureSection[Section];
      }
      if ( Manager == null )
      {
        return null;
      }
      if ( Manager.CustomTextureSections.ContainsKey( Section ) )
      {
        return Manager.CustomTextureSections[Section];
      }
      return null;
    }



    public Xtreme.XMTextureSection DirectCustomSection( GUI.GUIConstants.CustomTextureSections Section )
    {
      if ( CustomTextureSection.ContainsKey( Section ) )
      {
        return CustomTextureSection[Section];
      }
      return null;
    }



    public void DisplayText( string Text,
                             GUI.GUIConstants.AlignmentFlagType textAlignment,
                             uint dwColor,
                             System.Drawing.Rectangle rectText,
                             int offsetX = 0, int offsetY = 0 )
    {

      if ( Font == null )
      {
        return;
      }

      _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );

      if ( ( textAlignment & GUIConstants.AlignmentFlagType.MULTILINE ) != 0 )
      {
        System.Collections.Generic.LinkedList<string>       vectText = new LinkedList<string>();

        if ( ( textAlignment & GUIConstants.AlignmentFlagType.AUTOWRAP ) != 0 )
        {
          WrapText( Text, ref rectText, ref vectText, false );
        }
        else
        {
          System.Drawing.Rectangle rectTemp = new System.Drawing.Rectangle();
          BreakText( Text, ref rectTemp, ref vectText, false );
        }

        int   iY = rectText.Top + offsetY;

        if ( ( textAlignment & GUIConstants.AlignmentFlagType.VCENTER ) == GUIConstants.AlignmentFlagType.VCENTER )
        {
          iY += ( rectText.Height - 20 * (int)vectText.Count ) / 2;
        }
        else if ( ( textAlignment & GUIConstants.AlignmentFlagType.BOTTOM ) != 0 )
        {
          iY = rectText.Bottom - 20 * (int)vectText.Count;
        }

        foreach ( string strText in vectText )
        {
          int     iX = rectText.Left;

          int     iLength = Font.TextLength( strText );

          if ( ( textAlignment & GUIConstants.AlignmentFlagType.CENTER ) == GUIConstants.AlignmentFlagType.CENTER )
          {
            iX += ( rectText.Width - iLength ) / 2;
          }
          else if ( ( textAlignment & GUIConstants.AlignmentFlagType.RIGHT ) != 0 )
          {
            iX = rectText.Right - iLength;
          }

          if ( ( textAlignment & GUIConstants.AlignmentFlagType.SHADOW_OFFSET ) != 0 )
          {
            _currentComponentRenderer.RenderText2d( Font, _currentComponentRenderOffset.X + iX + 1 + offsetX, _currentComponentRenderOffset.Y + iY + 1, strText, 0xff000000 );
          }
          _currentComponentRenderer.RenderText2d( Font, _currentComponentRenderOffset.X + iX + offsetX, _currentComponentRenderOffset.Y + iY, strText, dwColor );
          iY += Font.TextHeight( strText );
        }
        return;
      }

      System.Drawing.Point  ptText = TextOffset( Text, textAlignment, rectText );

      if ( ( textAlignment & GUIConstants.AlignmentFlagType.SHADOW_OFFSET ) != 0 )
      {
        _currentComponentRenderer.RenderText2d( Font, _currentComponentRenderOffset.X + ptText.X + 1 + offsetX, _currentComponentRenderOffset.Y + ptText.Y + 1 + offsetY, Text, 0xff000000 );
      }
      _currentComponentRenderer.RenderText2d( Font, _currentComponentRenderOffset.X + ptText.X + offsetX, _currentComponentRenderOffset.Y + ptText.Y + offsetY, Text, dwColor );
    }



    System.Drawing.Point TextOffset( string strText, GUI.GUIConstants.AlignmentFlagType textAlignment, System.Drawing.Rectangle? rect )
    {

      System.Drawing.Point    ptResult = new System.Drawing.Point( 0, 0 );

      if ( rect != null )
      {
        ptResult = rect.Value.Location;
      }

      if ( Font == null )
      {
        return ptResult;
      }


      if ( ( textAlignment & GUIConstants.AlignmentFlagType.VCENTER ) == GUIConstants.AlignmentFlagType.VCENTER )
      {
        if ( rect != null )
        {
          ptResult.Y = rect.Value.Top + ( rect.Value.Height - Font.TextHeight( strText ) ) / 2;
        }
        else
        {
          ptResult.Y = ( ClientRect.Height - Font.TextHeight( strText ) ) / 2;
        }
      }
      else if ( ( textAlignment & GUIConstants.AlignmentFlagType.BOTTOM ) != 0 )
      {
        if ( rect != null )
        {
          ptResult.Y = rect.Value.Top + rect.Value.Height - Font.TextHeight( strText );
        }
        else
        {
          ptResult.Y = ClientRect.Height - Font.TextHeight( strText );
        }
      }

      if ( ( textAlignment & GUIConstants.AlignmentFlagType.CENTER ) == GUIConstants.AlignmentFlagType.CENTER )
      {
        if ( rect != null )
        {
          ptResult.X = rect.Value.Left + ( rect.Value.Width - Font.TextLength( strText ) ) / 2;
        }
        else
        {
          ptResult.X = ( ClientRect.Width - Font.TextLength( strText ) ) / 2;
        }
      }
      else if ( ( textAlignment & GUIConstants.AlignmentFlagType.RIGHT ) != 0 )
      {
        if ( rect != null )
        {
          ptResult.X = rect.Value.Left + rect.Value.Width - Font.TextLength( strText );
        }
        else
        {
          ptResult.X = ClientRect.Width - Font.TextLength( strText );
        }
      }

      return ptResult;

    }



    protected void RenderRepeatH( Xtreme.XMRenderer Renderer, int X, int Y, int Width, Xtreme.XMTextureSection Section, UInt32 Color )
    {
      while ( Width > 0 )
      {
        if ( Section.m_Width <= Width )
        {
          Renderer.RenderTextureSection2d( X, Y, Section, Color );
          Width -= Section.m_Width;
          X += Section.m_Width;
        }
        else
        {
          // only need part of the section
          Xtreme.XMTextureSection   partSection = new Xtreme.XMTextureSection( Section.m_pTexture, Section.m_XOffset, Section.m_YOffset, Width, Section.m_Height, Section.m_Flags );
          partSection.CalcTexCoords();
          Renderer.RenderTextureSection2d( X, Y, partSection, Color );
          return;
        }
      }
    }



    protected void RenderRepeatV( Xtreme.XMRenderer Renderer, int X, int Y, int Height, Xtreme.XMTextureSection Section, UInt32 Color )
    {
      while ( Height > 0 )
      {
        if ( Section.m_Height <= Height )
        {
          Renderer.RenderTextureSection2d( X, Y, Section, Color );
          Height -= Section.m_Height;
          Y += Section.m_Height;
        }
        else
        {
          // only need part of the section
          Xtreme.XMTextureSection   partSection = new Xtreme.XMTextureSection( Section.m_pTexture, Section.m_XOffset, Section.m_YOffset, Section.m_Width, Height, Section.m_Flags );
          partSection.CalcTexCoords();
          Renderer.RenderTextureSection2d( X, Y, partSection, Color );
          return;
        }
      }
    }



    public void DrawEdge( GUI.GUIConstants.VisualFlagType EdgeType, System.Drawing.Rectangle rect )
    {
      DrawEdge( EdgeType, rect, true );
    }



    public void DrawEdgePart( GUI.GUIConstants.VisualFlagType EdgeType, GUIConstants.SectionType section, System.Drawing.Rectangle rect )
    {
      int   x1 = _currentComponentRenderOffset.X + rect.Left,
            y1 = _currentComponentRenderOffset.Y + rect.Top,
            x2 = _currentComponentRenderOffset.X + rect.Right,
            y2 = _currentComponentRenderOffset.Y + rect.Bottom;

      bool UseSectionsIfAvailable = true;
      _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );

      if ( ( EdgeType & GUI.GUIConstants.VisualFlagType.RAISED_BORDER ) != 0 )
      {
        if ( ( !UseSectionsIfAvailable )
        ||   ( Section( GUIConstants.SectionType.EDGE_TOP_LEFT ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_TOP ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_TOP_RIGHT ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_LEFT ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_RIGHT ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_BOTTOM_LEFT ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_BOTTOM ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_BOTTOM_RIGHT ) == null ) )
        {
          // per Hand zeichnen
          _currentComponentRenderer.SetTexture( 0, null );

          switch ( section )
          {
            case GUIConstants.SectionType.EDGE_TOP_LEFT:
              _currentComponentRenderer.RenderQuad2d( x1, y1, 2, 1, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );
              _currentComponentRenderer.RenderQuad2d( x1, y1, 1, 2, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );
              _currentComponentRenderer.RenderQuad2d( x1 + 1, y1 + 1, 1, 1, Color( GUIConstants.ColorIndex.BTNHIGHLIGHT ) );
              break;
            case GUIConstants.SectionType.EDGE_LEFT:
              _currentComponentRenderer.RenderQuad2d( x1, y1 + 2, 1, y2 - y1 - 4, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );
              _currentComponentRenderer.RenderQuad2d( x1 + 1, y1 + 2, 1, y2 - y1 - 4, Color( GUIConstants.ColorIndex.BTNHIGHLIGHT ) );
              break;
            case GUIConstants.SectionType.EDGE_BOTTOM_LEFT:
              _currentComponentRenderer.RenderQuad2d( x1, y2 - 2, 1, 2, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );
              _currentComponentRenderer.RenderQuad2d( x1 + 1, y2 - 2, 1, 1, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );
              _currentComponentRenderer.RenderQuad2d( x1 + 1, y2 - 1, 1, 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
              break;
            case GUIConstants.SectionType.EDGE_TOP:
              _currentComponentRenderer.RenderQuad2d( x1, y1, x2 - x1, 1, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );
              _currentComponentRenderer.RenderQuad2d( x1, y1 + 1, x2 - x1, 1, Color( GUIConstants.ColorIndex.BTNHIGHLIGHT ) );
              break;
            case GUIConstants.SectionType.EDGE_TOP_RIGHT:
              _currentComponentRenderer.RenderQuad2d( x2 - 2, y1, 2, 1, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );
              _currentComponentRenderer.RenderQuad2d( x2 - 2, y1 + 1, 1, 1, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );
              _currentComponentRenderer.RenderQuad2d( x2 - 1, y1 + 1, 1, 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
              break;
            case GUIConstants.SectionType.EDGE_RIGHT:
              _currentComponentRenderer.RenderQuad2d( x2 - 2, y1 + 2, 1, y2 - y1 - 4, Color( GUIConstants.ColorIndex.BTNSHADOW ) );
              _currentComponentRenderer.RenderQuad2d( x2 - 1, y1 + 2, 1, y2 - y1 - 4, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
              break;
            case GUIConstants.SectionType.EDGE_BOTTOM:
              _currentComponentRenderer.RenderQuad2d( x1 + 2, y2 - 2, x2 - x1 - 4, 1, Color( GUIConstants.ColorIndex.BTNSHADOW ) );
              _currentComponentRenderer.RenderQuad2d( x1 + 2, y2 - 1, x2 - x1 - 4, 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
              break;
            case GUIConstants.SectionType.EDGE_BOTTOM_RIGHT:
              _currentComponentRenderer.RenderQuad2d( x2 - 2, y2 - 2, 1, 1, Color( GUIConstants.ColorIndex.BTNSHADOW ) );
              _currentComponentRenderer.RenderQuad2d( x2 - 1, y2 - 2, 1, 2, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
              _currentComponentRenderer.RenderQuad2d( x2 - 2, y2 - 1, 1, 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
              break;
          }
          /*
          Renderer.RenderQuad2d( x1, y1, x2 - x1 - 1, 1, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );
          Renderer.RenderQuad2d( x1, y1, 1, y2 - y1 - 1, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );

          Renderer.RenderQuad2d( x1 + 1, y1 + 1, x2 - x1 - 2, 1, Color( GUIConstants.ColorIndex.BTNHIGHLIGHT ) );
          Renderer.RenderQuad2d( x1 + 1, y1 + 1, 1, y2 - y1 - 2, Color( GUIConstants.ColorIndex.BTNHIGHLIGHT ) );

          Renderer.RenderQuad2d( x2 - 2, y1 + 2, 1, y2 - y1 - 2, Color( GUIConstants.ColorIndex.BTNSHADOW ) );
          Renderer.RenderQuad2d( x1 + 2, y2 - 2, x2 - x1 - 2, 1, Color( GUIConstants.ColorIndex.BTNSHADOW ) );

          Renderer.RenderQuad2d( x2 - 1, y1 + 1, 1, y2 - y1 - 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
          Renderer.RenderQuad2d( x1 + 1, y2 - 1, x2 - x1 - 1, 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
          */
        }
        /*
        else
        {
          System.UInt32     dwNCColor = Color( GUIConstants.ColorIndex.NC_AREA );

          Renderer.RenderTextureSection2d( x1, y1, Section( GUIConstants.SectionType.EDGE_TOP_LEFT ), dwNCColor );
          if ( ( VisualFlags & GUIConstants.VisualFlagType.REPEAT_BORDER ) == GUIConstants.VisualFlagType.REPEAT_BORDER )
          {
            RenderRepeatH( Renderer,
                           x1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width,
                           y1,
                           rect.Width - Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width - Section( GUIConstants.SectionType.EDGE_TOP_RIGHT ).m_Width,
                           Section( GUIConstants.SectionType.EDGE_TOP ),
                           dwNCColor );
          }
          else
          {
            Renderer.RenderTextureSection2d( x1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width, y1, Section( GUIConstants.SectionType.EDGE_TOP ), dwNCColor, rect.Width - Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width - Section( GUIConstants.SectionType.EDGE_TOP_RIGHT ).m_Width, -1 );
          }
          Renderer.RenderTextureSection2d( x2 - Section( GUIConstants.SectionType.EDGE_TOP_RIGHT ).m_Width, y1, Section( GUIConstants.SectionType.EDGE_TOP_RIGHT ), dwNCColor );
          if ( ( VisualFlags & GUIConstants.VisualFlagType.REPEAT_BORDER ) == GUIConstants.VisualFlagType.REPEAT_BORDER )
          {
            RenderRepeatV( Renderer,
                           x1,
                           y1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Height,
                           rect.Height - 2 * Section( GUIConstants.SectionType.EDGE_TOP ).m_Height,
                           Section( GUIConstants.SectionType.EDGE_LEFT ),
                           dwNCColor );
          }
          else
          {
            Renderer.RenderTextureSection2d( x1, y1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Height, Section( GUIConstants.SectionType.EDGE_LEFT ), dwNCColor, -1, rect.Height - 2 * Section( GUIConstants.SectionType.EDGE_TOP ).m_Height );
          }
          if ( ( VisualFlags & GUIConstants.VisualFlagType.REPEAT_BORDER ) == GUIConstants.VisualFlagType.REPEAT_BORDER )
          {
            RenderRepeatV( Renderer,
                           x2 - Section( GUIConstants.SectionType.EDGE_RIGHT ).m_Width,
                           y1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Height,
                           rect.Height - 2 * Section( GUIConstants.SectionType.EDGE_TOP ).m_Height,
                           Section( GUIConstants.SectionType.EDGE_RIGHT ),
                           dwNCColor );
          }
          else
          {
            Renderer.RenderTextureSection2d( x2 - Section( GUIConstants.SectionType.EDGE_RIGHT ).m_Width, y1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Height, Section( GUIConstants.SectionType.EDGE_RIGHT ), dwNCColor, -1, rect.Height - 2 * Section( GUIConstants.SectionType.EDGE_TOP ).m_Height );
          }
          Renderer.RenderTextureSection2d( x1, y2 - Section( GUIConstants.SectionType.EDGE_BOTTOM_LEFT ).m_Height, Section( GUIConstants.SectionType.EDGE_BOTTOM_LEFT ), dwNCColor );
          if ( ( VisualFlags & GUIConstants.VisualFlagType.REPEAT_BORDER ) == GUIConstants.VisualFlagType.REPEAT_BORDER )
          {
            RenderRepeatH( Renderer,
                           x1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width,
                           y2 - Section( GUIConstants.SectionType.EDGE_BOTTOM ).m_Height,
                           rect.Width - Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width - Section( GUIConstants.SectionType.EDGE_TOP_RIGHT ).m_Width,
                           Section( GUIConstants.SectionType.EDGE_BOTTOM ),
                           dwNCColor );
          }
          else
          {
            Renderer.RenderTextureSection2d( x1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width, y2 - Section( GUIConstants.SectionType.EDGE_BOTTOM ).m_Height, Section( GUIConstants.SectionType.EDGE_BOTTOM ), dwNCColor, rect.Width - Section( GUIConstants.SectionType.EDGE_BOTTOM_LEFT ).m_Width - Section( GUIConstants.SectionType.EDGE_BOTTOM_RIGHT ).m_Width, -1 );
          }
          Renderer.RenderTextureSection2d( x2 - Section( GUIConstants.SectionType.EDGE_BOTTOM_RIGHT ).m_Width, y2 - Section( GUIConstants.SectionType.EDGE_BOTTOM_RIGHT ).m_Height, Section( GUIConstants.SectionType.EDGE_BOTTOM_RIGHT ), dwNCColor );
        }
        */
      }
      else if ( ( EdgeType & GUIConstants.VisualFlagType.SUNKEN_BORDER ) != 0 )
      {
        /*
        if ( ( !UseSectionsIfAvailable )
        || ( Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ) == null )
        || ( Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP ) == null )
        || ( Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT ) == null )
        || ( Section( GUIConstants.SectionType.SUNKEN_EDGE_LEFT ) == null )
        || ( Section( GUIConstants.SectionType.SUNKEN_EDGE_RIGHT ) == null )
        || ( Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ) == null )
        || ( Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM ) == null )
        || ( Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ) == null ) )
        {
          // per Hand zeichnen
          Renderer.SetTexture( 0, null );

          Renderer.RenderQuad2d( x1, y1, x2 - x1 - 1, 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
          Renderer.RenderQuad2d( x1, y1, 1, y2 - y1 - 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );

          Renderer.RenderQuad2d( x1 + 1, y1 + 1, x2 - x1 - 2, 1, Color( GUIConstants.ColorIndex.BTNSHADOW ) );
          Renderer.RenderQuad2d( x1 + 1, y1 + 1, 1, y2 - y1 - 2, Color( GUIConstants.ColorIndex.BTNSHADOW ) );

          Renderer.RenderQuad2d( x2 - 2, y1 + 2, 1, y2 - y1 - 2, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );
          Renderer.RenderQuad2d( x1 + 2, y2 - 2, x2 - x1 - 2, 1, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );

          Renderer.RenderQuad2d( x2 - 1, y1 + 1, 1, y2 - y1 - 1, Color( GUIConstants.ColorIndex.BTNHIGHLIGHT ) );
          Renderer.RenderQuad2d( x1 + 1, y2 - 1, x2 - x1 - 1, 1, Color( GUIConstants.ColorIndex.BTNHIGHLIGHT ) );
        }
        else
        {
          System.UInt32     dwNCColor = Color( GUIConstants.ColorIndex.NC_AREA );
          Renderer.RenderTextureSection2d( x1, y1, Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ), dwNCColor );
          Renderer.RenderTextureSection2d( x1 + Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ).m_Width, y1, Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP ), dwNCColor, rect.Width - Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ).m_Width - Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT ).m_Width, -1 );
          Renderer.RenderTextureSection2d( x2 - Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT ).m_Width, y1, Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT ), dwNCColor );
          Renderer.RenderTextureSection2d( x1, y1 + Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ).m_Height, Section( GUIConstants.SectionType.SUNKEN_EDGE_LEFT ), dwNCColor, -1, rect.Height - 2 * Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP ).m_Height );
          Renderer.RenderTextureSection2d( x2 - Section( GUIConstants.SectionType.SUNKEN_EDGE_RIGHT ).m_Width, y1 + Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ).m_Height, Section( GUIConstants.SectionType.SUNKEN_EDGE_RIGHT ), dwNCColor, -1, rect.Height - 2 * Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP ).m_Height );
          Renderer.RenderTextureSection2d( x1, y2 - Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ).m_Height, Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ), dwNCColor );
          Renderer.RenderTextureSection2d( x1 + Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ).m_Width, y2 - Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM ).m_Height, Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM ), dwNCColor, rect.Width - Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ).m_Width - Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ).m_Width, -1 );
          Renderer.RenderTextureSection2d( x2 - Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ).m_Width, y2 - Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ).m_Height, Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ), dwNCColor );
        }
        */
      }
      else if ( ( EdgeType & GUIConstants.VisualFlagType.FLAT_BORDER ) != 0 )
      {
        /*
        // per Hand zeichnen
        Renderer.SetTexture( 0, null );

        Renderer.RenderQuad2d( x1, y1, x2 - x1, 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
        Renderer.RenderQuad2d( x1, y1 + 1, 1, y2 - y1 - 2, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );

        Renderer.RenderQuad2d( x2 - 1, y1 + 1, 1, y2 - y1 - 2, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
        Renderer.RenderQuad2d( x1, y2 - 1, x2 - x1, 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
        */
      }
    }



    public void DrawEdge( GUI.GUIConstants.VisualFlagType EdgeType, System.Drawing.Rectangle rect, bool UseSectionsIfAvailable )
    {
      int   iX1 = _currentComponentRenderOffset.X + rect.Left,
            iY1 = _currentComponentRenderOffset.Y + rect.Top,
            iX2 = _currentComponentRenderOffset.X + rect.Right,
            iY2 = _currentComponentRenderOffset.Y + rect.Bottom;

      _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );

      if ( ( EdgeType & GUI.GUIConstants.VisualFlagType.RAISED_BORDER ) != 0 )
      {
        if ( ( !UseSectionsIfAvailable )
        ||   ( Section( GUIConstants.SectionType.EDGE_TOP_LEFT ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_TOP ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_TOP_RIGHT ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_LEFT ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_RIGHT ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_BOTTOM_LEFT ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_BOTTOM ) == null )
        ||   ( Section( GUIConstants.SectionType.EDGE_BOTTOM_RIGHT ) == null ) )
        {
          // per Hand zeichnen
          _currentComponentRenderer.SetTexture( 0, null );

          _currentComponentRenderer.RenderQuad2d( iX1, iY1, iX2 - iX1 - 1, 1, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );
          _currentComponentRenderer.RenderQuad2d( iX1, iY1, 1, iY2 - iY1 - 1, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );

          _currentComponentRenderer.RenderQuad2d( iX1 + 1, iY1 + 1, iX2 - iX1 - 2, 1, Color( GUIConstants.ColorIndex.BTNHIGHLIGHT ) );
          _currentComponentRenderer.RenderQuad2d( iX1 + 1, iY1 + 1, 1, iY2 - iY1 - 2, Color( GUIConstants.ColorIndex.BTNHIGHLIGHT ) );

          _currentComponentRenderer.RenderQuad2d( iX2 - 2, iY1 + 2, 1, iY2 - iY1 - 2, Color( GUIConstants.ColorIndex.BTNSHADOW ) );
          _currentComponentRenderer.RenderQuad2d( iX1 + 2, iY2 - 2, iX2 - iX1 - 2, 1, Color( GUIConstants.ColorIndex.BTNSHADOW ) );

          _currentComponentRenderer.RenderQuad2d( iX2 - 1, iY1 + 1, 1, iY2 - iY1 - 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
          _currentComponentRenderer.RenderQuad2d( iX1 + 1, iY2 - 1, iX2 - iX1 - 1, 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
        }
        else
        {
          System.UInt32     dwNCColor = Color( GUIConstants.ColorIndex.NC_AREA );

          _currentComponentRenderer.RenderTextureSection2d( iX1, iY1, Section( GUIConstants.SectionType.EDGE_TOP_LEFT ), dwNCColor );
          if ( ( VisualFlags & GUIConstants.VisualFlagType.REPEAT_BORDER ) == GUIConstants.VisualFlagType.REPEAT_BORDER )
          {
            RenderRepeatH( _currentComponentRenderer,
                           iX1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width, 
                           iY1, 
                           rect.Width - Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width - Section( GUIConstants.SectionType.EDGE_TOP_RIGHT ).m_Width,
                           Section( GUIConstants.SectionType.EDGE_TOP ), 
                           dwNCColor );
          }
          else
          {
            _currentComponentRenderer.RenderTextureSection2d( iX1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width, iY1, Section( GUIConstants.SectionType.EDGE_TOP ), dwNCColor, rect.Width - Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width - Section( GUIConstants.SectionType.EDGE_TOP_RIGHT ).m_Width, -1 );
          }
          _currentComponentRenderer.RenderTextureSection2d( iX2 - Section( GUIConstants.SectionType.EDGE_TOP_RIGHT ).m_Width, iY1, Section( GUIConstants.SectionType.EDGE_TOP_RIGHT ), dwNCColor );
          if ( ( VisualFlags & GUIConstants.VisualFlagType.REPEAT_BORDER ) == GUIConstants.VisualFlagType.REPEAT_BORDER )
          {
            RenderRepeatV( _currentComponentRenderer,
                           iX1,
                           iY1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Height,
                           rect.Height - 2 * Section( GUIConstants.SectionType.EDGE_TOP ).m_Height,
                           Section( GUIConstants.SectionType.EDGE_LEFT ),
                           dwNCColor );
          }
          else
          {
            _currentComponentRenderer.RenderTextureSection2d( iX1, iY1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Height, Section( GUIConstants.SectionType.EDGE_LEFT ), dwNCColor, -1, rect.Height - 2 * Section( GUIConstants.SectionType.EDGE_TOP ).m_Height );
          }
          if ( ( VisualFlags & GUIConstants.VisualFlagType.REPEAT_BORDER ) == GUIConstants.VisualFlagType.REPEAT_BORDER )
          {
            RenderRepeatV( _currentComponentRenderer,
                           iX2 - Section( GUIConstants.SectionType.EDGE_RIGHT ).m_Width,
                           iY1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Height,
                           rect.Height - 2 * Section( GUIConstants.SectionType.EDGE_TOP ).m_Height,
                           Section( GUIConstants.SectionType.EDGE_RIGHT ),
                           dwNCColor );
          }
          else
          {
            _currentComponentRenderer.RenderTextureSection2d( iX2 - Section( GUIConstants.SectionType.EDGE_RIGHT ).m_Width, iY1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Height, Section( GUIConstants.SectionType.EDGE_RIGHT ), dwNCColor, -1, rect.Height - 2 * Section( GUIConstants.SectionType.EDGE_TOP ).m_Height );
          }
          _currentComponentRenderer.RenderTextureSection2d( iX1, iY2 - Section( GUIConstants.SectionType.EDGE_BOTTOM_LEFT ).m_Height, Section( GUIConstants.SectionType.EDGE_BOTTOM_LEFT ), dwNCColor );
          if ( ( VisualFlags & GUIConstants.VisualFlagType.REPEAT_BORDER ) == GUIConstants.VisualFlagType.REPEAT_BORDER )
          {
            RenderRepeatH( _currentComponentRenderer,
                           iX1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width,
                           iY2 - Section( GUIConstants.SectionType.EDGE_BOTTOM ).m_Height,
                           rect.Width - Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width - Section( GUIConstants.SectionType.EDGE_TOP_RIGHT ).m_Width,
                           Section( GUIConstants.SectionType.EDGE_BOTTOM ),
                           dwNCColor );
          }
          else
          {
            _currentComponentRenderer.RenderTextureSection2d( iX1 + Section( GUIConstants.SectionType.EDGE_TOP_LEFT ).m_Width, iY2 - Section( GUIConstants.SectionType.EDGE_BOTTOM ).m_Height, Section( GUIConstants.SectionType.EDGE_BOTTOM ), dwNCColor, rect.Width - Section( GUIConstants.SectionType.EDGE_BOTTOM_LEFT ).m_Width - Section( GUIConstants.SectionType.EDGE_BOTTOM_RIGHT ).m_Width, -1 );
          }
          _currentComponentRenderer.RenderTextureSection2d( iX2 - Section( GUIConstants.SectionType.EDGE_BOTTOM_RIGHT ).m_Width, iY2 - Section( GUIConstants.SectionType.EDGE_BOTTOM_RIGHT ).m_Height, Section( GUIConstants.SectionType.EDGE_BOTTOM_RIGHT ), dwNCColor );
        }
      }
      else if ( ( EdgeType & GUIConstants.VisualFlagType.SUNKEN_BORDER ) != 0 )
      {
        if ( ( !UseSectionsIfAvailable )
        ||   ( Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ) == null )
        ||   ( Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP ) == null )
        ||   ( Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT ) == null )
        ||   ( Section( GUIConstants.SectionType.SUNKEN_EDGE_LEFT ) == null )
        ||   ( Section( GUIConstants.SectionType.SUNKEN_EDGE_RIGHT ) == null )
        ||   ( Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ) == null )
        ||   ( Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM ) == null )
        ||   ( Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ) == null ) )
        {
          // per Hand zeichnen
          _currentComponentRenderer.SetTexture( 0, null );

          _currentComponentRenderer.RenderQuad2d( iX1, iY1, iX2 - iX1 - 1, 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
          _currentComponentRenderer.RenderQuad2d( iX1, iY1, 1, iY2 - iY1 - 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );

          _currentComponentRenderer.RenderQuad2d( iX1 + 1, iY1 + 1, iX2 - iX1 - 2, 1, Color( GUIConstants.ColorIndex.BTNSHADOW ) );
          _currentComponentRenderer.RenderQuad2d( iX1 + 1, iY1 + 1, 1, iY2 - iY1 - 2, Color( GUIConstants.ColorIndex.BTNSHADOW ) );

          _currentComponentRenderer.RenderQuad2d( iX2 - 2, iY1 + 2, 1, iY2 - iY1 - 2, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );
          _currentComponentRenderer.RenderQuad2d( iX1 + 2, iY2 - 2, iX2 - iX1 - 2, 1, Color( GUIConstants.ColorIndex.THREEDDLIGHT ) );

          _currentComponentRenderer.RenderQuad2d( iX2 - 1, iY1 + 1, 1, iY2 - iY1 - 1, Color( GUIConstants.ColorIndex.BTNHIGHLIGHT ) );
          _currentComponentRenderer.RenderQuad2d( iX1 + 1, iY2 - 1, iX2 - iX1 - 1, 1, Color( GUIConstants.ColorIndex.BTNHIGHLIGHT ) );
        }
        else
        {
          System.UInt32     dwNCColor = Color( GUIConstants.ColorIndex.NC_AREA );
          _currentComponentRenderer.RenderTextureSection2d( iX1, iY1, Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ), dwNCColor );
          _currentComponentRenderer.RenderTextureSection2d( iX1 + Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ).m_Width, iY1, Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP ), dwNCColor, rect.Width - Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ).m_Width - Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT ).m_Width, -1 );
          _currentComponentRenderer.RenderTextureSection2d( iX2 - Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT ).m_Width, iY1, Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT ), dwNCColor );
          _currentComponentRenderer.RenderTextureSection2d( iX1, iY1 + Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ).m_Height, Section( GUIConstants.SectionType.SUNKEN_EDGE_LEFT ), dwNCColor, -1, rect.Height - 2 * Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP ).m_Height );
          _currentComponentRenderer.RenderTextureSection2d( iX2 - Section( GUIConstants.SectionType.SUNKEN_EDGE_RIGHT ).m_Width, iY1 + Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ).m_Height, Section( GUIConstants.SectionType.SUNKEN_EDGE_RIGHT ), dwNCColor, -1, rect.Height - 2 * Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP ).m_Height );
          _currentComponentRenderer.RenderTextureSection2d( iX1, iY2 - Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ).m_Height, Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ), dwNCColor );
          _currentComponentRenderer.RenderTextureSection2d( iX1 + Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ).m_Width, iY2 - Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM ).m_Height, Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM ), dwNCColor, rect.Width - Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ).m_Width - Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ).m_Width, -1 );
          _currentComponentRenderer.RenderTextureSection2d( iX2 - Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ).m_Width, iY2 - Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ).m_Height, Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ), dwNCColor );
        }
      }
      else if ( ( EdgeType & GUIConstants.VisualFlagType.FLAT_BORDER ) != 0 )
      {
        // per Hand zeichnen
        _currentComponentRenderer.SetTexture( 0, null );

        _currentComponentRenderer.RenderQuad2d( iX1, iY1, iX2 - iX1, 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
        _currentComponentRenderer.RenderQuad2d( iX1, iY1 + 1, 1, iY2 - iY1 - 2, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );

        _currentComponentRenderer.RenderQuad2d( iX2 - 1, iY1 + 1, 1, iY2 - iY1 - 2, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
        _currentComponentRenderer.RenderQuad2d( iX1, iY2 - 1, iX2 - iX1, 1, Color( GUIConstants.ColorIndex.THREEDDKSHADOW ) );
      }
    }




    public virtual bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      X         = GR.Convert.ToI32( elementAsset.Attribute( "X" ) );
      Y         = GR.Convert.ToI32( elementAsset.Attribute( "Y" ) );
      Width     = GR.Convert.ToI32( elementAsset.Attribute( "W" ) );
      Height    = GR.Convert.ToI32( elementAsset.Attribute( "H" ) );
      Name      = elementAsset.Attribute( "Name" );
      UserData  = GR.Convert.ToI64( elementAsset.Attribute( "UserData" ) );
      UserText  = elementAsset.Attribute( "UserText" );
      /*
      if ( elementAsset.HasAttribute( "Visible" ) )
      {
        Visible = GR.Convert.ToBoolean( elementAsset.Attribute( "Visible" ) );
      }
      else
      {
        Visible = true;
      }
      Enabled   = GR.Convert.ToBoolean( elementAsset.Attribute( "Enabled" ) );
      Style     = (GUI.GUIConstants.ComponentStyle)GR.Convert.ToU32( elementAsset.Attribute( "Style" ) );
       */
      if ( elementAsset.HasAttribute( "Edge" ) )
      {
        VisualFlags = (GUI.GUIConstants.VisualFlagType)Enum.Parse( typeof( GUI.GUIConstants.VisualFlagType ), elementAsset.Attribute( "Edge" ) );
      }
      TextAlignment = (GUI.GUIConstants.AlignmentFlagType)GR.Convert.ToU32( elementAsset.Attribute( "TextAlignment" ) );
      if ( elementAsset.HasAttribute( "HottipID" ) )
      {
        HotTipID = GR.Convert.ToI32( elementAsset.Attribute( "HottipID" ) );
      }
      else
      {
        HotTipID = -1;
      }
      if ( elementAsset.HasAttribute( "HotTipText" ) )
      {
        HotTipText = elementAsset.Attribute( "HotTipText" );
      }
      ID = GR.Convert.ToU32( elementAsset.Attribute( "ID" ) );
      /*
      if ( elementAsset.HasAttribute( "EdgeTopLeft" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_LEFT] = elementAsset.Attribute( "EdgeTopLeft" );
      }
      if ( elementAsset.HasAttribute( "EdgeTop" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP] = elementAsset.Attribute( "EdgeTop" );
      }
      if ( elementAsset.HasAttribute( "EdgeTopRight" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_RIGHT] = elementAsset.Attribute( "EdgeTopRight" );
      }
      if ( elementAsset.HasAttribute( "EdgeLeft" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_LEFT] = elementAsset.Attribute( "EdgeLeft" );
      }
      if ( elementAsset.HasAttribute( "EdgeRight" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_RIGHT] = elementAsset.Attribute( "EdgeRight" );
      }
      if ( elementAsset.HasAttribute( "EdgeBottomLeft" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_LEFT] = elementAsset.Attribute( "EdgeBottomLeft" );
      }
      if ( elementAsset.HasAttribute( "EdgeBottom" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM] = elementAsset.Attribute( "EdgeBottom" );
      }
      if ( elementAsset.HasAttribute( "EdgeBottomRight" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP] = elementAsset.Attribute( "EdgeBottomRight" );
      }*/

      Flags = (GUI.GUIConstants.ComponentFlagType)GR.Convert.ToU32( elementAsset.Attribute( "Flags" ) );
      Style = (GUI.GUIConstants.ComponentStyle)GR.Convert.ToU32( elementAsset.Attribute( "Style" ) );
      if ( elementAsset.HasAttribute( "Visible" ) )
      {
        Visible = ( elementAsset.Attribute( "Visible" ) != "False" );
      }
      if ( elementAsset.HasAttribute( "Enabled" ) )
      {
        Enabled = ( elementAsset.Attribute( "Enabled" ) != "False" );
      }
      if ( elementAsset.HasAttribute( "EdgeTopLeft" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_LEFT] = elementAsset.Attribute( "EdgeTopLeft" );
      }
      if ( elementAsset.HasAttribute( "EdgeTop" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP] = elementAsset.Attribute( "EdgeTop" );
      }
      if ( elementAsset.HasAttribute( "EdgeTopRight" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_RIGHT] = elementAsset.Attribute( "EdgeTopRight" );
      }
      if ( elementAsset.HasAttribute( "EdgeLeft" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_LEFT] = elementAsset.Attribute( "EdgeLeft" );
      }
      if ( elementAsset.HasAttribute( "EdgeRight" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_RIGHT] = elementAsset.Attribute( "EdgeRight" );
      }
      if ( elementAsset.HasAttribute( "EdgeBottomLeft" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_LEFT] = elementAsset.Attribute( "EdgeBottomLeft" );
      }
      if ( elementAsset.HasAttribute( "EdgeBottom" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM] = elementAsset.Attribute( "EdgeBottom" );
      }
      if ( elementAsset.HasAttribute( "EdgeBottomRight" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_RIGHT] = elementAsset.Attribute( "EdgeBottomRight" );
      }
      if ( elementAsset.HasAttribute( "Background" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.BACKGROUND] = elementAsset.Attribute( "Background" );
      }

      if ( elementAsset.HasAttribute( "SunkenEdgeTopLeft" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT] = elementAsset.Attribute( "SunkenEdgeTopLeft" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeTop" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP] = elementAsset.Attribute( "SunkenEdgeTop" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeTopRight" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT] = elementAsset.Attribute( "SunkenEdgeTopRight" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeLeft" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_LEFT] = elementAsset.Attribute( "SunkenEdgeLeft" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeRight" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_RIGHT] = elementAsset.Attribute( "SunkenEdgeRight" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeBottomLeft" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] = elementAsset.Attribute( "SunkenEdgeBottomLeft" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeBottom" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM] = elementAsset.Attribute( "SunkenEdgeBottom" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeBottomRight" ) )
      {
        TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] = elementAsset.Attribute( "SunkenEdgeBottomRight" );
      }


      if ( elementAsset.HasAttribute( "CustomSection.Button" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.BUTTON] = elementAsset.Attribute( "CustomSection.Button" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ButtonMouseOver" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.BUTTON_MOUSEOVER] = elementAsset.Attribute( "CustomSection.ButtonMouseOver" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ButtonPushed" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.BUTTON_PUSHED] = elementAsset.Attribute( "CustomSection.ButtonPushed" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ButtonDisabled" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.BUTTON_DISABLED] = elementAsset.Attribute( "CustomSection.ButtonDisabled" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ToggleMinus" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.TOGGLE_MINUS] = elementAsset.Attribute( "CustomSection.ToggleMinus" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.TogglePlus" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.TOGGLE_PLUS] = elementAsset.Attribute( "CustomSection.TogglePlus" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowUp" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_UP] = elementAsset.Attribute( "CustomSection.ArrowUp" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowUpMouseOver" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_UP_MOUSEOVER] = elementAsset.Attribute( "CustomSection.ArrowUpMouseOver" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowUpPushed" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_UP_PUSHED] = elementAsset.Attribute( "CustomSection.ArrowUpPushed" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowUpDisabled" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_UP_DISABLED] = elementAsset.Attribute( "CustomSection.ArrowUpDisabled" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowDown" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_DOWN] = elementAsset.Attribute( "CustomSection.ArrowDown" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowDownMouseOver" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_MOUSEOVER] = elementAsset.Attribute( "CustomSection.ArrowDownMouseOver" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowDownPushed" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_PUSHED] = elementAsset.Attribute( "CustomSection.ArrowDownPushed" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowDownDisabled" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_DISABLED] = elementAsset.Attribute( "CustomSection.ArrowDownDisabled" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.CheckboxChecked" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECKED] = elementAsset.Attribute( "CustomSection.CheckboxChecked" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.CheckboxUnchecked" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.CHECKBOX_UNCHECKED] = elementAsset.Attribute( "CustomSection.CheckboxUnchecked" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.CheckboxCheck" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECK] = elementAsset.Attribute( "CustomSection.CheckboxCheck" );
      }

      if ( elementAsset.HasAttribute( "CustomSection.RadioUnchecked" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_UNCHECKED] = elementAsset.Attribute( "CustomSection.RadioUnchecked" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.RadioChecked" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_CHECKED] = elementAsset.Attribute( "CustomSection.RadioChecked" );
      }
      if ( elementAsset.HasAttribute( "CustomSection.Slider" ) )
      {
        CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.SLIDER] = elementAsset.Attribute( "CustomSection.Slider" );
      }

      if ( elementAsset.HasAttribute( "Font" ) )
      {
        FontName = elementAsset.Attribute( "Font" );
      }
      return true;
    }



    public void WrapText( string strText, ref System.Drawing.Rectangle rectText, ref System.Collections.Generic.LinkedList<string> vectText, bool bCalcRect )
    {
      vectText.Clear();

      if ( Font == null )
      {
        return;
      }

      // jetzt Text schnippeln
      string        strDummy = strText;

      int           iPos = -1;

      System.Drawing.Rectangle    rcResult = new System.Drawing.Rectangle();

      do
      {
        ++iPos;
        if ( iPos >= (int)strDummy.Length )
        {
          vectText.AddLast( strDummy );
          if ( bCalcRect )
          {
            int   iPixelLength = Font.TextLength( strDummy );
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
            vectText.AddLast( strDummy.Substring( 0, iPos ) );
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
            int   iPixelLength = Font.TextLength( strDummy.Substring( 0, iPos ) );
            if ( iPixelLength > rcResult.Width )
            {
              rcResult.Width = iPixelLength;
            }
          }
          vectText.AddLast( strDummy.Substring( 0, iPos ) );
          strDummy = strDummy.Substring( iPos + 2 );
          iPos = -1;
        }
        else if ( Font.TextLength( strDummy.Substring( 0, iPos ) ) >= rectText.Width )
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
            int   iPixelLength = Font.TextLength( strDummy.Substring( 0, iPos ) );
            if ( iPixelLength > rcResult.Width )
            {
              rcResult.Width = iPixelLength;
            }
          }
          vectText.AddLast( strDummy.Substring( 0, iPos ) );
          strDummy = strDummy.Substring( iPos + 1 );
          iPos = -1;
        }
      }
      while ( strDummy.Length > 0 );

      if ( bCalcRect )
      {
        rcResult.Height = vectText.Count * Font.TextHeight( "" );
        rectText = rcResult;
      }
    }



    public void BreakText( string strText, ref System.Drawing.Rectangle rectResult, ref System.Collections.Generic.LinkedList<string> vectText, bool bCalcRect )
    {

      vectText.Clear();

      if ( Font == null )
      {
        return;
      }

      // jetzt Text schnippeln
      string        strDummy = strText;

      int           iPos = -1;

      System.Drawing.Rectangle    rcResult = new System.Drawing.Rectangle();

      do
      {
        ++iPos;
        if ( iPos >= strDummy.Length )
        {
          vectText.AddLast( strDummy );
          if ( bCalcRect )
          {
            int   iPixelLength = Font.TextLength( strDummy );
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
            vectText.AddLast( strDummy.Substring( 0, iPos ) );
            strDummy = strDummy.Substring( iPos + 1 );
            iPos = -1;
            continue;
          }

          strDummy.Remove( iPos, 1 );
          --iPos;
          continue;
        }
        if ( ( strDummy[iPos] == '\\' )   // erzwungener Umbruch
        &&   ( iPos < strDummy.Length )
        &&   ( strDummy[iPos + 1] == 'n' ) )
        {
          if ( bCalcRect )
          {
            int   iPixelLength = Font.TextLength( strDummy.Substring( 0, iPos ) );
            if ( iPixelLength > rcResult.Width )
            {
              rcResult.Width = iPixelLength;
            }
          }
          vectText.AddLast( strDummy.Substring( 0, iPos ) );
          strDummy = strDummy.Substring( iPos + 2 );
          iPos = -1;
        }
      }
      while ( strDummy.Length > 0 );

      if ( bCalcRect )
      {
        rcResult.Height = vectText.Count * Font.TextHeight( "" );
        rectResult = rcResult;
      }

    }

    System.Drawing.Rectangle GetComponentRect()
    {
      return new System.Drawing.Rectangle( 0, 0, Width, Height );
    }



    public virtual void RecalcClientRect()
    {
      ClientRect.X = EdgeWidth( VisualFlags );
      ClientRect.Y = EdgeHeight( VisualFlags );
      ClientRect.Width = Width - 2 * EdgeWidth( VisualFlags );
      ClientRect.Height = Height - 2 * EdgeHeight( VisualFlags );
    }



    public virtual bool IsInsideComponent( int X, int Y )
    {
      // default rectangular
      if ( ( X < 0 )
      ||   ( X >= Width )
      ||   ( Y < 0 )
      ||   ( Y >= Height ) )
      {
        return false;
      }
      return true;
    }



    public virtual Component ComponentAt( int X, int Y )
    {
      if ( !IsInsideComponent( X, Y ) )
      {
        return null;
      }
      for ( int i = 0; i < Childs.Count; i++ )
      {
        var child = Childs[Childs.Count - 1 - i];

        Component childHit = child.ComponentAt( X - ClientRect.X - child.X, Y - ClientRect.Y - child.Y );
        if ( childHit != null )
        {
          return childHit;
        }
      }
      return this;
    }



    public virtual int EdgeWidth( GUIConstants.VisualFlagType EdgeType )
    {
      if ( ( VisualFlags & ( GUIConstants.VisualFlagType.SUNKEN_BORDER | GUIConstants.VisualFlagType.FLAT_BORDER | GUIConstants.VisualFlagType.RAISED_BORDER ) ) == 0 )
      {
        return 0;
      }

      Xtreme.XMTextureSection sectionL = null;
      Xtreme.XMTextureSection sectionR = null;

      if ( ( VisualFlags & GUIConstants.VisualFlagType.RAISED_BORDER ) != 0 )
      {
        sectionL = Section( GUIConstants.SectionType.EDGE_LEFT );
        sectionR = Section( GUIConstants.SectionType.EDGE_RIGHT );
      }
      else if ( ( VisualFlags & GUIConstants.VisualFlagType.SUNKEN_BORDER ) != 0 )
      {
        sectionL = Section( GUIConstants.SectionType.SUNKEN_EDGE_LEFT );
        sectionR = Section( GUIConstants.SectionType.SUNKEN_EDGE_RIGHT );
      }

      if ( ( sectionL == null )
      &&   ( sectionR == null ) )
      {
        if ( ( ( VisualFlags & GUIConstants.VisualFlagType.RAISED_BORDER ) != 0 )
        ||   ( ( VisualFlags & GUIConstants.VisualFlagType.SUNKEN_BORDER ) != 0 ) )
        {
          return 2;
        }
        else if ( ( VisualFlags & GUIConstants.VisualFlagType.FLAT_BORDER ) != 0 )
        {
          return 1;
        }
        return 0;
      }
      if ( sectionL == null )
      {
        return sectionR.m_Width;
      }
      else if ( sectionR == null )
      {
        return sectionL.m_Width;
      }
      return Math.Max( sectionL.m_Width, sectionR.m_Width );
    }



    public virtual int EdgeHeight( GUIConstants.VisualFlagType EdgeType )
    {
      if ( ( VisualFlags & ( GUIConstants.VisualFlagType.SUNKEN_BORDER | GUIConstants.VisualFlagType.FLAT_BORDER | GUIConstants.VisualFlagType.RAISED_BORDER ) ) == 0 )
      {
        return 0;
      }
      Xtreme.XMTextureSection sectionT = null;
      Xtreme.XMTextureSection sectionB = null;

      if ( ( VisualFlags & GUIConstants.VisualFlagType.RAISED_BORDER ) != 0 )
      {
        sectionT = Section( GUIConstants.SectionType.EDGE_TOP );
        sectionB = Section( GUIConstants.SectionType.EDGE_BOTTOM );
      }
      else if ( ( VisualFlags & GUIConstants.VisualFlagType.SUNKEN_BORDER ) != 0 )
      {
        sectionT = Section( GUIConstants.SectionType.SUNKEN_EDGE_TOP );
        sectionB = Section( GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM );
      }
      if ( ( sectionT == null )
      &&   ( sectionB == null ) )
      {
        if ( ( ( VisualFlags & GUIConstants.VisualFlagType.RAISED_BORDER ) != 0 )
        ||   ( ( VisualFlags & GUIConstants.VisualFlagType.SUNKEN_BORDER ) != 0 ) )
        {
          return 2;
        }
        else if ( ( VisualFlags & GUIConstants.VisualFlagType.FLAT_BORDER ) != 0 )
        {
          return 1;
        }
        return 0;
      }
      if ( sectionT == null )
      {
        return sectionB.m_Height;
      }
      else if ( sectionB == null )
      {
        return sectionT.m_Height;
      }
      return Math.Max( sectionT.m_Height, sectionB.m_Height );
    }



    public void ScreenToClient( ref int X, ref int Y )
    {
      if ( Parent != null )
      {
        Parent.ScreenToClient( ref X, ref Y );
      }
      X -= this.X + ClientRect.X;
      Y -= this.Y + ClientRect.Y;
    }



    public void ClientToScreen( ref int X, ref int Y )
    {
      if ( Parent != null )
      {
        Parent.ClientToScreen( ref X, ref Y );
      }
      X += ClientRect.X + this.X;
      Y += ClientRect.Y + this.Y;
    }



    public System.Drawing.Rectangle ClientToScreen( System.Drawing.Rectangle Rect )
    {
      int   x = Rect.Left;
      int   y = Rect.Top;
      if ( Parent != null )
      {
        Parent.ClientToScreen( ref x, ref y );
      }
      x += ClientRect.X + this.X;
      y += ClientRect.Y + this.Y;

      Rect.X = x;
      Rect.Y = y;
      return Rect;
    }



    public virtual void OnProjectLoadComplete( AssetProject Project )
    {
      foreach ( Component child in Childs )
      {
        child.OnProjectLoadComplete( Project );
      }
    }



  } 
}
