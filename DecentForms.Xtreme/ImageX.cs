using GR.Image;
using System.Runtime.InteropServices;



namespace DecentForms
{
  public class ImageX : IImage
  {
    public Xtreme.XMTextureSection    NativeHandle { get; private set; }



    public int Width
    {
      get
      {
        return NativeHandle.m_Width;
      }
    }



    public int Height
    {
      get
      {
        return NativeHandle.m_Height;
      }
    }



    public ImageFormat Format
    {
      get
      {
        return (ImageFormat)NativeHandle.m_pTexture.Format;
      }
    }



    public ImageX( Xtreme.XMTextureSection section )
    {
      NativeHandle = section;
    }









  }
}
