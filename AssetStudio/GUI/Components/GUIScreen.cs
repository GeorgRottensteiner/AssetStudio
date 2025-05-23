using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUIScreen : Component
  {
    public string                       ImageName = "";
    public Xtreme.XMTexture             Image = null;



    public GUIScreen()
    {
      VisualFlags = GUIConstants.VisualFlagType.TRANSPARENT_BKGND;
    }



    public override void DrawNonClient()
    {
      if ( Image != null )
      {
        Xtreme.XMTextureSection   ts = new Xtreme.XMTextureSection( Image, 0, 0, Image.ImageSourceWidth, Image.ImageSourceHeight, 0 );

        _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_FLAT );
        _currentComponentRenderer.RenderTextureSection2d( _currentComponentRenderOffset.X, _currentComponentRenderOffset.Y, ts, 0xffffffff );
      }
      base.DrawNonClient();
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      ImageName = elementAsset.Attribute( "Image" );
      return base.ParseFromXML( elementAsset );
    }

  }
}
