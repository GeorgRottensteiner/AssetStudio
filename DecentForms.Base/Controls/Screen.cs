using GR.Strings;

namespace DecentForms
{
  [ControlClass( "Screen" )]
  public class Screen : Control
  {
    private IImage?       _image = null;
    private string        _imageName = "";



    public Screen( GUIManager manager ) : base( manager )
    {
    }



    public IImage? Image
    {
      get
      {
        return _image;
      }
      set
      {
        if ( _image != value )
        {
          _image = value;
          Invalidate();
        }
      }
    }



    public string ImageName
    {
      get
      {
        return _imageName ?? "";
      }
      set
      {
        if ( _imageName != value )
        {
          _imageName = value;
          // TODO - lookup image
          Invalidate();
        }
      }
    }



    protected override void OnPaintNonClient( ControlRenderer Renderer )
    {
      if ( Image != null )
      {
        Renderer.DrawImage( Image, 0, 0 );
        return;
      }
      base.OnPaintNonClient( Renderer );
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      if ( !base.ParseFromXML( elementAsset ) )
      {
        return false;
      }
      ImageName = elementAsset.Attribute( "Image" );
      return true;
    }



    public override void PropertiesToXML( XMLElement xmlComponent )
    {
      if ( !string.IsNullOrEmpty( ImageName ) )
      {
        xmlComponent.AddAttribute( "Image", ImageName );
      }
      base.PropertiesToXML( xmlComponent );
    }


  }
}