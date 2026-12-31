using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Windows.Forms;
using AssetStudio.PropertyGrid;
using AssetStudio.AssetProps;
using AssetStudio.Assets;

namespace AssetStudio.Editor
{
  public class UIBrowseAssetEditor : PropertyEditorBase
  {
    protected AssetPropsContext           _context = null;



    protected virtual AssetType Type
    {
      get
      {
        return AssetType.IMAGE;
      }
    }



    public override object EditValue( CustomPropertyGrid.CustomPropertyGridStartEditorEventArgs args )
    {
      _context = (AssetPropsContext)args.Tag;

      var browseAsset = new FormBrowseAsset( Type, _context.Project, _context.Project.FindAsset( Type, (string)args.Value ) );

      if ( browseAsset.ShowDialog() == DialogResult.OK )
      {
        var result = Constants.ASSET_NONE;
        if ( browseAsset.m_Asset != null )
        {
          result = browseAsset.m_Asset.Name;
        }
        OnEditorClosed( result );
        return result;
      }
      Cancelled = true;
      OnEditorClosed( null );
      return args.Value;
    }



  }

}
