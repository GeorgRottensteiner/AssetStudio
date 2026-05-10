using GR.Image;
using System.Runtime.InteropServices;



namespace DecentForms
{
  public class ImageWF : IImage
  {
    public Bitmap        NativeHandle { get; private set; }



    public int Width
    {
      get
      {
        return NativeHandle.Width;
      }
    }



    public int Height
    {
      get
      {
        return NativeHandle.Height;
      }
    }



    public ImageFormat Format
    {
      get
      {
        switch ( NativeHandle.PixelFormat )
        {
          case System.Drawing.Imaging.PixelFormat.Format8bppIndexed:
            return ImageFormat.PALETTED;
          case System.Drawing.Imaging.PixelFormat.Format16bppArgb1555:
            return ImageFormat.A1R5G5B5;
          case System.Drawing.Imaging.PixelFormat.Format32bppArgb:
            return ImageFormat.A8R8G8B8;
          case System.Drawing.Imaging.PixelFormat.Format32bppRgb:
            return ImageFormat.X8R8G8B8;
          case System.Drawing.Imaging.PixelFormat.Format4bppIndexed:
            return ImageFormat.INDEX4;
          default:
            Debug.Log( $"Unsupported PixelFormat: {NativeHandle.PixelFormat}" );
            break;
        }
        return ImageFormat.UNKNOWN;
      }
    }



    public ImageWF( Bitmap bitmap )
    {
      NativeHandle = bitmap;
    }






  }
}
