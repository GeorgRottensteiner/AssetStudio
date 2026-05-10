using System.Runtime.InteropServices;



namespace DecentForms.WinForms
{
  public class ControlWF : Control
  {
    private int                 _AccumulatedMouseWheelDelta = 0;

    private FormsBaseControl    _nativeControl = new FormsBaseControl();



    public ControlWF( GUIManager manager ) : base( manager )
    {
      _nativeControl.TextChanged  += OnTextChanged;
      _nativeControl.Paint        += OnPaint;
      _nativeControl.MouseDown    += OnMouseDown;
      _nativeControl.MouseUp      += OnMouseUp;
      _nativeControl.MouseMove    += OnMouseMove;
      _nativeControl.MouseClick   += OnMouseClick;
      _nativeControl.MouseDoubleClick += OnMouseDoubleClick;
      _nativeControl.MouseEnter   += OnMouseEnter;
      _nativeControl.MouseLeave   += OnMouseLeave;
      _nativeControl.MouseWheel   += OnMouseWheel;
      _nativeControl.KeyDown      += OnKeyDown;
      _nativeControl.KeyUp        += OnKeyUp;
      _nativeControl.KeyPress     += OnKeyPress;
      _nativeControl.GotFocus     += OnGotFocus;
      _nativeControl.LostFocus    += OnLostFocus;

      _nativeControl.HandleDestroyed += _nativeControl_HandleDestroyed;
    }



    private void OnMouseLeave( object? sender, EventArgs e )
    {
      RaiseControlEvent( ControlEvent.EventType.MOUSE_LEAVE );
    }



    private void OnMouseEnter( object? sender, EventArgs e )
    {
      RaiseControlEvent( ControlEvent.EventType.MOUSE_ENTER );
    }



    private void _nativeControl_HandleDestroyed( object? sender, EventArgs e )
    {
      RaiseControlEvent( ControlEvent.EventType.DESTROYED );
    }



    protected void OnTextChanged( object? sender, EventArgs e )
    {
      _nativeControl.Invalidate();
    }



    protected void OnPaint( object? sender, PaintEventArgs e )
    {
      var renderer = new ControlRendererWF( e.Graphics );
      renderer.RenderFullControl( this );
    }



    protected void OnMouseDown( object? sender, MouseEventArgs e )
    {
      if ( !_MouseDown )
      {
        _MouseDown = true;
        RaiseControlEvent( ControlEvent.EventType.MOUSE_DOWN, e.X, e.Y, ToButtonBitMask( e.Button ) );
      }
    }



    protected void OnMouseUp( object? sender, MouseEventArgs e )
    {
      if ( _MouseDown )
      {
        _MouseDown = false;
        RaiseControlEvent( ControlEvent.EventType.MOUSE_UP, e.X, e.Y, ToButtonBitMask( e.Button ) );
      }
    }



    protected void OnMouseClick( object? sender, MouseEventArgs e )
    {
      RaiseControlEvent( ControlEvent.EventType.MOUSE_UPDATE, e.X, e.Y, ToButtonBitMask( e.Button ) );
    }



    protected void OnMouseDoubleClick( object? sender, MouseEventArgs e )
    {
      RaiseControlEvent( ControlEvent.EventType.MOUSE_DOUBLE_CLICK, e.X, e.Y, ToButtonBitMask( e.Button ) );
    }



    protected void OnMouseMove( object? sender, MouseEventArgs e )
    {
      RaiseControlEvent( ControlEvent.EventType.MOUSE_UPDATE, e.X, e.Y, ToButtonBitMask( e.Button ) );
    }


    protected void OnKeyDown( object? sender, KeyEventArgs e )
    {
      e.Handled = RaiseControlEvent( ControlEvent.EventType.KEY_DOWN, (Keys)e.KeyValue );
    }



    protected void OnKeyUp( object? sender, KeyEventArgs e )
    {
      e.Handled = RaiseControlEvent( ControlEvent.EventType.KEY_UP, (Keys)e.KeyValue );
    }



    protected void OnKeyPress( object? sender, KeyPressEventArgs e )
    {
      e.Handled = RaiseControlEvent( ControlEvent.EventType.KEY_PRESS, (Keys)e.KeyChar );
    }



    protected void OnGotFocus( object? sender, EventArgs e )
    {
      RaiseControlEvent( ControlEvent.EventType.FOCUSED );
    }



    protected void OnLostFocus( object? sender, EventArgs e )
    {
      RaiseControlEvent( ControlEvent.EventType.FOCUS_LOST );
    }



    // TODO !?!?
    protected bool IsInputKey( System.Windows.Forms.Keys keyData )
    {
      return true;
    }



    /*
    protected override bool IsInputKey( Keys keyData )
    {
      if ( ( keyData == Keys.Tab )
      ||   ( keyData == Keys.Escape )   // escape here, without that CancelButtons do not work!
      ||   ( keyData == ( Keys.Shift | Keys.Tab ) ) )
      {
        return false;
      }
      return true;
    }*/



    protected void OnMouseWheel( object? sender, MouseEventArgs e )
    {
      _AccumulatedMouseWheelDelta += e.Delta;

      while ( _AccumulatedMouseWheelDelta >= SystemInformation.MouseWheelScrollDelta )
      {
        RaiseControlEvent( ControlEvent.EventType.MOUSE_WHEEL, e.X, e.Y, (uint)e.Button, 1 );
        _AccumulatedMouseWheelDelta -= SystemInformation.MouseWheelScrollDelta;
      }
      while ( _AccumulatedMouseWheelDelta <= -SystemInformation.MouseWheelScrollDelta )
      {
        RaiseControlEvent( ControlEvent.EventType.MOUSE_WHEEL, e.X, e.Y, (uint)e.Button, -1 );
        _AccumulatedMouseWheelDelta += SystemInformation.MouseWheelScrollDelta;
      }

      // do not pass wheel event to parent
      var handledEvent = (HandledMouseEventArgs)e;

      handledEvent.Handled = true;
    }



    private MouseButtons ToMouseButtons( uint MouseButtons )
    {
      MouseButtons buttons = 0;

      if ( ( MouseButtons & 1 ) != 0 )
      {
        buttons |= System.Windows.Forms.MouseButtons.Left;
      }
      if ( ( MouseButtons & 2 ) != 0 )
      {
        buttons |= System.Windows.Forms.MouseButtons.Right;
      }
      if ( ( MouseButtons & 4 ) != 0 )
      {
        buttons |= System.Windows.Forms.MouseButtons.Middle;
      }

      return buttons;
    }



    private uint ToButtonBitMask( MouseButtons Button )
    {
      uint  mask = 0;

      if ( ( Button & MouseButtons.Left ) == MouseButtons.Left )
      {
        mask |= 1;
      }
      if ( ( Button & MouseButtons.Right ) == MouseButtons.Right )
      {
        mask |= 2;
      }
      if ( ( Button & MouseButtons.Middle ) == MouseButtons.Middle )
      {
        mask |= 4;
      }
      return mask;
    }



    protected bool IsInputKey( Keys keyData )
    {
      return true;
    }



  }
}
