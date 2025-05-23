namespace DecentForms
{
  public class TextBox : Control
  {
    public TextBox()
    {
      //AccessibleRole = AccessibleRole.PushButton;
    }

    private int                     _SelectionAnchor  = -1;
    private int                     _CaretPos         = -1;



    protected override void OnControlEvent( ControlEvent Event )
    {
      switch ( Event.Type )
      {
        case ControlEvent.EventType.FOCUS_LOST:
          Invalidate();
          break;
        case ControlEvent.EventType.FOCUSED:
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_ENTER:
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_LEAVE:
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_DOWN:
          if ( CanBeFocused )
          {
            Focus();
          }
          Capture = true;
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_UP:
          Capture = false;
          Invalidate();
          break;
        case ControlEvent.EventType.KEY_DOWN:
          break;
        case ControlEvent.EventType.KEY_UP:
          break;
      }
      base.OnControlEvent( Event );
    }



    protected override void OnPaint( ControlRenderer Renderer )
    {
      Renderer.DrawText( Text, ClientRectangle.X, ClientRectangle.Y, ClientSize.Width, ClientSize.Height, TextAlignment.LEFT | TextAlignment.CENTERED_V, 0xff000000 );
    }



    public void SelectAll()
    {
      if ( ( _SelectionAnchor != 0 )
      ||   ( _CaretPos != Text.Length ) )
      {
        _SelectionAnchor  = 0;
        _CaretPos         = Text.Length;
        Invalidate();
      }
    }



  }
}