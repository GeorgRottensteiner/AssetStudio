using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.AssetProps
{
  public partial class ProjectProps : AssetPropsGrid
  {
    public ProjectProps( AssetProject Project )
    {
      m_Project = Project;
    }



    protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
    {
      customPropertyGrid.AddProperty( "Base Path",
                                      m_Project.BasePath,
                                      "General",
                                      "Choose a base folder",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseFolderEditor() );
    }



    public override void OnChangeValue( AssetPropsContext context, object newValue )
    {
      if ( context.Property.Name == "Base Path" )
      {
        m_Project.BasePath = (string)newValue;
      }
    }

  }
}
