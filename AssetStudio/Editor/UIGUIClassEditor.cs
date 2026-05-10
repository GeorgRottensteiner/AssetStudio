using AssetStudio.Assets;
using AssetStudio.PropertyGrid;
using DecentForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIGUIClassEditor : UIBrowseGenericListEditor
  {
    protected override void AddItemsToList( AssetProject project, Item currentItem, System.Windows.Forms.ListBox list )
    {
      var classes = project.GUIManager.EnumerateAllClasses();
      foreach ( var className in classes )
      {
        list.Items.Add( className );
      }
      foreach ( var customClass in project.GUIManager.CustomClasses )
      {
        list.Items.Add( customClass.Key );
      }
    }



  }

}
