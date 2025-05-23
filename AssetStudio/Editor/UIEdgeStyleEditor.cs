using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIEdgeStyleEditor : Editor.UIBrowseGenericListEditor
  {
    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ref ListBox list )
    {
      list.Items.Add( "None" );
      list.Items.Add( "Raised" );
      list.Items.Add( "Sunken" );
      list.Items.Add( "Flat" );
    }
  }

}
