using System.ComponentModel;

namespace DecentForms
{
  [ControlClass( "MenuBar" )]
  public class MenuBar : Control
  {
    private List<MenuItem>      Items = new List<MenuItem>();



    public MenuBar( GUIManager manager ) : base( manager )
    {
      Flags = ComponentFlagType.TAB_STOP;
    }


    protected override void OnControlEvent( ControlEvent Event )
    {
      switch ( Event.Type )
      {
        case ControlEvent.EventType.MOUSE_DOWN:
          {
            //bool    hitMenu = false;
            int     lineX = ClientRectangle.Width - 18;
            int     menuShowX = 0;


            /*
            if ( ( Menu != null )
            &&   ( hitMenu )
            &&   ( mevent.Button == MouseButtons.Left ) )
            {
              System.Drawing.Point    ptMenu = new Point( menuShowX, Height );

              if ( ptMenu.Y + Menu.Height >= Screen.FromControl( this ).WorkingArea.Height )
              {
                ptMenu = PointToScreen( new Point( menuShowX, -Menu.Height ) );
              }
              Menu.Show( this, ptMenu );
            }
            else*/
            {
              //OnClick();
            }
          }
          break;
      }
      base.OnControlEvent( Event );
    }



    protected override void OnPaint( ControlRenderer Renderer )
    {
      base.OnPaint( Renderer );

    }



  }
}
