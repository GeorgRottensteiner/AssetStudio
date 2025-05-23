using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIBrowseFontTypeEditor : Editor.UIBrowseGenericListEditor
  {
    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ref ListBox list )
    {
      list.Items.Add( "General Font Format" );
      list.Items.Add( "Squared Font (1 Font)" );
      list.Items.Add( "Squared Font (2 Fonts)" );
    }
  }
}
