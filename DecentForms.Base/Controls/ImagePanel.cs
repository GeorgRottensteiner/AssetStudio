using GR.Strings;
using System.ComponentModel;

namespace DecentForms
{
  [ControlClass( "Image" )]
  public class ImagePanel : Control
  {
    public string         ImageName = "";
    private IImage?       _Image = null;



    public ImagePanel( GUIManager manager ) : base( manager )
    {
    }



    public IImage? Image
    {
      get
      {
        return _Image;
      }
      set
      {
        if ( value == null )
        {
          _Image = null;
        }
        else
        {
          if ( GUIManager?.Renderer != null )
          {
            _Image = GUIManager.Renderer.GetImageStretchedDPI( value );
          }
        }
        Invalidate();
      }
    }



    protected override void OnPaint( ControlRenderer Renderer )
    {
      if ( _Image != null )
      {
        Renderer.DrawImage( _Image, ClientRectangle );
      }
    }



    public override bool ParseFromXML( XMLElement elementAsset )
    {
      ImageName = elementAsset.Attribute( "Image" );
      return base.ParseFromXML( elementAsset );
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