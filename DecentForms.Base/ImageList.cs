using System.Collections.ObjectModel;
using System.Xml.Linq;
using static DecentForms.TreeView;

namespace DecentForms
{
  public class ImageList : IEnumerable<IImage>
  {
    private List<IImage>                _Images = new List<IImage>();


    public ReadOnlyCollection<IImage>   Images
    {
      get
      {
        return _Images.AsReadOnly();
      }
    }



    public IEnumerator<IImage> GetEnumerator()
    {
      return _Images.GetEnumerator();
    }



    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
      return _Images.GetEnumerator();
    }



  }
}
