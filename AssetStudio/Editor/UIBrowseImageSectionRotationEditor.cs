using AssetStudio.AssetProps;
using AssetStudio.Assets;
using AssetStudio.PropertyGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIBrowseImageSectionRotationEditor : UIBrowseGenericListEditor
  {
    protected override void AddItemsToList( AssetProject project, Item currentItem, ListBox list )
    {
      list.Items.Add( "None" );
      list.Items.Add( "90 degrees" );
      list.Items.Add( "180 degrees" );
      list.Items.Add( "270 degrees" );
    }



  }
}
