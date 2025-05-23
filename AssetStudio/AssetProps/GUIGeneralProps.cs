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
    public partial class GUIGeneralProps : AssetPropsGrid
    {
      public GUIGeneralProps( AssetProject project )
      {
        m_Bag.UserData  = project;
        m_Project       = project;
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



      void AssignSection( GUI.GUIConstants.SectionType edge, string texSec )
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

          m_Project.GUIManager.TextureSection[(int)edge] = section.Section;
        }
        else
        {
          m_Project.GUIManager.TextureSection[(int)edge] = null;
        }
      }



      void AssignCustomSection( GUI.GUIConstants.CustomTextureSections CustomSection, string texSec )
      {
        if ( texSec == null )
        {
          texSec = "";
        }
        else if ( texSec == Constants.ASSET_NONE )
        {
          texSec = "";
        }
        m_Project.GUIManager.CustomTextureSectionNames[CustomSection] = texSec;
        Assets.Item   sectionItem = m_Project.FindAsset( AssetType.IMAGE_SECTION, texSec );
        if ( sectionItem != null )
        {
          Assets.ImageSection  section = (Assets.ImageSection)sectionItem;

          m_Project.GUIManager.CustomTextureSections[CustomSection] = section.Section;
        }
        else
        {
          m_Project.GUIManager.CustomTextureSections[CustomSection] = null;
        }
      }



      void AddColor( string ColorName, GUI.GUIConstants.ColorIndex ColorIndex )
      {
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( ColorName,
                                                                      typeof( Editor.UIColorEditor ),
                                                                      "Colors",
                                                                      "Color of " + ColorName,
                                                                      System.Drawing.Color.FromArgb( (int)m_Project.GUIManager.Color[(int)ColorIndex] ),
                                                                      typeof( Editor.UIColorEditor ),
                                                                      typeof( Editor.UIColorEditor ),
                                                                      ColorIndex ) );
        m_Bag[ColorName] = System.Drawing.Color.FromArgb( (int)m_Project.GUIManager.Color[(int)ColorIndex] );
      }



      private void AddCustomSection( string Desc, GUI.GUIConstants.CustomTextureSections CustomSection )
      {
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( Desc,
                                                              typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                              "Custom Sections",
                                                              "Section for " + Desc,
                                                              SectionName( m_Project.GUIManager.CustomTextureSectionNames[CustomSection] ),
                                                              typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                              typeof( System.Drawing.Design.UITypeEditor ),
                                                              CustomSection ) );
        m_Bag[Desc] = SectionName( m_Project.GUIManager.CustomTextureSectionNames[CustomSection] );
      }



      protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
      {
        Assets.GUIElement    Screen = (Assets.GUIElement)Asset;

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Font",
                                                                      typeof( Editor.UIBrowseFontEditor ),
                                                                      "General",
                                                                      "Default Font",
                                                                      m_Project.GUIManager.DefaultFontName,
                                                                      typeof( Editor.UIBrowseFontEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      Font ) );

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Top Left Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ), 
                                                                      "Sections", 
                                                                      "Section for top left edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_LEFT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ), 
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_TOP_LEFT  ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Top Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Section for top edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_TOP ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Top Right Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Section for top right edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_RIGHT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_TOP_RIGHT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Left Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Section for left edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_LEFT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_LEFT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Right Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Section for right edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_RIGHT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_RIGHT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Bottom Left Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Section for bottom left edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_LEFT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_BOTTOM_LEFT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Bottom Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Section for bottom edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_BOTTOM ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Bottom Right Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Section for bottom right edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_RIGHT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.EDGE_BOTTOM_RIGHT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Text Database",
                                                                      typeof( Editor.UIBrowseAssetTextbaseEditor ),
                                                                      "General",
                                                                      "GUI Elements text database",
                                                                      m_Project.GUIManager.DatabaseAsset,
                                                                      typeof( Editor.UIBrowseAssetTextbaseEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      m_Project.GUIManager ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Text Table",
                                                                      typeof( Editor.UIBrowseAssetTextbaseTableEditor ),
                                                                      "General",
                                                                      "GUI Elements text table",
                                                                      m_Project.GUIManager.DatabaseTable,
                                                                      typeof( Editor.UIBrowseAssetTextbaseTableEditor ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      m_Project.GUIManager ) );
        // -------------------- Sunken Edges ----------------------------
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Top Left Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Sunken Section for top left edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Top Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Sunken Section for top edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Top Right Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Sunken Section for top right edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Left Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Sunken Section for left edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_LEFT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_LEFT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Right Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Sunken Section for right edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_RIGHT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_RIGHT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Bottom Left Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Sunken Section for bottom left edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Bottom Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Sunken Section for bottom edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Sunken Bottom Right Edge",
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      "Sections",
                                                                      "Sunken Section for bottom right edge",
                                                                      SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] ),
                                                                      typeof( Editor.UIBrowseImageSectionEditorWithoutDefault ),
                                                                      typeof( System.Drawing.Design.UITypeEditor ),
                                                                      GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ) );

        // ------------- custom texture sections -------------------------------------------------------------------------
        AddCustomSection( "Button", GUI.GUIConstants.CustomTextureSections.BUTTON );
        AddCustomSection( "Button Mouseover", GUI.GUIConstants.CustomTextureSections.BUTTON_MOUSEOVER );
        AddCustomSection( "Button pushed", GUI.GUIConstants.CustomTextureSections.BUTTON_PUSHED );
        AddCustomSection( "Button disabled", GUI.GUIConstants.CustomTextureSections.BUTTON_DISABLED );

        AddCustomSection( "Arrow up", GUI.GUIConstants.CustomTextureSections.ARROW_UP );
        AddCustomSection( "Arrow up Mouseover", GUI.GUIConstants.CustomTextureSections.ARROW_UP_MOUSEOVER );
        AddCustomSection( "Arrow up pushed", GUI.GUIConstants.CustomTextureSections.ARROW_UP_PUSHED );
        AddCustomSection( "Arrow up disabled", GUI.GUIConstants.CustomTextureSections.ARROW_UP_DISABLED );

        AddCustomSection( "Arrow down", GUI.GUIConstants.CustomTextureSections.ARROW_DOWN );
        AddCustomSection( "Arrow down Mouseover", GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_MOUSEOVER );
        AddCustomSection( "Arrow down pushed", GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_PUSHED );
        AddCustomSection( "Arrow down disabled", GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_DISABLED );

        AddCustomSection( "Arrow left", GUI.GUIConstants.CustomTextureSections.ARROW_LEFT );
        AddCustomSection( "Arrow left Mouseover", GUI.GUIConstants.CustomTextureSections.ARROW_LEFT_MOUSEOVER );
        AddCustomSection( "Arrow left pushed", GUI.GUIConstants.CustomTextureSections.ARROW_LEFT_PUSHED );
        AddCustomSection( "Arrow left disabled", GUI.GUIConstants.CustomTextureSections.ARROW_LEFT_DISABLED );

        AddCustomSection( "Arrow right", GUI.GUIConstants.CustomTextureSections.ARROW_RIGHT );
        AddCustomSection( "Arrow right Mouseover", GUI.GUIConstants.CustomTextureSections.ARROW_RIGHT_MOUSEOVER );
        AddCustomSection( "Arrow right pushed", GUI.GUIConstants.CustomTextureSections.ARROW_RIGHT_PUSHED );
        AddCustomSection( "Arrow right disabled", GUI.GUIConstants.CustomTextureSections.ARROW_RIGHT_DISABLED );

        AddCustomSection( "Toggle minus", GUI.GUIConstants.CustomTextureSections.TOGGLE_MINUS );
        AddCustomSection( "Toggle plus", GUI.GUIConstants.CustomTextureSections.TOGGLE_PLUS );

        AddCustomSection( "Checkbox unchecked", GUI.GUIConstants.CustomTextureSections.CHECKBOX_UNCHECKED );
        AddCustomSection( "Checkbox checked", GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECKED );
        AddCustomSection( "Checkbox check", GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECK );

        AddCustomSection( "Slider", GUI.GUIConstants.CustomTextureSections.SLIDER );
        AddCustomSection( "Slider Top", GUI.GUIConstants.CustomTextureSections.SLIDER_TOP );
        AddCustomSection( "Slider VCenter", GUI.GUIConstants.CustomTextureSections.SLIDER_VCENTER );
        AddCustomSection( "Slider Bottom", GUI.GUIConstants.CustomTextureSections.SLIDER_BOTTOM );
        AddCustomSection( "Slider Left", GUI.GUIConstants.CustomTextureSections.SLIDER_LEFT );
        AddCustomSection( "Slider HCenter", GUI.GUIConstants.CustomTextureSections.SLIDER_HCENTER );
        AddCustomSection( "Slider Right", GUI.GUIConstants.CustomTextureSections.SLIDER_RIGHT );
        AddCustomSection( "Combo Button", GUI.GUIConstants.CustomTextureSections.COMBO_BUTTON );
        AddCustomSection( "Radio button checked", GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_CHECKED );
        AddCustomSection( "Radio button unchecked", GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_UNCHECKED );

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
        AddColor( "Hottip Background", GUI.GUIConstants.ColorIndex.HOTTIP_BACKGROUND );
        AddColor( "Hottip Text", GUI.GUIConstants.ColorIndex.HOTTIP_TEXT );

        // custom GUI classes
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Custom GUI classes",
                                                                      typeof( String ),
                                                                      "Custom GUI classes",
                                                                      "List of custom GUI class inheritance",
                                                                      m_Project.GUIManager.CustomClassesToString() ) );


        m_Bag["Font"]           = m_Project.GUIManager.DefaultFontName;
        m_Bag["Text Database"]  = m_Project.GUIManager.DatabaseAsset;
        m_Bag["Text Table"]     = m_Project.GUIManager.DatabaseTable;
        

        m_Bag["Top Left Edge"]      = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_LEFT] );
        m_Bag["Top Edge"]           = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP] );
        m_Bag["Top Right Edge"]     = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_RIGHT] );
        m_Bag["Left Edge"]          = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_LEFT] );
        m_Bag["Right Edge"]         = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_RIGHT] );
        m_Bag["Bottom Left Edge"]   = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_LEFT] );
        m_Bag["Bottom Edge"]        = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM] );
        m_Bag["Bottom Right Edge"]  = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_RIGHT] );

        m_Bag["Sunken Top Left Edge"]     = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT] );
        m_Bag["Sunken Top Edge"]          = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP] );
        m_Bag["Sunken Top Right Edge"]    = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT] );
        m_Bag["Sunken Left Edge"]         = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_LEFT] );
        m_Bag["Sunken Right Edge"]        = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_RIGHT] );
        m_Bag["Sunken Bottom Left Edge"]  = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] );
        m_Bag["Sunken Bottom Edge"]       = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM] );
        m_Bag["Sunken Bottom Right Edge"] = SectionName( m_Project.GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] );

        m_Bag["Custom GUI classes"] = m_Project.GUIManager.CustomClassesToString();
      }



      protected override void OnSetValue( object sender, Flobbster.Windows.Forms.PropertySpecEventArgs e )
      {
        if ( e.Property.Category == "Colors" )
        {
          GUI.GUIConstants.ColorIndex colorIndex = (AssetStudio.GUI.GUIConstants.ColorIndex)e.Property.Tag;
          System.Drawing.Color color = (System.Drawing.Color)e.Value;

          m_Project.GUIManager.Color[(int)colorIndex] = (uint)color.ToArgb();
        }
        else if ( e.Property.Tag is GUI.GUIConstants.SectionType )
        {
          AssignSection( (GUI.GUIConstants.SectionType)e.Property.Tag, (string)e.Value );
        }
        else if ( e.Property.Tag is GUI.GUIConstants.CustomTextureSections )
        {
          AssignCustomSection( (GUI.GUIConstants.CustomTextureSections)e.Property.Tag, (string)e.Value );
        }
        else if ( e.Property.Name == "Font" )
        {
          m_Project.GUIManager.DefaultFontName = (string)e.Value;
          if ( ( m_Project.GUIManager.DefaultFontName == null )
          ||   ( m_Project.GUIManager.DefaultFontName == Constants.ASSET_DEFAULT ) )
          {
            m_Project.GUIManager.DefaultFont = null;
          }
          else
          {
            m_Project.GUIManager.DefaultFont = ( (Assets.Font)m_Project.FindAsset( AssetType.FONT, m_Project.GUIManager.DefaultFontName ) ).XFont;
          }
        }
        else if ( e.Property.Name == "Text Database" )
        {
          m_Project.GUIManager.DatabaseAsset = (string)e.Value;
          if ( m_Project.GUIManager.DatabaseAsset == Constants.ASSET_NONE )
          {
            m_Project.GUIManager.DatabaseAsset = "";
          }
          AssetStudio.Assets.Textbase textBase = (AssetStudio.Assets.Textbase)m_Project.FindAsset( AssetType.TEXT_BASE, m_Project.GUIManager.DatabaseAsset );

          if ( ( textBase == null )
          || ( textBase.m_Textbase.FindTable( m_Project.GUIManager.DatabaseTable ) == null ) )
          {
            // table is not valid anymore
            m_Bag["Text Table"] = "";
            m_Project.GUIManager.DatabaseTable = "";
          }
        }
        else if ( e.Property.Name == "Custom GUI classes" )
        {
          m_Project.GUIManager.CustomClassesFromString( (string)e.Value );
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Text Table" )
        {
          m_Project.GUIManager.DatabaseTable = (string)e.Value;
          if ( m_Project.GUIManager.DatabaseTable == Constants.ASSET_NONE )
          {
            m_Project.GUIManager.DatabaseTable = "";
          }
          else
          {
            AssetStudio.Assets.Textbase textBase = (AssetStudio.Assets.Textbase)m_Project.FindAsset( AssetType.TEXT_BASE, m_Project.GUIManager.DatabaseAsset );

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
}
