using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUIButton : Component
  {
    public GUIButton()
    {
      Style = GUIConstants.ComponentStyle.BUTTON_DEFAULT;
      TextAlignment = GUIConstants.AlignmentFlagType.CENTER | GUIConstants.AlignmentFlagType.VCENTER;
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      if ( !base.ParseFromXML( elementAsset ) )
      {
        return false;
      }
      if ( ( Style & GUIConstants.ComponentStyle.BUTTON_NO_BORDER ) != 0 )
      {
        VisualFlags &= ~GUIConstants.VisualFlagType.RAISED_BORDER;
        VisualFlags &= ~GUIConstants.VisualFlagType.FLAT_BORDER;
        VisualFlags &= ~GUIConstants.VisualFlagType.SUNKEN_BORDER;
      }
      return true;
    }



    public override void Draw()
    {
      if ( CustomSection( GUIConstants.CustomTextureSections.BUTTON ) != null )
      {
        _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );
        _currentComponentRenderer.RenderTextureSection2d( _currentComponentRenderOffset.X, _currentComponentRenderOffset.Y, CustomSection( GUIConstants.CustomTextureSections.BUTTON ), 0xffffffff );
      }
      DisplayText( Caption, TextAlignment, Color( GUIConstants.ColorIndex.BTNTEXT ), ClientRect );
    }
  }
}
