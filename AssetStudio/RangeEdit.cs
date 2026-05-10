using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssetStudio
{
  public partial class RangeEdit : UserControl
  {
    private class RangeEditPopup : Form
    {
      public RangeEditPopup( int Width )
      {
        FormBorderStyle = FormBorderStyle.None;
        MinimizeBox = false;
        MaximizeBox = false;
        TopLevel = true;
        ShowInTaskbar = false;
        ShowIcon = false;
        ControlBox = false;
        MinimumSize = new Size( Width, 16 );
        AutoSize = false;

        DoubleBuffered = true;
      }



      protected override void OnLoad( EventArgs e )
      {
        Size = new Size( 20, 16 );
      }



      protected override void OnPaint( PaintEventArgs e )
      {
      }



      protected override void OnPaintBackground( PaintEventArgs e )
      {
        if ( PaintBackground != null )
        {
          PaintBackground( this, e );
        }
        else
        {
          base.OnPaintBackground( e );
        }
      }

      public event PaintEventHandler PaintBackground;
    }



#if NET10_0_OR_GREATER
    [DesignerSerializationVisibility( DesignerSerializationVisibility.Content )]
#endif
    public int RangeMinimum { get; set; }



#if NET10_0_OR_GREATER
    [DesignerSerializationVisibility( DesignerSerializationVisibility.Content )]
#endif
    public int RangeMaximum { get; set; }



#if NET10_0_OR_GREATER
    [DesignerSerializationVisibility( DesignerSerializationVisibility.Content )]
#endif
    public Color SliderColor { get; set; }

    private bool              _ButtonPushed = false;
    private bool              _CapturingSmallSlider = false;
    private RangeEditPopup    _PopupSlider = null;
    private int               _Value = 0;



#if NET10_0_OR_GREATER
    [DesignerSerializationVisibility( DesignerSerializationVisibility.Hidden )]
#endif
    public int Value
    {
      get
      {
        return _Value;
      }
      set
      {
        if ( ( value < RangeMinimum )
        ||   ( value > RangeMaximum ) )
        {
          return;
        }
        if ( _Value != value )
        {
          _Value = value;
          editValue.Text = value.ToString();
          Invalidate();
        }
      }
    }



    public Rectangle GetButtonRect()
    {
      return new System.Drawing.Rectangle( ClientSize.Width - 20, 0, 20, 20 );
    }



    public Rectangle GetSliderRect()
    {
      return new System.Drawing.Rectangle( 0, 20, ClientSize.Width, 5 );
    }



    public override Size MinimumSize
    {
      get
      {
        var baseSize = base.MinimumSize;

        baseSize.Height = 20 + 5;

        return baseSize;
      }

      set
      {
        base.MinimumSize = value;
      }
    }


    public delegate void ValueChangedHandler( int Value );



    public event PaintEventHandler      PaintPopupSlider;

    public event ValueChangedHandler    ValueChanged;



    public RangeEdit()
    {
      RangeMinimum = 0;
      RangeMaximum = 100;
      Value = 0;
      SliderColor = SystemColors.Highlight;

      InitializeComponent();
      editValue.Text = "0";
    }



    private void RangeEdit_Paint( object sender, PaintEventArgs e )
    {
      if ( _ButtonPushed )
      {
        ControlPaint.DrawComboButton( e.Graphics, GetButtonRect(), ButtonState.Pushed );
      }
      else
      {
        ControlPaint.DrawComboButton( e.Graphics, GetButtonRect(), ButtonState.Normal );
      }

      var sliderRect = GetSliderRect();
      ControlPaint.DrawBorder( e.Graphics, sliderRect, Color.Black, ButtonBorderStyle.Solid );

      sliderRect.Inflate( -1, -1 );
      sliderRect.Width = ( sliderRect.Width * Value / ( RangeMaximum - RangeMinimum ) );
      e.Graphics.FillRectangle( new SolidBrush( SliderColor ), sliderRect );
    }



    private void editValue_TextChanged( object sender, EventArgs e )
    {
      int     value = 0;

      if ( int.TryParse( editValue.Text, out value ) )
      {
        if ( ( value >= RangeMinimum )
        &&   ( value <= RangeMaximum )
        &&   ( value != Value ) )
        {
          Value = value;
          Invalidate();
          RaiseValueChanged();
        }
      }
    }



    private void RangeEdit_MouseDown( object sender, MouseEventArgs e )
    {
      var   btnRect = GetButtonRect();
      if ( btnRect.Contains( e.Location ) )
      {
        Select();
        _ButtonPushed = true;
        Capture = true;

        int     sliderX = btnRect.Left + btnRect.Width / 2 - ( RangeMaximum - RangeMinimum ) / 2;
        int     sliderWidth = RangeMaximum - RangeMinimum + 1;
        _PopupSlider = new RangeEditPopup( sliderWidth );
        _PopupSlider.StartPosition = FormStartPosition.Manual;
        _PopupSlider.Location = PointToScreen( new Point( sliderX, btnRect.Bottom ) );
        _PopupSlider.PaintBackground += _PopupSlider_Paint;

        _PopupSlider.Show();

        //_PopupSlider.Show( _PopupSlider.Location );
        //_PopupSlider.BringToFront();

        //TopmostDisplayWindow.Owner = _PopupSlider;
        Invalidate();
        return;
      }

      var   sliderRect = GetSliderRect();

      if ( sliderRect.Contains( e.Location ) )
      {
        Select();

        sliderRect = RectangleToScreen( sliderRect );
        Cursor.Clip = sliderRect;
        _CapturingSmallSlider = true;
        return;
      }
    }



    private void _PopupSlider_Paint( object sender, PaintEventArgs e )
    {
      if ( PaintPopupSlider != null )
      {
        PaintPopupSlider( this, e );
      }
      else
      {
        var sliderRectInner = new Rectangle( new Point(),  _PopupSlider.Size );

        sliderRectInner.Width = Value;
        e.Graphics.FillRectangle( new SolidBrush( SliderColor ), sliderRectInner );

        if ( Value < RangeMaximum )
        {
          sliderRectInner.Location = new Point( Value, 0 );
          sliderRectInner.Width = RangeMaximum - Value;
          e.Graphics.FillRectangle( SystemBrushes.ButtonFace, sliderRectInner );
        }
      }

      var sliderRect = new Rectangle( new Point(), _PopupSlider.Size );
      ControlPaint.DrawBorder( e.Graphics, sliderRect, Color.Black, ButtonBorderStyle.Solid );
    }



    private void RangeEdit_MouseUp( object sender, MouseEventArgs e )
    {
      if ( _ButtonPushed )
      {
        _ButtonPushed = false;
        Capture = false;
        _PopupSlider.Dispose();
        _PopupSlider = null;
        Invalidate();
        return;
      }
      if ( _CapturingSmallSlider )
      {
        _CapturingSmallSlider = false;
        Capture = false;
        Cursor.Clip = Rectangle.Empty;
        return;
      }
    }



    private void RangeEdit_Leave( object sender, EventArgs e )
    {
      if ( _ButtonPushed )
      {
        _ButtonPushed = false;
        Capture = false;
        _PopupSlider.Dispose();
        _PopupSlider = null;
        Invalidate();
        return;
      }
      if ( _CapturingSmallSlider )
      {
        _CapturingSmallSlider = false;
        Capture = false;
        Cursor.Clip = Rectangle.Empty;
        return;
      }
    }



    private void RangeEdit_MouseMove( object sender, MouseEventArgs e )
    {
      if ( _PopupSlider != null )
      {
        int   screenX = PointToScreen( e.Location ).X;
        var   screenPos = _PopupSlider.Location;

        int   value = RangeMinimum + ( screenX - screenPos.X );
        if ( value < RangeMinimum )
        {
          value = RangeMinimum;
        }
        if ( value > RangeMaximum )
        {
          value = RangeMaximum;
        }
        if ( value != Value )
        {
          Value = value;
          editValue.Text = value.ToString();
          Invalidate();
          RaiseValueChanged();
        }
        _PopupSlider.Invalidate();
      }

      if ( _CapturingSmallSlider )
      {
        var   sliderRect = GetSliderRect();

        int   smallSliderPos = e.X - sliderRect.Left;

        int   value = RangeMinimum + ( RangeMaximum - RangeMinimum ) * smallSliderPos / ( sliderRect.Width - 1 );
        if ( value != Value )
        {
          Value = value;
          editValue.Text = value.ToString();
          Invalidate();
          RaiseValueChanged();
        }
      }
    }



    private void RaiseValueChanged()
    {
      if ( ValueChanged != null )
      {
        ValueChanged( Value );
      }
    }
  }
}
