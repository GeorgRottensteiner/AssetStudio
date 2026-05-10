using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using AssetStudio.Assets;

namespace AssetStudio.AssetProps
{
  public partial class ImageProps : AssetPropsGrid
  {
    public Assets.Image      m_Image = null;

    public ImageProps( Assets.Image Image )
    {
      m_Image = Image;
    }



    protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
    {
      m_Image = (Assets.Image)Asset;

      customPropertyGrid.AddProperty( "Filename",
                                       m_Image.Filename, 
                                      "General",
                                      "Choose an image file",
                                      PropertyGrid.PropertyType.Custom, 
                                      new Editor.UIBrowseImageFileEditor() );

      customPropertyGrid.AddProperty( "ColorKey",
                                      m_Image.Colorkey.ToString( "X8" ),
                                      "General",
                                      "Color Key color (hex AARRGGBB)",
                                      PropertyGrid.PropertyType.String );

      customPropertyGrid.AddProperty( "ColorKeyReplacementColor",
                                      m_Image.ColorkeyReplacementColor.ToString( "X8" ),
                                      "General",
                                      "Color Key replacement color (hex AARRGGBB)",
                                      PropertyGrid.PropertyType.String );

      customPropertyGrid.AddProperty( "MipMaps",
                                      new GR.Generic.Tupel<string, List<string>>( m_Image.MipMaps.Count.ToString(), m_Image.MipMaps ),
                                      "General",
                                      "Choose an image file",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIImageFilesEditor() );

      customPropertyGrid.AddProperty( "Also as normal image",
                                      m_Image.AsNormalImage,
                                      "General",
                                      "Also load as regular image",
                                      PropertyGrid.PropertyType.Bool );
    }



    public override void OnChangeValue( AssetPropsContext context, object newValue )
    {
      if ( context.Property.Name == "Filename" )
      {
        m_Image.Filename = (string)newValue;
        m_Image.ReloadResource( m_Renderer );
        m_Image.Invalidate();
      }
      else if ( context.Property.Name == "ColorKey" )
      {
        m_Image.Colorkey = GR.Convert.ToU32( (string)newValue, 16 );
        m_Image.ReloadResource( m_Renderer );
        m_Image.Invalidate();
      }
      else if ( context.Property.Name == "ColorKeyReplacementColor" )
      {
        m_Image.ColorkeyReplacementColor = GR.Convert.ToU32( (string)newValue, 16 );
      }
      else if ( context.Property.Name == "Also as normal image" )
      {
        m_Image.AsNormalImage = (bool)newValue;
        m_Project.Modified = true;
      }
    }



    private new void InitializeComponent()
    {
    this.SuspendLayout();
    // 
    // ImageProps
    // 
    this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
    this.ClientSize = new System.Drawing.Size(265, 422);
    this.ControlBox = false;
    this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
    this.Name = "ImageProps";
    this.ShowIcon = false;
    this.ShowInTaskbar = false;
    this.ResumeLayout(false);

    }
  }
}
