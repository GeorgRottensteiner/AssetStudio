using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIPullInAlignmentEditor : Editor.UIBrowseGenericListEditor
  {
    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ref ListBox list )
    {
      list.Items.Add( "Bottom" );
      list.Items.Add( "Top" );
      list.Items.Add( "Left" );
      list.Items.Add( "Right" );
    }
  }

}
