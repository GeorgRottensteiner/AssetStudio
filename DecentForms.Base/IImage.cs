using GR.Image;

namespace DecentForms
{
  public interface IImage
  {
    public int          Width { get; }
    public int          Height { get; }
    public ImageFormat  Format { get; }
  }
}
