using System.ComponentModel;
using System.Runtime.InteropServices;



namespace DecentForms
{
  public class Control
  {
    protected bool                  _MouseOver = false;
    protected bool                  _MouseDown = false;

    public bool                     CanBeFocused = true;
    private bool                    _Enabled = true;
    private bool                    _Visible = true;
    private bool                    _Focused = false;
    private string                  _text = "";
    private bool                    _layoutSuspended = false;
    protected bool                  _updateSuspended = false;
    protected bool                  _updateRequired = false;    

    protected int                   _DisplayOffsetX = 0;
    protected int                   _DisplayOffsetY = 0;
    protected int                   _ActualWorkWidth = 0;
    protected int                   _ActualWorkHeight = 0;

    protected int                   _x = 0;
    protected int                   _y = 0;
    protected int                   _Width = 0;
    protected int                   _Height = 0;

    private List<Control>           _controls = new List<Control>();
    private Control?                _parent = null;

    protected GR.Math.Rectangle     _ClientRect = new GR.Math.Rectangle();

    private BorderStyle             _borderStyle = BorderStyle.NONE;

    protected AnchorStyles          _anchor = AnchorStyles.None;



    public IFont? Font
    {
      get; set;
    }



    public Control()
    {
    }



    public event CustomDrawEventHandler?    CustomDraw;
    public event CustomDrawEventHandler?    CustomDrawNonClient;
    public event EventHandler?              LostFocus;
    public event EventHandler?              Destroyed;
    public event ControlEventHandler?       KeyDown;
    public event ControlEventHandler?       KeyPress;
    public event ControlEventHandler?       KeyUp;



    public List<Control> Controls
    {
      get
      {
        return _controls;
      }
    }



    public BorderStyle BorderStyle
    {
      get
      {
        return _borderStyle;
      }
      set
      {
        if ( _borderStyle != value )
        {
          _borderStyle = value;
          Invalidate();
        }
      }
    }



    public AnchorStyles Anchor
    {
      get
      {
        return _anchor;
      }
      set
      {
        if ( _anchor != value )
        {
          _anchor = value;
        }
      }
    }



    public string Text
    {
      get
      {
        return _text;
      }
      set
      {
        if ( _text != value )
        {
          _text = value;
          Invalidate();
        }
      }
    }



    public GR.Math.Rectangle ClientRectangle
    {
      get
      {
        return _ClientRect;
      }
    }



    public GR.Math.Rectangle Bounds
    {
      get
      {
        return new GR.Math.Rectangle( X, Y, Width, Height );
      }
      set
      {
        _x      = value.X;
        _y      = value.Y;
        _Width  = value.Width;
        _Height = value.Height;

        if ( _parent != null )
        {
          _parent.Invalidate();
        }
        Invalidate();
      }
    }



    public GR.Math.Size Size
    {
      get
      {
        return new GR.Math.Size( Width, Height );
      }
      set
      {
        if ( ( Width != value.Width )
        ||   ( Height != value.Height ) )
        {
          Width   = value.Width;
          Height  = value.Height;
          RaiseControlEvent( ControlEvent.EventType.RECALC_CLIENT_RECT );
          Invalidate();
        }
      }
    }



    public GR.Math.Size ClientSize
    {
      get
      {
        return new GR.Math.Size( _ClientRect.Width, _ClientRect.Height );
      }
    }



    private static int BorderWidth( BorderStyle style )
    {
      switch ( style )
      {
        case BorderStyle.NONE:
        default:
          return 0;
        case BorderStyle.RAISED:
        case BorderStyle.SUNKEN:
          return 2;
      }
    }



    private static int BorderHeight( BorderStyle style )
    {
      switch ( style )
      {
        case BorderStyle.NONE:
        default:
          return 0;
        case BorderStyle.RAISED:
        case BorderStyle.SUNKEN:
          return 2;
      }
    }



    public Control? Parent
    {
      get
      {
        return _parent;
      }
      set
      {
        if ( _parent != value )
        {
          _parent = value;
        }
      }
    }



    public int DisplayOffsetX
    {
      get
      {
        return _DisplayOffsetX;
      }
    }



    public int DisplayOffsetY
    {
      get
      {
        return _DisplayOffsetY;
      }
    }



    public bool MouseOver
    {
      get
      {
        return _MouseOver;
      }
    }



    public int X
    {
      get
      {
        return _x;
      }
      set
      {
        _x = value;
      }
    }



    public int Y
    {
      get
      {
        return _y;
      }
      set
      {
        _y = value;
      }
    }



    public int Width
    {
      get
      {
        return _Width;
      }
      set
      {
        _Width = value;
      }
    }



    public int Height
    {
      get
      {
        return _Height;
      }
      set
      {
        _Height = value;
      }
    }



    public bool Enabled
    {
      get
      {
        return _Enabled;
      }
      set
      {
        if ( _Enabled != value )
        {
          _Enabled = value;
          Invalidate();
        }
      }
    }



    public bool Visible
    {
      get
      {
        return _Visible;
      }
      set
      {
        if ( _Visible != value )
        {
          _Visible = value;
          if ( Parent != null )
          {
            Parent.Invalidate();
          }
          Invalidate();
        }
      }
    }



    public void Focus()
    {
      // TODO
    }



    public bool Capture
    {
      set
      {
        // TODO
      }
    }



    public bool Focused
    {
      get
      {
        return _Focused;
      }
      set
      {
        if ( CanBeFocused )
        {
          if ( _Focused != value )
          {
            _Focused = value;
            Invalidate();
          }
        }
      }
    }



    public int ActualWorkWidth
    {
      get
      {
        if ( _ActualWorkWidth == 0 )
        {
          return ClientSize.Width;
        }
        return _ActualWorkWidth;
      }
    }



    public int ActualWorkHeight
    {
      get
      {
        if ( _ActualWorkHeight == 0 )
        {
          return ClientSize.Height;
        }
        return _ActualWorkHeight;
      }
    }



    public bool IsOutside( int X, int Y )
    {
      if ( ( X < 0 )
      ||   ( X >= Width )
      ||   ( Y < 0 )
      ||   ( Y >= Height ) )
      {
        return true;
      }
      return false;
    }



    public bool RaiseControlEvent( ControlEvent Event )
    {
      OnControlEvent( Event );

      return Event.Handled;
    }



    public bool RaiseControlEvent( ControlEvent.EventType Type, int MouseX = -1, int MouseY = -1, uint MouseButtons = 0, int MouseWheelDelta = 0 )
    {
      var newEvent = new ControlEvent()
      {
        Type            = Type,
        MouseX          = MouseX,
        MouseY          = MouseY,
        MouseButtons    = MouseButtons,
        MouseWheelDelta = MouseWheelDelta
      };
      OnControlEvent( newEvent );

      return newEvent.Handled;
    }



    public bool RaiseControlEvent( ControlEvent.EventType Type, Keys Key )
    {
      var newEvent = new ControlEvent()
      {
        Type  = Type,
        Key   = Key
      };

      OnControlEvent( newEvent );

      return newEvent.Handled;
    }



    protected virtual void OnControlEvent( ControlEvent Event )
    {
      switch ( Event.Type )
      {
        case ControlEvent.EventType.FOCUS_LOST:
          if ( _Focused )
          {
            _Focused = false;
            LostFocus?.Invoke( this );
            Invalidate();
          }
          break;
        case ControlEvent.EventType.DESTROYED:
          if ( _parent != null )
          {
            _parent.Controls.Remove( this );
            _parent = null;
          }
          Destroyed?.Invoke( this );
          break;
        case ControlEvent.EventType.SIZE_CHANGED:
          switch ( _borderStyle )
          {
            case BorderStyle.FLAT:
              _ClientRect.X       = 1;
              _ClientRect.Width   = _Width - 2;
              _ClientRect.Y       = 1;
              _ClientRect.Height  = _Height - 2;
              break;
            case BorderStyle.SUNKEN:
            case BorderStyle.RAISED:
              _ClientRect.X       = 2;
              _ClientRect.Width   = _Width - 4;
              _ClientRect.Y       = 2;
              _ClientRect.Height  = _Height - 4;
              break;
            case BorderStyle.NONE:
              _ClientRect.X       = 0;
              _ClientRect.Width   = _Width;
              _ClientRect.Y       = 0;
              _ClientRect.Height  = _Height;
              break;
          }
          break;
        case ControlEvent.EventType.MOUSE_ENTER:
          if ( _MouseDown )
          {
            _MouseDown = false;
            Invalidate();
          }
          break;
        case ControlEvent.EventType.MOUSE_LEAVE:
          if ( _MouseOver )
          {
            _MouseOver = false;
            Invalidate();
          }
          break;
        case ControlEvent.EventType.MOUSE_UPDATE:
          if ( IsOutside( Event.MouseX, Event.MouseY ) )
          {
            if ( _MouseOver )
            {
              _MouseOver = false;
              RaiseControlEvent( ControlEvent.EventType.MOUSE_LEAVE, Event.MouseX, Event.MouseY, Event.MouseButtons );
              Invalidate();
            }
          }
          else
          {
            if ( !_MouseOver )
            {
              _MouseOver = true;
              RaiseControlEvent( ControlEvent.EventType.MOUSE_ENTER, Event.MouseX, Event.MouseY, Event.MouseButtons );
            }
            if ( ( Event.MouseButtons & 1 ) == 1 )
            {
              if ( _MouseOver )
              {
                if ( !_MouseDown )
                {
                  _MouseDown = true;
                  RaiseControlEvent( ControlEvent.EventType.MOUSE_DOWN, Event.MouseX, Event.MouseY, Event.MouseButtons );
                }
              }
            }
          }

          if ( ( Event.MouseButtons & 1 ) == 0 )
          {
            if ( _MouseDown )
            {
              _MouseDown = false;
              RaiseControlEvent( ControlEvent.EventType.MOUSE_UP, Event.MouseX, Event.MouseY, Event.MouseButtons );
            }
          }
          break;
        case ControlEvent.EventType.KEY_DOWN:
          KeyDown?.Invoke( Event ); 
          break;
        case ControlEvent.EventType.KEY_PRESS:
          KeyPress?.Invoke( Event );
          break;
        case ControlEvent.EventType.KEY_UP:
          KeyUp?.Invoke( Event );
          break;
      }
    }



    public void PaintNonClient( ControlRenderer renderer )
    {
      if ( CustomDrawNonClient != null )
      {
        CustomDrawNonClient( renderer );
      }
      else
      {
        OnPaintNonClient( renderer );
      }
    }



    public void Paint( ControlRenderer renderer )
    {
      if ( CustomDraw != null )
      {
        CustomDraw( renderer );
      }
      else
      {
        OnPaint( renderer );
      }
    }



    protected virtual void OnPaintNonClient( ControlRenderer Renderer )
    {
    }



    protected virtual void OnPaint( ControlRenderer Renderer )
    {
    }



    public void Invalidate()
    {
      if ( _updateSuspended )
      {
        _updateRequired = true;
        return;
      }
    }



    public void Invalidate( GR.Math.Rectangle rectangle )
    {
      if ( _updateSuspended )
      {
        // TODO - remember area(s)
        _updateRequired = true;
        return;
      }
      //rectangle.Offset( -_DisplayOffsetX, -_DisplayOffsetY );

      //base.Invalidate( rect );
    }



    public Control? GetNextControl( Control current, bool forward )
    {
      if ( current == null )
      {
        if ( Controls.Count == 0 )
        {
          return null;
        }
        if ( forward )
        {
          return Controls[0];
        }
        return Controls[Controls.Count - 1];  
      }
      // TODO - by tab index!
      int index = Controls.IndexOf( current );
      if ( forward )
      {
        if ( index + 1 < Controls.Count )
        {
          return Controls[index + 1];
        }
      }
      else
      {
        if ( index > 0 )
        {
          return Controls[index - 1];
        }
      }
      return null;
    }



    public void SuspendLayout()
    {
      _layoutSuspended = true;
    }



    public void ResumeLayout()
    {
      if ( _layoutSuspended )
      {
        _layoutSuspended = false;
      }
    }



    public virtual void BeginUpdate()
    {
      _updateSuspended = true;
    }



    public virtual void EndUpate()
    {
      if ( _updateSuspended )
      {
        _updateSuspended = false;
        if ( _updateRequired )
        {
          _updateRequired = false;
          Invalidate();
        }
      }
    }



  }
}
