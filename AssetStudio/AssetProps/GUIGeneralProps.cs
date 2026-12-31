using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Design;
using AssetStudio.Assets;

namespace AssetStudio.AssetProps
{
  public class GUIGeneralProps : AssetPropsGrid
  {
    public GUIGeneralProps( AssetProject project )
    {
      m_Project = project;
    }



    string SectionName( string SectionName )
    {
      if ( SectionName == null )
      {
        return Constants.ASSET_NONE;
      }
      else if ( SectionName == "" )
      {
        return Constants.ASSET_NONE;
      }
      return SectionName;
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
      m_Project.GUIManager.TextureSectionNames[(int)edge] = texSec;
      Assets.Item   sectionItem = m_Project.FindAsset( AssetType.IMAGE_SECTION, texSec );
      if ( sectionItem != null )
      {
        Assets.ImageSection  section = (Assets.ImageSection)sectionItem;

        m_Project.GUIManager.TextureSection[(int)edge] = new DecentForms.ImageX( section.Section );
      }
      else
      {
        m_Project.GUIManager.TextureSection[(int)edge] = null;
      }
    }



    void AssignCustomSection( DecentForms.CustomTextureSections CustomSection, string texSec )
    {
      if ( texSec == null )
      {
        texSec = "";
      }
      else if ( texSec == Constants.ASSET_NONE )
      {
        texSec = "";
      }
      m_Project.GUIManager.SetCustomTextureSectionName( CustomSection, texSec );
      Assets.Item   sectionItem = m_Project.FindAsset( AssetType.IMAGE_SECTION, texSec );
      if ( sectionItem != null )
      {
        Assets.ImageSection  section = (Assets.ImageSection)sectionItem;

        m_Project.GUIManager.SetCustomTextureSection( CustomSection, new DecentForms.ImageX( section.Section ) );
      }
      else
      {
        m_Project.GUIManager.SetCustomTextureSection( CustomSection, null );
      }
    }



    void AddColor( string ColorName, DecentForms.ColorIndex ColorIndex )
    {
      customPropertyGrid.AddProperty( ColorName,
                                      System.Drawing.Color.FromArgb( (int)m_Project.GUIManager.Color[(int)ColorIndex] ),
                                      "Colors",
                                      "Color of " + ColorName,
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIColorEditor(),
                                      ColorIndex );
    }



    private void AddCustomSection( string Desc, DecentForms.CustomTextureSections CustomSection )
    {
      customPropertyGrid.AddProperty( Desc,
                                      SectionName( m_Project.GUIManager.CustomTextureSectionName( CustomSection ) ),
                                      "Custom Sections",
                                      "Section for " + Desc,
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      CustomSection );
    }



    protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
    {
      var component = (Assets.GUIElement)Asset;

      customPropertyGrid.AddProperty( "Font", 
                                      string.IsNullOrEmpty( m_Project.GUIManager.DefaultFontName ) ? Constants.ASSET_NONE : m_Project.GUIManager.DefaultFontName,
                                      "General", 
                                      "Default Font to be used for the control", 
                                      PropertyGrid.PropertyType.Custom, new Editor.UIBrowseFontEditor() );

      customPropertyGrid.AddProperty( "Custom GUI classes",
                                      m_Project.GUIManager.CustomClassesToString(),
                                      "General",
                                      "List of custom GUI class inheritance",
                                      PropertyGrid.PropertyType.String );

      customPropertyGrid.AddProperty( "Top Left Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_LEFT] ),
                                      "Sections",
                                      "Section for top left edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.EDGE_TOP_LEFT );
      customPropertyGrid.AddProperty( "Top Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP] ),
                                      "Sections",
                                      "Section for top edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.EDGE_TOP );
      customPropertyGrid.AddProperty( "Top Right Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_RIGHT] ),
                                      "Sections",
                                      "Section for top right edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.EDGE_TOP_RIGHT );
      customPropertyGrid.AddProperty( "Left Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_LEFT] ),
                                      "Sections",
                                      "Section for left edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.EDGE_LEFT );
      customPropertyGrid.AddProperty( "Right Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_RIGHT] ),
                                      "Sections",
                                      "Section for right edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.EDGE_RIGHT );
      customPropertyGrid.AddProperty( "Bottom Left Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM_LEFT] ),
                                      "Sections",
                                      "Section for bottom left edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.EDGE_BOTTOM_LEFT );
      customPropertyGrid.AddProperty( "Bottom Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM] ),
                                      "Sections",
                                      "Section for bottom edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.EDGE_BOTTOM );
      customPropertyGrid.AddProperty( "Bottom Right Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM_RIGHT] ),
                                      "Sections",
                                      "Section for bottom right edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.EDGE_BOTTOM_RIGHT );

      customPropertyGrid.AddProperty( "Text Database",
                                      m_Project.GUIManager.DatabaseAsset,
                                      "General",
                                      "GUI Elements text database",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseAssetTextbaseEditor() );
      customPropertyGrid.AddProperty( "Text Table",
                                      m_Project.GUIManager.DatabaseTable,
                                      "General",
                                      "GUI Elements text table",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseAssetTextbaseTableEditor() );

      // -------------------- Sunken Edges ----------------------------
      customPropertyGrid.AddProperty( "Sunken Top Left Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT] ),
                                      "Sections",
                                      "Sunken Section for top left edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT );
      customPropertyGrid.AddProperty( "Sunken Top Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP] ),
                                      "Sections",
                                      "Sunken Section for top edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.SUNKEN_EDGE_TOP );
      customPropertyGrid.AddProperty( "Sunken Top Right Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT] ),
                                      "Sections",
                                      "Sunken Section for top right edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT );
      customPropertyGrid.AddProperty( "Sunken Left Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_LEFT] ),
                                      "Sections",
                                      "Sunken Section for left edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.SUNKEN_EDGE_LEFT );
      customPropertyGrid.AddProperty( "Sunken Right Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_RIGHT] ),
                                      "Sections",
                                      "Sunken Section for right edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.SUNKEN_EDGE_RIGHT );
      customPropertyGrid.AddProperty( "Sunken Bottom Left Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] ),
                                      "Sections",
                                      "Sunken Section for bottom left edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT );
      customPropertyGrid.AddProperty( "Sunken Bottom Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM] ),
                                      "Sections",
                                      "Sunken Section for bottom edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.SUNKEN_EDGE_BOTTOM );
      customPropertyGrid.AddProperty( "Sunken Bottom Right Edge",
                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] ),
                                      "Sections",
                                      "Sunken Section for bottom right edge",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionEditorWithoutDefault(),
                                      DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT );


      // ------------- custom texture sections -------------------------------------------------------------------------
      AddCustomSection( "Button", DecentForms.CustomTextureSections.BUTTON );
      AddCustomSection( "Button Mouseover", DecentForms.CustomTextureSections.BUTTON_MOUSEOVER );
      AddCustomSection( "Button pushed", DecentForms.CustomTextureSections.BUTTON_PUSHED );
      AddCustomSection( "Button disabled", DecentForms.CustomTextureSections.BUTTON_DISABLED );

      AddCustomSection( "Arrow up", DecentForms.CustomTextureSections.ARROW_UP );
      AddCustomSection( "Arrow up Mouseover", DecentForms.CustomTextureSections.ARROW_UP_MOUSEOVER );
      AddCustomSection( "Arrow up pushed", DecentForms.CustomTextureSections.ARROW_UP_PUSHED );
      AddCustomSection( "Arrow up disabled", DecentForms.CustomTextureSections.ARROW_UP_DISABLED );

      AddCustomSection( "Arrow down", DecentForms.CustomTextureSections.ARROW_DOWN );
      AddCustomSection( "Arrow down Mouseover", DecentForms.CustomTextureSections.ARROW_DOWN_MOUSEOVER );
      AddCustomSection( "Arrow down pushed", DecentForms.CustomTextureSections.ARROW_DOWN_PUSHED );
      AddCustomSection( "Arrow down disabled", DecentForms.CustomTextureSections.ARROW_DOWN_DISABLED );

      AddCustomSection( "Arrow left", DecentForms.CustomTextureSections.ARROW_LEFT );
      AddCustomSection( "Arrow left Mouseover", DecentForms.CustomTextureSections.ARROW_LEFT_MOUSEOVER );
      AddCustomSection( "Arrow left pushed", DecentForms.CustomTextureSections.ARROW_LEFT_PUSHED );
      AddCustomSection( "Arrow left disabled", DecentForms.CustomTextureSections.ARROW_LEFT_DISABLED );

      AddCustomSection( "Arrow right", DecentForms.CustomTextureSections.ARROW_RIGHT );
      AddCustomSection( "Arrow right Mouseover", DecentForms.CustomTextureSections.ARROW_RIGHT_MOUSEOVER );
      AddCustomSection( "Arrow right pushed", DecentForms.CustomTextureSections.ARROW_RIGHT_PUSHED );
      AddCustomSection( "Arrow right disabled", DecentForms.CustomTextureSections.ARROW_RIGHT_DISABLED );

      AddCustomSection( "Toggle minus", DecentForms.CustomTextureSections.TOGGLE_MINUS );
      AddCustomSection( "Toggle plus", DecentForms.CustomTextureSections.TOGGLE_PLUS );

      AddCustomSection( "Checkbox unchecked", DecentForms.CustomTextureSections.CHECKBOX_UNCHECKED );
      AddCustomSection( "Checkbox checked", DecentForms.CustomTextureSections.CHECKBOX_CHECKED );
      AddCustomSection( "Checkbox check", DecentForms.CustomTextureSections.CHECKBOX_CHECK );

      AddCustomSection( "Slider", DecentForms.CustomTextureSections.SLIDER );
      AddCustomSection( "Slider Top", DecentForms.CustomTextureSections.SLIDER_TOP );
      AddCustomSection( "Slider VCenter", DecentForms.CustomTextureSections.SLIDER_VCENTER );
      AddCustomSection( "Slider Bottom", DecentForms.CustomTextureSections.SLIDER_BOTTOM );
      AddCustomSection( "Slider Left", DecentForms.CustomTextureSections.SLIDER_LEFT );
      AddCustomSection( "Slider HCenter", DecentForms.CustomTextureSections.SLIDER_HCENTER );
      AddCustomSection( "Slider Right", DecentForms.CustomTextureSections.SLIDER_RIGHT );
      AddCustomSection( "Combo Button", DecentForms.CustomTextureSections.COMBO_BUTTON );
      AddCustomSection( "Radio button checked", DecentForms.CustomTextureSections.RADIOBUTTON_CHECKED );
      AddCustomSection( "Radio button unchecked", DecentForms.CustomTextureSections.RADIOBUTTON_UNCHECKED );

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
      AddColor( "Hottip Background", DecentForms.ColorIndex.HOTTIP_BACKGROUND );
      AddColor( "Hottip Text", DecentForms.ColorIndex.HOTTIP_TEXT );

      customPropertyGrid.CollapseCategory( "Colors" );
      customPropertyGrid.CollapseCategory( "Sections" );
      customPropertyGrid.CollapseCategory( "Custom Sections" );
    }



    public override void OnChangeValue( AssetPropsContext context, object newValue )
    {
      //Debug.Log( $"Prop {context.Property.Name} set to {newValue ?? "".ToString()}" );
      if ( context.Property.Category == "Colors" )
      {
        DecentForms.ColorIndex colorIndex = (DecentForms.ColorIndex)context.Property.Tag;
        System.Drawing.Color color = (System.Drawing.Color)newValue;

        m_Project.GUIManager.Color[(int)colorIndex] = (uint)color.ToArgb();
      }
      else if ( context.Property.Tag is DecentForms.SectionType )
      {
        AssignSection( (DecentForms.SectionType)context.Property.Tag, (string)newValue );
      }
      else if ( context.Property.Tag is DecentForms.CustomTextureSections )
      {
        AssignCustomSection( (DecentForms.CustomTextureSections)context.Property.Tag, (string)newValue );
      }
      else if ( context.Property.Name == "Font" )
      {
        m_Project.GUIManager.DefaultFontName = (string)newValue;
        if ( ( m_Project.GUIManager.DefaultFontName == null )
        ||   ( m_Project.GUIManager.DefaultFontName == Constants.ASSET_NONE ) )
        {
          m_Project.GUIManager.DefaultFont = null;
        }
        else
        {
          m_Project.GUIManager.DefaultFont = new DecentForms.FontX( ( (Assets.Font)m_Project.FindAsset( AssetType.FONT, m_Project.GUIManager.DefaultFontName ) ).XFont );
        }
      }
      else if ( context.Property.Name == "Text Database" )
      {
        m_Project.GUIManager.DatabaseAsset = (string)newValue;
        if ( m_Project.GUIManager.DatabaseAsset == Constants.ASSET_NONE )
        {
          m_Project.GUIManager.DatabaseAsset = "";
        }
        AssetStudio.Assets.AssetTextbase textBase = (AssetStudio.Assets.AssetTextbase)m_Project.FindAsset( AssetType.TEXT_BASE, m_Project.GUIManager.DatabaseAsset );

        if ( ( textBase == null )
        ||   ( textBase.m_Textbase.FindTable( m_Project.GUIManager.DatabaseTable ) == null ) )
        {
          // table is not valid anymore
          m_Project.GUIManager.DatabaseTable = "";
        }
      }
      else if ( context.Property.Name == "Custom GUI classes" )
      {
        m_Project.GUIManager.CustomClassesFromString( (string)newValue );
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Text Table" )
      {
        m_Project.GUIManager.DatabaseTable = (string)newValue;
        if ( m_Project.GUIManager.DatabaseTable == Constants.ASSET_NONE )
        {
          m_Project.GUIManager.DatabaseTable = "";
        }
        else
        {
          AssetStudio.Assets.AssetTextbase textBase = (AssetStudio.Assets.AssetTextbase)m_Project.FindAsset( AssetType.TEXT_BASE, m_Project.GUIManager.DatabaseAsset );

          if ( ( textBase == null )
          || ( textBase.m_Textbase.FindTable( m_Project.GUIManager.DatabaseTable ) == null ) )
          {
          }
          else
          {
            GR.Text.Textbase.Table table = textBase.m_Textbase.FindTable( m_Project.GUIManager.DatabaseTable );
            if ( table.LangCount > 0 )
            {
              textBase.m_Textbase.LangID = table.Language( 0 );
            }
          }
        }
      }
    }



  }
}
