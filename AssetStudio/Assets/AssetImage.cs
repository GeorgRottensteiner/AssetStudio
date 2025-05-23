using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.Assets
{
  public class AssetImage : AssetItem
  {
    public string             Filename = "";
    public Xtreme.XMTexture   Texture = null;
    public UInt32             Colorkey = 0;

    public AssetImage()
    {
      m_Type = AssetType.IMAGE;
    }

    public override void Display( Xtreme.XMRenderer Renderer )
    {
      if ( Texture != null )
      {
        Renderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );
        Renderer.SetTexture( 0, Texture );
        Renderer.RenderQuad2d( 0, 0, Texture.ImageSourceWidth, Texture.ImageSourceHeight, 
                               0.0f, 0.0f, 
                               1.0f * Texture.ImageSourceWidth / Texture.SurfaceWidth, 0.0f,
                               0.0f, 1.0f * Texture.ImageSourceHeight / Texture.SurfaceHeight,
                               1.0f * Texture.ImageSourceWidth / Texture.SurfaceWidth, 1.0f * Texture.ImageSourceHeight / Texture.SurfaceHeight, 0xffffffff );
      }
    }

    public override bool LoadResource( Xtreme.XMRenderer Renderer )
    {
      Texture = Renderer.LoadTexture( m_Project.BasePath + "\\" + Filename, Colorkey );
      return true;
    }

    public override bool UnloadResource( Xtreme.XMRenderer Renderer )
    {
      Renderer.DestroyTexture( Texture );
      Texture = null;
      return true;
    }

    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      Filename = elementAsset.Attribute( "File" );
      Colorkey = GR.Convert.ToU32( elementAsset.Attribute( "ColorKey" ), 16 );
      return true;
    }
  }
}
