using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUIEdit : Component
  {
    public int                  MaxCharacters = 0;
    public string               AllowedCharacters = "";


    public GUIEdit()
    {
      VisualFlags = GUI.GUIConstants.VisualFlagType.SUNKEN_BORDER;
      RecalcClientRect();
    }



    public override void Draw()
    {
      DisplayText( Caption, TextAlignment, Color( GUIConstants.ColorIndex.WINDOWTEXT ), ClientRect );
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      if ( !base.ParseFromXML( elementAsset ) )
      {
        return false;
      }
      if ( elementAsset.HasAttribute( "MaxCharacters" ) )
      {
        MaxCharacters = GR.Convert.ToI32( elementAsset.Attribute( "MaxCharacters" ) );
      }
      if ( elementAsset.HasAttribute( "AllowedCharacters" ) )
      {
        AllowedCharacters = elementAsset.Attribute( "AllowedCharacters" );
      }
      return true;
    }

  }
}
