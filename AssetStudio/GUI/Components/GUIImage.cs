using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUIImage : Component
  {
    public string                     ImageName = "";
    public Xtreme.XMTextureSection    ImageSection = null;



    public GUIImage()
    {
      VisualFlags = GUIConstants.VisualFlagType.TRANSPARENT_BKGND;
    }



    public override void Draw()
    {
      if ( ImageSection != null )
      {
        _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_ALPHA_TEST );
        _currentComponentRenderer.RenderTextureSection2d( _currentComponentRenderOffset.X, _currentComponentRenderOffset.Y, ImageSection, 0xffffffff );
      }
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      if ( !base.ParseFromXML( elementAsset ) )
      {
        return false;
      }

      ImageName = elementAsset.Attribute( "Image" );
      return true;
    }
  }
}
