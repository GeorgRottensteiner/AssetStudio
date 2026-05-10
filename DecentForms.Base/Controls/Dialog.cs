using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DecentForms
{
  [ControlClass( "Dialog" )]
  public class Dialog : Control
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



    public Dialog( GUIManager manager ) : base( manager )
    {
      Style = DecentForms.ComponentStyle.DIALOG_DEFAULT;
    }



    protected override void OnControlEvent( ControlEvent Event )
    {
      base.OnControlEvent( Event );

      switch ( Event.Type )
      {
        case ControlEvent.EventType.RECALC_CLIENT_RECT:
          if ( ( Style & DecentForms.ComponentStyle.DIALOG_SHOW_CAPTION ) == DecentForms.ComponentStyle.DIALOG_SHOW_CAPTION )
          {
            _ClientRect = new GR.Math.Rectangle( 0, CaptionHeight, Width, Height - CaptionHeight );
          }
          break;
      }
    }



    protected override void OnPaintNonClient( ControlRenderer Renderer )
    {
      base.OnPaintNonClient( Renderer );

      if ( ( Style & DecentForms.ComponentStyle.DIALOG_SHOW_CAPTION ) == DecentForms.ComponentStyle.DIALOG_SHOW_CAPTION )
      {
        Renderer.FillRectangle( 0, 0, Width, m_CaptionHeight, Color( ColorIndex.GRADIENTACTIVECAPTION ) );
        Renderer.DrawText( Text, 0, 0, Width, CaptionHeight, TextAlignment.CENTERED_H );
      }
    }


  }
}
