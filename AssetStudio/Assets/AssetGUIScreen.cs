using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.Assets
{
  public class AssetGUIScreen : AssetItem
  {
    public GUI.Component        Screen = new GUI.Component();

    public AssetGUIScreen()
    {
      m_Type = AssetType.GUI_SCREEN;
    }

    public override void Display( Xtreme.XMRenderer Renderer )
    {
      Screen.Display( Renderer );
    }

    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      return true;
    }
  }
}
