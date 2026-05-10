using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIBrowseDockStyleEditor : Editor.UIBrowseGenericListEditor
  {
    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ListBox list )
    {
      foreach ( var style in Enum.GetNames( typeof( DecentForms.DockStyle ) ) )
      {
        list.Items.Add( style );
      }
    }
  }

}
