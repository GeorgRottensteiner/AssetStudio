using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUILabel : Component
  {
    public GUILabel()
    {
      VisualFlags = GUIConstants.VisualFlagType.TRANSPARENT_BKGND;
      RecalcClientRect();
    }



    public override void Draw()
    {
      DisplayText( Caption, TextAlignment, Color( GUIConstants.ColorIndex.WINDOWTEXT ), ClientRect );
    }

  }
}
