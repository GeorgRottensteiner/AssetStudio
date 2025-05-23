using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUISlider : Component
  {
    public GUISlider()
    {
      VisualFlags = GUIConstants.VisualFlagType.TRANSPARENT_BKGND;
      Horizontal = true;
      Range = 100;
    }



    public int Range
    {
      get;
      set;
    }



    public bool Horizontal
    {
      get
      {
        return ( ( Style & GUIConstants.ComponentStyle.SLIDER_HORIZONTAL ) != 0 );
      }
      set
      {
        if ( value )
        {
          Style |= GUI.GUIConstants.ComponentStyle.SLIDER_HORIZONTAL;
        }
        else
        {
          Style &= ~GUI.GUIConstants.ComponentStyle.SLIDER_HORIZONTAL;
        }
      }
    }



    public override void Draw()
    {
      if ( Horizontal )
      {
        if ( CustomSection( GUIConstants.CustomTextureSections.SLIDER ) != null )
        {
          Xtreme.XMTextureSection   texSec = CustomSection( GUIConstants.CustomTextureSections.SLIDER );

          _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );
          _currentComponentRenderer.RenderTextureSection2d( _currentComponentRenderOffset.X + ( Width - texSec.m_Width ) / 2,
                                           _currentComponentRenderOffset.Y + ( Height - texSec.m_Height ) / 2,
                                           texSec,
                                           0xffffffff );
        }
        else
        {
          _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
          _currentComponentRenderer.RenderQuad2d( _currentComponentRenderOffset.X + ( Width - 20 ) / 2,
                                 _currentComponentRenderOffset.Y,
                                 20,
                                 Height,
                                 Color( GUIConstants.ColorIndex.SCROLLBAR ) );
        }
      }
      else
      {
        if ( CustomSection( GUIConstants.CustomTextureSections.SLIDER ) != null )
        {
          Xtreme.XMTextureSection   texSec = CustomSection( GUIConstants.CustomTextureSections.SLIDER );

          _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );
          _currentComponentRenderer.RenderTextureSection2d( _currentComponentRenderOffset.X + ( Width - texSec.m_Width ) / 2,
                                           _currentComponentRenderOffset.Y + ( Height - texSec.m_Height ) / 2,
                                           texSec,
                                           0xffffffff );
        }
        else
        {
          _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
          _currentComponentRenderer.RenderQuad2d( _currentComponentRenderOffset.X,
                                 _currentComponentRenderOffset.Y + ( Height - 20 ) / 2,
                                 Width,
                                 20,
                                 Color( GUIConstants.ColorIndex.SCROLLBAR ) );
        }
      }
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      if ( !base.ParseFromXML( elementAsset ) )
      {
        return false;
      }
      if ( elementAsset.HasAttribute( "FullLength" ) )
      {
        Range = GR.Convert.ToI32( elementAsset.Attribute( "FullLength" ) );
      }
      return true;
    }

  }
}
