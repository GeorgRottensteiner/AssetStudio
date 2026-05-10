using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIBrowseTextTableEntryEditor: Editor.UIBrowseGenericListEditor
  {

    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ListBox list )
    {
      Assets.GUIElement guiElement = (Assets.GUIElement)currentItem;

      if ( guiElement.Component != null )
      //&&   ( ( guiElement.Component.Flags & GUI.GUIConstants.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 ) )
      {
        Assets.AssetTextbase textAsset = (Assets.AssetTextbase)project.FindAsset( AssetType.TEXT_BASE, project.GUIManager.DatabaseAsset );
        if ( textAsset != null )
        {
          GR.Text.Textbase.Table table = textAsset.m_Textbase.FindTable( project.GUIManager.DatabaseTable );
          if ( table != null )
          {
            if ( ( table.LangID == 0 )
            &&   ( table.LangCount > 0 ) )
            {
              table.LangID = table.Language( 0 );
            }

            for ( int i = 0; i < table.EntryCount; ++i )
            {
              list.Items.Add( i.ToString() + ":" + table.Entry( i ) );
            }
          }
        }
      }
    }
  }

}
