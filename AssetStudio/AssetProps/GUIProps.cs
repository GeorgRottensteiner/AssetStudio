using AssetStudio.Assets.Models;
using AssetStudio.PropertyGrid;
using DecentForms;
using GR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;



namespace AssetStudio.AssetProps
{
  public class GUIComponentProps : AssetPropsGrid
  {
    public Assets.GUIElement      _GUIElement = null;
    public DecentForms.Control    Component = null;

    private Dictionary<string,bool>       _UserCollapsedCategories = new Dictionary<string, bool>();



    public GUIComponentProps( Assets.GUIElement guiElement = null )
    {
      _GUIElement = guiElement;
      Component = _GUIElement.Component;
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



    DecentForms.IImage FindSection( string Name )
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
      return new DecentForms.ImageX( section.Section );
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



    void AssignSection( DecentForms.SectionType edge, string texSec )
    {
      if ( texSec == null )
      {
        texSec = "";
      }
      else if ( texSec == Constants.ASSET_NONE )
      {
        texSec = "";
      }
      else if ( texSec == Constants.ASSET_DEFAULT )
      {
        texSec = null;

        Component.TextureSectionNames[(int)edge]  = texSec;
        Component.TextureSection[(int)edge]       = null;
        Component.RecalcClientRect();

        m_Project.Modified = true;
        return;
      }

      var section = FindSection( texSec );

      Component.TextureSectionNames[(int)edge]  = texSec;
      Component.TextureSection[(int)edge]       = section;
      Component.RecalcClientRect();

      m_Project.Modified = true;
    }



    void AddColor( string ColorName, DecentForms.ColorIndex colorIndex )
    {
      var holder = new ColorHolder( !Component.IsColorCustom( colorIndex ), 
                                    (int)colorIndex, 
                                    Component.Color( colorIndex ) );
      customPropertyGrid.AddProperty( ColorName,
                                      holder,
                                      "Colors",
                                      "Color of " + ColorName,
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIColorEditorWithDefault(),
                                      colorIndex );
    }



    protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
    {
      Assets.GUIElement    guiElement = (Assets.GUIElement)Asset;
      Component = guiElement.Component;
      _GUIElement = (Assets.GUIElement)Asset;

      string  componentClass = "None";
      if ( Component != null )
      {
        var attribute = (ControlClassAttribute)Component.GetType().GetCustomAttributes( typeof( ControlClassAttribute ), true )[0];
        componentClass = attribute.ClassName;
      }

      customPropertyGrid.AddProperty( "Class",
                                      componentClass,
                                      "General",
                                      "Choose a GUI class",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIGUIClassEditor() );

      if ( Component == null )
      {
        return;
      }
      customPropertyGrid.AddProperty( "CustomClass",
                                      Component.CustomClass,
                                      "General",
                                      "Overridden class in application",
                                      PropertyGrid.PropertyType.String );
      customPropertyGrid.AddProperty( "Name",
                                      Component.Name,
                                      "General",
                                      "Name",
                                      PropertyGrid.PropertyType.String );
      customPropertyGrid.AddProperty( "Caption",
                                      Component.Text,
                                      "General",
                                      "Caption",
                                      PropertyGrid.PropertyType.String );
      customPropertyGrid.AddProperty( "DefaultEventScript",
                                      Component.DefaultEventScript,
                                      "General",
                                      "DefaultEventScript",
                                      PropertyGrid.PropertyType.String );

      if ( ( Component.Flags & DecentForms.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 )
      {
        customPropertyGrid.AddProperty( "ID",
                                        _GUIElement.DetermineDisplayStringForID(),
                                        "General",
                                        "ID (from DB)",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseTextTableEntryEditor() );
      }
      else
      {
        customPropertyGrid.AddProperty( "ID",
                                        _GUIElement.DetermineDisplayStringForID(),
                                        "General",
                                        "ID",
                                        PropertyGrid.PropertyType.UnsignedInt );
      }

      customPropertyGrid.AddProperty( "Dock",
                                      Component.Dock,
                                      "Layout",
                                      "How the control is docked to its parent",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseDockStyleEditor() );
      customPropertyGrid.AddProperty( "Anchor",
                                      Component.Anchor,
                                      "Layout",
                                      "How the control is anchored to its parent",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIAnchorEditor() );

      string edgeStyle ="None";
      if ( ( Component.VisualFlags & DecentForms.VisualFlagType.FLAT_BORDER ) != 0 )
      {
        edgeStyle = "Flat";
      }
      else if ( ( Component.VisualFlags & DecentForms.VisualFlagType.SUNKEN_BORDER ) != 0 )
      {
        edgeStyle = "Sunken";
      }
      else if ( ( Component.VisualFlags & DecentForms.VisualFlagType.RAISED_BORDER ) != 0 )
      {
        edgeStyle = "Raised";
      }
      customPropertyGrid.AddProperty( "Edge",
                                      edgeStyle,
                                      "General",
                                      "Edge Style",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIEdgeStyleEditor() );

      customPropertyGrid.AddProperty( "Transparent Background",
                                      ( ( Component.VisualFlags & DecentForms.VisualFlagType.TRANSPARENT_BKGND ) != 0 ),
                                      "General",
                                      "Transparent Background",
                                      PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Repeat Border",
                                      ( ( Component.VisualFlags & DecentForms.VisualFlagType.REPEAT_BORDER ) != 0 ),
                                      "General",
                                      "If true a section is repeated instead of scaled",
                                      PropertyGrid.PropertyType.Bool );

      customPropertyGrid.AddProperty( "Enabled",
                                      Component.Enabled,
                                      "General",
                                      "Enabled",
                                      PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Visible",
                                      Component.Visible,
                                      "General",
                                      "Visible",
                                      PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Tab Stop",
                                      ( ( Component.Flags & DecentForms.ComponentFlagType.TAB_STOP ) != 0 ),
                                      "General",
                                      "Tab Stop",
                                      PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "DB Text",
                                      ( ( Component.Flags & DecentForms.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 ),
                                      "General",
                                      "Get Caption from Database",
                                      PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Owner Draw",
                                      ( ( Component.Flags & DecentForms.ComponentFlagType.OWNER_DRAW ) != 0 ),
                                      "General",
                                      "Raise Draw Event",
                                      PropertyGrid.PropertyType.Bool );

      if ( ( Component is DecentForms.ListControl )
      ||   ( Component is DecentForms.ListBox ) )
      {
        customPropertyGrid.AddProperty( "Owner Draw Item",
                                        ( ( Component.Flags & DecentForms.ComponentFlagType.OWNER_DRAW_ITEM ) != 0 ),
                                        "General",
                                        "Raise Draw Event for every item",
                                        PropertyGrid.PropertyType.Bool );
      }

      customPropertyGrid.AddProperty( "Hide Focus Rect",
                                      ( ( Component.VisualFlags & DecentForms.VisualFlagType.HIDE_FOCUS_RECT ) != 0 ),
                                      "General",
                                      "Do not display focus rectangle",
                                      PropertyGrid.PropertyType.Bool );

      customPropertyGrid.AddProperty( "Has Drag Content", ( ( Component.Flags & DecentForms.ComponentFlagType.DRAG_CONTENT ) != 0 ), "General", "Can drag content", PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Drag Content Target", ( ( Component.Flags & DecentForms.ComponentFlagType.DRAG_CONTENT_TARGET ) != 0 ), "General", "Can drop drag content here", PropertyGrid.PropertyType.Bool );

      customPropertyGrid.AddProperty( "Root Window", ( ( Component.Flags & DecentForms.ComponentFlagType.ROOT_WINDOW ) != 0 ), "General", "Receives native parent container window", PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Native Caption", ( ( Component.Flags & DecentForms.ComponentFlagType.NATIVE_CAPTION ) != 0 ), "General", "Has a native caption", PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Native Resizable", ( ( Component.Flags & DecentForms.ComponentFlagType.NATIVE_RESIZABLE ) != 0 ), "General", "Is native resizable", PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Native Minimizable", ( ( Component.Flags & DecentForms.ComponentFlagType.NATIVE_MINIMIZABLE ) != 0 ), "General", "Is native minimizable", PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Native Maximizable", ( ( Component.Flags & DecentForms.ComponentFlagType.NATIVE_MAXIMIZABLE ) != 0 ), "General", "Is native maximizable", PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Native Closeable", ( ( Component.Flags & DecentForms.ComponentFlagType.NATIVE_CLOSEABLE ) != 0 ), "General", "Can be natively closed", PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Native Taskable", ( ( Component.Flags & DecentForms.ComponentFlagType.NATIVE_TASKABLE ) != 0 ), "General", "Shows up on task bar when it has no parent", PropertyGrid.PropertyType.Bool );

      if ( Component is DecentForms.Label )
      {
        customPropertyGrid.AddProperty( "Multiline",
                                        ( ( Component.TextAlignment & DecentForms.TextAlignment.MULTILINE ) != 0 ),
                                        "General",
                                        "Allows multi line",
                                        PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "AutoWrap", ( ( Component.TextAlignment & DecentForms.TextAlignment.AUTOWRAP ) != 0 ), "General", "Wraps text inside rect", PropertyGrid.PropertyType.Bool );
      }
      if ( Component is DecentForms.ListControl )
      {
        var list = (DecentForms.ListControl)Component;

        customPropertyGrid.AddProperty( "SingleSelect", ( ( Component.Style & DecentForms.ComponentStyle.LISTCONTROL_SINGLE_SELECT ) != 0 ), "General", "Single Selection", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Show Header", ( ( Component.Style & DecentForms.ComponentStyle.LISTCONTROL_SHOW_HEADER ) != 0 ), "General", "Show Header", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Sort", ( ( Component.Style & DecentForms.ComponentStyle.LISTCONTROL_SORT ) != 0 ), "General", "Sort", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Header Sort", ( ( Component.Style & DecentForms.ComponentStyle.LISTCONTROL_HEADER_SORT ) != 0 ), "General", "Header clickable to change sorting", PropertyGrid.PropertyType.Bool );

        customPropertyGrid.AddProperty( "Header Height", list.HeaderHeight, "General", "Header Height", PropertyGrid.PropertyType.UnsignedInt );
        customPropertyGrid.AddProperty( "Item Height", list.ItemHeight, "General", "Item Height", PropertyGrid.PropertyType.UnsignedInt );

        customPropertyGrid.AddProperty( "Columns",
                                        "",
                                        "General",
                                        "Columns",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIColumnsEditor() );
      }
      if ( Component is DecentForms.ListBox )
      {
        var list = (DecentForms.ListBox)Component;
        customPropertyGrid.AddProperty( "SingleSelect", ( ( Component.Style & DecentForms.ComponentStyle.LISTBOX_SINGLE_SELECT ) != 0 ), "General", "Single Selection", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Multi Columns", ( ( Component.Style & DecentForms.ComponentStyle.LISTBOX_MULTI_COLUMN ) != 0 ), "General", "Allow multiple columns", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Item Width", list.ItemWidth, "General", "Item Width", PropertyGrid.PropertyType.UnsignedInt );
        customPropertyGrid.AddProperty( "Item Height", list.ItemHeight, "General", "Item Height", PropertyGrid.PropertyType.UnsignedInt );
      }
      if ( Component is DecentForms.TextBox )
      {
        var   edit = (DecentForms.TextBox)Component;
        customPropertyGrid.AddProperty( "Want Return", ( ( Component.Style & DecentForms.ComponentStyle.EDIT_WANT_RETURN ) != 0 ), "General", "Pass return event to parent", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Multi Line", ( ( Component.Style & DecentForms.ComponentStyle.EDIT_MULTILINE ) != 0 ), "General", "Allow multiple lines", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Word Wrap", ( ( Component.Style & DecentForms.ComponentStyle.EDIT_WORDBREAK ) != 0 ), "General", "Auto break lines", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Read Only", ( ( Component.Style & DecentForms.ComponentStyle.EDIT_READ_ONLY ) != 0 ), "General", "Read Only", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Auto H Scroll", ( ( Component.Style & DecentForms.ComponentStyle.EDIT_AUTO_H_SCROLL ) != 0 ), "General", "Auto H Scroll", PropertyGrid.PropertyType.Bool );

        customPropertyGrid.AddProperty( "Max Characters", edit.MaxCharacters, "General", "Allowed number of characters", PropertyGrid.PropertyType.UnsignedInt );
        customPropertyGrid.AddProperty( "Allowed Characters", edit.AllowedCharacters, "General", "Allowed characters (or empty for all)", PropertyGrid.PropertyType.String );
      }
      if ( Component is DecentForms.ScrollBarBase )
      {
        var scrollbar = (DecentForms.ScrollBarBase)Component;

        customPropertyGrid.AddProperty( "Alignment",
                                        ( ( Component.Style & DecentForms.ComponentStyle.SCROLLBAR_HORIZONTAL ) == DecentForms.ComponentStyle.SCROLLBAR_HORIZONTAL ) ? "Horizontal" : "Vertical",
                                        "General",
                                        "Type of scrollbar alignment",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UILineAlignmentEditor() );

        customPropertyGrid.AddProperty( "Min", scrollbar.Minimum, "General", "Minimum of scroll range", PropertyGrid.PropertyType.Integer );
        customPropertyGrid.AddProperty( "Max", scrollbar.Maximum, "General", "Maximum of scroll range", PropertyGrid.PropertyType.Integer );
      }
      if ( Component is DecentForms.Screen )
      {
        var screen = (DecentForms.Screen)Component;

        customPropertyGrid.AddProperty( "Image",
                                        screen.ImageName.Length != 0 ? screen.ImageName : Constants.ASSET_NONE,
                                        "General",
                                        "Choose an image asset",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseAssetImageEditor() );
      }
      if ( Component is DecentForms.PullIn )
      {
        var pullIn = (DecentForms.PullIn)Component;

        string alignmentDesc = "";


        DecentForms.ComponentStyle   mask = Component.Style & DecentForms.ComponentStyle.PULLIN_SIDE_MASK;

        if ( mask == DecentForms.ComponentStyle.PULLIN_BOTTOM )
        {
          alignmentDesc = "Bottom";
        }
        else if ( mask == DecentForms.ComponentStyle.PULLIN_TOP )
        {
          alignmentDesc = "Top";
        }
        else if ( mask == DecentForms.ComponentStyle.PULLIN_RIGHT )
        {
          alignmentDesc = "Right";
        }
        else if ( mask == DecentForms.ComponentStyle.PULLIN_LEFT )
        {
          alignmentDesc = "Left";
        }

        customPropertyGrid.AddProperty( "PullIn Alignment",
                                        alignmentDesc,
                                        "General",
                                        "Type of PullIn alignment",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIPullInAlignmentEditor() );

        customPropertyGrid.AddProperty( "Always Out", ( ( Component.Style & DecentForms.ComponentStyle.PULLIN_ALWAYS_OUT ) != 0 ), "General", "Is Pullin always out", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Caption Size", pullIn.CaptionSize, "General", "Width/Height of caption", PropertyGrid.PropertyType.Integer );
      }

      var horzAlignment = "";
      var vertAlignment = "";
      if ( ( Component.TextAlignment & DecentForms.TextAlignment.CENTERED_H ) == DecentForms.TextAlignment.LEFT )
      {
        horzAlignment = "Left";
      }
      else if ( ( Component.TextAlignment & DecentForms.TextAlignment.CENTERED_H ) == DecentForms.TextAlignment.RIGHT )
      {
        horzAlignment = "Right";
      }
      else if ( ( Component.TextAlignment & DecentForms.TextAlignment.CENTERED_H ) == DecentForms.TextAlignment.CENTERED_H )
      {
        horzAlignment = "Center";
      }
      if ( ( Component.TextAlignment & DecentForms.TextAlignment.CENTERED_V ) == DecentForms.TextAlignment.TOP )
      {
        vertAlignment = "Top";
      }
      else if ( ( Component.TextAlignment & DecentForms.TextAlignment.CENTERED_V ) == DecentForms.TextAlignment.BOTTOM )
      {
        vertAlignment = "Bottom";
      }
      else if ( ( Component.TextAlignment & DecentForms.TextAlignment.CENTERED_V ) == DecentForms.TextAlignment.CENTERED_V )
      {
        vertAlignment = "Center";
      }

      customPropertyGrid.AddProperty( "Horz Alignment",
                                      horzAlignment,
                                      "Text Alignment",
                                      "How to align text horizontally",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIHorizontalAlignmentEditor() );
      customPropertyGrid.AddProperty( "Vert Alignment",
                                      vertAlignment,
                                      "Text Alignment",
                                      "How to align text vertically",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIVerticalAlignmentEditor() );

      customPropertyGrid.AddProperty( "Text Shadow",
                                      ( ( Component.TextAlignment & DecentForms.TextAlignment.SHADOW_OFFSET ) != 0 ),
                                      "Text Alignment",
                                      "Display text with shadow",
                                      PropertyGrid.PropertyType.Bool );

      string hottipFromDB = Component.HotTipID.ToString();
      if ( Component.HotTipID != -1 )
      {
        Assets.AssetTextbase textAsset = (Assets.AssetTextbase)_GUIElement.Project.FindAsset( AssetType.TEXT_BASE, _GUIElement.Project.GUIManager.DatabaseAsset );
        if ( textAsset != null )
        {
          GR.Text.Textbase.Table table = textAsset.m_Textbase.FindTable( _GUIElement.Project.GUIManager.DatabaseTable );
          if ( table != null )
          {
            hottipFromDB = Component.HotTipID.ToString() + ": " + table.Entry( (int)Component.HotTipID );
          }
        }
      }

      customPropertyGrid.AddProperty( "HotTip ID",
                                      hottipFromDB,
                                      "General",
                                      "HotTip ID",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseTextTableEntryWithNoneEditor() );
      customPropertyGrid.AddProperty( "HotTip Text", Component.HotTipText, "General", "HotTip Text", PropertyGrid.PropertyType.String );

      if ( !Component.HasAttribute<DecentForms.ControlNonMovableAttribute>() )
      {
        customPropertyGrid.AddProperty( "X", Component.X, "General", "X Position", PropertyGrid.PropertyType.Integer );
        customPropertyGrid.AddProperty( "Y", Component.Y, "General", "Y Position", PropertyGrid.PropertyType.Integer );
      }
      if ( !Component.HasAttribute<DecentForms.ControlNonSizeableAttribute>() )
      {
        customPropertyGrid.AddProperty( "Width", Component.Width, "General", "Width", PropertyGrid.PropertyType.Integer );
        customPropertyGrid.AddProperty( "Height", Component.Height, "General", "Height", PropertyGrid.PropertyType.Integer );
      }

      // Control specific
      if ( Component is DecentForms.Button )
      {
        customPropertyGrid.AddProperty( "No Border", ( ( Component.Style & DecentForms.ComponentStyle.BUTTON_NO_BORDER ) != 0 ), "General", "Show no automated border", PropertyGrid.PropertyType.Bool );
      }
      else if ( Component is DecentForms.Checkbox )
      {
        customPropertyGrid.AddProperty( "Checked", ( ( Component.Style & DecentForms.ComponentStyle.CHECKBOX_CHECKED ) != 0 ), "General", "Check state", PropertyGrid.PropertyType.Bool );
      }
      else if ( Component is DecentForms.RadioButton )
      {
        customPropertyGrid.AddProperty( "Checked", ( ( Component.Style & DecentForms.ComponentStyle.RADIOBUTTON_CHECKED ) != 0 ), "General", "Check state", PropertyGrid.PropertyType.Bool );
      }
      else if ( Component is DecentForms.TreeView )
      {
        customPropertyGrid.AddProperty( "Single Select", ( ( Component.Style & DecentForms.ComponentStyle.TREE_SINGLE_SELECT ) != 0 ), "General", "Allow only single selection", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Show Buttons", ( ( Component.Style & DecentForms.ComponentStyle.TREE_SHOW_BUTTONS ) != 0 ), "General", "Show +/- buttons", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Icons", ( ( Component.Style & DecentForms.ComponentStyle.TREE_HAS_ICONS ) != 0 ), "General", "Uses Icons", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Autohide Scrollbar", ( ( Component.Style & DecentForms.ComponentStyle.TREE_AUTOHIDE_SCROLLBAR ) != 0 ), "General", "Autohide vertical scrollbar", PropertyGrid.PropertyType.Bool );
      }
      else if ( Component is DecentForms.Dialog )
      {
        customPropertyGrid.AddProperty( "Caption Bar", ( ( Component.Style & DecentForms.ComponentStyle.DIALOG_SHOW_CAPTION ) != 0 ), "General", "Show a dialog like caption", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Clip Drag", ( ( Component.Style & DecentForms.ComponentStyle.DIALOG_CLIP_DRAG ) != 0 ), "General", "Clip caption drag to screen", PropertyGrid.PropertyType.Bool );
        customPropertyGrid.AddProperty( "Full Clip Drag", ( ( Component.Style & DecentForms.ComponentStyle.DIALOG_CLIP_DRAG_FULL ) != 0 ), "General", "Clip dialog drag to screen", PropertyGrid.PropertyType.Bool );
      }

      string fontName = Constants.ASSET_DEFAULT;
      if ( Component.FontName.Length > 0 )
      {
        fontName = Component.FontName;
      }

      customPropertyGrid.AddProperty( "Font",
                                      string.IsNullOrEmpty( fontName ) ? Constants.ASSET_DEFAULT : fontName,
                                      "General",
                                      "Component Font",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseFontEditorWithDefault() );

      customPropertyGrid.AddProperty( "Top Left Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_LEFT] ),
                                      "Sections",
                                      "Section for top left edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.EDGE_TOP_LEFT );
      customPropertyGrid.AddProperty( "Top Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP] ),
                                      "Sections",
                                      "Section for top edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.EDGE_TOP );
      customPropertyGrid.AddProperty( "Top Right Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_RIGHT] ),
                                      "Sections",
                                      "Section for top right edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.EDGE_TOP_RIGHT );
      customPropertyGrid.AddProperty( "Left Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_LEFT] ),
                                      "Sections",
                                      "Section for left edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.EDGE_LEFT );
      customPropertyGrid.AddProperty( "Right Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_RIGHT] ),
                                      "Sections",
                                      "Section for right edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.EDGE_RIGHT );
      customPropertyGrid.AddProperty( "Bottom Left Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM_LEFT] ),
                                      "Sections",
                                      "Section for bottom left edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.EDGE_BOTTOM_LEFT );
      customPropertyGrid.AddProperty( "Bottom Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM] ),
                                      "Sections",
                                      "Section for bottom edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.EDGE_BOTTOM );
      customPropertyGrid.AddProperty( "Bottom Right Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM_RIGHT] ),
                                      "Sections",
                                      "Section for bottom right edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.EDGE_BOTTOM_RIGHT );


      // -------------------- Sunken Edges ----------------------------
      customPropertyGrid.AddProperty( "Sunken Top Left Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT] ),
                                      "Sections",
                                      "Sunken Section for top left edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT );
      customPropertyGrid.AddProperty( "Sunken Top Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP] ),
                                      "Sections",
                                      "Sunken Section for top edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.SUNKEN_EDGE_TOP );
      customPropertyGrid.AddProperty( "Sunken Top Right Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT] ),
                                      "Sections",
                                      "Sunken Section for top right edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT );
      customPropertyGrid.AddProperty( "Sunken Left Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_LEFT] ),
                                      "Sections",
                                      "Sunken Section for left edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.SUNKEN_EDGE_LEFT );
      customPropertyGrid.AddProperty( "Sunken Right Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_RIGHT] ),
                                      "Sections",
                                      "Sunken Section for right edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.SUNKEN_EDGE_RIGHT );
      customPropertyGrid.AddProperty( "Sunken Bottom Left Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] ),
                                      "Sections",
                                      "Sunken Section for bottom left edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT );
      customPropertyGrid.AddProperty( "Sunken Bottom Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM] ),
                                      "Sections",
                                      "Sunken Section for bottom edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.SUNKEN_EDGE_BOTTOM );
      customPropertyGrid.AddProperty( "Sunken Bottom Right Edge",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] ),
                                      "Sections",
                                      "Sunken Section for bottom right edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT );

      customPropertyGrid.AddProperty( "Background",
                                      SectionName( Component.TextureSectionNames[(int)DecentForms.SectionType.BACKGROUND] ),
                                      "Sections",
                                      "Section for backgroundFont",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditor(),
                                      DecentForms.SectionType.BACKGROUND );

      customPropertyGrid.AddProperty( "Tile Background", ( ( Component.VisualFlags & DecentForms.VisualFlagType.REPEAT_BKGND ) != 0 ), "General", "Fill background area with tiled image", PropertyGrid.PropertyType.Bool );

      if ( Component is DecentForms.Slider )
      {
        var slider = (DecentForms.Slider)Component;
        customPropertyGrid.AddProperty( "Slider",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.SLIDER ) ),
                                        "Sections",
                                        "Section for slider",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor() );

        customPropertyGrid.AddProperty( "Alignment",
                                        ( ( Component.Style & DecentForms.ComponentStyle.SCROLLBAR_HORIZONTAL ) == DecentForms.ComponentStyle.SCROLLBAR_HORIZONTAL ) ? "Horizontal" : "Vertical",
                                        "General",
                                        "Type of scrollbar alignment",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UILineAlignmentEditor() );

        customPropertyGrid.AddProperty( "Range", slider.Range, "General", "Range of slider", PropertyGrid.PropertyType.Integer );
        customPropertyGrid.AddProperty( "Slider Size", slider.SliderSize, "General", "Size of the slider", PropertyGrid.PropertyType.Integer );
      }

      if ( Component is DecentForms.ImagePanel )
      {
        var image = (DecentForms.ImagePanel)Component;

        customPropertyGrid.AddProperty( "Image",
                                        image.ImageName,
                                        "General",
                                        "Choose an image asset",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor() );
      }

      if ( Component is DecentForms.Button )
      {
        var button = (DecentForms.Button)Component;

        customPropertyGrid.AddProperty( "Button",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON ) ),
                                        "Sections",
                                        "Section for button",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor() );
        customPropertyGrid.AddProperty( "Button Mouseover",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_MOUSEOVER ) ),
                                        "Sections",
                                        "Section for button",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor() );
        customPropertyGrid.AddProperty( "Button Pushed",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_PUSHED ) ),
                                        "Sections",
                                        "Section for button",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor() );
        customPropertyGrid.AddProperty( "Button Disabled",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_DISABLED ) ),
                                        "Sections",
                                        "Section for button",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor() );
      }
      if ( Component is DecentForms.TreeView )
      {
        var tree = (DecentForms.TreeView)Component;

        customPropertyGrid.AddProperty( "Toggle Minus",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.TOGGLE_MINUS ) ),
                                        "Sections",
                                        "Section for minus button",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        CustomTextureSections.TOGGLE_MINUS );
        customPropertyGrid.AddProperty( "Toggle Plus",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.TOGGLE_PLUS ) ),
                                        "Sections",
                                        "Section for plus button",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(), 
                                        DecentForms.CustomTextureSections.TOGGLE_PLUS );

        customPropertyGrid.AddProperty( "Arrow Up",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP ) ),
                                        "Sections",
                                        "Section for scrollbar up button",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_UP );
        customPropertyGrid.AddProperty( "Arrow Up Mouseover",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_MOUSEOVER ) ),
                                        "Sections",
                                        "Section for scrollbar up button mouseover",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_UP_MOUSEOVER );
        customPropertyGrid.AddProperty( "Arrow Up Pushed",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_PUSHED ) ),
                                        "Sections",
                                        "Section for scrollbar up button pushed",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_UP_PUSHED );
        customPropertyGrid.AddProperty( "Arrow Up Disabled",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_DISABLED ) ),
                                        "Sections",
                                        "Section for scrollbar up button disabled",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_UP_DISABLED );
        customPropertyGrid.AddProperty( "Arrow Down",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN ) ),
                                        "Sections",
                                        "Section for scrollbar up button",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_DOWN );
        customPropertyGrid.AddProperty( "Arrow Down Mouseover",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_MOUSEOVER ) ),
                                        "Sections",
                                        "Section for scrollbar up button mouseover",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_DOWN_MOUSEOVER );
        customPropertyGrid.AddProperty( "Arrow Down Pushed",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_PUSHED ) ),
                                        "Sections",
                                        "Section for scrollbar up button pushed",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_DOWN_PUSHED );
        customPropertyGrid.AddProperty( "Arrow Down Disabled",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_DISABLED ) ),
                                        "Sections",
                                        "Section for scrollbar up button disabled",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_DOWN_DISABLED );
      }
      if ( Component is DecentForms.ListControl )
      {
        customPropertyGrid.AddProperty( "Arrow Up",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP ) ),
                                        "Sections",
                                        "Section for scrollbar up button",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_UP );
        customPropertyGrid.AddProperty( "Arrow Up Mouseover",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_MOUSEOVER ) ),
                                        "Sections",
                                        "Section for scrollbar up button mouseover",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_UP_MOUSEOVER );
        customPropertyGrid.AddProperty( "Arrow Up Pushed",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_PUSHED ) ),
                                        "Sections",
                                        "Section for scrollbar up button pushed",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_UP_PUSHED );
        customPropertyGrid.AddProperty( "Arrow Up Disabled",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_DISABLED ) ),
                                        "Sections",
                                        "Section for scrollbar up button disabled",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_UP_DISABLED );
        customPropertyGrid.AddProperty( "Arrow Down",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN ) ),
                                        "Sections",
                                        "Section for scrollbar up button",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_DOWN );
        customPropertyGrid.AddProperty( "Arrow Down Mouseover",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_MOUSEOVER ) ),
                                        "Sections",
                                        "Section for scrollbar up button mouseover",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_DOWN_MOUSEOVER );
        customPropertyGrid.AddProperty( "Arrow Down Pushed",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_PUSHED ) ),
                                        "Sections",
                                        "Section for scrollbar up button pushed",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_DOWN_PUSHED );
        customPropertyGrid.AddProperty( "Arrow Down Disabled",
                                        SectionName( Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_DISABLED ) ),
                                        "Sections",
                                        "Section for scrollbar up button disabled",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        DecentForms.CustomTextureSections.ARROW_DOWN_DISABLED );
      }
      if ( Component is DecentForms.Checkbox )
      {
        var checkBox = (DecentForms.Checkbox)Component;

        customPropertyGrid.AddProperty( "Checkbox checked",
                                        SectionName( Component.CustomTextureSectionName( CustomTextureSections.CHECKBOX_CHECKED ) ),
                                        "Sections",
                                        "Section for checked checkbox",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        CustomTextureSections.CHECKBOX_CHECKED );
        customPropertyGrid.AddProperty( "Checkbox unchecked",
                                        SectionName( Component.CustomTextureSectionName( CustomTextureSections.CHECKBOX_UNCHECKED ) ),
                                        "Sections",
                                        "Section for unchecked checkbox",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        CustomTextureSections.CHECKBOX_UNCHECKED );
        customPropertyGrid.AddProperty( "Checkbox check",
                                        SectionName( Component.CustomTextureSectionName( CustomTextureSections.CHECKBOX_CHECK ) ),
                                        "Sections",
                                        "Section for checked check",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        CustomTextureSections.CHECKBOX_CHECK );
      }
      if ( Component is DecentForms.RadioButton )
      {
        var radio = (DecentForms.RadioButton)Component;

        customPropertyGrid.AddProperty( "Radio checked",
                                        SectionName( Component.CustomTextureSectionName( CustomTextureSections.RADIOBUTTON_CHECKED ) ),
                                        "Sections",
                                        "Section for checked radio button",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        CustomTextureSections.RADIOBUTTON_CHECKED );
        customPropertyGrid.AddProperty( "Radio unchecked",
                                        SectionName( Component.CustomTextureSectionName( CustomTextureSections.RADIOBUTTON_UNCHECKED ) ),
                                        "Sections",
                                        "Section for unchecked radio button",
                                        PropertyGrid.PropertyType.Custom,
                                        new Editor.UIBrowseImageSectionEditor(),
                                        CustomTextureSections.RADIOBUTTON_UNCHECKED );
      }

      customPropertyGrid.AddProperty( "UserData", Component.UserData, "General", "UserData", PropertyGrid.PropertyType.Long );
      customPropertyGrid.AddProperty( "UserText", Component.UserData, "General", "UserText", PropertyGrid.PropertyType.String );

      AddColor( "Scrollbar Body", DecentForms.ColorIndex.SCROLLBAR );
      AddColor( "Control Background", DecentForms.ColorIndex.BACKGROUND );
      AddColor( "Active Caption", DecentForms.ColorIndex.ACTIVECAPTION );
      AddColor( "Inactive Caption", DecentForms.ColorIndex.INACTIVECAPTION );
      AddColor( "Menu", DecentForms.ColorIndex.MENU );
      AddColor( "Window", DecentForms.ColorIndex.WINDOW );
      AddColor( "Window Frame", DecentForms.ColorIndex.WINDOWFRAME );
      AddColor( "Menu Text", DecentForms.ColorIndex.MENUTEXT );
      AddColor( "Window Text", DecentForms.ColorIndex.WINDOWTEXT );
      AddColor( "Caption Text", DecentForms.ColorIndex.CAPTIONTEXT );
      AddColor( "Active Border", DecentForms.ColorIndex.ACTIVEBORDER );
      AddColor( "Inactive Border", DecentForms.ColorIndex.INACTIVEBORDER );
      AddColor( "App Workspace", DecentForms.ColorIndex.APPWORKSPACE );
      AddColor( "Highlight", DecentForms.ColorIndex.HIGHLIGHT );
      AddColor( "Highlight Text", DecentForms.ColorIndex.HIGHLIGHTTEXT );
      AddColor( "Button Face", DecentForms.ColorIndex.BTNFACE );
      AddColor( "Button Shadow", DecentForms.ColorIndex.BTNSHADOW );
      AddColor( "Gray Text", DecentForms.ColorIndex.GRAYTEXT );
      AddColor( "Button Text", DecentForms.ColorIndex.BTNTEXT );
      AddColor( "Inactive Caption Text", DecentForms.ColorIndex.INACTIVECAPTIONTEXT );
      AddColor( "Button Highlight", DecentForms.ColorIndex.BTNHIGHLIGHT );
      AddColor( "3d Dark Shadow", DecentForms.ColorIndex.THREEDDKSHADOW );
      AddColor( "3d Light", DecentForms.ColorIndex.THREEDDLIGHT );
      AddColor( "Info Text", DecentForms.ColorIndex.INFOTEXT );
      AddColor( "Info Back", DecentForms.ColorIndex.INFOBK );
      AddColor( "Hotlight", DecentForms.ColorIndex.HOTLIGHT );
      AddColor( "Gradient Active Caption", DecentForms.ColorIndex.GRADIENTACTIVECAPTION );
      AddColor( "Gradient Inactive Caption", DecentForms.ColorIndex.GRADIENTINACTIVECAPTION );
      AddColor( "Menu Highlight", DecentForms.ColorIndex.MENUHILIGHT );
      AddColor( "Menubar", DecentForms.ColorIndex.MENUBAR );
      AddColor( "NC Area", DecentForms.ColorIndex.NC_AREA );
      AddColor( "Focus Rect", DecentForms.ColorIndex.FOCUS_RECT );
      AddColor( "Thin Border", DecentForms.ColorIndex.THIN_BORDER );
      AddColor( "Cursor", DecentForms.ColorIndex.CURSOR );
      AddColor( "Hotlight Text", DecentForms.ColorIndex.HOTLIGHTTEXT );

      if ( _UserCollapsedCategories != null )
      {
        if ( _UserCollapsedCategories.Count == 0 )
        {
          CollapseCategory( "Colors" );
          CollapseCategory( "Sections" );
        }
        else
        {
          foreach ( var category in _UserCollapsedCategories.Where( c => c.Value ) )
          {
            CollapseCategory( category.Key );
          }
        }
      }
    }



    /*
    private string DetermineDisplayStringForID()
    {
      string captionFromDB = Component.ID.ToString();
      if ( ( Component.Flags & DecentForms.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 )
      {
        Assets.AssetTextbase textAsset = (Assets.AssetTextbase)_GUIElement.Project.FindAsset( AssetType.TEXT_BASE, _GUIElement.Project.GUIManager.DatabaseAsset );
        if ( textAsset != null )
        {
          GR.Text.Textbase.Table table = textAsset.m_Textbase.FindTable( _GUIElement.Project.GUIManager.DatabaseTable );
          if ( table != null )
          {
            captionFromDB = Component.ID.ToString() + ": " + table.Entry( (int)Component.ID );
          }
        }
      }
      return captionFromDB;
    }*/



    public override void OnChangeValue( AssetPropsContext context, object newValue )
    {
      if ( context.Property.Name == "Class" )
      {
        if ( _GUIElement.ComponentClass != (string)newValue )
        {
          var xmlProps = new GR.Strings.XMLElement();
          _GUIElement.Component?.PropertiesToXML( xmlProps );

          DecentForms.Control oldParent = null;
          var oldChilds = new List<DecentForms.Control>();
          if ( _GUIElement.Component != null )
          {
            oldParent = _GUIElement.Component.Parent;
            _GUIElement.Component.Parent = null;

            oldChilds = new List<DecentForms.Control>( _GUIElement.Component.Controls );
            _GUIElement.Component.Controls.Clear();
          }
          AssetStudio.Assets.GUIElement   guiParent = _GUIElement.Parent;
          _GUIElement.Parent = null;

          _GUIElement.ComponentClass = (string)newValue;
          Component = m_Project.GUIManager.CreateComponent( _GUIElement.ComponentClass );
          if ( Component != null )
          {
            _GUIElement.Component = Component;
            _GUIElement.Parent = guiParent;
            Component.Parent = oldParent;
            RefreshProperties( _GUIElement );

            foreach ( var child in oldChilds )
            {
              //child.Parent = Component;

              Component.Controls.Add( child );
            }

            Component.ParseFromXML( xmlProps );
          }
          else
          {
            // have to delete old childs!
            foreach ( TreeNode node in _GUIElement.m_Node.Nodes )
            {
              m_Project.ProjectForm.DeleteItemFromNode( node );
            }
          }
          m_Project.Modified = true;
          _GUIElement.Invalidate();
        }
      }
      if ( context.Property.Name == "Width" )
      {
        Component.Width = GR.Convert.ToI32( (string)newValue );
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Height" )
      {
        Component.Height = GR.Convert.ToI32( (string)newValue );
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "X" )
      {
        Component.X = GR.Convert.ToI32( (string)newValue );
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Y" )
      {
        Component.Y = GR.Convert.ToI32( (string)newValue );
        m_Project.Modified = true;
      }
      else if ( context.Property.Category == "Colors" )
      {
        DecentForms.ColorIndex colorIndex = (DecentForms.ColorIndex)context.Property.Tag;

        Component.SetColor( colorIndex, ( (ColorHolder)newValue ).ColorValue );
        Component.SetColorCustom( colorIndex, !( (ColorHolder)newValue ).UseDefault );
        m_Project.Modified = true;

        _GUIElement.Invalidate();
      }
      else if ( context.Property.Name == "Dock" )
      {
        if ( newValue is string )
        {
          if ( Enum.TryParse( (string)newValue, out DecentForms.DockStyle dockStyle ) )
          {
            Component.Dock = dockStyle;
            m_Project.Modified = true;
          }
        }
      }
      else if ( context.Property.Name == "ID" )
      {
        if ( newValue == null )
        {
        }
        else
        {
          if ( newValue is string )
          {
            string IDValue = (string)newValue;
            int separatorPos = IDValue.IndexOf( ':' );
            if ( separatorPos != -1 )
            {
              if ( uint.TryParse( IDValue.Substring( 0, separatorPos ).Trim(), out uint newID ) )
              {
                Component.ID = newID;
              }
            }
            else
            {
              if ( uint.TryParse( (string)newValue, out uint newID ) )
              {
                Component.ID = newID;
              }
            }
            string captionFromDB = Component.ID.ToString();
            if ( ( Component.Flags & DecentForms.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 )
            {
              Assets.AssetTextbase textAsset = (Assets.AssetTextbase)_GUIElement.Project.FindAsset( AssetType.TEXT_BASE, _GUIElement.Project.GUIManager.DatabaseAsset );
              if ( textAsset != null )
              {
                GR.Text.Textbase.Table table = textAsset.m_Textbase.FindTable( _GUIElement.Project.GUIManager.DatabaseTable );
                if ( table != null )
                {
                  captionFromDB = table.Entry( (int)Component.ID );
                  Component.Text = captionFromDB;
                }
              }
            }
            _GUIElement.m_Node.Text = _GUIElement.DetermineDisplayStringForID();
            _GUIElement.Name = captionFromDB;
          }
          else
          {
            uint IDValue = (uint)newValue;
            Component.ID = IDValue;

            string captionFromDB = Component.ID.ToString();
            Assets.AssetTextbase textAsset = (Assets.AssetTextbase)_GUIElement.Project.FindAsset( AssetType.TEXT_BASE, _GUIElement.Project.GUIManager.DatabaseAsset );
            if ( textAsset != null )
            {
              GR.Text.Textbase.Table table = textAsset.m_Textbase.FindTable( _GUIElement.Project.GUIManager.DatabaseTable );
              if ( table != null )
              {
                captionFromDB = table.Entry( (int)Component.ID );
              }
            }
            _GUIElement.m_Node.Text = _GUIElement.DetermineDisplayStringForID();
            _GUIElement.Name = "";
          }
          m_Project.Modified = true;
        }
      }
      else if ( context.Property.Name == "Alignment" )
      {
        string    value = (string)newValue;

        Component.Style &= ~DecentForms.ComponentStyle.SCROLLBAR_HORIZONTAL;
        if ( value == "Horizontal" )
        {
          Component.Style |= DecentForms.ComponentStyle.SCROLLBAR_HORIZONTAL;
        }
      }
      else if ( context.Property.Name == "Caption" )
      {
        Component.Text = (string)newValue;

        if ( ( Component.Flags & DecentForms.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 )
        {
          _GUIElement.m_Node.Text = Component.Text;
          _GUIElement.Name = Component.Text;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Name" )
      {
        Component.Name = (string)newValue;
        _GUIElement.m_Node.Text = _GUIElement.DetermineDisplayStringForID();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "UserText" )
      {
        Component.UserText = (string)newValue;
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "UserData" )
      {
        Component.UserData = (long)GR.Convert.ToI64( (string)newValue );
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "CustomClass" )
      {
        Component.CustomClass = (string)newValue;
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "DefaultEventScript" )
      {
        Component.DefaultEventScript = (string)newValue;
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "HotTip ID" )
      {
        if ( newValue is string )
        {
          string IDValue = (string)newValue;
          int separatorPos = IDValue.IndexOf( ':' );
          if ( separatorPos != -1 )
          {
            if ( int.TryParse( IDValue.Substring( 0, separatorPos ).Trim(), out int ID ) )
            {
              Component.HotTipID = ID;
            }
          }
          else
          {
            if ( int.TryParse( (string)newValue, out int ID ) )
            {
              Component.HotTipID = ID;
            }
          }
          m_Project.Modified = true;
        }
      }
      else if ( context.Property.Name == "HotTip Text" )
      {
        if ( newValue is string )
        {
          Component.HotTipText = newValue as string;
          m_Project.Modified = true;
        }
      }
      else if ( context.Property.Name == "Enabled" )
      {
        Component.Enabled = (bool)newValue;
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Visible" )
      {
        Component.Visible = (bool)newValue;
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Multiline" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.TextAlignment &= ~DecentForms.TextAlignment.MULTILINE;
        }
        else
        {
          Component.TextAlignment |= DecentForms.TextAlignment.MULTILINE;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Text Shadow" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.TextAlignment &= ~DecentForms.TextAlignment.SHADOW_OFFSET;
        }
        else
        {
          Component.TextAlignment |= DecentForms.TextAlignment.SHADOW_OFFSET;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Multi Columns" )
      {
        bool boolValue = (bool)newValue;
        if ( ( Component is DecentForms.ListBox )
        || ( Component is DecentForms.ImageListBox ) )
        {
          if ( !boolValue )
          {
            Component.Style &= ~DecentForms.ComponentStyle.LISTBOX_MULTI_COLUMN;
          }
          else
          {
            Component.Style |= DecentForms.ComponentStyle.LISTBOX_MULTI_COLUMN;
          }
          m_Project.Modified = true;
        }
      }
      else if ( context.Property.Name == "SingleSelect" )
      {
        bool boolValue = (bool)newValue;
        if ( ( Component is DecentForms.ListBox )
        || ( Component is DecentForms.ImageListBox ) )
        {
          if ( !boolValue )
          {
            Component.Style &= ~DecentForms.ComponentStyle.LISTBOX_SINGLE_SELECT;
          }
          else
          {
            Component.Style |= DecentForms.ComponentStyle.LISTBOX_SINGLE_SELECT;
          }
        }
        else if ( Component is DecentForms.ListControl )
        {
          if ( !boolValue )
          {
            Component.Style &= ~DecentForms.ComponentStyle.LISTCONTROL_SINGLE_SELECT;
          }
          else
          {
            Component.Style |= DecentForms.ComponentStyle.LISTCONTROL_SINGLE_SELECT;
          }
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Show Header" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.LISTCONTROL_SHOW_HEADER;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.LISTCONTROL_SHOW_HEADER;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Sort" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.LISTCONTROL_SORT;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.LISTCONTROL_SORT;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Header Sort" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.LISTCONTROL_HEADER_SORT;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.LISTCONTROL_HEADER_SORT;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Max Characters" )
      {
        ( (DecentForms.TextBox)Component ).MaxCharacters = (int)newValue;
      }
      else if ( context.Property.Name == "Allowed Characters" )
      {
        ( (DecentForms.TextBox)Component ).AllowedCharacters = (string)newValue;
      }
      else if ( context.Property.Name == "Want Return" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.EDIT_WANT_RETURN;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.EDIT_WANT_RETURN;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Multi Line" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.EDIT_MULTILINE;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.EDIT_MULTILINE;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Word Wrap" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.EDIT_WORDBREAK;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.EDIT_WORDBREAK;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Read Only" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.EDIT_READ_ONLY;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.EDIT_READ_ONLY;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Auto H Scroll" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.EDIT_AUTO_H_SCROLL;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.EDIT_AUTO_H_SCROLL;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Header Height" )
      {
        ( (DecentForms.ListControl)Component ).HeaderHeight = GR.Convert.ToI32( (string)newValue );
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Item Width" )
      {
        if ( Component is DecentForms.ListBox )
        {
          ( (DecentForms.ListBox)Component ).ItemWidth = GR.Convert.ToI32( (string)newValue );
        }
        /*
        else if ( Component is GUI.Components.GUIScrollableContainer )
        {
          ( (GUI.Components.GUIScrollableContainer)Component ).ItemWidth = (int)newValue;
        }*/
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Item Height" )
      {
        if ( Component is DecentForms.ListBox )
        {
          ( (DecentForms.ListBox)Component ).ItemHeight = GR.Convert.ToI32( (string)newValue );
        }
        else if ( Component is DecentForms.ListControl )
        {
          ( (DecentForms.ListControl)Component ).ItemHeight = GR.Convert.ToI32( (string)newValue );
        }
        /*
        else if ( Component is GUI.Components.GUIScrollableContainer )
        {
          ( (GUI.Components.GUIScrollableContainer)Component ).ItemHeight = (int)newValue;
        }*/
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "AutoWrap" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.TextAlignment &= ~DecentForms.TextAlignment.AUTOWRAP;
        }
        else
        {
          Component.TextAlignment |= DecentForms.TextAlignment.AUTOWRAP;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Single Select" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.TREE_SINGLE_SELECT;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.TREE_SINGLE_SELECT;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Caption Bar" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.DIALOG_SHOW_CAPTION;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.DIALOG_SHOW_CAPTION;
        }
        Component.RecalcClientRect();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Tile Background" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.VisualFlags &= ~DecentForms.VisualFlagType.REPEAT_BKGND;
        }
        else
        {
          Component.VisualFlags |= DecentForms.VisualFlagType.REPEAT_BKGND;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Clip Drag" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.DIALOG_CLIP_DRAG;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.DIALOG_CLIP_DRAG;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Full Clip Drag" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.DIALOG_CLIP_DRAG_FULL;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.DIALOG_CLIP_DRAG_FULL;
        }
        m_Project.Modified = true;
      }


      else if ( context.Property.Name == "Show Buttons" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.TREE_SHOW_BUTTONS;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.TREE_SHOW_BUTTONS;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Icons" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.TREE_HAS_ICONS;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.TREE_HAS_ICONS;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Autohide Scrollbar" )
      {
        bool boolValue = (bool)newValue;
        if ( !boolValue )
        {
          Component.Style &= ~DecentForms.ComponentStyle.TREE_AUTOHIDE_SCROLLBAR;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.TREE_AUTOHIDE_SCROLLBAR;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Checked" )
      {
        bool boolValue = (bool)newValue;
        DecentForms.ComponentStyle compFlag = DecentForms.ComponentStyle.CHECKBOX_CHECKED;
        if ( Component is DecentForms.RadioButton )
        {
          compFlag = DecentForms.ComponentStyle.RADIOBUTTON_CHECKED;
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
      else if ( context.Property.Name == "No Border" )
      {
        bool noBorder = (bool)newValue;
        if ( !noBorder )
        {
          Component.Style &= ~DecentForms.ComponentStyle.BUTTON_NO_BORDER;
        }
        else
        {
          Component.Style |= DecentForms.ComponentStyle.BUTTON_NO_BORDER;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Transparent Background" )
      {
        Component.VisualFlags &= ~DecentForms.VisualFlagType.TRANSPARENT_BKGND;
        if ( (bool)newValue )
        {
          Component.VisualFlags |= DecentForms.VisualFlagType.TRANSPARENT_BKGND;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Repeat Border" )
      {
        Component.VisualFlags &= ~DecentForms.VisualFlagType.REPEAT_BORDER;
        if ( (bool)newValue )
        {
          Component.VisualFlags |= DecentForms.VisualFlagType.REPEAT_BORDER;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "DB Text" )
      {
        Component.Flags &= ~DecentForms.ComponentFlagType.CAPTION_FROM_DBASE;
        if ( (bool)newValue )
        {
          Component.Flags |= DecentForms.ComponentFlagType.CAPTION_FROM_DBASE;
        }

        var propID = customPropertyGrid.GetProperty( "ID" );
        if ( propID != null )
        {
          propID.Value = _GUIElement.DetermineDisplayStringForID();
          if ( ( Component.Flags & DecentForms.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 )
          {
            propID.Description = "ID (from DB)";
            propID.Type = PropertyGrid.PropertyType.Custom;
            propID.Editor = new Editor.UIBrowseTextTableEntryEditor();

            Assets.AssetTextbase textAsset = (Assets.AssetTextbase)_GUIElement.Project.FindAsset( AssetType.TEXT_BASE, _GUIElement.Project.GUIManager.DatabaseAsset );
            if ( textAsset != null )
            {
              GR.Text.Textbase.Table table = textAsset.m_Textbase.FindTable( _GUIElement.Project.GUIManager.DatabaseTable );
              if ( table != null )
              {
                var captionFromDB = table.Entry( (int)Component.ID );
                _GUIElement.m_Node.Text = captionFromDB;
                _GUIElement.Name        = captionFromDB;
              }
            }

          }
          else
          {
            propID.Description = "ID";
            propID.Type = PropertyGrid.PropertyType.UnsignedInt;
            propID.Editor = null;
          }
        }


        
        //propID.Value = DetermineDisplayStringForID();
        //RefreshProperties( m_Project.m_CurrentItem );
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Owner Draw" )
      {
        Component.Flags &= ~DecentForms.ComponentFlagType.OWNER_DRAW;
        if ( (bool)newValue )
        {
          Component.Flags |= DecentForms.ComponentFlagType.OWNER_DRAW;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Tab Stop" )
      {
        Component.Flags &= ~DecentForms.ComponentFlagType.TAB_STOP;
        if ( (bool)newValue )
        {
          Component.Flags |= DecentForms.ComponentFlagType.TAB_STOP;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Owner Draw Item" )
      {
        Component.Flags &= ~DecentForms.ComponentFlagType.OWNER_DRAW_ITEM;
        if ( (bool)newValue )
        {
          Component.Flags |= DecentForms.ComponentFlagType.OWNER_DRAW_ITEM;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Hide Focus Rect" )
      {
        Component.VisualFlags &= ~DecentForms.VisualFlagType.HIDE_FOCUS_RECT;
        if ( (bool)newValue )
        {
          Component.VisualFlags |= DecentForms.VisualFlagType.HIDE_FOCUS_RECT;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Has Drag Content" )
      {
        Component.Flags &= ~DecentForms.ComponentFlagType.DRAG_CONTENT;
        if ( (bool)newValue )
        {
          Component.Flags |= DecentForms.ComponentFlagType.DRAG_CONTENT;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Drag Content Target" )
      {
        Component.Flags &= ~DecentForms.ComponentFlagType.DRAG_CONTENT_TARGET;
        if ( (bool)newValue )
        {
          Component.Flags |= DecentForms.ComponentFlagType.DRAG_CONTENT_TARGET;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Root Window" )
      {
        Component.Flags &= ~DecentForms.ComponentFlagType.ROOT_WINDOW;
        if ( (bool)newValue )
        {
          Component.Flags |= DecentForms.ComponentFlagType.ROOT_WINDOW;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Native Caption" )
      {
        Component.Flags &= ~DecentForms.ComponentFlagType.NATIVE_CAPTION;
        if ( (bool)newValue )
        {
          Component.Flags |= DecentForms.ComponentFlagType.NATIVE_CAPTION;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Native Resizable" )
      {
        Component.Flags &= ~DecentForms.ComponentFlagType.NATIVE_RESIZABLE;
        if ( (bool)newValue )
        {
          Component.Flags |= DecentForms.ComponentFlagType.NATIVE_RESIZABLE;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Native Minimizable" )
      {
        Component.Flags &= ~DecentForms.ComponentFlagType.NATIVE_MINIMIZABLE;
        if ( (bool)newValue )
        {
          Component.Flags |= DecentForms.ComponentFlagType.NATIVE_MINIMIZABLE;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Native Maximizable" )
      {
        Component.Flags &= ~DecentForms.ComponentFlagType.NATIVE_MAXIMIZABLE;
        if ( (bool)newValue )
        {
          Component.Flags |= DecentForms.ComponentFlagType.NATIVE_MAXIMIZABLE;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Native Closeable" )
      {
        Component.Flags &= ~DecentForms.ComponentFlagType.NATIVE_CLOSEABLE;
        if ( (bool)newValue )
        {
          Component.Flags |= DecentForms.ComponentFlagType.NATIVE_CLOSEABLE;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Native Taskable" )
      {
        Component.Flags &= ~DecentForms.ComponentFlagType.NATIVE_TASKABLE;
        if ( (bool)newValue )
        {
          Component.Flags |= DecentForms.ComponentFlagType.NATIVE_TASKABLE;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Edge" )
      {
        Component.VisualFlags &= ~( DecentForms.VisualFlagType.FLAT_BORDER | DecentForms.VisualFlagType.SUNKEN_BORDER | DecentForms.VisualFlagType.RAISED_BORDER );
        if ( (string)newValue == "Flat" )
        {
          Component.VisualFlags |= DecentForms.VisualFlagType.FLAT_BORDER;
        }
        else if ( (string)newValue == "Sunken" )
        {
          Component.VisualFlags |= DecentForms.VisualFlagType.SUNKEN_BORDER;
        }
        else if ( (string)newValue == "Raised" )
        {
          Component.VisualFlags |= DecentForms.VisualFlagType.RAISED_BORDER;
        }
        Component.RecalcClientRect();
        m_Project.Modified = true;
      }
      /*
      else if ( context.Property.Name == "Class" )
      {
        DecentForms.Control oldParent = null;
        var oldChilds = new List<DecentForms.Control>();
        if ( _GUIElement.Component != null )
        {
          oldParent = _GUIElement.Component.Parent;
          _GUIElement.Component.Parent = null;

          oldChilds = new List<DecentForms.Control>( _GUIElement.Component.Controls );
          _GUIElement.Component.Controls.Clear();
        }
        AssetStudio.Assets.GUIElement   guiParent = _GUIElement.Parent;
        _GUIElement.Parent = null;

        _GUIElement.ComponentClass = (string)newValue;
        Component = m_Project.GUIManager.CreateComponent( _GUIElement.ComponentClass );
        if ( Component != null )
        {
          Component.Width = 100;
          Component.Height = 30;
          Component.Text = "New Component";
          _GUIElement.Component = Component;
          _GUIElement.Parent = guiParent;
          Component.Parent = oldParent;
          RefreshProperties( _GUIElement );

          foreach ( var child in oldChilds )
          {
            child.Parent = Component;

            Component.Controls.Add( child );
          }
        }
        else
        {
          // have to delete old childs!
          foreach ( TreeNode node in _GUIElement.m_Node.Nodes )
          {
            m_Project.ProjectForm.DeleteItemFromNode( node );
          }
        }
        m_Project.Modified = true;
      }
      */
      else if ( context.Property.Name == "Font" )
      {
        Component.FontName = (string)newValue;
        if ( ( Component.FontName == null )
        ||   ( Component.FontName == Constants.ASSET_DEFAULT ) )
        {
          // TODO - default ist so nicht richtig!
          Component.Font = null;
        }
        else
        {
          Component.Font = new DecentForms.FontX( ( (Assets.Font)m_Project.FindAsset( AssetType.FONT, Component.FontName ) ).XFont );
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Tag is DecentForms.SectionType )
      {
        AssignSection( (DecentForms.SectionType)context.Property.Tag, (string)newValue );
      }
      else if ( context.Property.Name == "PullIn Alignment" )
      {
        Component.Style &= ~DecentForms.ComponentStyle.PULLIN_SIDE_MASK;

        string    mask = (string)newValue;

        if ( mask == "Left" )
        {
          Component.Style |= DecentForms.ComponentStyle.PULLIN_LEFT;
        }
        else if ( mask == "Right" )
        {
          Component.Style |= DecentForms.ComponentStyle.PULLIN_RIGHT;
        }
        else if ( mask == "Top" )
        {
          Component.Style |= DecentForms.ComponentStyle.PULLIN_TOP;
        }
        else if ( mask == "Bottom" )
        {
          Component.Style |= DecentForms.ComponentStyle.PULLIN_BOTTOM;
        }
        Component.RecalcClientRect();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Always Out" )
      {
        if ( (bool)newValue )
        {
          Component.Style |= DecentForms.ComponentStyle.PULLIN_ALWAYS_OUT;
        }
        else
        {
          Component.Style &= ~DecentForms.ComponentStyle.PULLIN_ALWAYS_OUT;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "CaptionSize" )
      {
        ( (DecentForms.PullIn)Component ).CaptionSize = (int)newValue;
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Horz Alignment" )
      {
        Component.TextAlignment &= ~DecentForms.TextAlignment.CENTERED_H;
        if ( (string)newValue == "Left" )
        {
          Component.TextAlignment |= DecentForms.TextAlignment.LEFT;
        }
        else if ( (string)newValue == "Right" )
        {
          Component.TextAlignment |= DecentForms.TextAlignment.RIGHT;
        }
        else if ( (string)newValue == "Center" )
        {
          Component.TextAlignment |= DecentForms.TextAlignment.CENTERED_H;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Vert Alignment" )
      {
        Component.TextAlignment &= ~DecentForms.TextAlignment.CENTERED_V;
        if ( (string)newValue == "Top" )
        {
          Component.TextAlignment |= DecentForms.TextAlignment.TOP;
        }
        else if ( (string)newValue == "Bottom" )
        {
          Component.TextAlignment |= DecentForms.TextAlignment.BOTTOM;
        }
        else if ( (string)newValue == "Center" )
        {
          Component.TextAlignment |= DecentForms.TextAlignment.CENTERED_V;
        }
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Min" )
      {
        if ( Component is DecentForms.ScrollBarBase )
        {
          var scrollbar = (DecentForms.ScrollBarBase)Component;
          scrollbar.Minimum = (int)GR.Convert.ToI32( (string)newValue );
        }
      }
      else if ( context.Property.Name == "Max" )
      {
        if ( Component is DecentForms.ScrollBarBase )
        {
          var scrollbar = (DecentForms.ScrollBarBase)Component;
          scrollbar.Maximum = (int)GR.Convert.ToI32( (string)newValue );
        }
      }
      else if ( context.Property.Name == "Slider Size" )
      {
        if ( Component is DecentForms.Slider )
        {
          var slider = (DecentForms.Slider)Component;
          slider.SliderSize = (int)GR.Convert.ToI32( (string)newValue );
        }
      }
      else if ( context.Property.Name == "Range" )
      {
        if ( Component is DecentForms.Slider )
        {
          var slider = (DecentForms.Slider)Component;
          slider.Range = (int)GR.Convert.ToI32( (string)newValue );
        }
      }
      else if ( context.Property.Name == "Image" )
      {
        if ( Component is DecentForms.ImagePanel )
        {
          var image = (DecentForms.ImagePanel)Component;
          image.ImageName = (string)newValue;
          image.Image = FindSection( image.ImageName );
          if ( image.Image != null )
          {
            Assets.Item   sectionItem = m_Project.FindAsset( AssetType.IMAGE_SECTION, image.ImageName );
            if ( sectionItem != null )
            {
              var section = (Assets.ImageSection)sectionItem;
              if ( ( (uint)( section.Section.m_Flags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) != 0 )
              &&   ( (uint)( section.Section.m_Flags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) != (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_180 ) )
              {
                image.Height = section.Section.m_Width;
                image.Width = section.Section.m_Height;
              }
              else
              {
                image.Width = section.Section.m_Width;
                image.Height = section.Section.m_Height;
              }
            }
            else
            {
              image.Width = image.Image.Width;
              image.Height = image.Image.Height;
            }
            m_Project.Modified = true;
          }
        }
        else if ( Component is DecentForms.Screen )
        {
          var screen = (DecentForms.Screen)Component;
          if ( (string)newValue == Constants.ASSET_NONE )
          {
            screen.ImageName = "";
            screen.Image = null;
          }
          else
          {
            screen.ImageName = (string)newValue;

            var texture = FindTexture( screen.ImageName );
            if ( texture != null )
            {
              screen.Image = new ImageX( new Xtreme.XMTextureSection( texture, 0, 0, texture.ImageSourceWidth, texture.ImageSourceHeight, 0 ) );
            }
          }
          m_Project.Modified = true;
        }
      }
      else if ( context.Property.Tag is DecentForms.CustomTextureSections )
      {
        DecentForms.CustomTextureSections    customSection = (DecentForms.CustomTextureSections)context.Property.Tag;

        if ( newValue == null )
        {
          Component.RemoveCustomTextureSectionName( customSection );
          Component.RemoveCustomTextureSection( customSection );
        }
        else
        {
          var section = FindSection( (string)newValue );
          if ( section != null )
          {
            Component.SetCustomTextureSectionName( customSection, (string)newValue );
            Component.SetCustomTextureSection( customSection, section );
          }
          else
          {
            Component.RemoveCustomTextureSectionName( customSection );
            Component.RemoveCustomTextureSection( customSection );
          }
        }
        m_Project.Modified = true;
      }

      _GUIElement.Invalidate();
    }



    protected override void OnCategoryToggled( CustomPropertyGrid.CategoryToggledEventArgs e )
    {
      if ( _UserCollapsedCategories.ContainsKey( e.Category ) )
      {
        _UserCollapsedCategories[e.Category] = e.Collapsed;
      }
      else
      {
        _UserCollapsedCategories.Add( e.Category, e.Collapsed );
      }
    }



  }
}
