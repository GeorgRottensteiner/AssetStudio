using System.ComponentModel;

namespace DecentForms
{
  [ControlClass( "MenuButton" )]
  public class MenuButton : Button
  {
    private bool _ShowDropDownArrow = true;
    private bool _ShowSplitBar      = false;



    public MenuButton( GUIManager manager ) : base( manager )
    {
      Flags = ComponentFlagType.TAB_STOP;
    }


    /*
    [DefaultValue( null )]
    public ContextMenuStrip Menu
    {
      get;
      set;
    }*/



    [DefaultValue( true )]
    public bool ShowDropDownArrow
    {
      get
      {
        return _ShowDropDownArrow;
      }
      set
      {
        if ( _ShowDropDownArrow != value )
        {
          _ShowDropDownArrow = value;
          Invalidate();
        }
      }
    }



    [DefaultValue( false )]
    public bool ShowSplitBar
    {
      get
      {
        return _ShowSplitBar;
      }
      set
      {
        if ( _ShowSplitBar != value )
        {
          _ShowSplitBar = value;
          Invalidate();
        }
      }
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

            if ( ShowSplitBar )
            {
              if ( Event.MouseX >= lineX )
              {
                //hitMenu = true;
                menuShowX = lineX;
              }
            }
            else
            {
              //hitMenu = true;
            }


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
              OnClick();
            }
          }
          break;
      }
      base.OnControlEvent( Event );
    }



    protected override void OnPaint( ControlRenderer Renderer )
    {
      base.OnPaint( Renderer );

      int arrowX = ClientRectangle.Width - 14;
      int arrowY = ClientRectangle.Height / 2 - 1;

      if ( ShowDropDownArrow )
      {
        Renderer.DrawImage( GUIManager.GetSystemImage( SystemImage.ARROW_DOWN )!, arrowX, arrowY );//, 8, 4, Enabled );
      }

      if ( ShowSplitBar )
      {
        // Draw a dashed separator on the left of the arrow
        int lineX = ClientRectangle.Width - 18;
        int lineYFrom = 4;
        int lineYTo = ClientRectangle.Height - 5;

        Renderer.DrawLine( lineX, lineYFrom, lineX, lineYTo, Renderer.DarkenColor( ControlRenderer.ColorControlBackground ) );
      }
    }



  }
}
