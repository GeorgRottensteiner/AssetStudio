using GR.Math;
using System.Runtime.CompilerServices;

namespace DecentForms
{
  public abstract class ControlRenderer : IControlRenderer
  {
    protected Control       _Control;

    protected int           _DisplayOffsetX = 0;
    protected int           _DisplayOffsetY = 0;



    static ControlRenderer()
    {
    }



    public ControlRenderer( Control control )
    {
      _Control        = control;
      _DisplayOffsetX = control.DisplayOffsetX;
      _DisplayOffsetY = control.DisplayOffsetY;
    }



    static public uint      ColorControlInActiveBackground { get; set; }  = 0xfff0f0f0;
    static public uint      ColorControlActiveBackground { get; set; }    = 0xffffffff;
    static public uint      ColorControlBackground { get; set; }          = 0xffc0c0c0;
    static public uint      ColorControlBackgroundMouseOver { get; set; } = 0xff8080ff;
    static public uint      ColorControlBackgroundSelected { get; set; }  = 0xff80ff80;
    static public uint      ColorControlText { get; set; }                = 0xff000000;
    static public uint      ColorControlTextMouseOver { get; set; }       = 0xff000000;
    static public uint      ColorControlTextSelected { get; set; }        = 0xffffffff;
    static public uint      ColorControlBorderFlat { get; set; }          = 0xff000000;



    public uint DarkenColor( uint OrigColor )
    {
      float   darkFactor = 0.85f;
      return ( OrigColor & 0xff000000 ) 
           | ( (uint)( ( ( OrigColor & 0xff0000 ) >> 16 ) * darkFactor ) << 16 )
           | ( (uint)( ( ( OrigColor & 0x00ff00 ) >>  8 ) * darkFactor ) <<  8 )
           | ( (uint)( ( ( OrigColor & 0x0000ff ) >>  0 ) * darkFactor ) <<  0 );
    }



    public uint Lighten( uint Value, float Factor )
    {
      Value = (uint)( Value * Factor );
      if ( Value > 255 )
      {
        Value = 255;
      }
      return Value;
    }



    public uint LightenColor( uint OrigColor )
    {
      float   lightFactor = 1.25f;
      return ( OrigColor & 0xff000000 )
           | ( Lighten( ( OrigColor & 0xff0000 ) >> 16, lightFactor ) << 16 )
           | ( Lighten( ( OrigColor & 0x00ff00 ) >>  8, lightFactor ) <<  8 )
           | ( Lighten( ( OrigColor & 0x0000ff ) >>  0, lightFactor ) <<  0 );
    }



    public void DrawRaisedRectangle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      var   regularPen    = BaseColor;
      var   highlightPen  = LightenColor( BaseColor );
      var   darkPen       = DarkenColor( BaseColor );
      var   darkShadowPen = DarkenColor( DarkenColor( BaseColor ) );

      X -= _DisplayOffsetX;
      Y -= _DisplayOffsetY;

      DrawLine( X, Y, X + Width - 2, Y, regularPen );
      DrawLine( X, Y, X, Y + Height - 2, regularPen );
      DrawLine( X, Y + Height - 1, X + 1, Y + Height - 2, regularPen );
      DrawLine( X + Width - 2, Y + 1, X + Width - 1, Y, regularPen );

      DrawLine( X + 1, Y + 1, X + Width - 3, Y + 1, highlightPen );
      DrawLine( X + 1, Y + 1, X + 1, Y + Height - 3, highlightPen );
      DrawLine( X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2, darkPen );
      DrawLine( X + 2, Y + Height - 2, X + Width - 3, Y + Height - 2, darkPen );
      DrawLine( X + Width - 1, Y + 1, X + Width - 1, Y + Height - 1, darkShadowPen );
      DrawLine( X + 1, Y + Height - 1, X + Width - 2, Y + Height - 1, darkShadowPen );
    }



    public void FillRaisedRectangle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      var   highlightPen  = LightenColor( BaseColor );
      var   darkPen       = DarkenColor( BaseColor );
      var   darkShadowPen = DarkenColor( DarkenColor( BaseColor ) );
      var   fillBrush     = BaseColor;

      X -= _DisplayOffsetX;
      Y -= _DisplayOffsetY;

      FillRectangle( X, Y, Width, Height, fillBrush );
      DrawLine( X + 1, Y + 1, X + Width - 3, Y + 1, highlightPen );
      DrawLine( X + 1, Y + 1, X + 1, Y + Height - 3, highlightPen );
      DrawLine( X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2, darkPen );
      DrawLine( X + 2, Y + Height - 2, X + Width - 3, Y + Height - 2, darkPen );
      DrawLine( X + Width - 1, Y + 1, X + Width - 1, Y + Height - 1, darkShadowPen );
      DrawLine( X + 1, Y + Height - 1, X + Width - 2, Y + Height - 1, darkShadowPen );
    }



    public void DrawSunkenRectangle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      var   regularPen    = BaseColor;
      var   highlightPen  = LightenColor( BaseColor );
      var   darkPen       = DarkenColor( BaseColor );
      var   darkShadowPen = DarkenColor( DarkenColor( BaseColor ) );

      X -= _DisplayOffsetX;
      Y -= _DisplayOffsetY;

      DrawLine( X, Y + Height - 1, X + Width - 2, Y + Height - 1, highlightPen );
      DrawLine( X + Width - 1, Y, X + Width - 1, Y + Height - 1, highlightPen );
      DrawLine( X, Y + Height - 1, X + 1, Y + Height - 2, regularPen );
      DrawLine( X + Width - 2, Y + 1, X + Width - 1, Y, regularPen );
                
      DrawLine( X, Y, X + Width - 2, Y, darkShadowPen );
      DrawLine( X, Y, X, Y + Height - 2, darkShadowPen );
      DrawLine( X + 1, Y + 1, X + Width - 3, Y + 1, darkPen );
      DrawLine( X + 1, Y + 1, X + 1, Y + Height - 3, darkPen );
      DrawLine( X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2, regularPen );
      DrawLine( X + 2, Y + Height - 2, X + Width - 3, Y + Height - 2, regularPen );
    }



    public void FillSunkenRectangle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      var   highlightPen  = LightenColor( BaseColor );
      var   darkPen       = DarkenColor( BaseColor );
      var   darkShadowPen = DarkenColor( DarkenColor( BaseColor ) );
      var   fillBrush     = BaseColor;

      X -= _DisplayOffsetX;
      Y -= _DisplayOffsetY;

      FillRectangle( X, Y, Width, Height, fillBrush );
      DrawLine( X, Y, X + Width - 2, Y, darkShadowPen );
      DrawLine( X, Y, X, Y + Height - 2, darkShadowPen );
      DrawLine( X + 1, Y + 1, X + Width - 3, Y + 1, darkPen );
      DrawLine( X + 1, Y + 1, X + 1, Y + Height - 3, darkPen );
      DrawLine( X, Y + Height - 1, X + Width - 2, Y + Height - 1, highlightPen );
      DrawLine( X + Width - 1, Y, X + Width - 1, Y + Height - 1, highlightPen );
    }



    public abstract void DrawLine( int X1, int Y1, int X2, int Y2, uint BaseColor );

    public abstract void DrawRectangle( int X, int Y, int Width, int Height, uint BaseColor );


    public abstract void FillRectangle( int X, int Y, int Width, int Height, uint BaseColor );

    public abstract void DrawText( IFont? Font, string Text, int BoundsX, int BoundsY, int Width, int Height, TextAlignment Alignment, int DX = 0, int DY = 0 );

    public static float DPIX { get; set; }
    public static float DPIY { get; set; }
    public abstract IImage? GetImageStretchedDPI( IImage? imageIn );



    public void DrawText( string Text, int BoundsX, int BoundsY, int Width, int Height, TextAlignment Alignment, int DX = 0, int DY = 0 )
    {
      DrawText( _Control.Font, Text, BoundsX, BoundsY, Width, Height, Alignment, DX, DY );
    }



    public abstract void DrawText( IFont? Font, string Text, int BoundsX, int BoundsY, int Width, int Height, TextAlignment Alignment, uint Color );



    public void DrawText( string Text, int BoundsX, int BoundsY, int Width, int Height, TextAlignment Alignment, uint Color )
    {
      DrawText( _Control.Font, Text, BoundsX, BoundsY, Width, Height, Alignment, Color );
    }



    public abstract void DrawDisabledText( string Text, int BoundsX, int BoundsY, int Width, int Height, TextAlignment Alignment, int DX = 0, int DY = 0 );
    public abstract void DrawFocusRect( int X, int Y, int Width, int Height, uint Color );



    public void RenderButton()
    {
      if ( _Control is Button )
      {
        var button = (Button)_Control;
        RenderButton( button.MouseOver, button.Pushed, button.IsDefault, button.ButtonBorder );
      }
    }



    public void RenderButton( bool MouseOver, bool Pushed, bool IsDefault, Button.ButtonStyle Style )
    {
      RenderButton( MouseOver, Pushed, IsDefault, Style, new GR.Math.Rectangle( 0, 0, _Control.Width, _Control.Height ) );
    }



    internal void RenderButton( bool MouseOver, bool Pushed, bool IsDefault, Button.ButtonStyle Style, GR.Math.Rectangle Rect )
    {
      Rect.Offset( -_DisplayOffsetX, -_DisplayOffsetY );

      IImage?   imageToDraw = null;
      if ( _Control is Button )
      {
        imageToDraw = ( (Button)_Control ).Image;
      }
      else if ( _Control is RadioButton )
      {
        imageToDraw = ( (RadioButton)_Control ).Image;
      }
      else if ( _Control is CheckBox )
      {
        imageToDraw = ( (CheckBox)_Control ).Image;
      }
      if ( ( imageToDraw != null ) 
      &&   ( !_Control.Enabled ) )
      {
        imageToDraw = GetGrayScaleBitmap( imageToDraw );
      }

      switch ( Style )
      {
        case Button.ButtonStyle.RAISED:
          if ( !_Control.Enabled )
          {
            if ( Pushed )
            {
              FillSunkenRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackgroundSelected );
            }
            else
            {
              FillRaisedRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackground );
            }
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawDisabledText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED );
          }
          else if ( Pushed )
          {
            FillSunkenRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackgroundSelected );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect, 0, 1 );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED, 0, 1 );
          }
          else if ( MouseOver )
          {
            DrawRaisedRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackground );
            FillRectangle( Rect.Left + 2, Rect.Top + 2, Rect.Width - 4, Rect.Height - 4, ColorControlBackgroundMouseOver );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED );
          }
          else
          {
            FillRaisedRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackground );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED );
          }
          if ( IsDefault )
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, LightenColor( ColorControlText ) );
          }
          break;
        case Button.ButtonStyle.FLAT:
          if ( !_Control.Enabled )
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, DarkenColor( ColorControlBackground ) );
            FillRectangle( Rect.Left + 1, Rect.Top + 1, _Control.Width - 2, _Control.Height - 2, ColorControlBackground );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawDisabledText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED );
          }
          else if ( Pushed )
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, DarkenColor( ColorControlBackgroundSelected ) );
            FillRectangle( Rect.Left + 1, Rect.Top + 1, Rect.Width - 2, Rect.Height - 2, ColorControlBackgroundSelected );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect, 0, 1 );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED, 0, 1 );
          }
          else if ( MouseOver )
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, DarkenColor( ColorControlBackgroundMouseOver ) );
            FillRectangle( Rect.Left + 1, Rect.Top + 1, Rect.Width - 2, Rect.Height - 2, ColorControlBackgroundMouseOver );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED );
          }
          else
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, DarkenColor( ColorControlBackground ) );
            FillRectangle( Rect.Left + 1, Rect.Top + 1, Rect.Width - 2, Rect.Height - 2, ColorControlBackground );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED );
          }
          if ( IsDefault )
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, LightenColor( ColorControlText ) );
          }
          break;
      }

      if ( _Control.Focused )
      {
        DrawFocusRect( Rect.Left + 3, Rect.Top + 3, Rect.Width - 6, Rect.Height - 6, ColorControlText );
      }
    }



    public void RenderCheckBox( string Text, ContentAlignment Alignment, bool MouseOver, bool Pushed, bool Checked )
    {
      var checkBox = (CheckBox)_Control;

      if ( checkBox.Appearance == Appearance.Normal )
      {
        var checkRect = checkBox.GetCheckRect();
        DrawCheckBox( checkRect, MouseOver, Checked );

        var textRect = checkBox.GetTextRect();
        SetClip( textRect );
        DrawText( Text, textRect.Left, textRect.Top, textRect.Width, textRect.Height, TextAlignment.CENTERED, ColorControlText );
      }
      else
      {
        RenderButton( MouseOver, Checked, false, Button.ButtonStyle.RAISED );
      }
    }



    protected abstract void SetClip( Rectangle clipRect );

    public abstract IImage? GetGrayScaleBitmap( IImage Image );



    public void RenderRadioButton( string Text, ContentAlignment Alignment, bool MouseOver, bool Pushed, bool Checked )
    {
      var checkBox = (RadioButton)_Control;

      var checkRect = checkBox.GetRadioRect();
      DrawRadioButton( checkRect, MouseOver, Checked );

      var textRect = checkBox.GetTextRect();
      SetClip( textRect );
      DrawText( Text, textRect.Left, textRect.Top, textRect.Width, textRect.Height, TextAlignment.CENTERED, ColorControlText );
    }



    private void DrawRadioButton( GR.Math.Rectangle CheckRect, bool MouseOver, bool Checked )
    {
      uint    color = ( MouseOver ? ColorControlBackgroundMouseOver: ColorControlBorderFlat );
      DrawCircle( CheckRect.Left, CheckRect.Top, CheckRect.Width, CheckRect.Height, color );
      if ( Checked )
      {
        FillCircle( CheckRect.Left + 2, CheckRect.Top + 2, CheckRect.Width - 5, CheckRect.Height - 5, color );
      }
    }



    public void RenderSlider( int X, int Y, int Width, int Height, bool MouseOver, bool Pushed )
    {
      X -= _DisplayOffsetX;
      Y -= _DisplayOffsetY;
      if ( Pushed )
      {
        FillSunkenRectangle( X, Y, Width, Height, ColorControlBackgroundSelected );
      }
      else if ( MouseOver )
      {
        FillRaisedRectangle( X, Y, Width, Height, ColorControlBackgroundMouseOver );
      }
      else
      {
        FillRaisedRectangle( X, Y, Width, Height, ColorControlBackground );
      }
    }



    public abstract void DrawImage( IImage Image, int X, int Y );
    public abstract void DrawImage( IImage Image, int X, int Y, int Width, int Height );
    public abstract void DrawImage( IImage Image, GR.Math.Rectangle ImageRect );
    public abstract void DrawImageCentered( IImage Image, GR.Math.Rectangle ImageRect, int DX = 0, int DY = 0 );




    public void RenderTreeViewExpansionToggle( bool IsExpanded, GR.Math.Rectangle Rect )
    {
      int     rectSize = Rect.Height;

      DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBorderFlat );
      DrawLine( Rect.Left + 2, Rect.Top + rectSize / 2, Rect.Right - 3, Rect.Top + rectSize / 2, ColorControlBorderFlat );

      if ( !IsExpanded )
      {
        DrawLine( Rect.Left + Rect.Width / 2, Rect.Top + 2, Rect.Left + Rect.Width / 2, Rect.Bottom - 3, ColorControlBorderFlat );
      }
    }



    internal void RenderBorder()
    {
      switch ( _Control.BorderStyle )
      {
        case BorderStyle.RAISED:
          DrawRaisedRectangle( 0, 0, _Control.Width, _Control.Height, ColorControlBackground );
          break;
        case BorderStyle.SUNKEN:
          DrawSunkenRectangle( 0, 0, _Control.Width, _Control.Height, ColorControlBackground );
          break;
        case BorderStyle.FLAT:
          DrawRectangle( 0, 0, _Control.Width, _Control.Height, ColorControlBorderFlat );
          break;
      }
    }



    /*
    internal void RenderTabControl()
    {
      var tabControl = (TabControl)_Control;

      int   X = 0;
      int   Y = tabControl._TabHeight;
      int   Width = tabControl.ClientSize.Width;
      int   Height = tabControl.ClientSize.Height - tabControl._TabHeight;

      // bottom, left, right border
      uint BaseColor = ColorControlActiveBackground;
      var   regularPen    = ColoredPen( BaseColor );
      var   highlightPen  = ColoredPen( LightenColor( BaseColor ) );
      var   darkPen       = ColoredPen( DarkenColor( BaseColor ) );
      var   darkShadowPen = ColoredPen( DarkenColor( DarkenColor( BaseColor ) ) );

      X -= _DisplayOffsetX;
      Y -= _DisplayOffsetY;

      _G.DrawLine( regularPen, X, Y, X, Y + Height - 2 );
      _G.DrawLine( regularPen, X, Y + Height - 1, X + 1, Y + Height - 2 );

      _G.DrawLine( highlightPen, X + 1, Y + 1, X + 1, Y + Height - 3 );
      _G.DrawLine( darkPen, X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2 );
      _G.DrawLine( darkPen, X + 2, Y + Height - 2, X + Width - 3, Y + Height - 2 );
      _G.DrawLine( darkShadowPen, X + Width - 1, Y + 1, X + Width - 1, Y + Height - 1 );
      _G.DrawLine( darkShadowPen, X + 1, Y + Height - 1, X + Width - 2, Y + Height - 1 );

      int     rightestX = 0;
      for ( int i = 0; i < tabControl.TabPages.Count; ++i )
      {
        var rect = tabControl.GetTabRect( i );
        rightestX = rect.Right;

        RenderTabControlTab( rect, tabControl.TabPages[i].Text, tabControl.MouseOverItem == i, tabControl.SelectedIndex == i );
      }

      // top border of tab control body to the right of tabs
      if ( rightestX < tabControl.ClientSize.Width )
      {
        _G.DrawLine( highlightPen, rightestX + 1, Y - 1, tabControl.ClientSize.Width, Y - 1 );
      }
    }
    */



    private void RenderTabControlTab( GR.Math.Rectangle Rect, string Text, bool MouseOver, bool Selected )
    {
      if ( Selected )
      {
        int   X = Rect.Left;
        int   Y = Rect.Top;
        int   Width = Rect.Width;
        int   Height = Rect.Height;

        uint baseColor      = ColorControlActiveBackground;
        var   regularPen    = baseColor;
        var   highlightPen  = LightenColor( baseColor );
        var   darkPen       = DarkenColor( baseColor );
        var   darkShadowPen = DarkenColor( DarkenColor( baseColor ) );

        X -= _DisplayOffsetX;
        Y -= _DisplayOffsetY;

        FillRectangle( X, Y, Width, Height, baseColor );

        DrawLine( X, Y, X + Width - 2, Y, regularPen );
        DrawLine( X, Y, X, Y + Height - 2, regularPen );
        DrawLine( X, Y + Height - 1, X + 1, Y + Height - 2, regularPen );
        DrawLine( X + Width - 2, Y + 1, X + Width - 1, Y, regularPen );

        DrawLine( X + 1, Y + 1, X + Width - 3, Y + 1, highlightPen );
        DrawLine( X + 1, Y + 1, X + 1, Y + Height - 3, highlightPen );
        DrawLine( X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2, darkPen );
        DrawLine( X + Width - 1, Y + 1, X + Width - 1, Y + Height - 1, darkShadowPen );

        DrawText( Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED );
      }
      else
      {
        int   X = Rect.Left;
        int   Y = Rect.Top;
        int   Width = Rect.Width;
        int   Height = Rect.Height;

        uint baseColor      = ColorControlActiveBackground;
        var   regularPen    = baseColor;
        var   highlightPen  = LightenColor( baseColor );
        var   darkPen       = DarkenColor( baseColor );
        var   darkShadowPen = DarkenColor( DarkenColor( baseColor ) );

        X -= _DisplayOffsetX;
        Y -= _DisplayOffsetY;

        if ( MouseOver )
        {
          FillRectangle( X, Y, Width, Height, ColorControlBackgroundMouseOver );
        }
        else
        {
          FillRectangle( X, Y, Width, Height, DarkenColor( baseColor ) );
        }

        DrawLine( X, Y, X + Width - 2, Y, regularPen );
        DrawLine( X, Y, X, Y + Height - 2, regularPen );
        DrawLine( X, Y + Height - 1, X + 1, Y + Height - 2, regularPen );
        DrawLine( X + Width - 2, Y + 1, X + Width - 1, Y, regularPen );

        DrawLine( X + 1, Y + 1, X + Width - 3, Y + 1, highlightPen );
        DrawLine( X + 1, Y + 1, X + 1, Y + Height - 3, highlightPen );
        DrawLine( X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2, darkPen );
        DrawLine( X + Width - 1, Y + 1, X + Width - 1, Y + Height - 1, darkShadowPen );

        DrawText( Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED, 0, 2 );
      }
    }



    /*
    internal void RenderCheckBox( string Text, ContentAlignment Alignment, bool MouseOver, bool Pushed, bool Checked )
    {
      var checkBox = (CheckBox)_Control;

      var checkRect = checkBox.GetCheckRect();
      DrawCheckBox( checkRect, MouseOver, Checked );

      var textRect = checkBox.GetTextRect();
      _G.SetClip( textRect );
      DrawText( Text, textRect.Left, textRect.Top, textRect.Width, textRect.Height, TextAlignment.CENTERED, ColorControlText );
    }
    */



    private void DrawCheckBox( GR.Math.Rectangle CheckRect, bool MouseOver, bool Checked )
    {
      uint    color = ColorControlBorderFlat;
      uint    bgColor = ( MouseOver ? ColorControlBackgroundMouseOver: ColorControlActiveBackground );
      DrawRectangle( CheckRect.Left, CheckRect.Top, CheckRect.Width, CheckRect.Height, color );
      FillRectangle( CheckRect.Left + 1, CheckRect.Top + 1, CheckRect.Width - 2, CheckRect.Height - 2, bgColor );
      if ( Checked )
      {
        DrawLine( CheckRect.Left, CheckRect.Top, CheckRect.Right - 1, CheckRect.Bottom - 1, color );
        DrawLine( CheckRect.Left, CheckRect.Bottom - 1, CheckRect.Right - 1, CheckRect.Top, color );
      }
    }



    public abstract void DrawCircle( int X, int Y, int Width, int Height, uint BaseColor );
    public abstract void FillCircle( int X, int Y, int Width, int Height, uint BaseColor );



    public abstract IImage? GetSystemImage( SystemImage image );
    public abstract IImage? GetStateBitmap( IImage? Bitmap, bool Enabled );



    public void DrawArrowUp( int X, int Y, int Width, int Height, bool Enabled )
    {
      var imageToDraw = GetStateBitmap( GetSystemImage( SystemImage.ARROW_UP ), Enabled );
      if ( imageToDraw != null )
      {
        DrawImageCentered( imageToDraw, new GR.Math.Rectangle( X, Y, Width, Height ) );
      }
    }



    public void DrawArrowDown( int X, int Y, int Width, int Height, bool Enabled )
    {
      var imageToDraw = GetStateBitmap( GetSystemImage( SystemImage.ARROW_DOWN ), Enabled );
      if ( imageToDraw != null )
      {
        DrawImageCentered( imageToDraw, new GR.Math.Rectangle( X, Y, Width, Height ) );
      }
    }



    public void DrawArrowLeft( int X, int Y, int Width, int Height, bool Enabled )
    {
      var imageToDraw = GetStateBitmap( GetSystemImage( SystemImage.ARROW_LEFT ), Enabled );
      if ( imageToDraw != null )
      {
        DrawImageCentered( imageToDraw, new GR.Math.Rectangle( X, Y, Width, Height ) );
      }
    }



    public void DrawArrowRight( int X, int Y, int Width, int Height, bool Enabled )
    {
      var imageToDraw = GetStateBitmap( GetSystemImage( SystemImage.ARROW_RIGHT ), Enabled );
      if ( imageToDraw != null )
      {
        DrawImageCentered( imageToDraw, new GR.Math.Rectangle( X, Y, Width, Height ) );
      }
    }



    public void DrawTreeViewNodeImage( TreeView.TreeNode Node )
    {
      var treeView = (TreeView)_Control;
      if ( ( treeView.ImageList == null )
      ||   ( treeView.ImageList.Images.Count == 0 ) )
      {
        return;
      }

      var imageRect = treeView.GetImageRect( Node );
      int imageIndex = Node.ImageIndex;
      if ( ( imageIndex < 0 )
      ||   ( imageIndex >= treeView.ImageList.Images.Count ) )
      {
        imageIndex = 0;
      }

      DrawImageCentered( treeView.ImageList.Images[imageIndex], imageRect );
    }



    public void DrawTreeViewNode( TreeView.TreeNode Node )
    {
      var treeView = (TreeView)_Control;

      var rect = Node.Bounds;

      // expand toggle
      if ( Node.Nodes.Count > 0 )
      {
        var toggleRect = treeView.GetToggleRect( Node );

        RenderTreeViewExpansionToggle( Node.IsExpanded, toggleRect );
      }
      if ( ( treeView.ImageList != null )
      &&   ( treeView.ImageList.Images.Count > 0 ) )
      {
        treeView.RenderNodeImage( this, Node );
      }

      RenderTreeViewNodeText( Node, rect );
    }



    public void RenderTreeView()
    {
      var treeView = (TreeView)_Control;

      FillRectangle( 0, 0, _Control.ClientSize.Width, _Control.ClientSize.Height, ColorControlActiveBackground );

      SetClip( new Rectangle( 0, 0, _Control.ActualWorkWidth, _Control.ActualWorkHeight ) );

      var node = treeView.FirstVisibleNode;

      for ( int i = 0; i <= treeView.VisibleItemCount; ++i )
      {
        if ( node == null )
        {
          break;
        }

        treeView.RenderNode( this, node );

        node = TreeView.GetNextVisibleNode( node );
      }
    }



    public void RenderTreeViewNodeText( TreeView.TreeNode Node, GR.Math.Rectangle Rect )
    {
      var treeView = (TreeView)_Control;

      var fontToUse = treeView.Font;
      if ( Node.NodeFont != null )
      {
        fontToUse = Node.NodeFont;
      }

      if ( Node == treeView.SelectedNode )
      {
        FillRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackgroundSelected );

        DrawText( fontToUse, Node.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.LEFT | TextAlignment.CENTERED_V, ColorControlTextSelected );
        DrawFocusRect( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlText );
      }
      else if ( Node == treeView.MouseOverNode )
      {
        FillRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackgroundMouseOver );
        DrawText( fontToUse, Node.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.LEFT | TextAlignment.CENTERED_V, ColorControlTextMouseOver );
      }
      else
      {
        DrawText( fontToUse, Node.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.LEFT | TextAlignment.CENTERED_V );
      }

      /*
      // If the node has focus, draw the focus rectangle large, making
      // it large enough to include the text of the node tag, if present.
      if ( e.State & TreeNodeStates.Focused ) != 0 )
      {
        using ( Pen focusPen = new Pen( GR.Color.Helper.FromARGB( Core.Settings.FGColor( ColorableElement.CONTROL_TEXT ) ) ) )
        {
          focusPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
          bounds.Size = new Size( bgBounds.Width - 1, bgBounds.Height - 1 );
          bounds.Offset( -3, 0 );
          e.Graphics.DrawRectangle( focusPen, bounds );
        }
      }*/
    }



    public void RenderListBox()
    {
      var listBox = (ListBox)_Control;

      FillRectangle( 0, 0, _Control.ClientSize.Width, _Control.ClientSize.Height, ColorControlActiveBackground );

      SetClip( new Rectangle( 0, 0, _Control.ActualWorkWidth, _Control.ActualWorkHeight ) );

      int   firstItem = listBox.FirstVisibleItemIndex;

      for ( int i = 0; i <= listBox.VisibleItemCount; ++i )
      {
        int   realIndex = firstItem + i;
        if ( realIndex >= listBox.Items.Count )
        {
          break;
        }
        var item = listBox.Items[realIndex];
        var rect = listBox.GetItemRect( realIndex );

        if ( realIndex == listBox.SelectedIndex )
        {
          FillRectangle( rect.Left, rect.Top, rect.Width, rect.Height, ColorControlBackgroundSelected );

          DrawText( item.Text, rect.Left, rect.Top, rect.Width, rect.Height, TextAlignment.LEFT, ColorControlTextSelected );
          DrawFocusRect( rect.Left, rect.Top, rect.Width, rect.Height, ColorControlText );
        }
        else if ( realIndex == listBox.MouseOverItem )
        {
          FillRectangle( rect.Left, rect.Top, rect.Width, rect.Height, ColorControlBackgroundMouseOver );
          DrawText( item.Text, rect.Left, rect.Top, rect.Width, rect.Height, TextAlignment.LEFT, ColorControlTextMouseOver );
        }
        else
        {
          DrawText( item.Text, rect.Left, rect.Top, rect.Width, rect.Height, TextAlignment.LEFT );
        }

      }
    }



    /*
    internal void RenderGroupBox( string Text )
    {
      var groupBox = (GroupBox)_Control;

      var clientRect = groupBox.ClientRectangle;
      clientRect.Inflate( -8, -8 );

      DrawRectangle( clientRect.Left, clientRect.Top, clientRect.Width, clientRect.Height, ColorControlBackground );

      if ( !groupBox.HasCheckBox )
      {
        var textRect = groupBox.GetTextRect();
        FillRectangle( textRect.Left, textRect.Top, textRect.Width, textRect.Height, ColorControlInActiveBackground );
        DrawText( Text, textRect.Left, textRect.Top, textRect.Width, textRect.Height, TextAlignment.CENTERED_H, ColorControlText );
      }
    }
    */



    public void RenderFullControl( Control control )
    {
      if ( !control.Visible )
      {
        return;
      }
      SetClip( control.Bounds );
      _DisplayOffsetX = control.X;
      _DisplayOffsetY = control.Y;
      control.PaintNonClient( this );

      var client = control.ClientRectangle;
      _DisplayOffsetX = client.X + control.X;
      _DisplayOffsetY = client.Y + control.Y;
      SetClip( new Rectangle( _DisplayOffsetX, _DisplayOffsetY, client.Width, client.Height ) );
      control.Paint( this );
      foreach ( var child in control.Controls )
      {
        if ( !child.Visible )
        {
          continue;
        }
        RenderFullControl( child );
      }
    }


  }
}
