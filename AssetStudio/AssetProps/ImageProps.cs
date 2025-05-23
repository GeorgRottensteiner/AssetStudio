using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    public partial class ImageProps : AssetPropsGrid
    {
      public Assets.Image      m_Image = null;

      public ImageProps( Assets.Image Image )
      {
        m_Bag.UserData = Image.Project;
        m_Image = Image;
      }

      protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
      {
        m_Image = (Assets.Image)Asset;

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Filename",
                                                                        typeof( Editor.UIBrowseImageFileEditor ),
                                                                        "General",
                                                                        "Choose an image file",
                                                                        "None",
                                                                        typeof( Editor.UIBrowseImageFileEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        m_Image.Filename ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "ColorKey", typeof( String ), "General" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "ColorKeyReplacementColor", typeof( String ), "General" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "MipMaps",
                                                                        typeof( Editor.UIImageFilesEditor ),
                                                                        "General",
                                                                        "A list of mip maps",
                                                                        "None",
                                                                        typeof( Editor.UIImageFilesEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        new GR.Generic.Tupel<string,List<string>>( m_Image.MipMaps.Count.ToString(), m_Image.MipMaps ) ) );

        m_Bag["Filename"] = m_Image.Filename;
        m_Bag["ColorKey"] = m_Image.Colorkey.ToString( "X8" );
        m_Bag["ColorKeyReplacementColor"] = m_Image.ColorkeyReplacementColor.ToString( "X8" );
        m_Bag["MipMaps"] = new GR.Generic.Tupel<string, List<string>>( m_Image.MipMaps.Count.ToString(), m_Image.MipMaps );

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Also as normal image", typeof( bool ), "General", "Also as normal image", 
                      m_Image.AsNormalImage ) );


        m_Bag["Also as normal image"] = m_Image.AsNormalImage;
      }



      protected override void OnSetValue( object sender, Flobbster.Windows.Forms.PropertySpecEventArgs e )
      {
        if ( e.Property.Name == "Filename" )
        {
          m_Image.Filename = (string)e.Value;
          m_Image.ReloadResource( m_Renderer );
          m_Image.Invalidate();
        }
        else if ( e.Property.Name == "ColorKey" )
        {
          m_Image.Colorkey = GR.Convert.ToU32( (string)e.Value, 16 );
          m_Image.ReloadResource( m_Renderer );
          m_Image.Invalidate();
        }
        else if ( e.Property.Name == "ColorKeyReplacementColor" )
        {
          m_Image.ColorkeyReplacementColor = GR.Convert.ToU32( (string)e.Value, 16 );
        }
        else if ( e.Property.Name == "Also as normal image" )
        {
          m_Image.AsNormalImage = (bool)e.Value;
          m_Project.Modified = true;
        }
      }



      private new void InitializeComponent()
      {
      this.SuspendLayout();
      // 
      // propertyGrid
      // 
      this.propertyGrid.Size = new System.Drawing.Size(265, 422);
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
}
