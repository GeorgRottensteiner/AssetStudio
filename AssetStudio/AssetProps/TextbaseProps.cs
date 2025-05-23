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
    public partial class TextbaseProps : AssetPropsGrid
    {
      public Assets.Textbase        m_Database = null;

      public TextbaseProps( Assets.Textbase Database )
      {
        m_Database = Database;
        m_Bag.UserData = Database.Project;
      }



      protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
      {
        m_Database = (Assets.Textbase)Asset;

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Filename",
                                                                        typeof( Editor.UIBrowseFileEditor ),
                                                                        "General",
                                                                        "Choose a database file",
                                                                        m_Database.Filename,
                                                                        typeof( Editor.UIBrowseFileEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        m_Database ) );

        m_Bag["Filename"] = m_Database.Filename;
      }



      protected override void OnSetValue( object sender, Flobbster.Windows.Forms.PropertySpecEventArgs e )
      {
        if ( e.Property.Name == "Filename" )
        {
          m_Database.Filename = (string)e.Value;// GR.Path.RelativePathTo( m_Project.BasePath, true, (string)e.Value, false );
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
}
