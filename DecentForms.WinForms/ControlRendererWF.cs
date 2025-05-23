using System.Drawing.Imaging;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;



namespace DecentForms.WinForms
{
  public class ControlRendererWF : ControlRenderer
  {
    private Graphics        _G;

    private static Dictionary<IImage,IImage>    _GrayscaledImageCache = new Dictionary<IImage, IImage>();

    private static string   _BitmapArrowUpData    = "424D760200000000000036000000280000000C0000000C00000001002000000000000000000000000000000000000000000000000000DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FF000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00";
    private static string   _BitmapArrowDownData  = "424D760200000000000036000000280000000C0000000C00000001002000000000000000000000000000000000000000000000000000DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FF000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00";
    private static string   _BitmapArrowLeftData  = "424D760200000000000036000000280000000C0000000C00000001002000000000000000000000000000000000000000000000000000DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00";
    private static string   _BitmapArrowRightData = "424D760200000000000036000000280000000C0000000C00000001002000000000000000000000000000000000000000000000000000DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00";

    private static Bitmap   _BitmapArrowUp;
    private static Bitmap   _BitmapArrowDown;
    private static Bitmap   _BitmapArrowLeft;
    private static Bitmap   _BitmapArrowRight;

    private static Bitmap   EmptyBitmap = new Bitmap( 0, 0 );



    static ControlRendererWF()
    {
      _BitmapArrowUp    = ImageFromHex( _BitmapArrowUpData );
      _BitmapArrowDown  = ImageFromHex( _BitmapArrowDownData );
      _BitmapArrowLeft  = ImageFromHex( _BitmapArrowLeftData );
      _BitmapArrowRight = ImageFromHex( _BitmapArrowRightData );

      DPIX = DPIHandler.DPIX;
      DPIY = DPIHandler.DPIY;
    }



    public static Bitmap ImageFromHex( string ImageData )
    {
      byte[] imageBytes = StringToByteArray( ImageData );
      return ByteArrayToBitmap( imageBytes );
    }



    public static byte[] StringToByteArray( String HexString )
    {
      int numberOfChars = HexString.Length / 2;
      byte[] byteArray = new byte[numberOfChars];
      using ( var sr = new System.IO.StringReader( HexString ) )
      {
        for ( int i = 0; i < numberOfChars; i++ )
        {
          byteArray[i] = Convert.ToByte( new string( new char[2] { (char)sr.Read(), (char)sr.Read() } ), 16 );
        }
      }
      return byteArray;
    }



    public static Bitmap ByteArrayToBitmap( byte[] pData )
    {
      var mStream = new MemoryStream();
      mStream.Write( pData, 0, Convert.ToInt32( pData.Length ) );
      Bitmap bm = new Bitmap( mStream, false );
      mStream.Dispose();

      // HACK clone bitmap to keep alpha working (Bitmap from stream doesn't set 32bit with alpha format!)
      var clearBitmap = new Bitmap( bm.Width, bm.Height, PixelFormat.Format32bppArgb );

      // Lock the bitmap's bits.  
      Rectangle rect = new Rectangle( 0, 0, bm.Width, bm.Height );

      System.Drawing.Imaging.BitmapData bmpDataSource = bm.LockBits( rect, System.Drawing.Imaging.ImageLockMode.ReadWrite, bm.PixelFormat );
      System.Drawing.Imaging.BitmapData bmpDataTarget = clearBitmap.LockBits( rect, System.Drawing.Imaging.ImageLockMode.ReadWrite, clearBitmap.PixelFormat );

      // Get the address of the first line.
      IntPtr ptrSource = bmpDataSource.Scan0;
      IntPtr ptrTarget = bmpDataTarget.Scan0;
      int bytes  = Math.Abs( bmpDataTarget.Stride ) * clearBitmap.Height;
      byte[] rgbValues = new byte[bytes];

      // Copy the RGB values into the array.
      System.Runtime.InteropServices.Marshal.Copy( ptrSource, rgbValues, 0, bytes );
      System.Runtime.InteropServices.Marshal.Copy( rgbValues, 0, ptrTarget, bytes );

      // Unlock the bits.
      bm.UnlockBits( bmpDataSource );
      clearBitmap.UnlockBits( bmpDataTarget );

      bm.Dispose();

      return clearBitmap;
    }



    public ControlRendererWF( Graphics G, Control control ) : base( control )
    {
      _G = G;
    }



    internal Color ToColor( uint ColorValue )
    {
      return Color.FromArgb( unchecked( (int)ColorValue ) );
    }



    public override void DrawLine( int X1, int Y1, int X2, int Y2, uint BaseColor )
    {
      var   borderPen       = ColoredPen( BaseColor );

      X1 -= _DisplayOffsetX;
      Y1 -= _DisplayOffsetY;
      X2 -= _DisplayOffsetX;
      Y2 -= _DisplayOffsetY;

      _G.DrawLine( borderPen, X1, Y1, X2, Y2 );
    }



    public override void DrawRectangle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      var   borderPen       = ColoredPen( BaseColor );

      X -= _DisplayOffsetX;
      Y -= _DisplayOffsetY;

      _G.DrawRectangle( borderPen, X, Y, Width - 1, Height - 1 );
    }



    public override void FillRectangle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      var   fillBrush = new SolidBrush( Color.FromArgb( (int)BaseColor ) );

      _G.FillRectangle( fillBrush, X, Y, Width, Height );
    }



    private Pen ColoredPen( uint BaseColor )
    {
      return new Pen( ToColor( BaseColor ) );
    }



    public void DrawText( System.Drawing.Font Font, string Text, int BoundsX, int BoundsY, int Width, int Height, TextAlignment Alignment, uint Color )
    {
      BoundsX -= _DisplayOffsetX;
      BoundsY -= _DisplayOffsetY;

      TextRenderer.DrawText( _G, Text, Font, new Rectangle( BoundsX, BoundsY, Width, Height ), ToColor( Color ), MapAlignmentToFlags( Alignment ) | TextFormatFlags.PreserveGraphicsClipping );
    }



    private TextFormatFlags MapAlignmentToFlags( TextAlignment Alignment )
    {
      var flags = TextFormatFlags.Default;
      if ( ( Alignment & TextAlignment.LEFT ) != 0 )
      {
        flags |= TextFormatFlags.Left;
      }
      if ( ( Alignment & TextAlignment.RIGHT ) != 0 )
      {
        flags |= TextFormatFlags.Right;
      }
      if ( ( Alignment & TextAlignment.TOP ) != 0 )
      {
        flags |= TextFormatFlags.Top;
      }
      if ( ( Alignment & TextAlignment.BOTTOM ) != 0 )
      {
        flags |= TextFormatFlags.Bottom;
      }
      if ( ( Alignment & TextAlignment.CENTERED_H ) != 0 )
      {
        flags |= TextFormatFlags.HorizontalCenter;
      }
      if ( ( Alignment & TextAlignment.CENTERED_V ) != 0 )
      {
        flags |= TextFormatFlags.VerticalCenter;
      }

      return flags;
    }



    public override void DrawDisabledText( string Text, int BoundsX, int BoundsY, int Width, int Height, TextAlignment Alignment, int DX = 0, int DY = 0 )
    {
      if ( ( _Control == null )
      ||   ( _Control.Font == null ) )
      {
        return;
      }

      BoundsX -= _DisplayOffsetX;
      BoundsY -= _DisplayOffsetY;

      //TextRenderer.DrawText( _G, Text, _Control.Font, new Rectangle( BoundsX + DX, BoundsY + DY, Width, Height ), ToColor( ColorControlText ) );
      //TextRenderer.DrawText( _G, Text, _Control.Font, new Rectangle( BoundsX + DX + 1, BoundsY + DY, Width, Height ), ToColor( LightenColor( ColorControlBackground ) ) );
      TextRenderer.DrawText( _G, Text, ( (FontWF)_Control.Font ).NativeHandle, new Rectangle( BoundsX + DX, BoundsY + DY, Width, Height ), ToColor( DarkenColor( DarkenColor( ColorControlBackground ) ) ) );
    }



    public override void DrawFocusRect( int X, int Y, int Width, int Height, uint Color )
    {
      var   focusRectPen = ColoredPen( Color );
      focusRectPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;

      X -= _DisplayOffsetX;
      Y -= _DisplayOffsetY;

      _G.DrawRectangle( focusRectPen, X, Y, Width - 1, Height - 1 );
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
        /*
        if ( ( rgbValues[counter + 3] == 0xff )
        &&   ( rgbValues[counter + 0] == 0xda )
        &&   ( rgbValues[counter + 1] == 0xda )
        &&   ( rgbValues[counter + 2] == 0xda ) )
        {
          // make transparent
          rgbValues[counter + 3] = 0;
        } 
        else*/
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
      /*
      using ( Graphics g = Graphics.FromImage( newBitmap ) )
      {
        ColorMatrix colorMatrix = new ColorMatrix(new float[][]
        {
            new float[] { 0.3f, 0.3f, 0.3f, 0, 0 },
            new float[] { 0.59f, 0.59f, 0.59f, 0, 0 },
            new float[] { 0.11f, 0.11f, 0.11f, 0, 0 },
            new float[] { 0, 0, 0, 1, 0 },
            new float[] { 0, 0, 0, 0, 1 }
        });

        using ( ImageAttributes attributes = new ImageAttributes() )
        {
          attributes.SetColorMatrix( colorMatrix );
          g.DrawImage( Image, new Rectangle( 0, 0, Image.Width, Image.Height ), 0, 0, Image.Width, Image.Height, GraphicsUnit.Pixel, attributes );
        }
      }*/
      var newImg = new ImageWF( newBitmap ); 
      _GrayscaledImageCache.Add( Image, newImg );

      return newImg;
    }



    private Bitmap ToBitmap( IImage image )
    {
      if ( image is ImageWF )
      {
        return ( (ImageWF)image ).NativeHandle;
      }
      return EmptyBitmap;
    }



    public override void DrawImage( IImage Image, int X, int Y )
    {
      _G.DrawImage( ToBitmap( Image ), X - _DisplayOffsetX, Y - _DisplayOffsetY, Image.Width, Image.Height );
    }



    public override void DrawImage( IImage Image, int X, int Y, int Width, int Height )
    {
      _G.DrawImage( ToBitmap( Image ), X - _DisplayOffsetX, Y - _DisplayOffsetY, Width, Height );
    }



    public override void DrawImage( IImage Image, GR.Math.Rectangle ImageRect )
    {
      _G.DrawImage( ToBitmap( Image ), ImageRect.X - _DisplayOffsetX, ImageRect.Y - _DisplayOffsetY, Image.Width, Image.Height );
    }



    public override void DrawImageCentered( IImage Image, GR.Math.Rectangle ImageRect, int DX = 0, int DY = 0 )
    {
      _G.DrawImage( ToBitmap( Image ), 
                    ImageRect.X + ( ImageRect.Width - Image.Width ) / 2 + DX - _DisplayOffsetX,
                    ImageRect.Y + ( ImageRect.Height - Image.Height ) / 2 + DY - _DisplayOffsetY,
                    Image.Width, Image.Height );
    }



    public void RenderTreeViewExpansionToggle( bool IsExpanded, Rectangle Rect )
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



    private void RenderTabControlTab( Rectangle Rect, string Text, bool MouseOver, bool Selected )
    {
      if ( Selected )
      {
        int   X = Rect.Left;
        int   Y = Rect.Top;
        int   Width = Rect.Width;
        int   Height = Rect.Height;

        uint baseColor      = ColorControlActiveBackground;
        var   regularPen    = ColoredPen( baseColor );
        var   highlightPen  = ColoredPen( LightenColor( baseColor ) );
        var   darkPen       = ColoredPen( DarkenColor( baseColor ) );
        var   darkShadowPen = ColoredPen( DarkenColor( DarkenColor( baseColor ) ) );

        X -= _DisplayOffsetX;
        Y -= _DisplayOffsetY;

        FillRectangle( X, Y, Width, Height, baseColor );

        _G.DrawLine( regularPen, X, Y, X + Width - 2, Y );
        _G.DrawLine( regularPen, X, Y, X, Y + Height - 2 );
        _G.DrawLine( regularPen, X, Y + Height - 1, X + 1, Y + Height - 2 );
        _G.DrawLine( regularPen, X + Width - 2, Y + 1, X + Width - 1, Y );

        _G.DrawLine( highlightPen, X + 1, Y + 1, X + Width - 3, Y + 1 );
        _G.DrawLine( highlightPen, X + 1, Y + 1, X + 1, Y + Height - 3 );
        _G.DrawLine( darkPen, X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2 );
        _G.DrawLine( darkShadowPen, X + Width - 1, Y + 1, X + Width - 1, Y + Height - 1 );

        DrawText( Text, Rect.Left, Rect.Top, Rect.Width, Rect.Height, TextAlignment.CENTERED );
      }
      else
      {
        int   X = Rect.Left;
        int   Y = Rect.Top;
        int   Width = Rect.Width;
        int   Height = Rect.Height;

        uint baseColor      = ColorControlActiveBackground;
        var   regularPen    = ColoredPen( baseColor );
        var   highlightPen  = ColoredPen( LightenColor( baseColor ) );
        var   darkPen       = ColoredPen( DarkenColor( baseColor ) );
        var   darkShadowPen = ColoredPen( DarkenColor( DarkenColor( baseColor ) ) );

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

        _G.DrawLine( regularPen, X, Y, X + Width - 2, Y );
        _G.DrawLine( regularPen, X, Y, X, Y + Height - 2 );
        _G.DrawLine( regularPen, X, Y + Height - 1, X + 1, Y + Height - 2 );
        _G.DrawLine( regularPen, X + Width - 2, Y + 1, X + Width - 1, Y );

        _G.DrawLine( highlightPen, X + 1, Y + 1, X + Width - 3, Y + 1 );
        _G.DrawLine( highlightPen, X + 1, Y + 1, X + 1, Y + Height - 3 );
        _G.DrawLine( darkPen, X + Width - 2, Y + 2, X + Width - 2, Y + Height - 2 );
        _G.DrawLine( darkShadowPen, X + Width - 1, Y + 1, X + Width - 1, Y + Height - 1 );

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



    public override void DrawCircle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      var   borderPen       = ColoredPen( BaseColor );

      X -= _DisplayOffsetX;
      Y -= _DisplayOffsetY;

      _G.DrawArc( borderPen, X, Y, Width - 1, Height - 1, 0, 360 );
    }



    public override void FillCircle( int X, int Y, int Width, int Height, uint BaseColor )
    {
      var   fillBrush = new SolidBrush( Color.FromArgb( (int)BaseColor ) );

      _G.FillPie( fillBrush, X, Y, Width, Height, 0, 360 );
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



    public override void DrawText( IFont? Font, string Text, int BoundsX, int BoundsY, int Width, int Height, TextAlignment Alignment, int DX = 0, int DY = 0 )
    {
      if ( Font == null )
      {
        Font = _Control.Font;
      }
      if ( Font == null )
      {
        return;
      }
      BoundsX -= _DisplayOffsetX;
      BoundsY -= _DisplayOffsetY;

      TextRenderer.DrawText( _G, Text, ( (FontWF)Font ).NativeHandle, new Rectangle( BoundsX + DX, BoundsY + DY, Width, Height ), ToColor( ColorControlText ), MapAlignmentToFlags( Alignment ) | TextFormatFlags.PreserveGraphicsClipping );
    }



    public override void DrawText( IFont? Font, string Text, int BoundsX, int BoundsY, int Width, int Height, TextAlignment Alignment, uint Color )
    {
      throw new NotImplementedException();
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



    protected override void SetClip( GR.Math.Rectangle clipRect )
    {
      //_G.SetClip( new Rectangle( clipRect.X - _DisplayOffsetX, clipRect.Y - _DisplayOffsetY, clipRect.Width, clipRect.Height ) );
      _G.SetClip( new Rectangle( clipRect.X, clipRect.Y, clipRect.Width, clipRect.Height ) );
    }

    public override IImage? GetImageStretchedDPI( IImage? imageIn )
    {
      throw new NotImplementedException();
    }



    public override IImage? GetSystemImage( SystemImage image )
    {
      switch ( image )
      {
        case SystemImage.ARROW_LEFT:
          return new ImageWF( _BitmapArrowLeft );
        case SystemImage.ARROW_DOWN:
          return new ImageWF( _BitmapArrowDown );
          case SystemImage.ARROW_UP:
          return new ImageWF( _BitmapArrowUp );
        case SystemImage.ARROW_RIGHT:
          return new ImageWF( _BitmapArrowRight );
      }
      return null;
    }



  }
}
