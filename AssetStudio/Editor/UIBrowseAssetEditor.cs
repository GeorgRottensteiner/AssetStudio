using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIBrowseAssetEditor : System.Drawing.Design.UITypeEditor
  {
    public override System.Drawing.Design.UITypeEditorEditStyle GetEditStyle( ITypeDescriptorContext context )
    {
      if ( context != null )
      {
        return System.Drawing.Design.UITypeEditorEditStyle.DropDown;
      }
      return System.Drawing.Design.UITypeEditorEditStyle.None;
    }

    protected virtual AssetType Type
    {
      get
      {
        return AssetType.UNKNOWN;
      }
    }

    [RefreshProperties( RefreshProperties.All )]
    public override object EditValue( ITypeDescriptorContext context, IServiceProvider provider, object value )
    {
      if ( context == null || provider == null || context.Instance == null )
      {
        return base.EditValue( provider, value );
      }

      AssetProject  project = (AssetProject)( ( (Flobbster.Windows.Forms.PropertyTable)context.Instance ).UserData );


      FormBrowseAsset   browseAsset = new FormBrowseAsset( Type, project, project.FindAsset( Type, (string)value ) );

      if ( browseAsset.ShowDialog() == DialogResult.OK )
      {
        if ( browseAsset.m_Asset == null )
        {
          return Constants.ASSET_NONE;
        }
        return browseAsset.m_Asset.Name;
      }
      return value;
    }
  }

}
