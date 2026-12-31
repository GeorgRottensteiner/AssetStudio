using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIBrowseFontEditorWithDefault : UIBrowseFontEditor
  {
    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ListBox list )
    {
      list.Items.Add( Constants.ASSET_DEFAULT );

      base.AddItemsToList( project, currentItem, list );

      list.Items.Remove( Constants.ASSET_NONE );
    }
  }
}
