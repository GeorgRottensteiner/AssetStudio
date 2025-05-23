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
    public partial class MeshProps : AssetPropsGrid
    {
      public Assets.Mesh      m_Mesh = null;

      public MeshProps( Assets.Mesh Mesh )
      {
        m_Mesh = Mesh;
        m_Bag.UserData = Mesh.Project;

        
      }

      protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
      {
        m_Mesh = (Assets.Mesh)Asset;

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Filename",
                                                                        typeof( Editor.UIBrowseMeshFileEditor ),
                                                                        "General",
                                                                        "Choose a mesh file",
                                                                        "None",
                                                                        typeof( Editor.UIBrowseMeshFileEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        m_Mesh ) );

        m_Bag["Filename"] = m_Mesh.Filename;
      }

      protected override void OnSetValue( object sender, Flobbster.Windows.Forms.PropertySpecEventArgs e )
      {
        if ( e.Property.Name == "Filename" )
        {
          if ( e.Value != null )
          {
            m_Mesh.Filename = (string)e.Value;
            m_Mesh.ReloadResource( m_Renderer );
            m_Mesh.Invalidate();
          }
        }
      }
    }
  }
}
