using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    public partial class GUIComponentProps : AssetPropsGrid
    {
      public Assets.GUIElement      Screen = null;
      public GUI.Component          Component = null;



      public GUIComponentProps( Assets.GUIElement screen )
      {
        m_Bag.UserData = screen.Project;
        Screen = screen;
        Component = Screen.Component;
      }



      string SectionName( string SectionName )
      {
        if ( SectionName == null )
        {
          return Constants.ASSET_DEFAULT;
        }
        else if ( SectionName == "" )
        {
          return Constants.ASSET_NONE;
        }
        return SectionName;
      }



      Xtreme.XMTextureSection FindSection( string Name )
      {
        if ( Name == Constants.ASSET_DEFAULT )
        {
          Name = null;
        }
        else if ( Name == Constants.ASSET_NONE )
        {
          Name = "";
        }
        Assets.Item   sectionItem = m_Project.FindAsset( AssetType.IMAGE_SECTION, Name );
        if ( sectionItem == null )
        {
          return null;
        }
        Assets.ImageSection  section = (Assets.ImageSection)sectionItem;
        return section.Section;
      }



      Xtreme.XMTexture FindTexture( string Name )
      {
        if ( Name == Constants.ASSET_NONE )
        {
          Name = "";
        }
        Assets.Item sectionItem = m_Project.FindAsset( AssetType.IMAGE, Name );
        if ( sectionItem == null )
        {
          return null;
        }
        Assets.Image texture = (Assets.Image)sectionItem;
        return texture.Texture;
      }



      void AssignSection( GUI.GUIConstants.SectionType edge, string texSec )
      {
        Xtreme.XMTextureSection section = FindSection( texSec );

        Component.TextureSectionNames[(int)edge]  = texSec;
        Component.TextureSection[(int)edge]       = section;
        Component.RecalcClientRect();

        m_Project.Modified = true;
      }



      void AddColor( string ColorName, GUI.GUIConstants.ColorIndex ColorIndex )
      {
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( ColorName,
                                                                      typeof( Editor.UIColorEditorWithDefault ),
                                                                      "Colors",
                                                                      "Color of " + ColorName,
                                                                      null,
                                                                      typeof( Editor.UIColorEditorWithDefault ),
                                                                      typeof( Editor.UIColorEditorWithDefault ),
                                                                      ColorIndex ) );

        m_Bag[ColorName] = Component.GetColorHolder( ColorIndex );
      }



      protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
      {
        Assets.GUIElement    guiElement = (Assets.GUIElement)Asset;
        Component = guiElement.Component;
        Screen = (Assets.GUIElement)Asset;

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Class",
                                                                      typeof( Editor.UIGUIClassEditor ),
                                                                      "General",
                                                                      "Choose a GUI class",
                                                                      "None",
                                                                      typeof( Editor.UIGUIClassEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      guiElement ) );
        if ( Component == null )
        {
          return;
        }
        string captionFromDB = Component.ID.ToString();
        if ( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 )
        {
          Assets.Textbase textAsset = (Assets.Textbase)Screen.Project.FindAsset( AssetType.TEXT_BASE, Screen.Project.GUIManager.DatabaseAsset );
          if ( textAsset != null )
          {
            GR.Text.Textbase.Table table = textAsset.m_Textbase.FindTable( Screen.Project.GUIManager.DatabaseTable );
            if ( table != null )
            {
              captionFromDB = Component.ID.ToString() + ": " + table.Entry( (int)Component.ID );
            }
          }
        }
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "CustomClass", typeof( String ), "General" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Caption", typeof( String ), "General" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "DefaultEventScript", typeof( String ), "General" ) );

        if ( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 )
        {
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "ID",
                                                                          typeof( Editor.UIBrowseTextTableEntryEditor ),
                                                                          "General",
                                                                          "ID",
                                                                          captionFromDB,
                                                                          typeof( Editor.UIBrowseTextTableEntryEditor ),
                                                                          typeof( System.Drawing.Design.UITypeEditor ),
                                                                          Component ) );
        }
        else
        {
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "ID", typeof( uint ), "General", "ID" ) );
        }


        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Edge Style",
                                                                      typeof( Editor.UIEdgeStyleEditor ),
                                                                      "General",
                                                                      "Edge Styles", 
                                                                      "None",
                                                                      typeof( Editor.UIEdgeStyleEditor ), 
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      Component ) );

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Transparent Background", typeof( bool ), "General", "Transparent Background", (bool)( ( Component.VisualFlags & GUI.GUIConstants.VisualFlagType.TRANSPARENT_BKGND ) != 0 ) ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Repeat Border", typeof( bool ), "General", "If true a section is repeated instead of scaled", (bool)( (  Component.VisualFlags & GUI.GUIConstants.VisualFlagType.REPEAT_BORDER ) != 0 ) ) );

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Enabled", typeof( bool ), "General", "Enabled", Component.Enabled ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Visible", typeof( bool ), "General", "Visible", Component.Visible ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Tab Stop", typeof( bool ), "General", "Tab Stop", (bool)( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.TAB_STOP ) != 0 ) ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "DB Text", typeof( bool ), "General", "Get Caption from Database", (bool)( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 ) ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Owner Draw", typeof( bool ), "General", "Raise Draw Event", (bool)( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.OWNER_DRAW ) != 0 ) ) );

        if ( ( Component is GUI.Components.GUIListControl )
        ||   ( Component is GUI.Components.GUIListbox ) )
        {
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Owner Draw Item", typeof( bool ), "General", "Raise Draw Event for every item", (bool)( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.OWNER_DRAW_ITEM ) != 0 ) ) );
        }
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Hide Focus Rect", typeof( bool ), "General", "Do not display focus rectangle", (bool)( ( Component.VisualFlags & GUI.GUIConstants.VisualFlagType.HIDE_FOCUS_RECT ) != 0 ) ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Has Drag Content", typeof( bool ), "General", "Can drag content", (bool)( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.DRAG_CONTENT ) != 0 ) ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Drag Content Target", typeof( bool ), "General", "Can drop drag content here", (bool)( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.DRAG_CONTENT_TARGET ) != 0 ) ) );

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Root Window", typeof( bool ), "General", "Receives native parent container window", (bool)( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.ROOT_WINDOW ) != 0 ) ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Native Caption", typeof( bool ), "General", "Has a native caption", (bool)( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.NATIVE_CAPTION ) != 0 ) ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Native Resizable", typeof( bool ), "General", "Is native resizable", (bool)( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.NATIVE_RESIZABLE ) != 0 ) ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Native Minimizable", typeof( bool ), "General", "Is native minimizable", (bool)( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.NATIVE_MINIMIZABLE ) != 0 ) ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Native Maximizable", typeof( bool ), "General", "Is native maximizable", (bool)( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.NATIVE_MAXIMIZABLE ) != 0 ) ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Native Closeable", typeof( bool ), "General", "Can be natively closed", (bool)( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.NATIVE_CLOSEABLE ) != 0 ) ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Native Taskable", typeof( bool ), "General", "Shows up on task bar when it has no parent", (bool)( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.NATIVE_TASKABLE ) != 0 ) ) );

        if ( Component is GUI.Components.GUILabel )
        {
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Multiline", typeof( bool ), "General", "Allows multi line", (bool)( ( Component.TextAlignment & GUI.GUIConstants.AlignmentFlagType.MULTILINE ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "AutoWrap", typeof( bool ), "General", "Wraps text inside rect", (bool)( ( Component.TextAlignment & GUI.GUIConstants.AlignmentFlagType.AUTOWRAP ) != 0 ) ) );
        }
        if ( Component is GUI.Components.GUIListControl )
        {
          GUI.Components.GUIListControl   list = (GUI.Components.GUIListControl)Component;
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "SingleSelect", typeof( bool ), "General", "Single Selection", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_SINGLE_SELECT ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Show Header", typeof( bool ), "General", "Show Header", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_SHOW_HEADER ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sort", typeof( bool ), "General", "Sort", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_SORT ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Header Sort", typeof( bool ), "General", "Header clickable to change sorting", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_HEADER_SORT ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Header Height", typeof( int ), "General", "Header Height", list.HeaderHeight ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Item Height", typeof( int ), "General", "Item Height", list.ItemHeight ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Columns",
                                                                        typeof( Editor.UIColumnsEditor ),
                                                                        "General",
                                                                        "Columns",
                                                                        "None",
                                                                        typeof( Editor.UIColumnsEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        Component ) );
          m_Bag["Header Height"] = list.HeaderHeight;
          m_Bag["Item Height"] = list.ItemHeight;
        }
        if ( Component is GUI.Components.GUIListbox )
        {
          GUI.Components.GUIListbox list = (GUI.Components.GUIListbox)Component;
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "SingleSelect", typeof( bool ), "General", "Single Selection", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.LISTBOX_SINGLE_SELECT ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Multi Columns", typeof( bool ), "General", "Allow multiple columns", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.LISTBOX_MULTI_COLUMN ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Item Width", typeof( int ), "General", "Item Width (only for multiple columns)", list.ItemWidth ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Item Height", typeof( int ), "General", "Item Height", list.ItemHeight ) );

          m_Bag["Item Width"] = list.ItemWidth;
          m_Bag["Item Height"] = list.ItemHeight;
        }
        if ( Component is GUI.Components.GUIScrollableContainer )
        {
          GUI.Components.GUIScrollableContainer list = (GUI.Components.GUIScrollableContainer)Component;
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Show Vertical Scrollbar", typeof( bool ), "General", "Show Vertical Scrollbar", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLL_CONTAINER_SHOW_V_SCROLLBAR ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Show Horizontal Scrollbar", typeof( bool ), "General", "Show Horizontal Scrollbar", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLL_CONTAINER_SHOW_H_SCROLLBAR ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Autohide Scrollbar", typeof( bool ), "General", "Show Horizontal Scrollbar", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLL_CONTAINER_AUTO_HIDE_SCROLLBAR ) != 0 ) ) );

          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Item Width", typeof( int ), "General", "Item Width (only for multiple columns)", list.ItemWidth ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Item Height", typeof( int ), "General", "Item Height", list.ItemHeight ) );

          m_Bag["Show Vertical Scrollbar"] = (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLL_CONTAINER_SHOW_V_SCROLLBAR ) != 0 );
          m_Bag["Show Horizontal Scrollbar"] = (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLL_CONTAINER_SHOW_H_SCROLLBAR ) != 0 );
          m_Bag["Autohide Scrollbar"] = (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLL_CONTAINER_AUTO_HIDE_SCROLLBAR ) != 0 );
          m_Bag["Item Width"] = list.ItemWidth;
          m_Bag["Item Height"] = list.ItemHeight;

        }
        if ( Component is GUI.Components.GUIEdit )
        {
          GUI.Components.GUIEdit   edit = (GUI.Components.GUIEdit)Component;
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Want Return", typeof( bool ), "General", "Pass return event to parent", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_WANT_RETURN ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Multi Line", typeof( bool ), "General", "Allow multiple lines", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_MULTILINE ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Word Wrap", typeof( bool ), "General", "Auto break lines", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_WORDBREAK ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Read Only", typeof( bool ), "General", "Read Only", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_READ_ONLY ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Auto H Scroll", typeof( bool ), "General", "Auto H Scroll", (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_AUTO_H_SCROLL ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Max Characters", typeof( int ), "General", "Allowed number of characters", edit.MaxCharacters ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Allowed Characters", typeof( string ), "General", "Allowed characters (or empty for all)", "" ) );

          m_Bag["Want Return"]        = (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_WANT_RETURN ) != 0 );
          m_Bag["Multi Line"]         = (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_MULTILINE ) != 0 );
          m_Bag["Word Wrap"]          = (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_WORDBREAK ) != 0 );
          m_Bag["Read Only"]          = (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_READ_ONLY ) != 0 );
          m_Bag["Auto H Scroll"]      = (bool)( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_AUTO_H_SCROLL ) != 0 );
          m_Bag["Max Characters"]     = edit.MaxCharacters;
          m_Bag["Allowed Characters"] = edit.AllowedCharacters;
        }
        if ( Component is GUI.Components.GUIScrollbar )
        {
          GUI.Components.GUIScrollbar scrollbar = (GUI.Components.GUIScrollbar)Component;
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Alignment",
                                                                          typeof( Editor.UILineAlignmentEditor ),
                                                                          "General",
                                                                          "Type of scrollbar alignment",
                                                                          ( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLLBAR_HORIZONTAL ) == AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLLBAR_HORIZONTAL ) ? "Horizontal" : "Vertical",
                                                                          typeof( Editor.UILineAlignmentEditor ),
                                                                          typeof( System.Drawing.Design.UITypeEditor ),
                                                                          Component ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Min", typeof( int ), "General", "Minimum of scroll range", scrollbar.Min ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Max", typeof( int ), "General", "Maximum of scroll range", scrollbar.Max ) );

          m_Bag["Alignment"] = ( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLLBAR_HORIZONTAL ) == AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLLBAR_HORIZONTAL ) ? "Horizontal" : "Vertical";
          m_Bag["Min"] = scrollbar.Min;
          m_Bag["Max"] = scrollbar.Max;
        }
        if ( Component is GUI.Components.GUIScreen )
        {
          GUI.Components.GUIScreen screen = (GUI.Components.GUIScreen)Component;

          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Image",
                                                                          typeof( Editor.UIBrowseAssetImageEditor ),
                                                                          "General",
                                                                          "Choose an image asset",
                                                                          "None",
                                                                          typeof( Editor.UIBrowseAssetImageEditor ),
                                                                          typeof( System.Drawing.Design.UITypeEditor ),
                                                                          screen.ImageName.Length != 0 ? screen.ImageName : Constants.ASSET_NONE ) );
          m_Bag["Image"] = screen.ImageName.Length != 0 ? screen.ImageName : Constants.ASSET_NONE;
        }
        if ( Component is GUI.Components.GUIPullIn )
        {
          GUI.Components.GUIPullIn    pullIn = ( GUI.Components.GUIPullIn)Component;

          string alignmentDesc = "";


          AssetStudio.GUI.GUIConstants.ComponentStyle   mask = Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.PULLIN_SIDE_MASK;

          if ( mask == AssetStudio.GUI.GUIConstants.ComponentStyle.PULLIN_BOTTOM )
          {
            alignmentDesc = "Bottom";
          }
          else if ( mask == AssetStudio.GUI.GUIConstants.ComponentStyle.PULLIN_TOP )
          {
            alignmentDesc = "Top";
          }
          else if ( mask == AssetStudio.GUI.GUIConstants.ComponentStyle.PULLIN_RIGHT )
          {
            alignmentDesc = "Right";
          }
          else if ( mask == AssetStudio.GUI.GUIConstants.ComponentStyle.PULLIN_LEFT )
          {
            alignmentDesc = "Left";
          }

          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "PullIn Alignment",
                                                                          typeof( Editor.UIPullInAlignmentEditor ),
                                                                          "General",
                                                                          "Type of PullIn alignment",
                                                                          alignmentDesc,
                                                                          typeof( Editor.UIPullInAlignmentEditor ),
                                                                          typeof( System.Drawing.Design.UITypeEditor ),
                                                                          Component ) );

          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Always Out", typeof( bool ), "General", "Is Pullin always out", (bool)( ( Component.Style & GUI.GUIConstants.ComponentStyle.PULLIN_ALWAYS_OUT ) != 0 ) ) );
          m_Bag["Always Out"] = ( Component.Style & GUI.GUIConstants.ComponentStyle.PULLIN_ALWAYS_OUT ) != 0;

          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Caption Size", typeof( int ), "General", "Width/Height of caption", pullIn.CaptionSize ) );

          m_Bag["PullIn Alignment"] = alignmentDesc;
          m_Bag["CaptionSize"] = pullIn.CaptionSize;
        }

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Horz Alignment", 
                                                                        typeof( Editor.UIHorizontalAlignmentEditor ), 
                                                                        "Text Alignment", 
                                                                        "How to align text horizontally", 
                                                                        "Center",
                                                                        typeof( Editor.UIHorizontalAlignmentEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        Component ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Vert Alignment",
                                                                        typeof( Editor.UIVerticalAlignmentEditor ),
                                                                        "Text Alignment",
                                                                        "How to align text vertically",
                                                                        "Center",
                                                                        typeof( Editor.UIVerticalAlignmentEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        Component ) );

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Text Shadow", typeof( bool ), "Text Alignment", "Display text with shadow", false ) );
        m_Bag["Text Shadow"] = ( ( Component.TextAlignment & AssetStudio.GUI.GUIConstants.AlignmentFlagType.SHADOW_OFFSET ) != 0 );

        string hottipFromDB = Component.HotTipID.ToString();
        if ( Component.HotTipID != -1 )
        {
          Assets.Textbase textAsset = (Assets.Textbase)Screen.Project.FindAsset( AssetType.TEXT_BASE, Screen.Project.GUIManager.DatabaseAsset );
          if ( textAsset != null )
          {
            GR.Text.Textbase.Table table = textAsset.m_Textbase.FindTable( Screen.Project.GUIManager.DatabaseTable );
            if ( table != null )
            {
              hottipFromDB = Component.HotTipID.ToString() + ": " + table.Entry( (int)Component.HotTipID );
            }
          }
        }

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "HotTip ID",
                                                                        typeof( Editor.UIBrowseTextTableEntryWithNoneEditor ),
                                                                        "General",
                                                                        "HotTip ID",
                                                                        hottipFromDB,
                                                                        typeof( Editor.UIBrowseTextTableEntryWithNoneEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        Component ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "HotTip Text", typeof( String ), "General" ) );

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "X", typeof( int ), "General", "X Position" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Y", typeof( int ), "General", "Y Position" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Width", typeof( int ), "General", "Width" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Height", typeof( int ), "General", "Height" ) );

        // Control specific
        if ( Component is GUI.Components.GUIButton )
        {
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "No Border", typeof( bool ), "General", "Show no automated border", (bool)( ( Component.Style & GUI.GUIConstants.ComponentStyle.BUTTON_NO_BORDER ) != 0 ) ) );
        }
        else if ( Component is GUI.Components.GUICheckbox )
        {
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Checked", typeof( bool ), "General", "Check state", (bool)( ( Component.Style & GUI.GUIConstants.ComponentStyle.CHECKBOX_CHECKED ) != 0 ) ) );
          m_Bag["Checked"] = ( Component.Style & GUI.GUIConstants.ComponentStyle.CHECKBOX_CHECKED ) != 0;
        }
        else if ( Component is GUI.Components.GUIRadioButton )
        {
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Checked", typeof( bool ), "General", "Check state", (bool)( ( Component.Style & GUI.GUIConstants.ComponentStyle.RADIOBUTTON_CHECKED ) != 0 ) ) );
          m_Bag["Checked"] = ( Component.Style & GUI.GUIConstants.ComponentStyle.RADIOBUTTON_CHECKED ) != 0;
        }
        else if ( Component is GUI.Components.GUITreeControl )
        {
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Single Select", typeof( bool ), "General", "Allow only single selection", (bool)( ( Component.Style & GUI.GUIConstants.ComponentStyle.TREE_SINGLE_SELECT ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Show Buttons", typeof( bool ), "General", "Show +/- buttons", (bool)( ( Component.Style & GUI.GUIConstants.ComponentStyle.TREE_SHOW_BUTTONS ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Icons", typeof( bool ), "General", "Uses Icons", (bool)( ( Component.Style & GUI.GUIConstants.ComponentStyle.TREE_HAS_ICONS ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Autohide Scrollbar", typeof( bool ), "General", "Autohide vertical scrollbar", (bool)( ( Component.Style & GUI.GUIConstants.ComponentStyle.TREE_AUTOHIDE_SCROLLBAR ) != 0 ) ) );
        }
        else if ( Component is GUI.Components.GUIDialog )
        {
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Caption Bar", typeof( bool ), "General", "Show a dialog like caption", (bool)( ( Component.Style & GUI.GUIConstants.ComponentStyle.DIALOG_SHOW_CAPTION ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Clip Drag", typeof( bool ), "General", "Clip caption drag to screen", (bool)( ( Component.Style & GUI.GUIConstants.ComponentStyle.DIALOG_CLIP_DRAG ) != 0 ) ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Full Clip Drag", typeof( bool ), "General", "Clip dialog drag to screen", (bool)( ( Component.Style & GUI.GUIConstants.ComponentStyle.DIALOG_CLIP_DRAG_FULL ) != 0 ) ) );

          m_Bag["Caption Bar"] = ( Component.Style & GUI.GUIConstants.ComponentStyle.DIALOG_SHOW_CAPTION ) != 0;
          m_Bag["Clip Drag"] = ( Component.Style & GUI.GUIConstants.ComponentStyle.DIALOG_CLIP_DRAG ) != 0;
          m_Bag["Full Clip Drag"] = ( Component.Style & GUI.GUIConstants.ComponentStyle.DIALOG_CLIP_DRAG_FULL ) != 0;
        }

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Font",
                                                                      typeof( Editor.UIBrowseFontEditorWithDefault ),
                                                                      "General",
                                                                      "Component Font",
                                                                      null,
                                                                      typeof( Editor.UIBrowseFontEditorWithDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      Font ) );

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Top Left Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Section for top left edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_LEFT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_TOP_LEFT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Top Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Section for top edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_TOP ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Top Right Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Section for top right edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_RIGHT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_TOP_RIGHT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Left Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Section for left edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_LEFT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_LEFT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Right Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Section for right edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_RIGHT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_RIGHT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Bottom Left Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Section for bottom left edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_LEFT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_BOTTOM_LEFT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Bottom Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Section for bottom edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_BOTTOM ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Bottom Right Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Section for bottom right edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_RIGHT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_BOTTOM_RIGHT ) );

        // -------------------- Sunken Edges ----------------------------
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Top Left Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Sunken Section for top left edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Top Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Sunken Section for top edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Top Right Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Sunken Section for top right edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Left Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Sunken Section for left edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_LEFT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_LEFT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Right Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Sunken Section for right edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_RIGHT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_RIGHT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Bottom Left Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Sunken Section for bottom left edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Bottom Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Sunken Section for bottom edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Bottom Right Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Sunken Section for bottom right edge",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ) );


        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Background",
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      "Sections",
                                                                      "Section for background",
                                                                      SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.BACKGROUND] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.BACKGROUND ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Tile Background", typeof( bool ), "General", "Fill background area with tiled image", (bool)( ( Component.VisualFlags & GUI.GUIConstants.VisualFlagType.REPEAT_BKGND ) != 0 ) ) );

        if ( Component is GUI.Components.GUISlider )
        {
          GUI.Components.GUISlider slider = (GUI.Components.GUISlider)Component;
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Slider",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Sections",
                                                                        "Section for background",
                                                                        slider.CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.SLIDER],
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        AssetStudio.GUI.GUIConstants.CustomTextureSections.SLIDER ) );
          m_Bag["Slider"] = SectionName( slider.CustomTextureSectionName[AssetStudio.GUI.GUIConstants.CustomTextureSections.SLIDER] );

          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Alignment",
                                                                          typeof( Editor.UILineAlignmentEditor ),
                                                                          "General",
                                                                          "Type of scrollbar alignment",
                                                                          ( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.SLIDER_HORIZONTAL ) == AssetStudio.GUI.GUIConstants.ComponentStyle.SLIDER_HORIZONTAL ) ? "Horizontal" : "Vertical",
                                                                          typeof( Editor.UILineAlignmentEditor ),
                                                                          typeof( System.Drawing.Design.UITypeEditor ),
                                                                          Component ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "FullLength", typeof( int ), "General", "Range of slider", slider.Range ) );

          m_Bag["Alignment"] = ( ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLLBAR_HORIZONTAL ) == AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLLBAR_HORIZONTAL ) ? "Horizontal" : "Vertical";
          m_Bag["FullLength"] = slider.Range;
        }

        if ( Component is GUI.Components.GUIImage )
        {
          GUI.Components.GUIImage image = (GUI.Components.GUIImage)Component;
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Image",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Sections",
                                                                        "Section for background",
                                                                        image.ImageName,
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        Component ) );
          m_Bag["Image"] = SectionName( image.ImageName );
        }

        if ( Component is GUI.Components.GUIButton )
        {
          GUI.Components.GUIButton button = (GUI.Components.GUIButton)Component;

          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Button",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for button",
                                                                        SectionName( button.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.BUTTON] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.BUTTON ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Button Mouseover",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for button mouse over",
                                                                        SectionName( button.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.BUTTON_MOUSEOVER] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.BUTTON_MOUSEOVER ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Button Pushed",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for pushed button",
                                                                        SectionName( button.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.BUTTON_PUSHED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.BUTTON_PUSHED ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Button Disabled",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for disabled button",
                                                                        SectionName( button.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.BUTTON_DISABLED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.BUTTON_DISABLED ) );

          m_Bag["Button"] = SectionName( button.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.BUTTON] );
          m_Bag["Button Mouseover"] = SectionName( button.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.BUTTON_MOUSEOVER] );
          m_Bag["Button Pushed"] = SectionName( button.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.BUTTON_PUSHED] );
          m_Bag["Button Disabled"] = SectionName( button.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.BUTTON_DISABLED] );
        }
        if ( Component is GUI.Components.GUITreeControl )
        {
          GUI.Components.GUITreeControl tree = (GUI.Components.GUITreeControl)Component;

          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Toggle Minus",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for minus button",
                                                                        SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.TOGGLE_MINUS] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.TOGGLE_MINUS ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Toggle Plus",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for plus button",
                                                                        SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.TOGGLE_PLUS] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.TOGGLE_PLUS ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Up",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar up button",
                                                                        SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_UP ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Up Mouseover",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar up button mouseover",
                                                                        SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_MOUSEOVER] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_UP_MOUSEOVER ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Up Pushed",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar up button pushed",
                                                                        SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_PUSHED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_UP_PUSHED ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Up Disabled",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar up button disabled",
                                                                        SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_DISABLED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_UP_DISABLED ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Down",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar down button",
                                                                        SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_DOWN ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Down Mouseover",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar down button mouseover",
                                                                        SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_MOUSEOVER] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_MOUSEOVER ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Down Pushed",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar down button pushed",
                                                                        SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_PUSHED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_PUSHED ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Down Disabled",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar down button disabled",
                                                                        SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_DISABLED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_DISABLED ) );

          m_Bag["Toggle Minus"] = SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.TOGGLE_MINUS] );
          m_Bag["Toggle Plus"] = SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.TOGGLE_PLUS] );
          m_Bag["Arrow Up"] = SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP] );
          m_Bag["Arrow Up Mouseover"] = SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_MOUSEOVER] );
          m_Bag["Arrow Up Pushed"] = SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_PUSHED] );
          m_Bag["Arrow Up Disabled"] = SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_DISABLED] );
          m_Bag["Arrow Down"] = SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN] );
          m_Bag["Arrow Down Mouseover"] = SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_MOUSEOVER] );
          m_Bag["Arrow Down Pushed"] = SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_PUSHED] );
          m_Bag["Arrow Down Disabled"] = SectionName( tree.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_DISABLED] );
        }
        if ( Component is GUI.Components.GUIListControl )
        {
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Up",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar up button",
                                                                        SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_UP ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Up Mouseover",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar up button mouseover",
                                                                        SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_MOUSEOVER] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_UP_MOUSEOVER ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Up Pushed",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar up button pushed",
                                                                        SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_PUSHED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_UP_PUSHED ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Up Disabled",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar up button disabled",
                                                                        SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_DISABLED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_UP_DISABLED ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Down",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar down button",
                                                                        SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_DOWN ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Down Mouseover",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar down button mouseover",
                                                                        SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_MOUSEOVER] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_MOUSEOVER ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Down Pushed",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar down button pushed",
                                                                        SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_PUSHED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_PUSHED ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Arrow Down Disabled",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for scrollbar down button disabled",
                                                                        SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_DISABLED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_DISABLED ) );

          m_Bag["Arrow Up"] = SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP] );
          m_Bag["Arrow Up Mouseover"] = SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_MOUSEOVER] );
          m_Bag["Arrow Up Pushed"] = SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_PUSHED] );
          m_Bag["Arrow Up Disabled"] = SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_DISABLED] );
          m_Bag["Arrow Down"] = SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN] );
          m_Bag["Arrow Down Mouseover"] = SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_MOUSEOVER] );
          m_Bag["Arrow Down Pushed"] = SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_PUSHED] );
          m_Bag["Arrow Down Disabled"] = SectionName( Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_DISABLED] );
          m_Bag["SingleSelect"] = ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_SINGLE_SELECT ) != 0;
          m_Bag["Show Header"] = ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_SHOW_HEADER ) != 0;
          m_Bag["Sort"] = ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_SORT ) != 0;
          m_Bag["Header Sort"] = ( Component.Style & AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_HEADER_SORT ) != 0;
        }
        if ( Component is GUI.Components.GUICheckbox )
        {
          GUI.Components.GUICheckbox checkBox = (GUI.Components.GUICheckbox)Component;

          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Checkbox checked",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for checked checkbox",
                                                                        SectionName( checkBox.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECKED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECKED ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Checkbox unchecked",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for unchecked checkbox",
                                                                        SectionName( checkBox.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.CHECKBOX_UNCHECKED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.CHECKBOX_UNCHECKED ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Checkbox check",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for checkmark",
                                                                        SectionName( checkBox.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECK] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECK ) );

          m_Bag["Checkbox checked"] = SectionName( checkBox.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECKED] );
          m_Bag["Checkbox unchecked"] = SectionName( checkBox.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.CHECKBOX_UNCHECKED] );
          m_Bag["Checkbox check"] = SectionName( checkBox.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECK] );
        }
        if ( Component is GUI.Components.GUIRadioButton )
        {
          GUI.Components.GUIRadioButton radio = (GUI.Components.GUIRadioButton)Component;

          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Radio checked",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for checked radio button",
                                                                        SectionName( radio.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_CHECKED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_CHECKED ) );
          m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Radio unchecked",
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        "Custom Sections",
                                                                        "Section for unchecked radio button",
                                                                        SectionName( radio.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_UNCHECKED] ),
                                                                        typeof( Editor.UIBrowseImageSectionEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_UNCHECKED ) );

          m_Bag["Radio checked"] = SectionName( radio.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_CHECKED] );
          m_Bag["Radio unchecked"] = SectionName( radio.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_UNCHECKED] );
        }

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "UserData", typeof( long ), "General" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "UserText", typeof( String ), "General" ) );

        AddColor( "Scrollbar Body", GUI.GUIConstants.ColorIndex.SCROLLBAR );
        AddColor( "Control Background", GUI.GUIConstants.ColorIndex.BACKGROUND );
        AddColor( "Active Caption", GUI.GUIConstants.ColorIndex.ACTIVECAPTION );
        AddColor( "Inactive Caption", GUI.GUIConstants.ColorIndex.INACTIVECAPTION );
        AddColor( "Menu", GUI.GUIConstants.ColorIndex.MENU );
        AddColor( "Window", GUI.GUIConstants.ColorIndex.WINDOW );
        AddColor( "Window Frame", GUI.GUIConstants.ColorIndex.WINDOWFRAME );
        AddColor( "Menu Text", GUI.GUIConstants.ColorIndex.MENUTEXT );
        AddColor( "Window Text", GUI.GUIConstants.ColorIndex.WINDOWTEXT );
        AddColor( "Caption Text", GUI.GUIConstants.ColorIndex.CAPTIONTEXT );
        AddColor( "Active Border", GUI.GUIConstants.ColorIndex.ACTIVEBORDER );
        AddColor( "Inactive Border", GUI.GUIConstants.ColorIndex.INACTIVEBORDER );
        AddColor( "App Workspace", GUI.GUIConstants.ColorIndex.APPWORKSPACE );
        AddColor( "Highlight", GUI.GUIConstants.ColorIndex.HIGHLIGHT );
        AddColor( "Highlight Text", GUI.GUIConstants.ColorIndex.HIGHLIGHTTEXT );
        AddColor( "Button Face", GUI.GUIConstants.ColorIndex.BTNFACE );
        AddColor( "Button Shadow", GUI.GUIConstants.ColorIndex.BTNSHADOW );
        AddColor( "Gray Text", GUI.GUIConstants.ColorIndex.GRAYTEXT );
        AddColor( "Button Text", GUI.GUIConstants.ColorIndex.BTNTEXT );
        AddColor( "Inactive Caption Text", GUI.GUIConstants.ColorIndex.INACTIVECAPTIONTEXT );
        AddColor( "Button Highlight", GUI.GUIConstants.ColorIndex.BTNHIGHLIGHT );
        AddColor( "3d Dark Shadow", GUI.GUIConstants.ColorIndex.THREEDDKSHADOW );
        AddColor( "3d Light", GUI.GUIConstants.ColorIndex.THREEDDLIGHT );
        AddColor( "Info Text", GUI.GUIConstants.ColorIndex.INFOTEXT );
        AddColor( "Info Back", GUI.GUIConstants.ColorIndex.INFOBK );
        AddColor( "Hotlight", GUI.GUIConstants.ColorIndex.HOTLIGHT );
        AddColor( "Gradient Active Caption", GUI.GUIConstants.ColorIndex.GRADIENTACTIVECAPTION );
        AddColor( "Gradient Inactive Caption", GUI.GUIConstants.ColorIndex.GRADIENTINACTIVECAPTION );
        AddColor( "Menu Highlight", GUI.GUIConstants.ColorIndex.MENUHILIGHT );
        AddColor( "Menubar", GUI.GUIConstants.ColorIndex.MENUBAR );
        AddColor( "NC Area", GUI.GUIConstants.ColorIndex.NC_AREA );
        AddColor( "Thin Border", GUI.GUIConstants.ColorIndex.THIN_BORDER );
        AddColor( "Cursor", GUI.GUIConstants.ColorIndex.CURSOR );
        AddColor( "Hotlight Text", GUI.GUIConstants.ColorIndex.HOTLIGHTTEXT );

        m_Bag["Class"] = Screen.ComponentClass;
        if ( Component.FontName.Length == 0 )
        {
          m_Bag["Font"] = Constants.ASSET_DEFAULT;
        }
        else
        {
          m_Bag["Font"] = Component.FontName;
        }
        m_Bag["Caption"] = Component.Caption;
        m_Bag["DefaultEventScript"] = Component.DefaultEventScript;
        m_Bag["CustomClass"] = Component.CustomClass;

        if ( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 )
        {
          m_Bag["ID"] = captionFromDB;
        }
        else
        {
          m_Bag["ID"] = Component.ID;
        }
        m_Bag["UserData"] = Component.UserData;
        m_Bag["UserText"] = Component.UserText;
        m_Bag["HotTip ID"] = hottipFromDB;
        m_Bag["HotTip Text"] = Component.HotTipText;
        m_Bag["X"] = Component.X;
        m_Bag["Y"] = Component.Y;
        m_Bag["Width"] = Component.Width;
        m_Bag["Height"] = Component.Height;
        m_Bag["Transparent Background"] = ( Component.VisualFlags & GUI.GUIConstants.VisualFlagType.TRANSPARENT_BKGND ) != 0;
        m_Bag["Repeat Border"] = ( Component.VisualFlags & GUI.GUIConstants.VisualFlagType.REPEAT_BORDER ) != 0;


        m_Bag["Enabled"] = Component.Enabled;
        m_Bag["Visible"] = Component.Visible;

        m_Bag["Tab Stop"] = ( Component.Flags & GUI.GUIConstants.ComponentFlagType.TAB_STOP ) != 0;
        m_Bag["DB Text"] = ( Component.Flags & GUI.GUIConstants.ComponentFlagType.CAPTION_FROM_DBASE ) != 0;
        m_Bag["Owner Draw"] = ( Component.Flags & GUI.GUIConstants.ComponentFlagType.OWNER_DRAW ) != 0;
        m_Bag["Owner Draw Item"] = ( Component.Flags & GUI.GUIConstants.ComponentFlagType.OWNER_DRAW_ITEM ) != 0;
        m_Bag["Hide Focus Rect"] = ( Component.VisualFlags & GUI.GUIConstants.VisualFlagType.HIDE_FOCUS_RECT ) != 0;
        m_Bag["Has Drag Content"] = ( Component.Flags & GUI.GUIConstants.ComponentFlagType.DRAG_CONTENT ) != 0;
        m_Bag["Drag Content Target"] = ( Component.Flags & GUI.GUIConstants.ComponentFlagType.DRAG_CONTENT_TARGET ) != 0;

        m_Bag["Root Window"]        = ( Component.Flags & GUI.GUIConstants.ComponentFlagType.ROOT_WINDOW ) != 0;
        m_Bag["Native Caption"]     = ( Component.Flags & GUI.GUIConstants.ComponentFlagType.NATIVE_CAPTION ) != 0;
        m_Bag["Native Resizable"]   = ( Component.Flags & GUI.GUIConstants.ComponentFlagType.NATIVE_RESIZABLE ) != 0;
        m_Bag["Native Minimizable"] = ( Component.Flags & GUI.GUIConstants.ComponentFlagType.NATIVE_MINIMIZABLE ) != 0;
        m_Bag["Native Maximizable"] = ( Component.Flags & GUI.GUIConstants.ComponentFlagType.NATIVE_MAXIMIZABLE ) != 0;
        m_Bag["Native Closeable"]   = ( Component.Flags & GUI.GUIConstants.ComponentFlagType.NATIVE_CLOSEABLE ) != 0;
        m_Bag["Native Taskable"]    = ( Component.Flags & GUI.GUIConstants.ComponentFlagType.NATIVE_TASKABLE ) != 0;

        if ( Component is GUI.Components.GUILabel )
        {
          m_Bag["Multiline"] = ( Component.TextAlignment & GUI.GUIConstants.AlignmentFlagType.MULTILINE ) != 0;
          m_Bag["AutoWrap"] = ( Component.TextAlignment & GUI.GUIConstants.AlignmentFlagType.AUTOWRAP ) != 0;
        }
          /*
          m_Bag["No Border"] = ( Component.Style & GUI.GUIConstants.ComponentStyle.BUTTON_NO_BORDER ) != 0;

          m_Bag["Single Select"] = ( Component.Style & GUI.GUIConstants.ComponentStyle.TREE_SINGLE_SELECT ) != 0;
          m_Bag["Show Buttons"] = ( Component.Style & GUI.GUIConstants.ComponentStyle.TREE_SHOW_BUTTONS ) != 0;
          m_Bag["Icons"] = ( Component.Style & GUI.GUIConstants.ComponentStyle.TREE_HAS_ICONS ) != 0;
          m_Bag["Autohide Scrollbar"] = ( Component.Style & GUI.GUIConstants.ComponentStyle.TREE_AUTOHIDE_SCROLLBAR ) != 0;


          */

          if ( ( Component.TextAlignment & GUI.GUIConstants.AlignmentFlagType.CENTER ) == GUI.GUIConstants.AlignmentFlagType.LEFT )
        {
          m_Bag["Horz Alignment"] = "Left";
        }
        else if ( ( Component.TextAlignment & GUI.GUIConstants.AlignmentFlagType.CENTER ) == GUI.GUIConstants.AlignmentFlagType.RIGHT )
        {
          m_Bag["Horz Alignment"] = "Right";
        }
        else if ( ( Component.TextAlignment & GUI.GUIConstants.AlignmentFlagType.CENTER ) == GUI.GUIConstants.AlignmentFlagType.CENTER )
        {
          m_Bag["Horz Alignment"] = "Center";
        }
        if ( ( Component.TextAlignment & GUI.GUIConstants.AlignmentFlagType.VCENTER ) == GUI.GUIConstants.AlignmentFlagType.TOP )
        {
          m_Bag["Vert Alignment"] = "Top";
        }
        else if ( ( Component.TextAlignment & GUI.GUIConstants.AlignmentFlagType.VCENTER ) == GUI.GUIConstants.AlignmentFlagType.BOTTOM )
        {
          m_Bag["Vert Alignment"] = "Bottom";
        }
        else if ( ( Component.TextAlignment & GUI.GUIConstants.AlignmentFlagType.VCENTER ) == GUI.GUIConstants.AlignmentFlagType.VCENTER )
        {
          m_Bag["Vert Alignment"] = "Center";
        }

        if ( ( Component.VisualFlags & GUI.GUIConstants.VisualFlagType.FLAT_BORDER ) != 0 )
        {
          m_Bag["Edge Style"] = "Flat";
        }
        else if ( ( Component.VisualFlags & GUI.GUIConstants.VisualFlagType.SUNKEN_BORDER ) != 0 )
        {
          m_Bag["Edge Style"] = "Sunken";
        }
        else if ( ( Component.VisualFlags & GUI.GUIConstants.VisualFlagType.RAISED_BORDER ) != 0 )
        {
          m_Bag["Edge Style"] = "Raised";
        }
        else
        {
          m_Bag["Edge Style"] = "None";
        }

        m_Bag["Top Left Edge"]      = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_LEFT] );
        m_Bag["Top Edge"]           = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP] );
        m_Bag["Top Right Edge"]     = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_RIGHT] );
        m_Bag["Left Edge"]          = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_LEFT] );
        m_Bag["Right Edge"]         = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_RIGHT] );
        m_Bag["Bottom Left Edge"]   = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_LEFT] );
        m_Bag["Bottom Edge"]        = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM] );
        m_Bag["Bottom Right Edge"]  = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_RIGHT] );

        m_Bag["Sunken Top Left Edge"]     = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT] );
        m_Bag["Sunken Top Edge"]          = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP] );
        m_Bag["Sunken Top Right Edge"]    = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT] );
        m_Bag["Sunken Left Edge"]         = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_LEFT] );
        m_Bag["Sunken Right Edge"]        = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_RIGHT] );
        m_Bag["Sunken Bottom Left Edge"]  = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] );
        m_Bag["Sunken Bottom Edge"]       = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM] );
        m_Bag["Sunken Bottom Right Edge"] = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] );

        m_Bag["Background"]               = SectionName( Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.BACKGROUND] );

        m_Bag["Tile Background"] = ( Component.VisualFlags & GUI.GUIConstants.VisualFlagType.REPEAT_BKGND ) != 0;
      }



      protected override void OnSetValue( object sender, Flobbster.Windows.Forms.PropertySpecEventArgs e )
      {
        if ( e.Property.Name == "Width" )
        {
          Component.Width = (int)e.Value;
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Height" )
        {
          Component.Height = (int)e.Value;
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "X" )
        {
          Component.X = (int)e.Value;
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Y" )
        {
          Component.Y = (int)e.Value;
          m_Project.Modified = true;
        }
        else if ( e.Property.Category == "Colors" )
        {
          // NOTE - not handled here, works directly
          GUI.GUIConstants.ColorIndex colorIndex = (AssetStudio.GUI.GUIConstants.ColorIndex)e.Property.Tag;

          Component.GetColorHolder( colorIndex ).ColorValue = ( (GUI.Component.ColorHolder)e.Value ).ColorValue;
          Component.GetColorHolder( colorIndex ).UseDefault = ( (GUI.Component.ColorHolder)e.Value ).UseDefault;
          m_Project.Modified = true;

          Screen.Invalidate();
        }
        else if ( e.Property.Name == "ID" )
        {
          if ( e.Value == null )
          {
          }
          else
          {
            if ( e.Value is string )
            {
              string IDValue = (string)e.Value;
              int separatorPos = IDValue.IndexOf( ':' );
              if ( separatorPos != -1 )
              {
                uint.TryParse( IDValue.Substring( 0, separatorPos ).Trim(), out Component.ID );
              }
              else
              {
                uint.TryParse( (string)e.Value, out Component.ID );
              }
              string captionFromDB = Component.ID.ToString();
              if ( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 )
              {
                Assets.Textbase textAsset = (Assets.Textbase)Screen.Project.FindAsset( AssetType.TEXT_BASE, Screen.Project.GUIManager.DatabaseAsset );
                if ( textAsset != null )
                {
                  GR.Text.Textbase.Table table = textAsset.m_Textbase.FindTable( Screen.Project.GUIManager.DatabaseTable );
                  if ( table != null )
                  {
                    captionFromDB = table.Entry( (int)Component.ID );
                  }
                }
              }
              Component.Caption = captionFromDB;
              Screen.m_Node.Text = Component.ID.ToString() + ":" + captionFromDB;
              Screen.Name = captionFromDB;
              m_Bag["Caption"] = captionFromDB;
            }
            else
            {
              uint IDValue = (uint)e.Value;
              Component.ID = IDValue;

              string captionFromDB = Component.ID.ToString();
              Assets.Textbase textAsset = (Assets.Textbase)Screen.Project.FindAsset( AssetType.TEXT_BASE, Screen.Project.GUIManager.DatabaseAsset );
              if ( textAsset != null )
              {
                GR.Text.Textbase.Table table = textAsset.m_Textbase.FindTable( Screen.Project.GUIManager.DatabaseTable );
                if ( table != null )
                {
                  captionFromDB = table.Entry( (int)Component.ID );
                }
              }
              Screen.m_Node.Text = Component.ID.ToString() + ":" + captionFromDB;
              Screen.Name = "";
            }
            m_Project.Modified = true;
          }
        }
        else if ( e.Property.Name == "Alignment" )
        {
          string    value = (string)e.Value;

          Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLLBAR_HORIZONTAL;
          if ( value == "Horizontal" )
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLLBAR_HORIZONTAL;
          }
        }
        else if ( e.Property.Name == "Caption" )
        {
          Component.Caption = (string)e.Value;

          if ( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 )
          {
            Screen.m_Node.Text = Component.Caption;
            Screen.Name = Component.Caption;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "UserText" )
        {
          Component.UserText = (string)e.Value;
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "UserData" )
        {
          Component.UserData = (long)e.Value;
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "CustomClass" )
        {
          Component.CustomClass = (string)e.Value;
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "DefaultEventScript" )
        {
          Component.DefaultEventScript = (string)e.Value;
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "HotTip ID" )
        {
          if ( e.Value is string )
          {
            string IDValue = (string)e.Value;
            int separatorPos = IDValue.IndexOf( ':' );
            if ( separatorPos != -1 )
            {
              int.TryParse( IDValue.Substring( 0, separatorPos ).Trim(), out Component.HotTipID );
            }
            else
            {
              int.TryParse( (string)e.Value, out Component.HotTipID );
            }
            m_Project.Modified = true;
          }
        }
        else if ( e.Property.Name == "HotTip Text" )
        {
          if ( e.Value is string )
          {
            Component.HotTipText = e.Value as string;
            m_Project.Modified = true;
          }
        }
        else if ( e.Property.Name == "Enabled" )
        {
          Component.Enabled = (bool)e.Value;
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Visible" )
        {
          Component.Visible = (bool)e.Value;
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Multiline" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.TextAlignment &= ~AssetStudio.GUI.GUIConstants.AlignmentFlagType.MULTILINE;
          }
          else
          {
            Component.TextAlignment |= AssetStudio.GUI.GUIConstants.AlignmentFlagType.MULTILINE;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Text Shadow" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.TextAlignment &= ~AssetStudio.GUI.GUIConstants.AlignmentFlagType.SHADOW_OFFSET;
          }
          else
          {
            Component.TextAlignment |= AssetStudio.GUI.GUIConstants.AlignmentFlagType.SHADOW_OFFSET;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Multi Columns" )
        {
          bool boolValue = (bool)e.Value;
          if ( ( Component is GUI.Components.GUIListbox )
          || ( Component is GUI.Components.GUIImageList ) )
          {
            if ( !boolValue )
            {
              Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.LISTBOX_MULTI_COLUMN;
            }
            else
            {
              Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.LISTBOX_MULTI_COLUMN;
            }
            m_Project.Modified = true;
          }
        }
        else if ( e.Property.Name == "Show Horizontal Scrollbar" )
        {
          bool boolValue = (bool)e.Value;
          if ( Component is GUI.Components.GUIScrollableContainer )
          {
            if ( !boolValue )
            {
              Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLL_CONTAINER_SHOW_H_SCROLLBAR;
            }
            else
            {
              Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLL_CONTAINER_SHOW_H_SCROLLBAR;
            }
            m_Project.Modified = true;
          }
        }
        else if ( e.Property.Name == "Autohide Scrollbar" )
        {
          bool boolValue = (bool)e.Value;
          if ( Component is GUI.Components.GUIScrollableContainer )
          {
            if ( !boolValue )
            {
              Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLL_CONTAINER_AUTO_HIDE_SCROLLBAR;
            }
            else
            {
              Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLL_CONTAINER_AUTO_HIDE_SCROLLBAR;
            }
            m_Project.Modified = true;
          }
        }
        else if ( e.Property.Name == "Show Vertical Scrollbar" )
        {
          bool boolValue = (bool)e.Value;
          if ( Component is GUI.Components.GUIScrollableContainer )
          {
            if ( !boolValue )
            {
              Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLL_CONTAINER_SHOW_V_SCROLLBAR;
            }
            else
            {
              Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLL_CONTAINER_SHOW_V_SCROLLBAR;
            }
            m_Project.Modified = true;
          }
        }
        else if ( e.Property.Name == "SingleSelect" )
        {
          bool boolValue = (bool)e.Value;
          if ( ( Component is GUI.Components.GUIListbox )
          || ( Component is GUI.Components.GUIImageList ) )
          {
            if ( !boolValue )
            {
              Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.LISTBOX_SINGLE_SELECT;
            }
            else
            {
              Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.LISTBOX_SINGLE_SELECT;
            }
          }
          else if ( Component is GUI.Components.GUIListControl )
          {
            if ( !boolValue )
            {
              Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_SINGLE_SELECT;
            }
            else
            {
              Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_SINGLE_SELECT;
            }
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Show Header" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_SHOW_HEADER;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_SHOW_HEADER;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Sort" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_SORT;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_SORT;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Header Sort" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_HEADER_SORT;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.LISTCONTROL_HEADER_SORT;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Max Characters" )
        {
          ( (GUI.Components.GUIEdit)Component ).MaxCharacters = (int)e.Value;
        }
        else if ( e.Property.Name == "Allowed Characters" )
        {
          ( (GUI.Components.GUIEdit)Component ).AllowedCharacters = (string)e.Value;
        }
        else if ( e.Property.Name == "Want Return" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_WANT_RETURN;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_WANT_RETURN;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Multi Line" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_MULTILINE;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_MULTILINE;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Word Wrap" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_WORDBREAK;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_WORDBREAK;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Read Only" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_READ_ONLY;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_READ_ONLY;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Auto H Scroll" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_AUTO_H_SCROLL;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.EDIT_AUTO_H_SCROLL;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Header Height" )
        {
          ( (GUI.Components.GUIListControl)Component ).HeaderHeight = (int)e.Value;
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Item Width" )
        {
          if ( ( Component is GUI.Components.GUIListbox )
          ||   ( Component is GUI.Components.GUIImageList ) )
          {
            ( (GUI.Components.GUIListbox)Component ).ItemWidth = (int)e.Value;
          }
          else if ( Component is GUI.Components.GUIScrollableContainer )
          {
            ( (GUI.Components.GUIScrollableContainer)Component ).ItemWidth = (int)e.Value;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Item Height" )
        {
          if ( ( Component is GUI.Components.GUIListbox )
          || ( Component is GUI.Components.GUIImageList ) )
          {
            ( (GUI.Components.GUIListbox)Component ).ItemHeight = (int)e.Value;
          }
          else if ( Component is GUI.Components.GUIListControl )
          {
            ( (GUI.Components.GUIListControl)Component ).ItemHeight = (int)e.Value;
          }
          else if ( Component is GUI.Components.GUIScrollableContainer )
          {
            ( (GUI.Components.GUIScrollableContainer)Component ).ItemHeight = (int)e.Value;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "AutoWrap" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.TextAlignment &= ~AssetStudio.GUI.GUIConstants.AlignmentFlagType.AUTOWRAP;
          }
          else
          {
            Component.TextAlignment |= AssetStudio.GUI.GUIConstants.AlignmentFlagType.AUTOWRAP;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Single Select" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.TREE_SINGLE_SELECT;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.TREE_SINGLE_SELECT;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Caption Bar" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.DIALOG_SHOW_CAPTION;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.DIALOG_SHOW_CAPTION;
          }
          Component.RecalcClientRect();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Tile Background" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.VisualFlags &= ~AssetStudio.GUI.GUIConstants.VisualFlagType.REPEAT_BKGND;
          }
          else
          {
            Component.VisualFlags |= AssetStudio.GUI.GUIConstants.VisualFlagType.REPEAT_BKGND;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Clip Drag" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.DIALOG_CLIP_DRAG;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.DIALOG_CLIP_DRAG;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Full Clip Drag" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.DIALOG_CLIP_DRAG_FULL;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.DIALOG_CLIP_DRAG_FULL;
          }
          m_Project.Modified = true;
        }


        else if ( e.Property.Name == "Show Buttons" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.TREE_SHOW_BUTTONS;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.TREE_SHOW_BUTTONS;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Icons" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.TREE_HAS_ICONS;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.TREE_HAS_ICONS;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Autohide Scrollbar" )
        {
          bool boolValue = (bool)e.Value;
          if ( !boolValue )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.TREE_AUTOHIDE_SCROLLBAR;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.TREE_AUTOHIDE_SCROLLBAR;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Checked" )
        {
          bool boolValue = (bool)e.Value;
          AssetStudio.GUI.GUIConstants.ComponentStyle compFlag = AssetStudio.GUI.GUIConstants.ComponentStyle.CHECKBOX_CHECKED;
          if ( Component is AssetStudio.GUI.Components.GUIRadioButton )
          {
            compFlag = AssetStudio.GUI.GUIConstants.ComponentStyle.RADIOBUTTON_CHECKED;
          }
          if ( !boolValue )
          {
            Component.Style &= ~compFlag;
          }
          else
          {
            Component.Style |= compFlag;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "No Border" )
        {
          bool noBorder = (bool)e.Value;
          if ( !noBorder )
          {
            Component.Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.BUTTON_NO_BORDER;
          }
          else
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.BUTTON_NO_BORDER;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Transparent Background" )
        {
          Component.VisualFlags &= ~GUI.GUIConstants.VisualFlagType.TRANSPARENT_BKGND;
          if ( (bool)e.Value )
          {
            Component.VisualFlags |= GUI.GUIConstants.VisualFlagType.TRANSPARENT_BKGND;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Repeat Border" )
        {
          Component.VisualFlags &= ~GUI.GUIConstants.VisualFlagType.REPEAT_BORDER;
          if ( (bool)e.Value )
          {
            Component.VisualFlags |= GUI.GUIConstants.VisualFlagType.REPEAT_BORDER;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "DB Text" )
        {
          Component.Flags &= ~GUI.GUIConstants.ComponentFlagType.CAPTION_FROM_DBASE;
          int index = m_Bag.Properties.IndexOf( "ID" );

          m_Bag.Properties.Remove( "ID" );
          if ( (bool)e.Value )
          {
            Component.Flags |= GUI.GUIConstants.ComponentFlagType.CAPTION_FROM_DBASE;
            m_Bag.Properties.Insert( index, new Flobbster.Windows.Forms.PropertySpec( "ID",
                                                                            typeof( Editor.UIBrowseTextTableEntryEditor ),
                                                                            "General",
                                                                            "ID",
                                                                            Component.Caption,
                                                                            typeof( Editor.UIBrowseTextTableEntryEditor ),
                                                                            typeof( System.Drawing.Design.UITypeEditor ),
                                                                            Component ) );
          }
          else
          {
            m_Bag.Properties.Insert( index, new Flobbster.Windows.Forms.PropertySpec( "ID", typeof( uint ), "General", "ID" ) );
            m_Bag["ID"] = Component.ID;
          }
          propertyGrid.SelectedObject = m_Bag;
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Owner Draw" )
        {
          Component.Flags &= ~GUI.GUIConstants.ComponentFlagType.OWNER_DRAW;
          if ( (bool)e.Value )
          {
            Component.Flags |= GUI.GUIConstants.ComponentFlagType.OWNER_DRAW;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Tab Stop" )
        {
          Component.Flags &= ~GUI.GUIConstants.ComponentFlagType.TAB_STOP;
          if ( (bool)e.Value )
          {
            Component.Flags |= GUI.GUIConstants.ComponentFlagType.TAB_STOP;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Owner Draw Item" )
        {
          Component.Flags &= ~GUI.GUIConstants.ComponentFlagType.OWNER_DRAW_ITEM;
          if ( (bool)e.Value )
          {
            Component.Flags |= GUI.GUIConstants.ComponentFlagType.OWNER_DRAW_ITEM;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Hide Focus Rect" )
        {
          Component.VisualFlags &= ~GUI.GUIConstants.VisualFlagType.HIDE_FOCUS_RECT;
          if ( (bool)e.Value )
          {
            Component.VisualFlags |= GUI.GUIConstants.VisualFlagType.HIDE_FOCUS_RECT;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Has Drag Content" )
        {
          Component.Flags &= ~GUI.GUIConstants.ComponentFlagType.DRAG_CONTENT;
          if ( (bool)e.Value )
          {
            Component.Flags |= GUI.GUIConstants.ComponentFlagType.DRAG_CONTENT;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Drag Content Target" )
        {
          Component.Flags &= ~GUI.GUIConstants.ComponentFlagType.DRAG_CONTENT_TARGET;
          if ( (bool)e.Value )
          {
            Component.Flags |= GUI.GUIConstants.ComponentFlagType.DRAG_CONTENT_TARGET;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Root Window" )
        {
          Component.Flags &= ~GUI.GUIConstants.ComponentFlagType.ROOT_WINDOW;
          if ( (bool)e.Value )
          {
            Component.Flags |= GUI.GUIConstants.ComponentFlagType.ROOT_WINDOW;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Native Caption" )
        {
          Component.Flags &= ~GUI.GUIConstants.ComponentFlagType.NATIVE_CAPTION;
          if ( (bool)e.Value )
          {
            Component.Flags |= GUI.GUIConstants.ComponentFlagType.NATIVE_CAPTION;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Native Resizable" )
        {
          Component.Flags &= ~GUI.GUIConstants.ComponentFlagType.NATIVE_RESIZABLE;
          if ( (bool)e.Value )
          {
            Component.Flags |= GUI.GUIConstants.ComponentFlagType.NATIVE_RESIZABLE;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Native Minimizable" )
        {
          Component.Flags &= ~GUI.GUIConstants.ComponentFlagType.NATIVE_MINIMIZABLE;
          if ( (bool)e.Value )
          {
            Component.Flags |= GUI.GUIConstants.ComponentFlagType.NATIVE_MINIMIZABLE;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Native Maximizable" )
        {
          Component.Flags &= ~GUI.GUIConstants.ComponentFlagType.NATIVE_MAXIMIZABLE;
          if ( (bool)e.Value )
          {
            Component.Flags |= GUI.GUIConstants.ComponentFlagType.NATIVE_MAXIMIZABLE;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Native Closeable" )
        {
          Component.Flags &= ~GUI.GUIConstants.ComponentFlagType.NATIVE_CLOSEABLE;
          if ( (bool)e.Value )
          {
            Component.Flags |= GUI.GUIConstants.ComponentFlagType.NATIVE_CLOSEABLE;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Native Taskable" )
        {
          Component.Flags &= ~GUI.GUIConstants.ComponentFlagType.NATIVE_TASKABLE;
          if ( (bool)e.Value )
          {
            Component.Flags |= GUI.GUIConstants.ComponentFlagType.NATIVE_TASKABLE;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Edge Style" )
        {
          Component.VisualFlags &= ~( GUI.GUIConstants.VisualFlagType.FLAT_BORDER | GUI.GUIConstants.VisualFlagType.SUNKEN_BORDER | GUI.GUIConstants.VisualFlagType.RAISED_BORDER );
          if ( (string)e.Value == "Flat" )
          {
            Component.VisualFlags |= GUI.GUIConstants.VisualFlagType.FLAT_BORDER;
          }
          else if ( (string)e.Value == "Sunken" )
          {
            Component.VisualFlags |= GUI.GUIConstants.VisualFlagType.SUNKEN_BORDER;
          }
          else if ( (string)e.Value == "Raised" )
          {
            Component.VisualFlags |= GUI.GUIConstants.VisualFlagType.RAISED_BORDER;
          }
          Component.RecalcClientRect();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Class" )
        {
          GUI.Component   oldParent = null;
          LinkedList<GUI.Component>   oldChilds = new LinkedList<GUI.Component>();
          if ( Screen.Component != null )
          {
            oldParent = Screen.Component.Parent;
            Screen.Component.Parent = null;

            oldChilds = new LinkedList<GUI.Component>( Screen.Component.Childs );
            Screen.Component.Childs.Clear();
          }
          AssetStudio.Assets.GUIElement   guiParent = Screen.Parent;
          Screen.Parent = null;

          Screen.ComponentClass = (string)e.Value;
          Component = m_Project.GUIManager.CreateComponent( Screen.ComponentClass );
          if ( Component != null )
          {
            Component.Width = 100;
            Component.Height = 30;
            Component.Caption = "New Component";
            Screen.Component = Component;
            Screen.Parent = guiParent;
            Component.Parent = oldParent;
            RefreshProperties( Screen );

            foreach ( var child in oldChilds )
            {
              child.Parent = Component;

              Component.Childs.Add( child );
            }
          }
          else
          {
            // have to delete old childs!
            foreach ( TreeNode node in Screen.m_Node.Nodes )
            {
              m_Project.ProjectForm.DeleteItemFromNode( node );
            }
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Font" )
        {
          Component.FontName = (string)e.Value;
          if ( ( Component.FontName == null )
          || ( Component.FontName == Constants.ASSET_DEFAULT ) )
          {
            // TODO - default ist so nicht richtig!
            Component.Font = null;
          }
          else
          {
            Component.Font = ( (Assets.Font)m_Project.FindAsset( AssetType.FONT, Component.FontName ) ).XFont;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Tag is GUI.GUIConstants.SectionType )
        {
          AssignSection( (GUI.GUIConstants.SectionType)e.Property.Tag, (string)e.Value );
        }
        else if ( e.Property.Name == "PullIn Alignment" )
        {
          ( (GUI.Components.GUIPullIn)Component ).Style &= ~AssetStudio.GUI.GUIConstants.ComponentStyle.PULLIN_SIDE_MASK;

          string    mask = (string)e.Value;

          if ( mask == "Left" )
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.PULLIN_LEFT;
          }
          else if ( mask == "Right" )
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.PULLIN_RIGHT;
          }
          else if ( mask == "Top" )
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.PULLIN_TOP;
          }
          else if ( mask == "Bottom" )
          {
            Component.Style |= AssetStudio.GUI.GUIConstants.ComponentStyle.PULLIN_BOTTOM;
          }
          Component.RecalcClientRect();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Always Out" )
        {
          if ( (bool)e.Value )
          {
            Component.Style |= GUI.GUIConstants.ComponentStyle.PULLIN_ALWAYS_OUT;
          }
          else
          {
            Component.Style &= ~GUI.GUIConstants.ComponentStyle.PULLIN_ALWAYS_OUT;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "CaptionSize" )
        {
          ( (GUI.Components.GUIPullIn)Component ).CaptionSize = (int)e.Value;
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Horz Alignment" )
        {
          Component.TextAlignment &= ~GUI.GUIConstants.AlignmentFlagType.CENTER;
          if ( (string)e.Value == "Left" )
          {
            Component.TextAlignment |= GUI.GUIConstants.AlignmentFlagType.LEFT;
          }
          else if ( (string)e.Value == "Right" )
          {
            Component.TextAlignment |= GUI.GUIConstants.AlignmentFlagType.RIGHT;
          }
          else if ( (string)e.Value == "Center" )
          {
            Component.TextAlignment |= GUI.GUIConstants.AlignmentFlagType.CENTER;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Vert Alignment" )
        {
          Component.TextAlignment &= ~GUI.GUIConstants.AlignmentFlagType.VCENTER;
          if ( (string)e.Value == "Top" )
          {
            Component.TextAlignment |= GUI.GUIConstants.AlignmentFlagType.TOP;
          }
          else if ( (string)e.Value == "Bottom" )
          {
            Component.TextAlignment |= GUI.GUIConstants.AlignmentFlagType.BOTTOM;
          }
          else if ( (string)e.Value == "Center" )
          {
            Component.TextAlignment |= GUI.GUIConstants.AlignmentFlagType.VCENTER;
          }
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Min" )
        {
          if ( Component is GUI.Components.GUIScrollbar )
          {
            GUI.Components.GUIScrollbar scrollbar = (GUI.Components.GUIScrollbar)Component;
            scrollbar.Min = (int)e.Value;
          }
        }
        else if ( e.Property.Name == "Max" )
        {
          if ( Component is GUI.Components.GUIScrollbar )
          {
            GUI.Components.GUIScrollbar scrollbar = (GUI.Components.GUIScrollbar)Component;
            scrollbar.Max = (int)e.Value;
          }
        }
        else if ( e.Property.Name == "FullLength" )
        {
          if ( Component is GUI.Components.GUISlider )
          {
            GUI.Components.GUISlider slider = (GUI.Components.GUISlider)Component;
            slider.Range = (int)e.Value;
          }
        }
        else if ( e.Property.Name == "Image" )
        {
          if ( Component is GUI.Components.GUIImage )
          {
            GUI.Components.GUIImage image = (GUI.Components.GUIImage)Component;
            image.ImageName = (string)e.Value;
            image.ImageSection = FindSection( image.ImageName );
            if ( image.ImageSection != null )
            {
              if ( ( (uint)( image.ImageSection.m_Flags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) != 0 )
              && ( (uint)( image.ImageSection.m_Flags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) != (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_180 ) )
              {
                image.Height = image.ImageSection.m_Width;
                image.Width = image.ImageSection.m_Height;
              }
              else
              {
                image.Width = image.ImageSection.m_Width;
                image.Height = image.ImageSection.m_Height;
              }
              m_Bag["Width"] = image.Width;
              m_Bag["Height"] = image.Height;
              m_Project.Modified = true;
            }
          }
          else if ( Component is GUI.Components.GUIScreen )
          {
            GUI.Components.GUIScreen screen = (GUI.Components.GUIScreen)Component;
            if ( (string)e.Value == Constants.ASSET_NONE )
            {
              screen.ImageName = "";
              screen.Image = null;
            }
            else
            {
              screen.ImageName = (string)e.Value;
              screen.Image = FindTexture( screen.ImageName );
            }
            m_Project.Modified = true;
          }
        }
        else if ( e.Property.Tag is AssetStudio.GUI.GUIConstants.CustomTextureSections )
        {
          AssetStudio.GUI.GUIConstants.CustomTextureSections    customSection = (AssetStudio.GUI.GUIConstants.CustomTextureSections)e.Property.Tag;

          if ( e.Value == null )
          {
            Component.CustomTextureSectionName.Remove( customSection );
            Component.CustomTextureSection.Remove( customSection );
          }
          else
          {
            Xtreme.XMTextureSection section = FindSection( (string)e.Value );
            if ( section != null )
            {
              Component.CustomTextureSectionName[customSection] = (string)e.Value;
              Component.CustomTextureSection[customSection] = section;
            }
            else
            {
              Component.CustomTextureSectionName.Remove( customSection );
              Component.CustomTextureSection.Remove( customSection );
            }
          }
          m_Project.Modified = true;
        }

        Screen.Invalidate();
      }

    }
  }
}
