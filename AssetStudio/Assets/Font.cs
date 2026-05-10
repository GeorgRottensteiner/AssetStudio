using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.Assets
{
  public class Font : Item
  {
    public string             Filename = "";
    public UInt32             Colorkey = 0;
    public UInt32             LoadFlags = 0;
    public Xtreme.XMFont      XFont = null;

    public Font()
    {
      m_Type = AssetType.FONT;
      m_DisplayType = AssetDisplayType.ACCELLERATED;
    }

    public override void Display( RenderContext Context, Xtreme.XMMatrix MatParent )
    {
      if ( XFont != null )
      {
        Context.Renderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );
        Context.Renderer.SetState( Xtreme.RenderState.RS_LIGHTING, Xtreme.RenderStateValue.RSV_DISABLE );
        Context.Renderer.RenderText2d( XFont, 0, 0, "Hallo Welt", 0xffffffff );
      }
    }



    public override bool LoadResource( Xtreme.XMRenderer Renderer )
    {
      if ( ( LoadFlags & ( (uint)Xtreme.FontLoadFlags.FLF_SQUARED | (uint)Xtreme.FontLoadFlags.FLF_SQUARED_ONE_FONT ) ) != 0 )
      {
        XFont = Renderer.LoadFontSquare( Project.Path( Filename ), LoadFlags );
      }
      else
      {
        XFont = Renderer.LoadFont( Project.Path( Filename ), Colorkey );
      }
      
      return true;
    }



    public override bool UnloadResource( Xtreme.XMRenderer Renderer )
    {
      Renderer.DestroyFont( XFont );
      XFont = null;
      return true;
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      Filename = elementAsset.Attribute( "File" );
      Colorkey = GR.Convert.ToU32( elementAsset.Attribute( "ColorKey" ), 16 );
      LoadFlags = GR.Convert.ToU32( elementAsset.Attribute( "LoadFlags" ), 16 );
      return true;
    }



    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlImage = new GR.Strings.XMLElement( "Font" );

      xmlImage.AddAttribute( "ColorKey", Colorkey.ToString( "X8" ) );
      xmlImage.AddAttribute( "LoadFlags", LoadFlags.ToString( "X8" ) );
      xmlImage.AddAttribute( "File", Filename );
      xmlImage.AddAttribute( "Name", Name );

      return xmlImage;
    }
  }
}
