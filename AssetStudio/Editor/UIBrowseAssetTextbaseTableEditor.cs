using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIBrowseAssetTextbaseTableEditor : Editor.UIBrowseGenericListEditor
  {
    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ListBox list )
    {
      list.Items.Add( Constants.ASSET_NONE );

      Assets.AssetTextbase  assetTextDB = (Assets.AssetTextbase)project.FindAsset( AssetType.TEXT_BASE, project.GUIManager.DatabaseAsset );

      if ( assetTextDB != null )
      {
        GR.Text.Textbase    textBase = assetTextDB.m_Textbase;

        for ( int tableIndex = 0; tableIndex < textBase.TableCount; ++tableIndex )
        {
          list.Items.Add( textBase.TableByIndex( tableIndex ).Name );
        }
      }
    }
  }

}
