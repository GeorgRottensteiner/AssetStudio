using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI
{
  public class GUIButton : Component
  {
    public override void Draw( Xtreme.XMRenderer Renderer )
    {
      this.DisplayText( Renderer, 0, 0, Caption, TextAlignment, Color[(int)GUIConstants.eColorIndex.WINDOWTEXT], ClientRect );
      //DisplayText( Renderer );
    }
  }
}
