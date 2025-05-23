using System;
using System.Collections.Generic;
using System.Text;
using GR.Extensions;
using System.ComponentModel;
using AssetStudio.Editor;
using System.Windows.Forms;



namespace AssetStudio
{
  public class AssetProject
  {
    public class AssetGroup
    {
      public AssetType                        Type = AssetType.UNKNOWN;
      public System.Windows.Forms.TreeNode    Node = null;
      public GR.Collections.Map<string,Assets.Item>   Assets = new GR.Collections.Map<string,AssetStudio.Assets.Item>();



      public bool ContainsName( string Name )
      {
        if ( Name == null )
        {
          return false;
        }
        return Assets.ContainsKey( Name );
      }



      public string ProposeName( string ProposedName )
      {
        if ( !Assets.ContainsKey( ProposedName ) )
        {
          return ProposedName;
        }
        // check numbers
        long      CurrentNumber = 0;
        string    ProposePrefix = ProposedName;
        int   NotDigitPos = ProposedName.LastIndexNotOneOf( new char[]{ '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' } );
        if ( NotDigitPos != -1 )
        {
          ProposePrefix = ProposedName.Substring( 0, NotDigitPos + 1 );
          long.TryParse( ProposedName.Substring( NotDigitPos + 1 ), out CurrentNumber );
        }
        do
        {
          ++CurrentNumber;
          ProposedName = ProposePrefix + CurrentNumber;
          if ( !Assets.ContainsKey( ProposedName ) )
          {
            return ProposedName;
          }
        }
        while ( true );
      }
    };



    public static string ProposeClonedAssetName( string ProposedName )
    {
      if ( !System.IO.File.Exists( ProposedName ) )
      {
        return ProposedName;
      }

      string    origName = ProposedName;

      // check numbers
      long      CurrentNumber = 0;
      string    ProposePrefix = GR.Path.GetFilenameWithoutExtension( ProposedName );
      int   NotDigitPos = ProposePrefix.LastIndexNotOneOf( new char[]{ '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' } );
      if ( NotDigitPos != -1 )
      {
        long.TryParse( ProposePrefix.Substring( NotDigitPos + 1 ), out CurrentNumber );
        ProposePrefix = ProposePrefix.Substring( 0, NotDigitPos + 1 );
      }
      do
      {
        ++CurrentNumber;
        ProposedName = ProposePrefix + CurrentNumber;

        string  fullClonedFilename = GR.Path.RenameFilenameWithoutExtension( origName, ProposedName );
        if ( !System.IO.File.Exists( fullClonedFilename ) )
        {
          return fullClonedFilename;
        }
      }
      while ( true );
    }


    public Assets.Item                              m_CurrentItem = null;

    public AssetProps.AssetPropsBase                    m_CurrentProps = null;

    public long                                     m_ElapsedTime = 0;

    public AssetDisplayType                         m_CurrentDisplayType = AssetDisplayType.ACCELLERATED;

    public MultiSelectTreeview.MultiSelectTreeview  AssetTree = null;
    public Panel                                    AssetProperties = null;
    public FormProject                              ProjectForm = null;
    public TabPage                                  TabPage = null; 

    public TreeNode                                 m_ContextNode = null;

    public int                                      m_GlobalZoomBy1024 = 1024;


    public AssetStudio.FormAssetStudio              MainForm = null;
    public GUI.GUIManager                           GUIManager = new AssetStudio.GUI.GUIManager();

    public Dictionary<AssetType,AssetGroup>         Items = new Dictionary<AssetType,AssetGroup>();
    public string                                   Name = "New Project";
    public string                                   BasePath = "";
    public string                                   ProjectFile = null;
    private bool                                    m_Modified = false;



    public AssetProject( FormAssetStudio StudioMainForm )
    {
      MainForm        = StudioMainForm;
    }



    public static string EnumDesc( Enum value )
    {
      var fi = value.GetType().GetField( value.ToString() );
      if ( fi == null )
      {
        return "";
      }
      var attributes = (DescriptionAttribute[])fi.GetCustomAttributes( typeof( DescriptionAttribute ), false );
      if ( attributes.Length > 0 )
      {
        return attributes[0].Description;
      }
      return "";
    }



    public bool Modified
    {
      get
      {
        return m_Modified;
      }
      set
      {
        if ( m_Modified != value )
        {
          m_Modified = value;
          if ( m_Modified )
          {
            MainForm.Text += " *";
          }
          else if ( MainForm.Text.EndsWith( " *" ) )
          {
            MainForm.Text = MainForm.Text.Substring( 0, MainForm.Text.Length - 2 );
          }
        }
      }
    }



    public Assets.Item CreateAsset( AssetType Type, string ProposedName )
    {
      return CreateAsset( Type, ProposedName, false );
    }



    public Assets.Item CreateAsset( AssetType Type, string ProposedName, bool DoNoAddToMap )
    {
      Assets.Item    AItem = null;
      switch ( Type )
      {
        case AssetType.IMAGE:
          AItem = new AssetStudio.Assets.Image();
          break;
        case AssetType.IMAGE_SECTION:
          AItem = new AssetStudio.Assets.ImageSection();
          break;
        case AssetType.GUI_COMPONENT:
          AItem = new AssetStudio.Assets.GUIElement();
          break;
        case AssetType.TEXT_BASE:
          AItem = new AssetStudio.Assets.Textbase();
          break;
        case AssetType.SOUND:
          AItem = new AssetStudio.Assets.Sound();
          break;
        case AssetType.FONT:
          AItem = new AssetStudio.Assets.Font();
          break;
        case AssetType.MESH:
          AItem = new AssetStudio.Assets.Mesh();
          break;
        case AssetType.ANIMATION:
          AItem = new AssetStudio.Assets.Animation();
          break;
        case AssetType.TILESET:
          AItem = new AssetStudio.Assets.Tileset();
          break;
        case AssetType.LAYEREDTILEMAP:
          AItem = new AssetStudio.Assets.LayeredTileMap();
          break;
        case AssetType.PARAMETER_TABLE:
          AItem = new AssetStudio.Assets.ParameterTable();
          break;
        case AssetType.VALUE_TABLE:
          AItem = new AssetStudio.Assets.ValueTable();
          break;
        case AssetType.SCRIPT:
          AItem = new AssetStudio.Assets.Script();
          break;
        case AssetType.SPLINE:
          AItem = new AssetStudio.Assets.Spline();
          break;
        default:
          Debug.Log( "Unsupported asset type: " + Type.ToString() );
          break;
      }
      if ( AItem != null )
      {
        if ( !DoNoAddToMap )
        {
          if ( !Items.ContainsKey( Type ) )
          {
            AssetGroup Group = new AssetGroup();
            Group.Type = Type;
            Items.Add( Type, Group );
          }
          string TrueName = Items[Type].ProposeName( ProposedName );
          AItem.Name = TrueName;
          Items[Type].Assets.Add( TrueName, AItem );
        }
        else
        {
          AItem.Name = ProposedName;
        }

        AItem.Project = this;
        Modified = true;
      }
      return AItem;
    }



    public void DeleteAsset( Assets.Item Item )
    {
      if ( !Items.ContainsKey( Item.Type ) )
      {
        return;
      }
      if ( !Items[Item.Type].Assets.ContainsKey( Item.Name ) )
      {
        return;
      }

      Items[Item.Type].Assets.Remove( Item.Name );
      if ( Items[Item.Type].Assets.Count == 0 )
      {
        Items.Remove( Item.Type );
      }
      Modified = true;
    }



    public bool IsNameInUse( AssetType Type, string Name )
    {
      if ( !Items.ContainsKey( Type ) )
      {
        return false;
      }
      return Items[Type].ContainsName( Name );
    }



    public Assets.Item FindAsset( AssetType Type, string AssetName )
    {
      if ( !Items.ContainsKey( Type ) )
      {
        return null;
      }
      if ( !Items[Type].ContainsName( AssetName ) )
      {
        return null;
      }
      return Items[Type].Assets[AssetName];
    }



    public string FindNextAsset( AssetType Type, string AssetName )
    {
      if ( ( !Items.ContainsKey( Type ) )
      || ( Items[Type].Assets.Count == 0 ) )
      {
        return "";
      }
      if ( !Items[Type].ContainsName( AssetName ) )
      {
        foreach ( string key in Items[Type].Assets.Keys )
        {
          return key;
        }
      }
      bool    foundKey = false;
      foreach ( string key in Items[Type].Assets.Keys )
      {
        if ( foundKey )
        {
          return key;
        }
        if ( key == AssetName )
        {
          foundKey = true;
        }
      }
      foreach ( string key in Items[Type].Assets.Keys )
      {
        return key;
      }
      return "";
    }



    public string FindPreviousAsset( AssetType Type, string AssetName )
    {
      if ( ( !Items.ContainsKey( Type ) )
      || ( Items[Type].Assets.Count == 0 ) )
      {
        return "";
      }
      if ( !Items[Type].ContainsName( AssetName ) )
      {
        // find last item
        string    lastKey2 = "";
        foreach ( string key in Items[Type].Assets.Keys )
        {
          lastKey2 = key;
        }
        return lastKey2;
      }
      string  prevKey = "";

      foreach ( string key in Items[Type].Assets.Keys )
      {
        if ( key == AssetName )
        {
          return prevKey;
        }
        prevKey = key;
      }

      // find last item
      string    lastKey = "";
      foreach ( string key in Items[Type].Assets.Keys )
      {
        lastKey = key;
      }
      return lastKey;
    }



    public bool RenameAsset( Assets.Item AItem, string NewName )
    {
      if ( IsNameInUse( AItem.Type, NewName ) )
      {
        return false;
      }
      Items[AItem.Type].Assets.Remove( AItem.Name );
      Items[AItem.Type].Assets.Add( NewName, AItem );
      AItem.Name = NewName;
      if ( AItem is Assets.GUIElement )
      {
        if ( ( (Assets.GUIElement)AItem ).Component != null )
        {
          ( (Assets.GUIElement)AItem ).Component.Name = NewName;
        }
      }
      Modified = true;
      return true;
    }



    public void Clear()
    {
      foreach ( var group in Items.Values )
      {
        foreach ( var item in group.Assets.Values )
        {
          item.UnloadResource( MainForm.Renderer );
        }
      }
      Items.Clear();

      MainForm.PanelAssets.RemoveProject( this );
      ProjectForm.ReleasePreview();
      m_CurrentItem = null;
      Name        = "New Project";
      BasePath    = "";
      Modified    = false;
      ProjectFile = null;
    }



    private void SaveGroupSettings( AssetType AssetType, GR.Strings.XMLElement GroupElement )
    {
      if ( AssetType == AssetType.GUI_COMPONENT )
      {
        if ( ( GUIManager.DefaultFontName.Length != 0 )
        && ( GUIManager.DefaultFontName != Constants.ASSET_DEFAULT ) )
        {
          GroupElement.AddAttribute( "Font", GUIManager.DefaultFontName );
        }
        if ( GUIManager.DatabaseAsset.Length != 0 )
        {
          GroupElement.AddAttribute( "TextAsset", GUIManager.DatabaseAsset );
        }
        if ( GUIManager.DatabaseTable.Length != 0 )
        {
          GroupElement.AddAttribute( "TextTable", GUIManager.DatabaseTable );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_LEFT] ) )
        {
          GroupElement.AddAttribute( "EdgeTopLeft", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_LEFT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP] ) )
        {
          GroupElement.AddAttribute( "EdgeTop", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_RIGHT] ) )
        {
          GroupElement.AddAttribute( "EdgeTopRight", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_RIGHT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_LEFT] ) )
        {
          GroupElement.AddAttribute( "EdgeLeft", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_LEFT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_RIGHT] ) )
        {
          GroupElement.AddAttribute( "EdgeRight", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_RIGHT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_LEFT] ) )
        {
          GroupElement.AddAttribute( "EdgeBottomLeft", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_LEFT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM] ) )
        {
          GroupElement.AddAttribute( "EdgeBottom", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_RIGHT] ) )
        {
          GroupElement.AddAttribute( "EdgeBottomRight", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_RIGHT] );
        }

        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT] ) )
        {
          GroupElement.AddAttribute( "SunkenEdgeTopLeft", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP] ) )
        {
          GroupElement.AddAttribute( "SunkenEdgeTop", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT] ) )
        {
          GroupElement.AddAttribute( "SunkenEdgeTopRight", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_LEFT] ) )
        {
          GroupElement.AddAttribute( "SunkenEdgeLeft", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_LEFT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_RIGHT] ) )
        {
          GroupElement.AddAttribute( "SunkenEdgeRight", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_RIGHT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] ) )
        {
          GroupElement.AddAttribute( "SunkenEdgeBottomLeft", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM] ) )
        {
          GroupElement.AddAttribute( "SunkenEdgeBottom", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] ) )
        {
          GroupElement.AddAttribute( "SunkenEdgeBottomRight", GUIManager.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] );
        }

        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_UP] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowUp", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_UP] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_UP_MOUSEOVER] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowUpMouseOver", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_UP_MOUSEOVER] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_UP_PUSHED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowUpPushed", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_UP_PUSHED] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_UP_DISABLED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowUpDisabled", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_UP_DISABLED] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowDown", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_MOUSEOVER] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowDownMouseOver", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_MOUSEOVER] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_PUSHED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowDownPushed", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_PUSHED] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_DISABLED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowDownDisabled", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_DISABLED] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_LEFT] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowLeft", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_LEFT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_LEFT_MOUSEOVER] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowLeftMouseOver", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_LEFT_MOUSEOVER] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_LEFT_PUSHED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowLeftPushed", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_LEFT_PUSHED] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_LEFT_DISABLED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowLeftDisabled", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_LEFT_DISABLED] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_RIGHT] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowRight", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_RIGHT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_RIGHT_MOUSEOVER] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowRightMouseOver", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_RIGHT_MOUSEOVER] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_RIGHT_PUSHED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowRightPushed", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_RIGHT_PUSHED] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_RIGHT_DISABLED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ArrowRightDisabled", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.ARROW_RIGHT_DISABLED] );
        }

        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.BUTTON] ) )
        {
          GroupElement.AddAttribute( "CustomSection.Button", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.BUTTON] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.BUTTON_MOUSEOVER] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ButtonMouseOver", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.BUTTON_MOUSEOVER] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.BUTTON_PUSHED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ButtonPushed", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.BUTTON_PUSHED] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.BUTTON_DISABLED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ButtonDisabled", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.BUTTON_DISABLED] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECK] ) )
        {
          GroupElement.AddAttribute( "CustomSection.CheckboxCheck", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECK] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECKED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.CheckboxChecked", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECKED] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.CHECKBOX_UNCHECKED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.CheckboxUnchecked", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.CHECKBOX_UNCHECKED] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.COMBO_BUTTON] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ComboButton", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.COMBO_BUTTON] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_CHECKED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.RadioButtonChecked", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_CHECKED] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_UNCHECKED] ) )
        {
          GroupElement.AddAttribute( "CustomSection.RadioButtonUnchecked", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_UNCHECKED] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER] ) )
        {
          GroupElement.AddAttribute( "CustomSection.Slider", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER_TOP] ) )
        {
          GroupElement.AddAttribute( "CustomSection.Slider.Top", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER_TOP] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER_VCENTER] ) )
        {
          GroupElement.AddAttribute( "CustomSection.Slider.VCenter", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER_VCENTER] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER_BOTTOM] ) )
        {
          GroupElement.AddAttribute( "CustomSection.Slider.Bottom", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER_BOTTOM] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER_LEFT] ) )
        {
          GroupElement.AddAttribute( "CustomSection.Slider.Left", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER_LEFT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER_HCENTER] ) )
        {
          GroupElement.AddAttribute( "CustomSection.Slider.HCenter", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER_HCENTER] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER_RIGHT] ) )
        {
          GroupElement.AddAttribute( "CustomSection.Slider.Right", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.SLIDER_RIGHT] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.TOGGLE_MINUS] ) )
        {
          GroupElement.AddAttribute( "CustomSection.ToggleMinus", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.TOGGLE_MINUS] );
        }
        if ( !string.IsNullOrEmpty( GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.TOGGLE_PLUS] ) )
        {
          GroupElement.AddAttribute( "CustomSection.TogglePlus", GUIManager.CustomTextureSectionNames[GUI.GUIConstants.CustomTextureSections.TOGGLE_PLUS] );
        }

        for ( int i = 0; i < GUIManager.Color.Length; ++i )
        {
          if ( GUIManager.Color[i] != GUIManager.DefaultColor[i] )
          {
            GroupElement.AddAttribute( "Color." + ( (GUI.GUIConstants.ColorIndex)i ).ToString(), GUIManager.Color[i].ToString( "X8" ) );
          }
        }
        GroupElement.AddAttribute( "CustomClasses", GUIManager.CustomClassesToString() );
      }
    }



    public bool SaveXML()
    {
      GR.Strings.XMLParser      XMLTree = new GR.Strings.XMLParser();

      GR.Strings.XMLElement     xmlAssetProject = new GR.Strings.XMLElement( "AssetProject" );
      XMLTree.AddChild( xmlAssetProject );

      xmlAssetProject.AddAttribute( "BasePath", BasePath );
      xmlAssetProject.AddAttribute( "Name", Name );

      foreach ( KeyValuePair<AssetType, AssetGroup> pair in Items )
      {
        GR.Strings.XMLElement     xmlAssetGroup = new GR.Strings.XMLElement( "AssetGroup" );
        string Type = AssetProject.EnumDesc( pair.Key );
        xmlAssetGroup.AddAttribute( "Type", Type );

        SaveGroupSettings( pair.Key, xmlAssetGroup );

        foreach ( KeyValuePair<string, AssetStudio.Assets.Item> assetPair in pair.Value.Assets )
        {
          assetPair.Value.SaveToExternalFile();

          GR.Strings.XMLElement     xmlAsset = assetPair.Value.ToXML();

          xmlAssetGroup.AddChild( xmlAsset );
        }

        xmlAssetProject.AddChild( xmlAssetGroup );
      }

      System.IO.File.WriteAllText( ProjectFile, XMLTree.ToText() );
      return true;
    }



    public string Path( string Filename )
    {
      return System.IO.Path.Combine( BasePath, Filename );
    }



    public void RefreshAssets()
    {
      foreach ( KeyValuePair<AssetType, AssetGroup> pair in Items )
      {
        foreach ( KeyValuePair<string, Assets.Item> pairItem in pair.Value.Assets )
        {
          pairItem.Value.ReloadResource( MainForm.Renderer );
        }
      }
    }



    public Assets.GUIElement FindGUIElementByComponentRecursive( Assets.GUIElement Element, GUI.Component Component )
    {
      foreach ( Assets.GUIElement element in Element.Childs )
      {
        if ( element.Component == Component )
        {
          return element;
        }
        Assets.GUIElement childElement = FindGUIElementByComponentRecursive( element, Component );
        if ( childElement != null )
        {
          return childElement;
        }
      }
      return null;
    }



    public Assets.GUIElement FindGUIElementByComponent( GUI.Component Component )
    {
      if ( !Items.ContainsKey( AssetType.GUI_COMPONENT ) )
      {
        Debug.Log( "Component not found a" );
        return null;
      }
      foreach ( Assets.GUIElement element in Items[AssetType.GUI_COMPONENT].Assets.Values )
      {
        if ( element.Component == Component )
        {
          return element;
        }
        Assets.GUIElement childElement = FindGUIElementByComponentRecursive( element, Component );
        if ( childElement != null )
        {
          return childElement;
        }
      }
      // some controls (tab control) have indirect childs
      if ( Component.Parent != null )
      {
        return FindGUIElementByComponent( Component.Parent );
      }
      Debug.Log( "Component not found b" );
      return null;
    }



    public bool SaveProject()
    {
      if ( ProjectFile == null )
      {
        return SaveProjectAs();
      }
      if ( !SaveXML() )
      {
        return false;
      }
      Modified = false;
      return true;
    }



    public bool SaveProjectAs()
    {
      SaveFileDialog  saveDlg = new SaveFileDialog();

      saveDlg.Filter = "Asset Project Files|*.AssetProject|All Files|*.*";
      if ( saveDlg.ShowDialog() != DialogResult.OK )
      {
        return false;
      }
      ProjectFile = saveDlg.FileName;
      SaveXML();

      MainForm.UpdateCaption();
      MainForm.UpdateInMRU( ProjectFile );
      Modified = false;
      return true;
    }



    internal void AutoSectionsFromImage()
    {
      FormBrowseAsset formSelectImage = new FormBrowseAsset( AssetType.IMAGE, this );
      if ( ( formSelectImage.ShowDialog() != DialogResult.OK )
      ||   ( formSelectImage.m_Asset == null ) )
      {
        return;
      }
      FormAutoSection autoSection = new FormAutoSection( this, (Assets.Image)formSelectImage.m_Asset );
      if ( autoSection.ShowDialog() == DialogResult.OK )
      {
        int       curX = autoSection.OffsetX;
        int       curY = autoSection.OffsetY;
        string    curName = autoSection.AssetPrefix;

        while ( curY < autoSection.OffsetY + autoSection.SourceHeight )
        {
          curX = autoSection.OffsetX;

          while ( curX < autoSection.OffsetX + autoSection.SourceWidth )
          {
            Assets.ImageSection section = (Assets.ImageSection)CreateAsset( AssetType.IMAGE_SECTION, curName );
            section.AssetImage = (Assets.Image)formSelectImage.m_Asset;
            section.AssetImageName = section.AssetImage.Name;
            section.Section = new Xtreme.XMTextureSection( section.AssetImage.Texture, curX, curY, autoSection.SectionWidth, autoSection.SectionHeight, 0 );

            System.Windows.Forms.TreeNode GroupNode = null;
            if ( Items[AssetType.IMAGE_SECTION].Assets.Count == 1 )
            {
              // item group was created new
              GroupNode = AssetTree.Nodes[0].Nodes.Add( FormAssetStudio.GetEnumDescription( AssetType.IMAGE_SECTION ) );
              Items[AssetType.IMAGE_SECTION].Node = GroupNode;
              GroupNode.Tag = AssetType.IMAGE_SECTION;
              AssetTree.Nodes[0].Expand();
            }
            else
            {
              GroupNode = Items[AssetType.IMAGE_SECTION].Node;
            }
            section.m_Node = GroupNode.Nodes.Add( section.Name );
            section.m_Node.Tag = section;
            //GroupNode.Expand();
            AssetTree.SelectedNode = section.m_Node;

            curX += autoSection.SectionWidth;
          }
          curY += autoSection.SectionHeight;
        }
        Modified = true;
      }
    }



    public void Invalidate()
    {
      MainForm.PanelView.Invalidate();
    }





  }
}
