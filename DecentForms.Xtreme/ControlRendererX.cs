using GR.Image;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using Xtreme;
using static System.Net.Mime.MediaTypeNames;



namespace DecentForms.WinForms
{
  public class ControlRendererX : ControlRenderer
  {
    private XMRenderer        _renderer;

    private static Dictionary<IImage,IImage>    _GrayscaledImageCache = new Dictionary<IImage, IImage>();
    private static Dictionary<string,IImage>    _ImageCache = new Dictionary<string, IImage>();

    private static XMTextureSection   EmptySection = new XMTextureSection();



    static ControlRendererX()
    {
      //DPIX = DPIHandler.DPIX;
      //DPIY = DPIHandler.DPIY;
    }



    public ControlRendererX( XMRenderer renderer )
    {
      _renderer = renderer;
    }



    public override void DrawLine( int X1, int Y1, int X2, int Y2, uint BaseColor )
    {
      _renderer.SetShader( ShaderType.ST_FLAT_NO_TEXTURE );

      X1 += _DisplayOffsetX;
      Y1 += _DisplayOffsetY;
      X2 += _DisplayOffsetX;
      Y2 += _DisplayOffsetY;

      _renderer.RenderLine2d( X1, Y1, X2, Y2, BaseColor );
    }



    public override void DrawRectangle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      _renderer.SetShader( ShaderType.ST_FLAT_NO_TEXTURE );

      X += _DisplayOffsetX;
      Y += _DisplayOffsetY;

      _renderer.RenderRect2d( X, Y, Width - 1, Height - 1, BaseColor );
    }



    public override void FillRectangle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      _renderer.SetShader( ShaderType.ST_FLAT_NO_TEXTURE );

      X += _DisplayOffsetX;
      Y += _DisplayOffsetY;

      _renderer.RenderQuad2d( X, Y, Width, Height, BaseColor );
    }



    public override void InternalDrawText( IFont font, int xx, int yy, string line, uint color )
    {
      _renderer.SetShader( ShaderType.ST_ALPHA_BLEND_AND_TEST );
      _renderer.RenderText2d( ( (FontX)font ).NativeHandle, xx, yy, line, color );
    }




    public override void DrawFocusRect( int X, int Y, int Width, int Height, uint Color )
    {
      _renderer.SetShader( ShaderType.ST_FLAT_NO_TEXTURE );

      X += _DisplayOffsetX;
      Y += _DisplayOffsetY;

      _renderer.RenderRect2d( X, Y, Width, Height, Color );
    }



    public override void DrawBackground( GR.Math.Rectangle area, DecentForms.ColorIndex colorIndex = DecentForms.ColorIndex.BTNFACE )
    {
      _renderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );

      base.DrawBackground( area, colorIndex );
    }



    internal void RenderButton( bool MouseOver, bool Pushed, bool IsDefault, Button.ButtonStyle Style, GR.Math.Rectangle Rect )
    {
      if ( _Control == null )
      {
        return;
      }
      Rect.Offset( -_DisplayOffsetX, -_DisplayOffsetY );

      IImage?   imageToDraw = _Control.CustomSection( CustomTextureSections.BUTTON );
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
            DrawDisabledText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED_H );
          }
          else if ( Pushed )
          {
            FillSunkenRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackgroundSelected );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect, 0, 1 );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED_H, 0, 1 );
          }
          else if ( MouseOver )
          {
            DrawRaisedRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackground );
            FillRectangle( Rect.Left + 2, Rect.Top + 2, Rect.Width - 4, Rect.Height - 4, ColorControlBackgroundMouseOver );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED_H );
          }
          else
          {
            FillRaisedRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, ColorControlBackground );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED_H );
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
            DrawDisabledText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED_H );
          }
          else if ( Pushed )
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, DarkenColor( ColorControlBackgroundSelected ) );
            FillRectangle( Rect.Left + 1, Rect.Top + 1, Rect.Width - 2, Rect.Height - 2, ColorControlBackgroundSelected );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect, 0, 1 );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED_H, 0, 1 );
          }
          else if ( MouseOver )
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, DarkenColor( ColorControlBackgroundMouseOver ) );
            FillRectangle( Rect.Left + 1, Rect.Top + 1, Rect.Width - 2, Rect.Height - 2, ColorControlBackgroundMouseOver );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED_H );
          }
          else
          {
            DrawRectangle( Rect.Left, Rect.Top, Rect.Width, Rect.Height, DarkenColor( ColorControlBackground ) );
            FillRectangle( Rect.Left + 1, Rect.Top + 1, Rect.Width - 2, Rect.Height - 2, ColorControlBackground );
            if ( imageToDraw != null )
            {
              DrawImageCentered( imageToDraw, Rect );
            }
            DrawText( _Control.Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED_H );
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



    public override IImage? GetGrayScaleBitmap( IImage Image )
    {
      if ( _GrayscaledImageCache.TryGetValue( Image, out IImage? cachedImage ) )
      {
        if ( cachedImage != null )
        {
          return cachedImage;
        }
        return cachedImage;
      }

      /*
      var newBitmap = ToBitmap( Image );

      // Lock the bitmap's bits.  
      Rectangle rect = new Rectangle(0, 0, newBitmap.Width, newBitmap.Height);
      System.Drawing.Imaging.BitmapData bmpData =
            newBitmap.LockBits(rect, System.Drawing.Imaging.ImageLockMode.ReadWrite,
            newBitmap.PixelFormat);

      // Get the address of the first line.
      IntPtr ptr = bmpData.Scan0;

      // Declare an array to hold the bytes of the bitmap.
      int bytes  = Math.Abs( bmpData.Stride ) * newBitmap.Height;
      byte[] rgbValues = new byte[bytes];

      // Copy the RGB values into the array.
      System.Runtime.InteropServices.Marshal.Copy( ptr, rgbValues, 0, bytes );

      for ( int counter = 0; counter < rgbValues.Length; counter += 4 )
      {
        if ( rgbValues[counter + 3] > 0 ) 
        {
          byte  r = rgbValues[counter + 0];
          byte  g = rgbValues[counter + 1];
          byte  b = rgbValues[counter + 2];

          byte finalValue = 0xc0;

          rgbValues[counter + 0] = (byte)( ( finalValue * 3 + r ) / 4 );
          rgbValues[counter + 1] = (byte)( ( finalValue * 3 + g ) / 4 );
          rgbValues[counter + 2] = (byte)( ( finalValue * 3 + b ) / 4 );
        }
      }

      // Copy the RGB values back to the bitmap
      System.Runtime.InteropServices.Marshal.Copy( rgbValues, 0, ptr, bytes );

      // Unlock the bits.
      newBitmap.UnlockBits( bmpData );
      var newImg = new ImageX( newBitmap ); 
      _GrayscaledImageCache.Add( Image, newImg );

      return newImg;
      */
      return Image;
    }



    private XMTextureSection ToBitmap( IImage image )
    {
      if ( image is ImageX )
      {
        return ( (ImageX)image ).NativeHandle;
      }
      return EmptySection;
    }



    public override void DrawImageSection( IImage image, int x, int y, int xOffset, int yOffset, int width, int height, uint color = 0xffffffff )
    {
      var section = ( (ImageX)image ).NativeHandle;
      var sectionSection = new XMTextureSection( section.m_pTexture, xOffset, yOffset, width, height, 0 );

      DrawImage( image, x, y, color );
    }



    public override void DrawImage( IImage Image, int X, int Y, uint color = 0xffffffff )
    {
      if ( Image.Format.HasAlpha() )
      {
        _renderer.SetShader( ShaderType.ST_ALPHA_BLEND_AND_TEST );
      }
      else
      {
        _renderer.SetShader( ShaderType.ST_FLAT );
      }
      _renderer.RenderTextureSection2d( X + _DisplayOffsetX, Y + _DisplayOffsetY, ( (ImageX)Image ).NativeHandle, color );
    }



    public override void DrawImage( IImage Image, int X, int Y, int Width, int Height, uint color = 0xffffffff )
    {
      if ( Image.Format.HasAlpha() )
      {
        _renderer.SetShader( ShaderType.ST_ALPHA_BLEND_AND_TEST );
      }
      else
      {
        _renderer.SetShader( ShaderType.ST_FLAT );
      }
      _renderer.RenderTextureSection2d( X + _DisplayOffsetX, Y + _DisplayOffsetY, ( (ImageX)Image ).NativeHandle, color, Width, Height );
    }



    public override void DrawImage( IImage Image, GR.Math.Rectangle ImageRect, uint color = 0xffffffff )
    {
      if ( Image.Format.HasAlpha() )
      {
        _renderer.SetShader( ShaderType.ST_ALPHA_BLEND_AND_TEST );
      }
      else
      {
        _renderer.SetShader( ShaderType.ST_FLAT );
      }
      _renderer.RenderTextureSection2d( ImageRect.X + _DisplayOffsetX, ImageRect.Y + _DisplayOffsetY, ( (ImageX)Image ).NativeHandle, color, ImageRect.Width, ImageRect.Height );
    }



    public override void DrawImageCentered( IImage Image, GR.Math.Rectangle ImageRect, int DX = 0, int DY = 0 )
    {
      if ( Image.Format.HasAlpha() )
      {
        _renderer.SetShader( ShaderType.ST_ALPHA_BLEND_AND_TEST );
      }
      else
      {
        _renderer.SetShader( ShaderType.ST_FLAT );
      }
      _renderer.RenderTextureSection2d( ImageRect.X + ( ImageRect.Width - Image.Width ) / 2 + DX + _DisplayOffsetX,
                                        ImageRect.Y + ( ImageRect.Height - Image.Height ) / 2 + DY + _DisplayOffsetY,
                                        ( (ImageX)Image ).NativeHandle, 0xffffffff );
    }



    internal void RenderBorder()
    {
      if ( _Control == null )
      {
        return;
      }
      switch ( _Control.BorderStyle )
      {
        case BorderStyle.RAISED:
          DrawRaisedRectangle( 0, 0, _Control.Width, _Control.Height, ColorControlBackground );
          break;
        case BorderStyle.SUNKEN:
          DrawSunkenRectangle( 0, 0, _Control.Width, _Control.Height, ColorControlBackground );
          break;
        case BorderStyle.FLAT:
          DrawRectangle( 0, 0, _Control.Width, _Control.Height, _Control.Color( ColorIndex.THIN_BORDER ) );
          break;
      }
    }



    public override void DrawCircle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      // TODO
      /*
      var   borderPen       = ColoredPen( BaseColor );

      X += _DisplayOffsetX;
      Y += _DisplayOffsetY;

      _G.DrawArc( borderPen, X, Y, Width - 1, Height - 1, 0, 360 );*/
    }



    public override void FillCircle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      // TODO
      /*
      var   fillBrush = new SolidBrush( Color.FromArgb( (int)BaseColor ) );

      _G.FillPie( fillBrush, X, Y, Width, Height, 0, 360 );
      */
    }



    public override IImage? GetStateBitmap( IImage? Bitmap, bool Enabled )
    {
      if ( Enabled )
      {
        return Bitmap;
      }
      if ( Bitmap == null )
      {
        return null;
      }
      return GetGrayScaleBitmap( Bitmap );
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



    public override void PerformSetClip( int x, int y, int width, int height )
    {

      var vp = new XMViewport();
      vp.X        = x;
      vp.Y        = y; 
      vp.Width    = width; 
      vp.Height   = height;

      _renderer.SetViewport( vp );
    }



    public override GR.Math.Rectangle GetClipRect()
    {
      var vp = _renderer.Viewport();

      return new GR.Math.Rectangle( vp.X - _DisplayOffsetX, vp.Y - _DisplayOffsetY, vp.Width, vp.Height );
    }




    public override IImage? GetImageStretchedDPI( IImage? imageIn )
    {
      throw new NotImplementedException();
    }



    public override void DrawEdge( DecentForms.VisualFlagType EdgeType, GR.Math.Rectangle rect, bool UseSectionsIfAvailable = false )
    {
      _renderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );

      base.DrawEdge( EdgeType, rect, UseSectionsIfAvailable );
    }



    public override void DrawEdgePart( DecentForms.VisualFlagType EdgeType, DecentForms.SectionType section, GR.Math.Rectangle rect )
    {
      _renderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );

      base.DrawEdgePart( EdgeType, section, rect );
    }



    public override IImage? CreateImage( string imageDataHex, int width, int height, GR.Image.ImageFormat format )
    {
      var texture = _renderer.CreateTexture( width, height, (GR.Graphic.eImageFormat)format, imageDataHex );
      if ( texture == null )
      {
        return null;
      }
      return new ImageX( new XMTextureSection( texture, 0, 0, width, height, 0 ) );
    }


  }
}
