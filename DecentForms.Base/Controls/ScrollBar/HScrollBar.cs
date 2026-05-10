namespace DecentForms
{
  [ControlClass( "HScrollBar" )]
  public class HScrollBar : ScrollBarBase
  {
    private int       _ButtonWidth = 16;
    private int       _SliderWidth = 40;



    public HScrollBar( GUIManager manager ) : base( manager )
    {
      _ButtonWidth = manager.GetSystemValue( SystemValue.SCROLLBAR_WIDTH );
      DisplayType = SBDisplayType.RAISED;
      BorderStyle = BorderStyle.NONE;
      Height = 17;

      _TopButton.CanBeFocused = false;
      _TopButton.Click += OnScrollUp;
      _TopButton.Dock = DockStyle.LEFT;
      _TopButton.SetCustomTextureSection( CustomTextureSections.BUTTON, manager.GetSystemImage( SystemImage.ARROW_LEFT ) );

      _BottomButton.CanBeFocused = false;
      _BottomButton.Click += OnScrollDown;
      _BottomButton.Dock = DockStyle.RIGHT;
      _BottomButton.SetCustomTextureSection( CustomTextureSections.BUTTON, manager.GetSystemImage( SystemImage.ARROW_RIGHT ) );
    }



    private void OnScrollUp( Control Sender )
    {
      if ( Value > Minimum )
      {
        --Value;
        Invalidate();

        OnScroll();
      }
    }



    private void OnScrollDown( Control Sender )
    {
      if ( Value < Maximum )
      {
        ++Value;
        Invalidate();

        OnScroll();
      }
    }



    protected override void OnControlEvent( ControlEvent Event )
    {
      switch ( Event.Type )
      {
        case ControlEvent.EventType.MOUSE_UPDATE:
          _ButtonWidth = _TopButton.Width;
          if ( _SliderPushed )
          {
            // we're capturing
            int   newSliderPos = Event.MouseX - _ButtonWidth - _SliderDragOffset;
            if ( newSliderPos < 0 )
            {
              newSliderPos = 0;
            }
            if ( newSliderPos + _SliderWidth > ClientSize.Width - 2 * _ButtonWidth )
            {
              newSliderPos = ClientSize.Width - 2 * _ButtonWidth - _SliderWidth;
            }
            bool sliderPosChanged = _SliderDragPos != newSliderPos;
            _SliderDragPos = newSliderPos;
            int   newScrollPos = ( newSliderPos * ( Maximum - Minimum ) ) / ( ClientSize.Width - 2 * _ButtonWidth - _SliderWidth );
            if ( newScrollPos < Minimum )
            {
              newScrollPos = Minimum;
            }
            if ( newScrollPos > Maximum )
            {
              newScrollPos = Maximum;
            }

            if ( sliderPosChanged )
            {
              Invalidate();
              if ( Value != newScrollPos )
              {
                Value = newScrollPos;
                OnScroll();
              }
            }
            break;
          }
          UpdateMouseOverSlider( Event.MouseX, Event.MouseY );
          break;
        case ControlEvent.EventType.MOUSE_DOWN:
          {
            _ButtonWidth = _TopButton.Width;

            int   sliderXPos = GetSliderRect().Left;

            Focus();

            if ( _MouseOverSlider )
            {
              if ( !_SliderPushed )
              {
                _SliderDragPos = sliderXPos - _ButtonWidth;
                _SliderDragOffset = Event.MouseX - sliderXPos;
                _SliderPushed = true;
                Invalidate();
              }
              Capture = true;
            }
            else if ( Event.MouseX < sliderXPos )
            {
              // above slider
              ScrollBy( -LargeChange );
            }
            else
            {
              // below slider
              ScrollBy( LargeChange );
            }
          }
          break;
        case ControlEvent.EventType.MOUSE_UP:
          if ( _SliderPushed )
          {
            _ButtonWidth = _TopButton.Width;
            _SliderPushed = false;
            Capture = false;
            if ( !GetSliderRect().Contains( Event.MouseX, Event.MouseY ) )
            {
              _MouseOverSlider = false;
            }
            Invalidate();
          }
          break;
        case ControlEvent.EventType.KEY_DOWN:
          if ( Focused )
          {
            if ( Event.Key == Keys.Right )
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
            else if ( Event.Key == Keys.Left )
            {
              ScrollBy( -1 );
            }
            else if ( Event.Key == Keys.PageUp )
            {
              ScrollBy( -LargeChange );
            }
            else if ( Event.Key == Keys.End )
            {
              ScrollTo( Maximum );
            }
          }
          break;
        case ControlEvent.EventType.SIZE_CHANGED:
          base.OnControlEvent( Event );
          if ( _TopButton.Width == 0 )
          {
            _TopButton.Bounds     = new GR.Math.Rectangle( 0, 0, _ButtonWidth, ClientSize.Height );
            _BottomButton.Bounds  = new GR.Math.Rectangle( ClientSize.Width - _ButtonWidth, 0, _ButtonWidth, ClientSize.Height );
          }
          _ButtonWidth = _TopButton.Width;

          if ( ClientSize.Width > 2 * _ButtonWidth )
          {
            _SliderWidth = 40;
          }
          else
          {
            _SliderWidth = 20;
          }

          Invalidate();
          return;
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



    protected override GR.Math.Rectangle GetSliderRect()
    {
      int     sliderXPos = 0;
      if ( _SliderPushed )
      {
        // during dragging the slider has a better resolution
        sliderXPos = _SliderDragPos;
      }
      else if ( Maximum - Minimum != 0 )
      {
        sliderXPos = ( ClientSize.Width - 2 * _ButtonWidth - _SliderWidth ) * Value / ( Maximum - Minimum );
      }

      return new GR.Math.Rectangle( _ButtonWidth + sliderXPos, 0, _SliderWidth, ClientSize.Height );
    }



    public void SetSliderSize( int SliderSize )
    {
      if ( SliderSize < 20 )
      {
        SliderSize = 20;
      }
      _SliderWidth = SliderSize;
      Invalidate();
    }



  }
}