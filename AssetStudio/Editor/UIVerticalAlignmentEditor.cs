using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIVerticalAlignmentEditor : Editor.UIBrowseGenericListEditor
  {
    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ref ListBox list )
    {
      list.Items.Add( "Top" );
      list.Items.Add( "Center" );
      list.Items.Add( "Bottom" );
    }
  }

}
