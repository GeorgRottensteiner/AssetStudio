using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIBrowseAssetTextbaseEditor : Editor.UIBrowseGenericListEditor
  {
    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ref ListBox list )
    {
      list.Items.Add( Constants.ASSET_NONE );
      if ( project.Items.ContainsKey( AssetType.TEXT_BASE ) )
      {
        foreach ( String key in project.Items[AssetType.TEXT_BASE].Assets.Keys )
        {
          list.Items.Add( key );
        }
      }
    }
  }

}
