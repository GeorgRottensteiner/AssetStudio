using GR.Strings;
using Microsoft.VisualBasic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;



namespace DecentForms
{
  public partial class Control
  {
    protected uint                  _ID = 0;

    protected bool                  _MouseOver = false;
    protected bool                  _MouseDown = false;

    public bool                     CanBeFocused = true;
    public bool                     IsHiddenInDesigner = false;
    private bool                    _Enabled = true;
    private bool                    _Visible = true;
    private bool                    _Focused = false;
    private string                  _text = "";
    private int                     _layoutSuspendedCount = 0;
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

    protected string                _Name = ""; 
    protected TextAlignment         _textAlignment = TextAlignment.LEFT;

    protected int                   _hottipID = -1;
    protected string                _hottipText = "";

    protected ComponentStyle        _style = 0;
    protected ComponentFlagType     _flags = 0;
    protected VisualFlagType        _visualFlags = VisualFlagType.DEFAULT;

    private CursorType              _cursor = CursorType.DEFAULT;

    private ControlCollection       _controls;
    private Control?                _parent = null;

    protected GR.Math.Rectangle     _ClientRect = new GR.Math.Rectangle();

    private BorderStyle             _borderStyle = BorderStyle.NONE;

    protected AnchorStyles          _anchor = AnchorStyles.TOP | AnchorStyles.LEFT;

    private uint[]                  _Color = new uint[(int)ColorIndex.LAST_ENTRY];
    private bool[]                  _ColorIsCustom = new bool[(int)ColorIndex.LAST_ENTRY];

    public string[]                 TextureSectionNames = new string[(int)DecentForms.SectionType.EDGE_LAST_ENTRY];
    public IImage[]                 TextureSection = new IImage[(int)SectionType.EDGE_LAST_ENTRY];

    private Dictionary<CustomTextureSections, string>   _CustomTextureSectionNames = new Dictionary<CustomTextureSections, string>();
    private Dictionary<CustomTextureSections, IImage?>  _CustomTextureSections = new Dictionary<CustomTextureSections, IImage?>();

    public GUIManager               GUIManager;



    public string                   FontName { get; set; } = "";

    private IFont?                 _Font = null;
    private DockStyle              _dock = DockStyle.NONE;

    private Point                  _initialOffsetsUL = new Point( -32767, -32767 );
    private Point                  _initialOffsetsLR = new Point( -32767, -32767 );
    // store percentage as integer values to avoid rounding issues when resizing parent
    private int                     _initialPercentageOffsetXNominator = 0;
    private int                     _initialPercentageOffsetXDenominator = 1;
    private int                     _initialPercentageOffsetYNominator = 0;
    private int                     _initialPercentageOffsetYDenominator = 1;



    public IFont? Font 
    {
      get
      {
        if ( _Font == null )
        {
          return GUIManager?.NoFontDefinedFallbackFont;
        }
        return _Font;
      }
      set
      {
        _Font = value;
        Invalidate();
      }
    }



    public Control( GUIManager manager )
    {
      _controls   = new ControlCollection( this );
      GUIManager  = manager;
    }



    public event CustomDrawEventHandler?    CustomDraw;
    public event CustomDrawEventHandler?    CustomDrawNonClient;
    public event EventHandler?              LostFocus;
    public event EventHandler?              Destroyed;
    public event ControlEventHandler?       KeyDown;
    public event ControlEventHandler?       KeyPress;
    public event ControlEventHandler?       KeyUp;



    public ControlCollection Controls
    {
      get
      {
        return _controls;
      }
    }



    public DockStyle Dock
    {
      get
      {
        return _dock;
      }
      set
      {
        if ( _dock != value )
        {
          _dock = value;
          if ( _dock != DockStyle.NONE )
          {
            ApplyDockAndAnchor();
          }
          Invalidate();
        }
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



    public string? CustomTextureSectionName( CustomTextureSections section )
    {
      if ( !_CustomTextureSectionNames.TryGetValue( section, out string? value ) )
      {
        return "";
      }
      return value;
    }



    public void SetCustomTextureSectionName( CustomTextureSections section, string name )
    {
      _CustomTextureSectionNames[section] = name;
    }



    public void RemoveCustomTextureSectionName( CustomTextureSections section )
    {
      _CustomTextureSectionNames.Remove( section );
    }



    public IImage? CustomTextureSection( CustomTextureSections section )
    {
      if ( !_CustomTextureSections.TryGetValue( section, out IImage? value ) )
      {
        return null;
      }
      return value;
    }



    public void SetCustomTextureSection( CustomTextureSections section, IImage? image )
    {
      _CustomTextureSections[section] = image;
    }



    public void RemoveCustomTextureSection( CustomTextureSections section )
    {
      _CustomTextureSections.Remove( section );
    }



    public VisualFlagType VisualFlags
    {
      get
      {
        return _visualFlags;
      }
      set
      {
        if ( _visualFlags != value )
        {
          _visualFlags = value;
          Invalidate();
        }
      }
    }



    public ComponentStyle Style
    {
      get
      {
        return _style;
      }
      set
      {
        if ( _style != value )
        {
          _style = value;
          RaiseControlEvent( ControlEvent.EventType.STYLE_CHANGED );
          Invalidate();
        }
      }
    }



    public ComponentFlagType Flags
    {
      get
      {
        return _flags;
      }
      set
      {
        if ( _flags != value )
        {
          _flags = value;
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



    public TextAlignment TextAlignment
    {
      get
      {
        return _textAlignment;
      }
      set
      {
        if ( _textAlignment != value )
        {
          _textAlignment = value;
          Invalidate();
        }
      }
    }



    public uint ID
    {
      get
      {
        return _ID;
      }
      set
      {
        if ( _ID != value )
        {
          _ID = value;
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
    


    public string DefaultEventScript { get; set; } = "";
    public string UserText { get; set; } = "";
    public string CustomClass { get; set; } = "";
    public long UserData { get; set; } = 0;



    public string HotTipText
    {
      get
      {
        return _hottipText;
      }
      set
      {
        if ( _hottipText != value )
        {
          _hottipText = value;
          Invalidate();
        }
      }
    }



    public int HotTipID
    {
      get
      {
        return _hottipID;
      }
      set
      {
        if ( _hottipID != value )
        {
          _hottipID = value;
          Invalidate();
        }
      }
    }



    public string Name
    {
      get
      {
        return _Name;
      }
      set
      {
        if ( _Name != value )
        {
          _Name = value;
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
        bool  anyChanges =
            ( _x != value.X )
        ||  ( _y != value.Y )
        ||  ( _Width != value.Width )
        ||  ( _Height != value.Height );
        _x      = value.X;
        _y      = value.Y;
        _Width  = value.Width;
        _Height = value.Height;
        if ( anyChanges )
        {
          RaiseControlEvent( ControlEvent.EventType.SIZE_CHANGED );
        }

        if ( _parent != null )
        {
          _parent.Invalidate();
        }
        Invalidate();
      }
    }



    public void ClientToScreen( ref int X, ref int Y )
    {
      if ( Parent != null )
      {
        Parent.ClientToScreen( ref X, ref Y );
      }
      X += ClientRectangle.X + this.X;
      Y += ClientRectangle.Y + this.Y;
    }



    public void ScreenToClient( ref int X, ref int Y )
    {
      if ( Parent != null )
      {
        Parent.ScreenToClient( ref X, ref Y );
      }
      X -= ClientRectangle.X + this.X;
      Y -= ClientRectangle.Y + this.Y;
    }



    /// <summary>
    /// returns position in screen coordinates, taking parent into account
    /// </summary>
    public GR.Math.Point Location
    {
      get
      {
        int x = X;
        int y = Y;
        if ( Parent != null )
        {
          Parent.ClientToScreen( ref x, ref y );
        }
        return new GR.Math.Point( x, y );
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
          RaiseControlEvent( ControlEvent.EventType.SIZE_CHANGED );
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



    public void RecalcClientRect()
    {
      RaiseControlEvent( ControlEvent.EventType.RECALC_CLIENT_RECT );
    }



    public virtual bool IsInsideComponent( int X, int Y )
    {
      // default rectangular
      if ( ( X < 0 )
      ||   ( X >= Width )
      ||   ( Y < 0 )
      ||   ( Y >= Height ) )
      {
        return false;
      }
      return true;
    }



    public virtual Control? ComponentAt( int X, int Y )
    {
      if ( !IsInsideComponent( X, Y ) )
      {
        return null;
      }
      for ( int i = 0; i < Controls.Count; i++ )
      {
        var child = Controls[Controls.Count - 1 - i];
        if ( !child.Visible )
        {
          continue;
        }

        var childHit = child.ComponentAt( X - ClientRectangle.X - child.X, Y - ClientRectangle.Y - child.Y );
        if ( childHit != null )
        {
          return childHit;
        }
      }
      return this;
    }



    public IImage? Section( DecentForms.SectionType Type )
    {
      if ( TextureSection[(int)Type] != null )
      {
        return TextureSection[(int)Type];
      }
      /*
      if ( TextureSectionNames[(int)Type] == Constants.ASSET_NONE )
      {
        // explicit none
        return null;
      }*/

      if ( GUIManager == null )
      {
        return null;
      }
      return GUIManager.TextureSection[(int)Type];
    }



    public IImage? CustomSection( DecentForms.CustomTextureSections Section )
    {
      if ( _CustomTextureSections.TryGetValue( Section, out IImage? image ) )
      {
        return image;
      }
      if ( GUIManager == null )
      {
        return null;
      }
      return GUIManager.CustomTextureSection( Section );
    }



    public IImage? DirectCustomSection( DecentForms.CustomTextureSections Section )
    {
      if ( _CustomTextureSections.TryGetValue( Section, out IImage? image ) )
      {
        return image;
      }
      return null;
    }




    public virtual int EdgeWidth( DecentForms.VisualFlagType visualFlags )
    {
      if ( ( visualFlags & ( DecentForms.VisualFlagType.SUNKEN_BORDER | DecentForms.VisualFlagType.FLAT_BORDER | DecentForms.VisualFlagType.RAISED_BORDER ) ) == 0 )
      {
        return 0;
      }

      IImage? sectionL = null;
      IImage? sectionR = null;

      if ( ( visualFlags & DecentForms.VisualFlagType.RAISED_BORDER ) != 0 )
      {
        sectionL = Section( DecentForms.SectionType.EDGE_LEFT );
        sectionR = Section( DecentForms.SectionType.EDGE_RIGHT );
      }
      else if ( ( visualFlags & DecentForms.VisualFlagType.SUNKEN_BORDER ) != 0 )
      {
        sectionL = Section( DecentForms.SectionType.SUNKEN_EDGE_LEFT );
        sectionR = Section( DecentForms.SectionType.SUNKEN_EDGE_RIGHT );
      }

      if ( ( sectionL == null )
      &&   ( sectionR == null ) )
      {
        if ( ( ( visualFlags & DecentForms.VisualFlagType.RAISED_BORDER ) != 0 )
        ||   ( ( visualFlags & DecentForms.VisualFlagType.SUNKEN_BORDER ) != 0 ) )
        {
          return 2;
        }
        else if ( ( visualFlags & DecentForms.VisualFlagType.FLAT_BORDER ) != 0 )
        {
          return 1;
        }
        return 0;
      }
      if ( sectionL == null )
      {
        return sectionR!.Width;
      }
      else if ( sectionR == null )
      {
        return sectionL.Width;
      }
      return Math.Max( sectionL.Width, sectionR.Width );
    }



    public virtual int EdgeHeight( DecentForms.VisualFlagType EdgeType )
    {
      if ( ( VisualFlags & ( DecentForms.VisualFlagType.SUNKEN_BORDER | DecentForms.VisualFlagType.FLAT_BORDER | DecentForms.VisualFlagType.RAISED_BORDER ) ) == 0 )
      {
        return 0;
      }
      IImage? sectionT = null;
      IImage? sectionB = null;

      if ( ( VisualFlags & DecentForms.VisualFlagType.RAISED_BORDER ) != 0 )
      {
        sectionT = Section( DecentForms.SectionType.EDGE_TOP );
        sectionB = Section( DecentForms.SectionType.EDGE_BOTTOM );
      }
      else if ( ( VisualFlags & DecentForms.VisualFlagType.SUNKEN_BORDER ) != 0 )
      {
        sectionT = Section( DecentForms.SectionType.SUNKEN_EDGE_TOP );
        sectionB = Section( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM );
      }
      if ( ( sectionT == null )
      &&   ( sectionB == null ) )
      {
        if ( ( ( VisualFlags & DecentForms.VisualFlagType.RAISED_BORDER ) != 0 )
        ||   ( ( VisualFlags & DecentForms.VisualFlagType.SUNKEN_BORDER ) != 0 ) )
        {
          return 2;
        }
        else if ( ( VisualFlags & DecentForms.VisualFlagType.FLAT_BORDER ) != 0 )
        {
          return 1;
        }
        return 0;
      }
      if ( sectionT == null )
      {
        return sectionB!.Height;
      }
      else if ( sectionB == null )
      {
        return sectionT.Height;
      }
      return Math.Max( sectionT.Height, sectionB.Height );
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
        if ( _x != value )
        {
          _x = value;
          Invalidate();
        }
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
        if ( _y != value )
        {
          _y = value;
          Invalidate();
        }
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
        if ( _Width != value )
        {
          _Width = value;
          RaiseControlEvent( ControlEvent.EventType.SIZE_CHANGED );
          Invalidate();
        }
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
        if ( _Height != value )
        {
          _Height = value;
          RaiseControlEvent( ControlEvent.EventType.SIZE_CHANGED );
          Invalidate();
        }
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
        MouseWheelDelta = MouseWheelDelta,
        Control         = this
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
          RaiseControlEvent( ControlEvent.EventType.RECALC_CLIENT_RECT );
          ApplyDockAndAnchor();
          break;
        case ControlEvent.EventType.RECALC_CLIENT_RECT:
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
        case ControlEvent.EventType.APPLY_LAYOUT:
          ApplyDockAndAnchor();
          break;
      }
    }



    private void ApplyDockAndAnchor()
    {
      if ( _layoutSuspendedCount > 0 )
      {
        return;
      }

      SuspendLayout();

      var parent = Parent;
      if ( parent != null )
      {
        var parentRect = parent.ClientRectangle;

        // store anchor offsets
        if ( _initialOffsetsUL.X == -32767 )
        {
          // not stored yet
          UpdateAnchorOffsets();
        }

        switch ( _dock )
        {
          case DockStyle.TOP:
            X = 0;
            Y = 0;
            Size = new GR.Math.Size( parentRect.Width, Height );
            break;
          case DockStyle.BOTTOM:
            X = 0;
            Y = parentRect.Height - Height;
            Size = new GR.Math.Size( parentRect.Width, Height );
            break;
          case DockStyle.LEFT:
            X = 0;
            Y = 0;
            Size = new GR.Math.Size( Width, parentRect.Height );
            break;
          case DockStyle.RIGHT:
            X = parentRect.Width - Width;
            Y = 0;
            Size = new GR.Math.Size( Width, parentRect.Height );
            break;
          case DockStyle.FILL:
            X = 0;
            Y = 0;
            Size = parentRect.Size;
            break;
          default:
            break;
        }

        if ( _dock != DockStyle.FILL )
        {
          var currentPos = new Point( X, Y );
          var currentSize = Size;

          if ( _anchor == AnchorStyles.NONE )
          {
            // stay relative to start pos
            //currentPos.Y = (int)( _initialPercentageOffsetY * parentRect.Height ) - Height / 2;
            currentPos.X = (int)( (double)_initialPercentageOffsetXNominator * parentRect.Width / _initialPercentageOffsetXDenominator ) - Width / 2;
            currentPos.Y = (int)( (double)_initialPercentageOffsetYNominator * parentRect.Height / _initialPercentageOffsetYDenominator ) - Height / 2;
          }
          switch ( _anchor & ( AnchorStyles.LEFT | AnchorStyles.RIGHT ) )
          {
            case AnchorStyles.NONE:
              currentPos.X = (int)( (double)_initialPercentageOffsetXNominator * parentRect.Width / _initialPercentageOffsetXDenominator ) - Width / 2;
              break;
            case AnchorStyles.LEFT:
              currentSize.Width += _initialOffsetsUL.X - currentPos.X;
              currentPos.X = _initialOffsetsUL.X;
              break;
            case AnchorStyles.RIGHT:
              currentPos.X = parentRect.Width - _initialOffsetsLR.X - Width;
              break;
            case AnchorStyles.LEFT | AnchorStyles.RIGHT:
              currentPos.X = _initialOffsetsUL.X;
              currentSize.Width = parentRect.Width - _initialOffsetsUL.X - _initialOffsetsLR.X;
              break;
          }
          switch ( _anchor & ( AnchorStyles.TOP | AnchorStyles.BOTTOM ) )
          {
            case AnchorStyles.NONE:
              currentPos.Y = (int)( (double)_initialPercentageOffsetYNominator * parentRect.Height / _initialPercentageOffsetYDenominator ) - Height / 2;
              break;
            case AnchorStyles.TOP:
              currentSize.Height += _initialOffsetsUL.Y - currentPos.Y;
              currentPos.Y = _initialOffsetsUL.Y;
              break;
            case AnchorStyles.BOTTOM:
              currentPos.Y = parentRect.Height - _initialOffsetsLR.Y - Height;
              break;
            case AnchorStyles.TOP | AnchorStyles.BOTTOM:
              currentPos.Y = _initialOffsetsUL.Y;
              currentSize.Height = parentRect.Height - _initialOffsetsUL.Y - _initialOffsetsLR.Y;
              break;
          }
          if ( ( currentPos.X != X )
          ||   ( currentPos.Y != Y ) )
          {
            X = currentPos.X;
            Y = currentPos.Y;
          }
          if ( currentSize != Size )
          {
            Size = currentSize;
          }
        }
      }

      // Recursively apply to children
      foreach ( var child in Controls )
      {
        child.ApplyDockAndAnchor();
      }
      ResumeLayout();
    }



    public void UpdateAnchorOffsets()
    {
      var parent = Parent;
      if ( parent != null )
      {
        var parentRect = parent.ClientRectangle;

        _initialOffsetsUL.X = X;
        _initialOffsetsUL.Y = Y;
        _initialOffsetsLR.X = parentRect.Width - ( X + Width );
        _initialOffsetsLR.Y = parentRect.Height - ( Y + Height );

        _initialPercentageOffsetXNominator = X + Width / 2;
        _initialPercentageOffsetXDenominator = parentRect.Width;

        _initialPercentageOffsetYNominator = Y + Height / 2;
        _initialPercentageOffsetYDenominator  = parentRect.Height;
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
      var bounds = new GR.Math.Rectangle( 0, 0, Width, Height );

      Renderer.DrawBackground( bounds );
      Renderer.DrawEdge( VisualFlags, bounds );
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
      ++_layoutSuspendedCount;
      if ( _layoutSuspendedCount == 1 )
      {
        foreach ( var child in Controls )
        {
          child.SuspendLayout();
        }
      }
    }



    public void ResumeLayout()
    {
      if ( _layoutSuspendedCount > 0 )
      {
        --_layoutSuspendedCount;
        if ( _layoutSuspendedCount == 0 )
        {
          /*
          foreach ( var child in Controls )
          {
            child.ResumeLayout();
          }
          RaiseControlEvent( ControlEvent.EventType.APPLY_LAYOUT );
          ApplyDockAndAnchor();*/
        }
      }
      else
      {
        Debug.Log( "ResumeLayout called without matching SuspendLayout" );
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



    public void SetColor( ColorIndex ColorIndex, uint Color )
    {
      _Color[(int)ColorIndex] = Color;
    }



    public uint Color( ColorIndex colorIndex )
    {
      if ( _ColorIsCustom[(int)colorIndex] )
      {
        return _Color[(int)colorIndex];
      }
      return GUIManager.Color[(int)colorIndex];
    }



    public void SetColorCustom( ColorIndex colorIndex, bool isCustom )
    {
      _ColorIsCustom[(int)colorIndex] = isCustom;
    }



    public bool IsColorCustom( ColorIndex colorIndex )
    {
      return _ColorIsCustom[(int)colorIndex];
    }



    public virtual bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      X = GR.Convert.ToI32( elementAsset.Attribute( "X" ) );
      Y = GR.Convert.ToI32( elementAsset.Attribute( "Y" ) );
      Width = GR.Convert.ToI32( elementAsset.Attribute( "W" ) );
      Height = GR.Convert.ToI32( elementAsset.Attribute( "H" ) );
      Name = elementAsset.Attribute( "Name" );
      UserData = GR.Convert.ToI64( elementAsset.Attribute( "UserData" ) );
      UserText = elementAsset.Attribute( "UserText" );

      Text = elementAsset.Attribute( "Caption" );
      DefaultEventScript = elementAsset.Attribute( "DefaultEventScript" );
      FontName = elementAsset.Attribute( "Font" );
      CustomClass = elementAsset.Attribute( "CustomClass" );

      /*
      if ( elementAsset.HasAttribute( "Visible" ) )
      {
        Visible = GR.Convert.ToBoolean( elementAsset.Attribute( "Visible" ) );
      }
      else
      {
        Visible = true;
      }
      Enabled   = GR.Convert.ToBoolean( elementAsset.Attribute( "Enabled" ) );
      Style     = (DecentForms.ComponentStyle)GR.Convert.ToU32( elementAsset.Attribute( "Style" ) );
       */
      if ( elementAsset.HasAttribute( "Edge" ) )
      {
        VisualFlags = (DecentForms.VisualFlagType)Enum.Parse( typeof( DecentForms.VisualFlagType ), elementAsset.Attribute( "Edge" ) );
      }
      TextAlignment = (DecentForms.TextAlignment)GR.Convert.ToU32( elementAsset.Attribute( "TextAlignment" ) );
      Dock          = (DockStyle)GR.Convert.ToU32( elementAsset.Attribute( "Dock" ) );
      Anchor        = (AnchorStyles)GR.Convert.ToU32( elementAsset.Attribute( "Anchor" ) );
      if ( elementAsset.HasAttribute( "HottipID" ) )
      {
        HotTipID = GR.Convert.ToI32( elementAsset.Attribute( "HottipID" ) );
      }
      else
      {
        HotTipID = -1;
      }
      if ( elementAsset.HasAttribute( "HotTipText" ) )
      {
        HotTipText = elementAsset.Attribute( "HotTipText" );
      }
      ID = GR.Convert.ToU32( elementAsset.Attribute( "ID" ) );
      /*
      if ( elementAsset.HasAttribute( "EdgeTopLeft" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_LEFT] = elementAsset.Attribute( "EdgeTopLeft" );
      }
      if ( elementAsset.HasAttribute( "EdgeTop" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP] = elementAsset.Attribute( "EdgeTop" );
      }
      if ( elementAsset.HasAttribute( "EdgeTopRight" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_RIGHT] = elementAsset.Attribute( "EdgeTopRight" );
      }
      if ( elementAsset.HasAttribute( "EdgeLeft" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_LEFT] = elementAsset.Attribute( "EdgeLeft" );
      }
      if ( elementAsset.HasAttribute( "EdgeRight" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_RIGHT] = elementAsset.Attribute( "EdgeRight" );
      }
      if ( elementAsset.HasAttribute( "EdgeBottomLeft" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM_LEFT] = elementAsset.Attribute( "EdgeBottomLeft" );
      }
      if ( elementAsset.HasAttribute( "EdgeBottom" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM] = elementAsset.Attribute( "EdgeBottom" );
      }
      if ( elementAsset.HasAttribute( "EdgeBottomRight" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP] = elementAsset.Attribute( "EdgeBottomRight" );
      }*/

      Flags = (DecentForms.ComponentFlagType)GR.Convert.ToU32( elementAsset.Attribute( "Flags" ) );
      Style = (DecentForms.ComponentStyle)GR.Convert.ToU32( elementAsset.Attribute( "Style" ) );
      if ( elementAsset.HasAttribute( "Visible" ) )
      {
        Visible = ( elementAsset.Attribute( "Visible" ) != "False" );
      }
      if ( elementAsset.HasAttribute( "Enabled" ) )
      {
        Enabled = ( elementAsset.Attribute( "Enabled" ) != "False" );
      }
      if ( elementAsset.HasAttribute( "EdgeTopLeft" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_LEFT] = elementAsset.Attribute( "EdgeTopLeft" );
      }
      if ( elementAsset.HasAttribute( "EdgeTop" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP] = elementAsset.Attribute( "EdgeTop" );
      }
      if ( elementAsset.HasAttribute( "EdgeTopRight" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_RIGHT] = elementAsset.Attribute( "EdgeTopRight" );
      }
      if ( elementAsset.HasAttribute( "EdgeLeft" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_LEFT] = elementAsset.Attribute( "EdgeLeft" );
      }
      if ( elementAsset.HasAttribute( "EdgeRight" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_RIGHT] = elementAsset.Attribute( "EdgeRight" );
      }
      if ( elementAsset.HasAttribute( "EdgeBottomLeft" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM_LEFT] = elementAsset.Attribute( "EdgeBottomLeft" );
      }
      if ( elementAsset.HasAttribute( "EdgeBottom" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM] = elementAsset.Attribute( "EdgeBottom" );
      }
      if ( elementAsset.HasAttribute( "EdgeBottomRight" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM_RIGHT] = elementAsset.Attribute( "EdgeBottomRight" );
      }
      if ( elementAsset.HasAttribute( "Background" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.BACKGROUND] = elementAsset.Attribute( "Background" );
      }

      if ( elementAsset.HasAttribute( "SunkenEdgeTopLeft" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT] = elementAsset.Attribute( "SunkenEdgeTopLeft" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeTop" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP] = elementAsset.Attribute( "SunkenEdgeTop" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeTopRight" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT] = elementAsset.Attribute( "SunkenEdgeTopRight" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeLeft" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_LEFT] = elementAsset.Attribute( "SunkenEdgeLeft" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeRight" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_RIGHT] = elementAsset.Attribute( "SunkenEdgeRight" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeBottomLeft" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] = elementAsset.Attribute( "SunkenEdgeBottomLeft" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeBottom" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM] = elementAsset.Attribute( "SunkenEdgeBottom" );
      }
      if ( elementAsset.HasAttribute( "SunkenEdgeBottomRight" ) )
      {
        TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] = elementAsset.Attribute( "SunkenEdgeBottomRight" );
      }


      if ( elementAsset.HasAttribute( "CustomSection.Button" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON, elementAsset.Attribute( "CustomSection.Button" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ButtonMouseOver" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_MOUSEOVER, elementAsset.Attribute( "CustomSection.ButtonMouseOver" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ButtonPushed" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_PUSHED, elementAsset.Attribute( "CustomSection.ButtonPushed" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ButtonDisabled" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_DISABLED, elementAsset.Attribute( "CustomSection.ButtonDisabled" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ToggleMinus" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.TOGGLE_MINUS, elementAsset.Attribute( "CustomSection.ToggleMinus" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.TogglePlus" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.TOGGLE_PLUS, elementAsset.Attribute( "CustomSection.TogglePlus" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowUp" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP, elementAsset.Attribute( "CustomSection.ArrowUp" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowUpMouseOver" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_MOUSEOVER, elementAsset.Attribute( "CustomSection.ArrowUpMouseOver" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowUpPushed" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_PUSHED, elementAsset.Attribute( "CustomSection.ArrowUpPushed" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowUpDisabled" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_DISABLED, elementAsset.Attribute( "CustomSection.ArrowUpDisabled" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowDown" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN, elementAsset.Attribute( "CustomSection.ArrowDown" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowDownMouseOver" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_MOUSEOVER, elementAsset.Attribute( "CustomSection.ArrowDownMouseOver" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowDownPushed" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_PUSHED, elementAsset.Attribute( "CustomSection.ArrowDownPushed" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.ArrowDownDisabled" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_DISABLED, elementAsset.Attribute( "CustomSection.ArrowDownDisabled" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.CheckboxChecked" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.CHECKBOX_CHECKED, elementAsset.Attribute( "CustomSection.CheckboxChecked" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.CheckboxUnchecked" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.CHECKBOX_UNCHECKED, elementAsset.Attribute( "CustomSection.CheckboxUnchecked" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.CheckboxCheck" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.CHECKBOX_CHECK, elementAsset.Attribute( "CustomSection.CheckboxCheck" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.RadioUnchecked" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.RADIOBUTTON_UNCHECKED, elementAsset.Attribute( "CustomSection.RadioUnchecked" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.RadioChecked" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.RADIOBUTTON_CHECKED, elementAsset.Attribute( "CustomSection.RadioChecked" ) );
      }
      if ( elementAsset.HasAttribute( "CustomSection.Slider" ) )
      {
        SetCustomTextureSectionName( DecentForms.CustomTextureSections.SLIDER, elementAsset.Attribute( "CustomSection.Slider" ) );
      }

      if ( elementAsset.HasAttribute( "Font" ) )
      {
        FontName = elementAsset.Attribute( "Font" );
      }

      // overridden colors
      ParseColorFromAttribute( DecentForms.ColorIndex.ACTIVEBORDER, "Color.ACTIVEBORDER", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.ACTIVECAPTION, "Color.ACTIVECAPTION", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.APPWORKSPACE, "Color.APPWORKSPACE", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.BACKGROUND, "Color.BACKGROUND", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.BTNFACE, "Color.BTNFACE", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.BTNHIGHLIGHT, "Color.BTNHIGHLIGHT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.BTNSHADOW, "Color.BTNSHADOW", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.BTNTEXT, "Color.BTNTEXT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.CAPTIONTEXT, "Color.CAPTIONTEXT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.CURSOR, "Color.CURSOR", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.FOCUS_RECT, "Color.FOCUS_RECT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.GRADIENTACTIVECAPTION, "Color.GRADIENTACTIVECAPTION", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.GRADIENTINACTIVECAPTION, "Color.GRADIENTINACTIVECAPTION", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.GRAYTEXT, "Color.GRAYTEXT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.HIGHLIGHT, "Color.HIGHLIGHT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.HIGHLIGHTTEXT, "Color.HIGHLIGHTTEXT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.HOTLIGHT, "Color.HOTLIGHT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.HOTLIGHTTEXT, "Color.HOTLIGHTTEXT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.HOTTIP_BACKGROUND, "Color.COL_HOTTIP_BACKGROUND", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.HOTTIP_TEXT, "Color.HOTTIP_TEXT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.INACTIVEBORDER, "Color.INACTIVEBORDER", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.INACTIVECAPTION, "Color.INACTIVECAPTION", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.INACTIVECAPTIONTEXT, "Color.INACTIVECAPTIONTEXT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.INFOBK, "Color.INFOBK", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.INFOTEXT, "Color.INFOTEXT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.MENU, "Color.MENU", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.MENUBAR, "Color.MENUBAR", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.MENUHILIGHT, "Color.MENUHILIGHT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.MENUTEXT, "Color.MENUTEXT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.NC_AREA, "Color.NC_AREA", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.SCROLLBAR, "Color.SCROLLBAR", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.THIN_BORDER, "Color.THIN_BORDER", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.THREEDDKSHADOW, "Color.THREEDDKSHADOW", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.THREEDDLIGHT, "Color.THREEDDLIGHT", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.WINDOW, "Color.WINDOW", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.WINDOWFRAME, "Color.WINDOWFRAME", elementAsset );
      ParseColorFromAttribute( DecentForms.ColorIndex.WINDOWTEXT, "Color.WINDOWTEXT", elementAsset );

      return true;
    }



    public void SetCursor( CursorType cursor )
    {
      _cursor = cursor;
    }



    public bool IsAncestor( Control otherControl )
    {
      if ( otherControl == null )
      {
        return false;
      }
      var parent = Parent;
      while ( parent != null )
      {
        if ( parent == otherControl )
        {
          return true;
        } 
        parent = parent.Parent;
      }
      return false;
    }



    public virtual void PropertiesToXML( XMLElement xmlComponent )
    {
      xmlComponent.AddOptionalAttribute( "Caption", Text );
      xmlComponent.AddOptionalAttribute( "DefaultEventScript", DefaultEventScript );
      xmlComponent.AddOptionalAttribute( "Name", Name );
      xmlComponent.AddOptionalAttribute( "CustomClass", CustomClass );
      xmlComponent.AddAttribute( "X", X.ToString() );
      xmlComponent.AddAttribute( "Y", Y.ToString() );
      xmlComponent.AddAttribute( "W", Width.ToString() );
      xmlComponent.AddAttribute( "H", Height.ToString() );
      //if ( Component.Edge != 0 )
      {
        xmlComponent.AddAttribute( "Edge", ( (uint)VisualFlags ).ToString() );
      }
      if ( Flags != 0 )
      {
        xmlComponent.AddAttribute( "Flags", ( (uint)Flags ).ToString() );
      }
      if ( TextAlignment != 0 )
      {
        xmlComponent.AddAttribute( "TextAlignment", ( (uint)TextAlignment ).ToString() );
      }
      if ( ( FontName.Length != 0 )
      && ( FontName != Constants.ASSET_DEFAULT ) )
      {
        xmlComponent.AddAttribute( "Font", FontName );
      }
      if ( !Visible )
      {
        xmlComponent.AddAttribute( "Visible", Visible.ToString() );
      }
      if ( !Enabled )
      {
        xmlComponent.AddAttribute( "Enabled", Enabled.ToString() );
      }
      if ( Style != 0 )
      {
        xmlComponent.AddAttribute( "Style", ( (uint)Style ).ToString() );
      }
      if ( Dock != 0 )
      {
        xmlComponent.AddAttribute( "Dock", ( (uint)Dock ).ToString() );
      }
      if ( Anchor != 0 )
      {
        xmlComponent.AddAttribute( "Anchor", ( (uint)Anchor ).ToString() );
      }
      if ( HotTipID != -1 )
      {
        xmlComponent.AddAttribute( "HottipID", HotTipID.ToString() );
      }
      if ( !string.IsNullOrEmpty( HotTipText ) )
      {
        xmlComponent.AddAttribute( "HotTipText", HotTipText );
      }
      xmlComponent.AddAttribute( "ID", ID.ToString() );
      if ( UserData != 0 )
      {
        xmlComponent.AddAttribute( "UserData", UserData.ToString() );
      }
      if ( !string.IsNullOrEmpty( UserText ) )
      {
        xmlComponent.AddAttribute( "UserText", UserText );
      }

      if ( IsTextureSectionNameSet( DecentForms.SectionType.EDGE_TOP_LEFT ) )
      {
        xmlComponent.AddAttribute( "EdgeTopLeft", TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_LEFT] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.EDGE_TOP ) )
      {
        xmlComponent.AddAttribute( "EdgeTop", TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.EDGE_TOP_RIGHT ) )
      {
        xmlComponent.AddAttribute( "EdgeTopRight", TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_RIGHT] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.EDGE_LEFT ) )
      {
        xmlComponent.AddAttribute( "EdgeLeft", TextureSectionNames[(int)DecentForms.SectionType.EDGE_LEFT] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.EDGE_RIGHT ) )
      {
        xmlComponent.AddAttribute( "EdgeRight", TextureSectionNames[(int)DecentForms.SectionType.EDGE_RIGHT] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.EDGE_BOTTOM_LEFT ) )
      {
        xmlComponent.AddAttribute( "EdgeBottomLeft", TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM_LEFT] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.EDGE_BOTTOM ) )
      {
        xmlComponent.AddAttribute( "EdgeBottom", TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.EDGE_BOTTOM_RIGHT ) )
      {
        xmlComponent.AddAttribute( "EdgeBottomRight", TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM_RIGHT] );
      }

      if ( IsTextureSectionNameSet( DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT ) )
      {
        xmlComponent.AddAttribute( "SunkenEdgeTopLeft", TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.SUNKEN_EDGE_TOP ) )
      {
        xmlComponent.AddAttribute( "SunkenEdgeTop", TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT ) )
      {
        xmlComponent.AddAttribute( "SunkenEdgeTopRight", TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.SUNKEN_EDGE_LEFT ) )
      {
        xmlComponent.AddAttribute( "SunkenEdgeLeft", TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_LEFT] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.SUNKEN_EDGE_RIGHT ) )
      {
        xmlComponent.AddAttribute( "SunkenEdgeRight", TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_RIGHT] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ) )
      {
        xmlComponent.AddAttribute( "SunkenEdgeBottomLeft", TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM ) )
      {
        xmlComponent.AddAttribute( "SunkenEdgeBottom", TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM] );
      }
      if ( IsTextureSectionNameSet( DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ) )
      {
        xmlComponent.AddAttribute( "SunkenEdgeBottomRight", TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] );
      }

      if ( IsTextureSectionNameSet( DecentForms.SectionType.BACKGROUND ) )
      {
        xmlComponent.AddAttribute( "Background", TextureSectionNames[(int)DecentForms.SectionType.BACKGROUND] );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.BUTTON ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.Button", CustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.BUTTON_MOUSEOVER ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.ButtonMouseOver", CustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_MOUSEOVER ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.BUTTON_PUSHED ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.ButtonPushed", CustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_PUSHED ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.BUTTON_DISABLED ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.ButtonDisabled", CustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_DISABLED ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.TOGGLE_MINUS ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.ToggleMinus", CustomTextureSectionName( DecentForms.CustomTextureSections.TOGGLE_MINUS ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.TOGGLE_PLUS ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.TogglePlus", CustomTextureSectionName( DecentForms.CustomTextureSections.TOGGLE_PLUS ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.ARROW_UP ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.ArrowUp", CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.ARROW_UP_MOUSEOVER ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.ArrowUpMouseOver", CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_MOUSEOVER ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.ARROW_UP_PUSHED ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.ArrowUpPushed", CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_PUSHED ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.ARROW_UP_DISABLED ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.ArrowUpDisabled", CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_DISABLED ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.ARROW_DOWN ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.ArrowDown", CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.ARROW_DOWN_MOUSEOVER ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.ArrowDownMouseOver", CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_MOUSEOVER ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.ARROW_DOWN_PUSHED ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.ArrowDownPushed", CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_PUSHED ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.ARROW_DOWN_DISABLED ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.ArrowDownDisabled", CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_DISABLED ) );
      }

      if ( DirectCustomSection( DecentForms.CustomTextureSections.CHECKBOX_CHECK ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.CheckboxCheck", CustomTextureSectionName( DecentForms.CustomTextureSections.CHECKBOX_CHECK ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.CHECKBOX_CHECKED ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.CheckboxChecked", CustomTextureSectionName( DecentForms.CustomTextureSections.CHECKBOX_CHECKED ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.CHECKBOX_UNCHECKED ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.CheckboxUnchecked", CustomTextureSectionName( DecentForms.CustomTextureSections.CHECKBOX_UNCHECKED ) );
      }

      if ( DirectCustomSection( DecentForms.CustomTextureSections.RADIOBUTTON_CHECKED ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.RadioChecked", CustomTextureSectionName( DecentForms.CustomTextureSections.RADIOBUTTON_CHECKED ) );
      }
      if ( DirectCustomSection( DecentForms.CustomTextureSections.RADIOBUTTON_UNCHECKED ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.RadioUnchecked", CustomTextureSectionName( DecentForms.CustomTextureSections.RADIOBUTTON_UNCHECKED ) );
      }

      if ( DirectCustomSection( DecentForms.CustomTextureSections.SLIDER ) != null )
      {
        xmlComponent.AddOptionalAttribute( "CustomSection.Slider", CustomTextureSectionName( DecentForms.CustomTextureSections.SLIDER ) );
      }

      // overridden colors
      SaveColorToAttribute( DecentForms.ColorIndex.ACTIVEBORDER, "Color.ACTIVEBORDER", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.ACTIVECAPTION, "Color.ACTIVECAPTION", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.APPWORKSPACE, "Color.APPWORKSPACE", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.BACKGROUND, "Color.BACKGROUND", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.BTNFACE, "Color.BTNFACE", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.BTNHIGHLIGHT, "Color.BTNHIGHLIGHT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.BTNSHADOW, "Color.BTNSHADOW", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.BTNTEXT, "Color.BTNTEXT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.CAPTIONTEXT, "Color.CAPTIONTEXT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.CURSOR, "Color.CURSOR", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.FOCUS_RECT, "Color.FOCUS_RECT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.GRADIENTACTIVECAPTION, "Color.GRADIENTACTIVECAPTION", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.GRADIENTINACTIVECAPTION, "Color.GRADIENTINACTIVECAPTION", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.GRAYTEXT, "Color.GRAYTEXT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.HIGHLIGHT, "Color.HIGHLIGHT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.HIGHLIGHTTEXT, "Color.HIGHLIGHTTEXT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.HOTLIGHT, "Color.HOTLIGHT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.HOTLIGHTTEXT, "Color.HOTLIGHTTEXT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.HOTTIP_BACKGROUND, "Color.HOTTIP_BACKGROUND", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.HOTTIP_TEXT, "Color.HOTTIP_TEXT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.INACTIVEBORDER, "Color.INACTIVEBORDER", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.INACTIVECAPTION, "Color.INACTIVECAPTION", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.INACTIVECAPTIONTEXT, "Color.COL_INACTIVECAPTIONTEXT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.INFOBK, "Color.INFOBK", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.INFOTEXT, "Color.INFOTEXT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.MENU, "Color.MENU", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.MENUBAR, "Color.MENUBAR", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.MENUHILIGHT, "Color.MENUHILIGHT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.MENUTEXT, "Color.MENUTEXT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.NC_AREA, "Color.NC_AREA", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.SCROLLBAR, "Color.SCROLLBAR", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.THIN_BORDER, "Color.THIN_BORDER", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.THREEDDKSHADOW, "Color.THREEDDKSHADOW", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.THREEDDLIGHT, "Color.THREEDDLIGHT", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.WINDOW, "Color.WINDOW", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.WINDOWFRAME, "Color.WINDOWFRAME", xmlComponent );
      SaveColorToAttribute( DecentForms.ColorIndex.WINDOWTEXT, "Color.WINDOWTEXT", xmlComponent );
    }



    private bool IsTextureSectionNameSet( SectionType SectionType )
    {
      if ( ( TextureSectionNames[(int)SectionType] != null )
      &&   ( TextureSectionNames[(int)SectionType] != Constants.ASSET_DEFAULT ) )
      {
        return true;
      }
      return false;
    }



    private void SaveColorToAttribute( DecentForms.ColorIndex ColorIndex, string Attribute, GR.Strings.XMLElement xmlComponent )
    {
      if ( IsColorCustom( ColorIndex ) )
      {
        xmlComponent.AddAttribute( Attribute, Color( ColorIndex ).ToString( "X" ) );
      }
    }



    private void ParseColorFromAttribute( DecentForms.ColorIndex ColorIndex, string AttributeName, GR.Strings.XMLElement elementAsset )
    {
      if ( elementAsset.HasAttribute( AttributeName ) )
      {
        SetColor( ColorIndex, GR.Convert.ToU32( elementAsset.Attribute( AttributeName ), 16 ) );
        SetColorCustom( ColorIndex, true );
      }
    }




  }



  public static class Constants
  {
    public const string ASSET_NONE = "[None]";
    public const string ASSET_DEFAULT = "[Default]";
  }



}
