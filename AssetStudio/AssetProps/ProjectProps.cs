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
    public partial class ProjectProps : AssetPropsGrid
    {
      public ProjectProps( AssetProject Project )
      {
        m_Project = Project;
        m_Bag.UserData = Project;
      }



      protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
      {
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Base Path",
                                                                        typeof( Editor.UIBrowseFolderEditor ),
                                                                        "General",
                                                                        "Choose the base folder",
                                                                        m_Project.BasePath,
                                                                        typeof( Editor.UIBrowseFolderEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        m_Project ) );

        m_Bag["Base Path"] = m_Project.BasePath;
      }



      protected override void OnSetValue( object sender, Flobbster.Windows.Forms.PropertySpecEventArgs e )
      {
        if ( e.Property.Name == "Base Path" )
        {
          m_Project.BasePath = (string)e.Value;
        }
      }

    }
  }
}
