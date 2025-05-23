using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUICombobox : Component
  {
    public GUICombobox()
    {
      VisualFlags = GUI.GUIConstants.VisualFlagType.SUNKEN_BORDER;
      RecalcClientRect();
    }



    public override void Draw()
    {
      var rcClient = ClientRect;
      var rect = new System.Drawing.Rectangle( rcClient.Right - 20, 0, 20, rcClient.Height );

      rect = ClientToScreen( rect );

      _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
      DrawEdge( GUIConstants.VisualFlagType.RAISED_BORDER, rect, true );
      DisplayText( Caption, TextAlignment, Color( GUIConstants.ColorIndex.WINDOWTEXT ), ClientRect );
    }

  }
}
