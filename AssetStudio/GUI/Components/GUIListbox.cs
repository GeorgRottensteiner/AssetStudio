using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUIListbox : Component
  {
    public int                ItemWidth = 0;
    public int                ItemHeight = 12;



    public GUIListbox()
    {
      VisualFlags = GUI.GUIConstants.VisualFlagType.SUNKEN_BORDER;
      Style = GUIConstants.ComponentStyle.LISTBOX_DEFAULT;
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
      if ( elementAsset.HasAttribute( "ItemWidth" ) )
      {
        ItemWidth = GR.Convert.ToI32( elementAsset.Attribute( "ItemWidth" ) );
      }
      if ( elementAsset.HasAttribute( "ItemHeight" ) )
      {
        ItemHeight = GR.Convert.ToI32( elementAsset.Attribute( "ItemHeight" ) );
      }
      return true;
    }

  }
}
