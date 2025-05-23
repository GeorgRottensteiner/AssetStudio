using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIBrowseImageSectionEditor : Editor.UIBrowseGenericListEditor
  {
    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ref ListBox list )
    {
      list.Items.Add( Constants.ASSET_DEFAULT );
      list.Items.Add( Constants.ASSET_NONE );

      if ( project.Items.ContainsKey( AssetType.IMAGE_SECTION ) )
      {
        foreach ( String key in project.Items[AssetType.IMAGE_SECTION].Assets.Keys )
        {
          list.Items.Add( key );
        }
      }
    }
  }

}
