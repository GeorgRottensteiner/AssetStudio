using GR.Strings;
using System.ComponentModel;

namespace DecentForms
{
  [ControlClass( "Slider" )]
  public class Slider : Control
  {
    public enum SBDisplayType
    {
      RAISED,
      FLAT
    }

    protected bool      _MouseOverSlider = false;
    protected bool      _SliderPushed = false;
    protected int       _SliderDragOffset = 0;
    protected int       _SliderDragPos = 0;
    protected int       _MouseWheelFactor = 3;

    protected int       _Value = 0;
    protected int       _SliderSize = 0;



    public int Value 
    {
      get
      {
        return _Value;
      }
      set
      {
        int     newValue = value;
        if ( newValue < 0 )
        {
          newValue = 0;
        }
        if ( newValue > Range )
        {
          newValue = Range;
        }
        if ( newValue != _Value )
        {
          _Value = newValue;
          Invalidate();
        }
      }
    }



    public int SliderSize
    {
      get
      {
        return _SliderSize;
      }
      set
      {
        int     newValue = value;
        if ( newValue < 20 )
        {
          newValue = 20;
        }
        if ( newValue != _SliderSize )
        {
          _SliderSize = newValue;
          Invalidate();
        }
      }
    }



    public int Range { get; set; }        = 100;
    public int SmallChange { get; set; }  = 1;
    public int LargeChange { get; set; }  = 10;



    public bool Horizontal
    {
      get
      {
        return ( ( Style & DecentForms.ComponentStyle.SLIDER_HORIZONTAL ) != 0 );
      }
      set
      {
        if ( value )
        {
          Style |= DecentForms.ComponentStyle.SLIDER_HORIZONTAL;
        }
        else
        {
          Style &= ~DecentForms.ComponentStyle.SLIDER_HORIZONTAL;
        }
      }
    }



    public Slider( GUIManager manager ) : base( manager )
    {
      DisplayType = SBDisplayType.RAISED;
      BorderStyle = BorderStyle.NONE;
      Flags = ComponentFlagType.TAB_STOP;
    }



    protected void OnScroll()
    {
      Scroll?.Invoke( this );
    }



    public event EventHandler?    Scroll;



    public SBDisplayType DisplayType { get; set; }



    protected override void OnControlEvent( ControlEvent Event )
    {
      switch ( Event.Type )
      {
        case ControlEvent.EventType.MOUSE_WHEEL:
          if ( Value - Event.MouseWheelDelta * _MouseWheelFactor < 0 )
          {
            if ( Value > 0 )
            {
              Value = 0;
              Invalidate();
              Scroll?.Invoke( this );
            }
          }
          else if ( Value - Event.MouseWheelDelta * _MouseWheelFactor > Range )
          {
            if ( Value < Range )
            {
              Value = Range;
              Invalidate();
              Scroll?.Invoke( this );
            }
          }
          else
          {
            Value -= Event.MouseWheelDelta * _MouseWheelFactor;
            Invalidate();
            Scroll?.Invoke( this );
          }
          UpdateMouseOverSlider( Event.MouseX, Event.MouseY );
          break;
        case ControlEvent.EventType.MOUSE_LEAVE:
          if ( _MouseOverSlider )
          {
            _MouseOverSlider = false;
            Invalidate();
          }
          break;
        case ControlEvent.EventType.KEY_DOWN:
          if ( Focused )
          {
            if ( Event.Key == Keys.Down )
            {
              ScrollBy( 1 );
            }
            else if ( Event.Key == Keys.PageDown )
            {
              ScrollBy( LargeChange );
            }
            else if ( Event.Key == Keys.Home )
            {
              ScrollTo( 0 );
            }
            else if ( Event.Key == Keys.Up )
            {
              ScrollBy( -1 );
            }
            else if ( Event.Key == Keys.PageUp )
            {
              ScrollBy( -LargeChange );
            }
            else if ( Event.Key == Keys.End )
            {
              ScrollTo( Range );
            }
          }
          break;
          /*
          case ControlEvent.EventType.KEY_DOWN:
            if ( Focused )
            {
              if ( Event.Key == Keys.Space )
              {
                if ( !_PushedByKey )
                {
                  _PushedByKey = true;
                  Invalidate();
                  Click?.Invoke( this );
                }
              }
            }
            break;
          case ControlEvent.EventType.KEY_UP:
            if ( Focused )
            {
              if ( Event.Key == Keys.Space )
              {
                if ( _PushedByKey )
                {
                  _PushedByKey = false;
                  Invalidate();
                }
              }
            }
            break;*/
      }
      base.OnControlEvent( Event );
    }



    public void ScrollBy( int Delta )
    {
      if ( Value + Delta > Range )
      {
        if ( Value != Range )
        {
          Value = Range;
          Invalidate();
          Scroll?.Invoke( this );
        }
      }
      else if ( Value + Delta < 0 )
      {
        if ( Value != 0 )
        {
          Value = 0;
          Invalidate();
          Scroll?.Invoke( this );
        }
      }
      else
      {
        Value += Delta;
        Invalidate();
        Scroll?.Invoke( this );
      }
    }



    public void ScrollTo( int TargetValue )
    {
      if ( TargetValue < 0 )
      {
        TargetValue = 0;
      }
      if ( TargetValue > Range )
      {
        TargetValue = Range;
      }
      if ( TargetValue != Value )
      {
        Value = TargetValue;
        Invalidate();
        Scroll?.Invoke( this );
      }
    }



    public bool MouseOverSlider
    {
      get
      {
        return _MouseOverSlider;
      }
    }



    public bool SliderPushed
    {
      get
      {
        return _SliderPushed;
      }
    }



    protected void UpdateMouseOverSlider( int X, int Y )
    {
      if ( GetSliderRect().Contains( X, Y ) )
      {
        if ( !_MouseOverSlider )
        {
          _MouseOverSlider = true;
          Invalidate();
        }
      }
      else
      {
        if ( _MouseOverSlider )
        {
          _MouseOverSlider = false;
          Invalidate();
        }
      }
    }



    public virtual GR.Math.Rectangle GetSliderRect()
    {
      if ( Horizontal )
      {
        int     sliderWidth = (int)( (double)Width * 0.1 );
        if ( sliderWidth < 10 )
        {
          sliderWidth = 10;
        }
        sliderWidth = _SliderSize;
        int     sliderPos = (int)( (double)( Width - sliderWidth ) * (double)Value / (double)Range );
        return new GR.Math.Rectangle( sliderPos, 0, sliderWidth, Height );
      }
      int     sliderHeight = (int)( (double)Height * 0.1 );
      if ( sliderHeight < 10 )
      {
        sliderHeight = 10;
      }
      sliderHeight = _SliderSize;
      int     sliderPos2 = (int)( (double)( Height - sliderHeight ) * (double)Value / (double)Range );
      return new GR.Math.Rectangle( 0, sliderPos2, Width, sliderHeight );
    }



    protected override void OnPaint( ControlRenderer Renderer )
    {
      if ( !Enabled )
      {
        return;
      }
      Renderer.RenderSlider();
    }



    public override void PropertiesToXML( XMLElement xmlComponent )
    {
      if ( Range != 100 )
      {
        xmlComponent.AddAttribute( "FullLength", Range.ToString() );
      }
      if ( SliderSize != 20 )
      {
        xmlComponent.AddAttribute( "SliderLength", SliderSize.ToString() );
      }
      base.PropertiesToXML( xmlComponent );
    }



    public override bool ParseFromXML( XMLElement elementAsset )
    {
      if ( !base.ParseFromXML( elementAsset ) )
      {
        return false;
      }
      if ( elementAsset.HasAttribute( "FullLength" ) )
      {
        Range = GR.Convert.ToI32( elementAsset.Attribute( "FullLength" ) );
      }
      if ( elementAsset.HasAttribute( "SliderLength" ) )
      {
        SliderSize = GR.Convert.ToI32( elementAsset.Attribute( "SliderLength" ) );
      }
      return true;
    }



  }
}