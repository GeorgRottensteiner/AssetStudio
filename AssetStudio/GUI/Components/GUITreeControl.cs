using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUITreeControl : Component
  {
    public GUITreeControl()
    {
      VisualFlags = GUI.GUIConstants.VisualFlagType.SUNKEN_BORDER;
    }



    public override void Draw()
    {
      DisplayText( Caption, TextAlignment, Color( GUIConstants.ColorIndex.WINDOWTEXT ), ClientRect );
    }

  }
}
