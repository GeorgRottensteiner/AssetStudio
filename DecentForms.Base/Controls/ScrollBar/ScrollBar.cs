namespace DecentForms
{
  /// <summary>
  /// handles a versatile scrollbar, can be toggled between vert/horz
  /// </summary>
  [ControlClass( "Scrollbar" )]
  public class ScrollBar : ScrollBarBase
  {
    private int       _ButtonSize = 16;
    private int       _SliderLength = 40;



    public ScrollBar( GUIManager manager ) : base( manager )
    {
      DisplayType = SBDisplayType.RAISED;
      BorderStyle = BorderStyle.NONE;
      Height = 17;

      _TopButton.CanBeFocused = false;
      _TopButton.Click += OnScrollUp;
      _TopButton.Anchor = AnchorStyles.LEFT | AnchorStyles.BOTTOM | AnchorStyles.TOP;
      _TopButton.SetCustomTextureSection( CustomTextureSections.BUTTON, manager.GetSystemImage( SystemImage.ARROW_LEFT ) );

      _BottomButton.CanBeFocused = false;
      _BottomButton.Click += OnScrollDown;
      _BottomButton.Anchor = AnchorStyles.TOP | AnchorStyles.RIGHT | AnchorStyles.BOTTOM;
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
          _ButtonSize = _TopButton.Width;
          if ( _SliderPushed )
          {
            // we're capturing
            int   newSliderPos = Event.MouseX - _ButtonSize - _SliderDragOffset;
            if ( newSliderPos < 0 )
            {
              newSliderPos = 0;
            }
            if ( newSliderPos + _SliderLength > ClientSize.Width - 2 * _ButtonSize )
            {
              newSliderPos = ClientSize.Width - 2 * _ButtonSize - _SliderLength;
            }
            bool sliderPosChanged = _SliderDragPos != newSliderPos;
            _SliderDragPos = newSliderPos;
            int   newScrollPos = ( newSliderPos * ( Maximum - Minimum ) ) / ( ClientSize.Width - 2 * _ButtonSize - _SliderLength );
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
            _ButtonSize = _TopButton.Width;

            int   sliderXPos = GetSliderRect().Left;

            Focus();

            if ( _MouseOverSlider )
            {
              if ( !_SliderPushed )
              {
                _SliderDragPos = sliderXPos - _ButtonSize;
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
            _ButtonSize = _TopButton.Width;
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

          if ( ( Style & ComponentStyle.SCROLLBAR_HORIZONTAL ) == ComponentStyle.SCROLLBAR_HORIZONTAL )
          {
            _TopButton.Bounds     = new GR.Math.Rectangle( 0, 0, _ButtonSize, ClientSize.Height );
            _BottomButton.Bounds  = new GR.Math.Rectangle( ClientSize.Width - _ButtonSize, 0, _ButtonSize, ClientSize.Height );
            if ( ClientSize.Width > 2 * _ButtonSize )
            {
              _SliderLength = 40;
            }
            else
            {
              _SliderLength = 20;
            }
          }
          else
          {
            _TopButton.Bounds     = new GR.Math.Rectangle( 0, 0, ClientSize.Width, _ButtonSize );
            _BottomButton.Bounds  = new GR.Math.Rectangle( 0, ClientSize.Height - _ButtonSize, ClientSize.Width, _ButtonSize );

            if ( ClientSize.Height > 2 * _ButtonSize )
            {
              _SliderLength = 40;
            }
            else
            {
              _SliderLength = 20;
            }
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
      if ( ( Style & ComponentStyle.SCROLLBAR_HORIZONTAL ) != 0 )
      {
        int     sliderXPos = 0;
        if ( _SliderPushed )
        {
          // during dragging the slider has a better resolution
          sliderXPos = _SliderDragPos;
        }
        else if ( Maximum - Minimum != 0 )
        {
          sliderXPos = ( ClientSize.Width - 2 * _ButtonSize - _SliderLength ) * Value / ( Maximum - Minimum );
        }

        return new GR.Math.Rectangle( _ButtonSize + sliderXPos, 0, _SliderLength, ClientSize.Height );
      }
      int     sliderYPos = 0;

      if ( _SliderPushed )
      {
        // during dragging the slider has a better resolution
        sliderYPos = _SliderDragPos;
      }
      else if ( Maximum - Minimum != 0 )
      {
        sliderYPos = ( ClientSize.Height - 2 * _ButtonSize - _SliderLength ) * Value / ( Maximum - Minimum );
      }

      return new GR.Math.Rectangle( 0, _ButtonSize + sliderYPos, ClientSize.Width, _SliderLength );
    }



    public void SetSliderSize( int SliderSize )
    {
      if ( SliderSize < 20 )
      {
        SliderSize = 20;
      }
      _SliderLength = SliderSize;
      Invalidate();
    }



  }
}