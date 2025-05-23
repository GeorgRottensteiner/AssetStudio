using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.Assets
{
  public class AssetImageSection : AssetItem
  {
    public string             AssetImageName = "";
    public int                X = 0;
    public int                Y = 0;
    public int                Width = 0;
    public int                Height = 0;
    public UInt32             TSFlags = 0;
    public AssetImage         AssetImage = null;

    public AssetImageSection()
    {
      m_Type = AssetType.IMAGE_SECTION;
    }

    public override void Display( Xtreme.XMRenderer Renderer )
    {
      if ( AssetImage != null )
      {
        Renderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );
        Renderer.SetTexture( 0, AssetImage.Texture );

        // TODO - Flags
        Renderer.RenderQuad2d( 0, 0, Width, Height,
                               (float)X / AssetImage.Texture.SurfaceWidth, (float)Y / AssetImage.Texture.SurfaceHeight,
                               (float)( X + Width ) / AssetImage.Texture.SurfaceWidth, (float)Y / AssetImage.Texture.SurfaceHeight,
                               (float)X / AssetImage.Texture.SurfaceWidth, (float)( Y + Height ) / AssetImage.Texture.SurfaceHeight,
                               (float)( X + Width ) / AssetImage.Texture.SurfaceWidth, (float)( Y + Height ) / AssetImage.Texture.SurfaceHeight, 0xffffffff );
      }
    }

    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      // <ImageSection Image="GUI.Back" X="0" Y="0" W="256" H="256" Flags="0" Name="GUI.Back" />
      AssetImageName = elementAsset.Attribute( "Image" );
      X = GR.Convert.ToI32( elementAsset.Attribute( "X" ) );
      Y = GR.Convert.ToI32( elementAsset.Attribute( "Y" ) );
      Width = GR.Convert.ToI32( elementAsset.Attribute( "W" ) );
      Height = GR.Convert.ToI32( elementAsset.Attribute( "H" ) );
      TSFlags = GR.Convert.ToU32( elementAsset.Attribute( "Flags" ), 16 );

      AssetImage = (Assets.AssetImage)m_Project.FindAsset( AssetType.IMAGE, AssetImageName );
      return true;
    }
  }
}
