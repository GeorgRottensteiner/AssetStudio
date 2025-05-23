using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUIDialog : Component
  {
    private int           m_CaptionHeight = 20;



    public int CaptionHeight
    {
      get
      {
        return m_CaptionHeight;
      }
      set
      {
        m_CaptionHeight = value;
        RecalcClientRect();
      }
    }



    public GUIDialog()
    {
      Style = GUIConstants.ComponentStyle.DIALOG_DEFAULT;
    }



    public override void RecalcClientRect()
    {
      base.RecalcClientRect();

      if ( ( Style & GUIConstants.ComponentStyle.DIALOG_SHOW_CAPTION ) == GUIConstants.ComponentStyle.DIALOG_SHOW_CAPTION )
      {
        ClientRect.Offset( 0, CaptionHeight );
        ClientRect.Size = new System.Drawing.Size( ClientRect.Width, ClientRect.Height - CaptionHeight );
      }
    }



    public override void DrawNonClient()
    {
      base.DrawNonClient();

      if ( ( Style & GUIConstants.ComponentStyle.DIALOG_SHOW_CAPTION ) == GUIConstants.ComponentStyle.DIALOG_SHOW_CAPTION )
      {
        DisplayText( Caption, GUIConstants.AlignmentFlagType.CENTER, Color( GUIConstants.ColorIndex.CAPTIONTEXT ), new System.Drawing.Rectangle( 0, 0, Width, CaptionHeight ) );
      }
    }


  }
}
