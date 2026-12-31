using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;
using AssetStudio.PropertyGrid;

namespace AssetStudio.Editor
{
  public class UIBrowseFontEditor : Editor.UIBrowseGenericListEditor
  {
    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ListBox list )
    {
      list.Items.Add( Constants.ASSET_NONE );
      if ( project.Items.ContainsKey( AssetType.FONT ) )
      {
        foreach ( String key in project.Items[AssetType.FONT].Assets.Keys )
        {
          list.Items.Add( key );
        }
      }
    }


  }

}
