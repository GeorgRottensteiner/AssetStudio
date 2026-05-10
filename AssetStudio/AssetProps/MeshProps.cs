using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.AssetProps
{
  public partial class MeshProps : AssetPropsGrid
  {
    public Assets.Mesh      m_Mesh = null;

    public MeshProps( Assets.Mesh Mesh )
    {
      m_Mesh = Mesh;
    }



    protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
    {
      m_Mesh = (Assets.Mesh)Asset;

      customPropertyGrid.AddProperty( "Filename",
                                      m_Mesh.Filename,
                                      "General",
                                      "Choose a mesh file",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseMeshFileEditor() );
    }



    public override void OnChangeValue( AssetPropsContext context, object newValue )
    {
      if ( context.Property.Name == "Filename" )
      {
        if ( newValue != null )
        {
          m_Mesh.Filename = (string)newValue;
          m_Mesh.ReloadResource( m_Renderer );
          m_Mesh.Invalidate();
        }
      }
    }
  }
}
