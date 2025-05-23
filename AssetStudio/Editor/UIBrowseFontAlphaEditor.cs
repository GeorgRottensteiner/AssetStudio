using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIBrowseFontAlphaEditor : Editor.UIBrowseGenericListEditor
  {
    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ref ListBox list )
    {
      list.Items.Add( "No Alpha" );
      list.Items.Add( "Alpha Bit" );
      list.Items.Add( "Alpha Byte" );
    }
  }

}
