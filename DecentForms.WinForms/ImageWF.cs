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



    public ImageWF( Bitmap bitmap )
    {
      NativeHandle = bitmap;
    }






  }
}
