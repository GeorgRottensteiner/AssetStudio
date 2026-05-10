using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.AssetProps
{
  public partial class TextbaseProps : AssetPropsGrid
  {
    public Assets.AssetTextbase        m_Database = null;

    public TextbaseProps( Assets.AssetTextbase Database )
    {
      m_Database = Database;
    }



    protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
    {
      m_Database = (Assets.AssetTextbase)Asset;

      customPropertyGrid.AddProperty( "Filename",
                                      m_Database.Filename,
                                      "General",
                                      "Choose a database file",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseFileEditor() );
    }



    public override void OnChangeValue( AssetPropsContext context, object newValue )
    {
      if ( context.Property.Name == "Filename" )
      {
        m_Database.Filename = GR.Path.RelativePathTo( m_Project.BasePath, true, (string)newValue, false );
        if ( !System.IO.File.Exists( m_Database.Filename ) )
        {
          // save as new file
          m_Database.SaveToExternalFile();
        }
        else
        {
          m_Database.LoadFromExternalFile();
        }
        m_Database.Invalidate();
      }
    }



  }
}
