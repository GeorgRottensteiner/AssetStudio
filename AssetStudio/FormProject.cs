using AssetStudio.Assets;
using GR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI.Docking;
using Xtreme;



namespace AssetStudio
{
  public partial class FormProject : Form
  {
    AssetProject                          _Project = null;



    public AssetProject Project
    {
      get
      {
        return _Project;
      }
    }



    public FormProject( AssetProject Project )
    {
      _Project = Project;
      _Project.ProjectForm = this;
      InitializeComponent();

      _Project.AssetTree = treeAssets;
      _Project.AssetProperties = panelProps;

      treeAssets.KeyDown += new System.Windows.Forms.KeyEventHandler( Project.MainForm.panelView_KeyDown );
    }



    protected override bool ProcessCmdKey( ref Message msg, Keys keyData )
    {
      if ( _Project.m_CurrentItem != null )
      {
        if ( _Project.AssetTree.Focused )
        {
          if ( keyData == (Keys)( Keys.Control | Keys.C ) )
          {
            CopyItemFromTree();
            return true;
          }
          if ( keyData == (Keys)( Keys.Control | Keys.V ) )
          {
            PasteItemInTree();
            return true;
          }
          System.Windows.Forms.KeyEventArgs ke = new KeyEventArgs( keyData );
          _Project.m_CurrentItem.OnKeyDown( ke );
          if ( ke.Handled )
          {
            return true;
          }
        }
        else if ( _Project.MainForm.PanelView.Focused )
        {
          if ( keyData == (Keys)( Keys.Control | Keys.C ) )
          {
            CopyItem();
            return true;
          }
          else if ( keyData == (Keys)( Keys.Control | Keys.V ) )
          {
            if ( _Project.m_CurrentItem.UsesClipboard )
            {
              _Project.m_CurrentItem.Paste();
            }
            else
            {
              string pasteData = Clipboard.GetText();
              InsertAssets( _Project.AssetTree.SelectedNode, pasteData );
            }
            return true;
          }

          System.Windows.Forms.KeyEventArgs ke = new KeyEventArgs( keyData );
          _Project.m_CurrentItem.OnKeyDown( ke );
          if ( ke.Handled )
          {
            return true;
          }
        }
      }
      else
      {
        if ( keyData == (Keys)( Keys.Control | Keys.V ) )
        {
          //Debug.Log( "processcmdkey Paste" );
          string pasteData = Clipboard.GetText();
          InsertAssets( _Project.AssetTree.SelectedNode, pasteData );
          return true;
        }
      }
      return base.ProcessCmdKey( ref msg, keyData );
    }



    private List<TreeNode> InsertAssets( TreeNode NodeParent, string AssetData )
    {
      GR.Strings.XMLParser    xmlAssets = new GR.Strings.XMLParser();

      var resultList = new List<TreeNode>();

      if ( !xmlAssets.Parse( AssetData ) )
      {
        return resultList;
      }
      GR.Strings.XMLElement   xmlItemContainer = xmlAssets.FindByType( "ClipboardContainer" );
      if ( xmlItemContainer == null )
      {
        return resultList;
      }
      int         nodeLevel = GR.Convert.ToI32( xmlItemContainer.Attribute( "Node.Level" ) );
      AssetType   type = AssetType.UNKNOWN;

      string      attType = xmlItemContainer.Attribute( "Type" );

      foreach ( AssetStudio.AssetType eType in Enum.GetValues( typeof( AssetStudio.AssetType ) ) )
      {
        if ( attType == AssetProject.EnumDesc( eType ) )
        {
          type = eType;
          break;
        }
      }
      if ( type == AssetType.UNKNOWN )
      {
        MessageBox.Show( "Unhandled Asset Type: " + attType );
        return resultList;
      }
      AssetStudio.Assets.Item parentItem = null;
      if ( nodeLevel > 2 )
      {
        if ( ( _Project.AssetTree.SelectedNode != null )
        && ( _Project.AssetTree.SelectedNode.Level >= 2 ) )
        {
          parentItem = (Assets.Item)_Project.AssetTree.SelectedNode.Tag;

          foreach ( GR.Strings.XMLElement xmlElement in xmlItemContainer )
          {
            Assets.Item AItem = _Project.CreateAsset( type, xmlElement.Attribute( "Name" ) );
            if ( AItem == null )
            {
              continue;
            }
            AItem.ParseFromXML( xmlElement );
            AItem.LoadResource( Project.MainForm.Renderer );
            AItem.LoadFromExternalFile();

            System.Windows.Forms.TreeNode   GroupNode = null;
            if ( _Project.Items[type].Assets.Count == 1 )
            {
              // item group was created new
              GroupNode = _Project.AssetTree.Nodes[0].Nodes.Add( FormAssetStudio.GetEnumDescription( type ) );
              _Project.Items[type].Node = GroupNode;
              GroupNode.Tag = type;
              _Project.AssetTree.Nodes[0].Expand();
            }
            else
            {
              GroupNode = _Project.AssetTree.SelectedNode;

              if ( parentItem.Type == AssetType.GUI_COMPONENT )
              {
                ( (Assets.GUIElement)parentItem ).AddChild( (Assets.GUIElement)AItem );
                ( (Assets.GUIElement)parentItem ).Component.Controls.Add( ( (Assets.GUIElement)AItem ).Component );
              }
            }
            AItem.m_Node = GroupNode.Nodes.Add( AItem.Name );
            AItem.m_Node.Tag = AItem;

            resultList.Add( AItem.m_Node );

            if ( HasTypeRecursiveElements( type ) )
            {
              // special, GUI has childs
              ReadRecursiveElements( AItem, xmlElement );
            }
            AItem.OnProjectLoadComplete();
            AItem.OnInit();
          }
        }
        return resultList;
      }
      foreach ( GR.Strings.XMLElement xmlElement in xmlItemContainer )
      {
        resultList.Add( AddItemFromElement( type, xmlElement, null ).m_Node );
      }
      return resultList;
    }



    private List<TreeNode> PasteItemInTree()
    {
      string pasteData = Clipboard.GetText();
      return InsertAssets( _Project.AssetTree.SelectedNode, pasteData );
    }



    public void CopyItemFromTree()
    {
      string copiedData = Project.MainForm.AssetHierarchyToXML( _Project.AssetTree.SelectedNode );
      Clipboard.SetText( copiedData );
    }



    private void CopyItem()
    {
      if ( _Project.m_CurrentItem.UsesClipboard )
      {
        _Project.m_CurrentItem.Copy();
      }
      else
      {
        CopyItemFromTree();
      }
    }



    public void HandleContextMenu( TreeNode treeNode, Point point )
    {
      if ( _Project.AssetTree.SelectedNode.Level == 2 )
      {
        Assets.Item     assetItem = (Assets.Item)_Project.AssetTree.SelectedNode.Tag;

        if ( assetItem != null )
        {
          if ( assetItem.Type == AssetType.LAYEREDTILEMAP )
          {
            var    menu = new ContextMenuStrip();

            menu.Items.Add( new ToolStripMenuItem( "Export to .csv in clipboard", null, OnMapExportToClipboard ) );
            menu.Items.Add( new ToolStripMenuItem( "Export to typescript in clipboard", null, OnMapExportToClipboardTypeScript ) );
            menu.Show( _Project.AssetTree.PointToScreen( point ) );
          }
          else if ( assetItem.Type == AssetType.TILESET )
          {
            var    menu = new ContextMenuStrip();

            menu.Items.Add( new ToolStripMenuItem( "Auto-Import ImageSets", null, OnTilesetImportImageSets ) );
            menu.Show( _Project.AssetTree.PointToScreen( point ) );
          }
          else if ( assetItem.Type == AssetType.TEXT_BASE )
          {
            var    menu = new ContextMenuStrip();

            menu.Items.Add( new ToolStripMenuItem( "Validate UTF-8 encoding", null, OnTextBaseValidateEncoding ) );
            menu.Show( _Project.AssetTree.PointToScreen( point ) );
          }
        }
      }
    }



    private static bool IsLegalUnicode( string text )
    {
      for ( int i = 0; i < text.Length; i++ )
      {
        var uc = char.GetUnicodeCategory( text, i );

        if ( uc == UnicodeCategory.Surrogate )
        {
          // Unpaired surrogate, like  "😵"[0] + "A" or  "😵"[1] + "A"
          return false;
        }
        else if ( uc == UnicodeCategory.OtherNotAssigned )
        {
          // \uF000 or \U00030000
          return false;
        }

        // Correct high-low surrogate, we must skip the low surrogate
        // (it is correct because otherwise it would have been a 
        // UnicodeCategory.Surrogate)
        if ( char.IsHighSurrogate( text, i ) )
        {
          i++;
        }
      }
      return true;
    }



    private void OnTextBaseValidateEncoding( object sender, EventArgs e )
    {
      var assetTextBase = (Assets.AssetTextbase)_Project.m_ContextNode.Tag;

      for ( int i = 0; i < assetTextBase.m_Textbase.TableCount; ++i )
      {
        var table = assetTextBase.m_Textbase.TableByIndex( i );
        if ( table is GR.Text.Textbase.KeyTable kt )
        {
          var origLang = kt.LangID;
          for ( int l = 0; l < kt.LangCount; ++l )
          {
            var lang = kt.Language( l );
            kt.LangID = lang;
            foreach ( var key in kt.Keys )
            {
              if ( !IsLegalUnicode( key ) )
              {
                Debug.Log( $"In Table {kt.Name}, key '{key}' is not valid UTF-8!" );
              }
              var value = kt.Entry( key );
              if ( !IsLegalUnicode( value ) )
              {
                Debug.Log( $"In Table {kt.Name}, value '{value}' for key '{key}' is not valid UTF-8!" );
              }
            }
          }
          kt.LangID = origLang;
        }
        else if ( table is GR.Text.Textbase.SequentialTable st )
        {
          var origLang = st.LangID;
          for ( int l = 0; l < st.LangCount; ++l )
          {
            var lang = st.Language( l );
            st.LangID = lang;
            for ( int k = 0; k < st.EntryCount; ++k )
            {
              var value = st.Entry( k );
              if ( !IsLegalUnicode( value ) )
              {
                Debug.Log( $"In Table {st.Name}, value '{value}' for index '{k}' is not valid UTF-8!" );
              }
            }
          }
          st.LangID = origLang;
        }
      }
    }



    private void OnMapExportToClipboard( object sender, EventArgs e )
    {
      Assets.LayeredTileMap     assetMap = (Assets.LayeredTileMap)_Project.m_ContextNode.Tag;

      assetMap.ExportDataToCSVInClipboard();
    }



    private void OnMapExportToClipboardTypeScript( object sender, EventArgs e )
    {
      Assets.LayeredTileMap     assetMap = (Assets.LayeredTileMap)_Project.m_ContextNode.Tag;

      assetMap.ExportDataToTypescriptInClipboard();
    }



    private void OnTilesetImportImageSets( object sender, EventArgs e )
    {
      if ( !_Project.Items.ContainsKey( AssetType.IMAGE_SECTION ) )
      {
        return;
      }
      Assets.Tileset     tileset = (Assets.Tileset)_Project.m_ContextNode.Tag;

      var autoTiles = new FormTilesetImportImageSets( _Project );
      if ( autoTiles.ShowDialog() == DialogResult.OK )
      {
        string    prefix = autoTiles.AssetPrefix;

        var assets = new SortedDictionary<int, string>();
        foreach ( var entry in _Project.Items[AssetType.IMAGE_SECTION].Assets )
        {
          if ( int.TryParse( entry.Key.Substring( prefix.Length + 1 ), out int index ) )
          {
            assets.Add( index, entry.Key );
          }
        }

        var list = ( (AssetProps.TilesetProps)_Project.m_CurrentProps ).listFrames;

        foreach ( var asset in assets.Values )
        {
          string                  section = asset;

          Assets.Tileset.TileInfo   tileInfo = new AssetStudio.Assets.Tileset.TileInfo();
          if ( section.StartsWith( "AN" ) )
          {
            tileInfo.Animation = section.Substring( 3 );
          }
          else
          {
            tileInfo.Section = section;
          }
          tileset.Tiles.Add( tileInfo );

          var item = new ListViewItem();
          item.Text = ( tileset.Tiles.Count - 1 ).ToString();
          item.SubItems.Add( section );
          item.Tag = tileInfo;

          list.Items.Add( item );
        }
        tileset.RebuildTileCache();
      }
    }



    public void SelectItem( Assets.Item Item )
    {
      if ( _Project.m_CurrentItem != Item )
      {
        bool    ChangePropertyType = true;

        if ( ( _Project.m_CurrentItem != null )
        && ( Item != null )
        && ( _Project.m_CurrentItem.Type == Item.Type )
        && ( _Project.m_CurrentProps != null ) )
        {
          ChangePropertyType = false;
        }
        Assets.Item     OldItem = _Project.m_CurrentItem;
        _Project.m_CurrentItem = Item;
        ReadjustPanelScrollbars();

        if ( ( _Project.m_CurrentItem != null )
        && ( _Project.m_CurrentItem.Type == AssetType.LAYEREDTILEMAP ) )
        {
          var tileMap = _Project.m_CurrentItem as Assets.LayeredTileMap;

          _Project.MainForm.PanelView.AutoScrollPosition = new Point( tileMap.m_CachedDisplayOffsetX, tileMap.m_CachedDisplayOffsetY );
        }

        if ( ( _Project.m_CurrentItem != null )
        && ( _Project.m_CurrentItem.Type == AssetType.GUI_COMPONENT ) )
        {
          Assets.GUIElement   element = _Project.m_CurrentItem as Assets.GUIElement;

          List<Assets.GUIElement>   selectedElements = new List<AssetStudio.Assets.GUIElement>();

          foreach ( var node in _Project.AssetTree.SelectedNodes )
          {
            if ( node.Tag is Assets.GUIElement )
            {
              selectedElements.Add( (Assets.GUIElement)node.Tag );
            }
          }
          Assets.GUIElement.m_SelectedElements = selectedElements;
        }

        // display property form
        if ( ChangePropertyType )
        {
          if ( _Project.m_CurrentProps != null )
          {
            _Project.AssetProperties.Controls.Remove( _Project.m_CurrentProps );
            _Project.m_CurrentProps.Hide();
            _Project.m_CurrentProps.Dispose();
            _Project.m_CurrentProps = null;
          }
          if ( Item == null )
          {
            return;
          }
          switch ( Item.Type )
          {
            case AssetType.IMAGE:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.ImageProps( (Assets.Image)Item );
              break;
            case AssetType.IMAGE_SECTION:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.ImageSectionProps( (Assets.ImageSection)Item );
              break;
            case AssetType.ANIMATION:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.AnimationProps( (Assets.Animation)Item );
              break;
            case AssetType.GUI_COMPONENT:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.GUIComponentProps( (Assets.GUIElement)Item );
              _Project.MainForm.toolStripAsset.Visible = true;

              /*
              // display topmost parent component
              TreeNode  curNode = Item.m_Node;
              while ( curNode.Level > 2 )
              {
                curNode = curNode.Parent;
              }
              m_CurrentItem = (Assets.Item)e.Node.Tag;*/
              break;
            case AssetType.SOUND:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.SoundProps( (Assets.Sound)Item );
              break;
            case AssetType.FONT:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.FontProps( (Assets.Font)Item );
              break;
            case AssetType.MESH:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.MeshProps( (Assets.Mesh)Item );
              break;
            case AssetType.SPLINE:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.SplineProps( (Assets.Spline)Item );
              break;
            case AssetType.TEXT_BASE:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.TextbaseProps( (Assets.AssetTextbase)Item );
              _Project.MainForm.toolStripTextbase.Visible = true;
              break;
            case AssetType.TILESET:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.TilesetProps( (Assets.Tileset)Item );
              break;
            case AssetType.LAYEREDTILEMAP:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.LayeredTileMapProps( (Assets.LayeredTileMap)Item );
              _Project.MainForm.toolStripLayeredMap.Visible = true;
              // fix button order
              //toolStripLayeredMap.Items.Remove( toolStripBtnObjectProperties );
              //toolStripLayeredMap.Items.Insert( toolStripLayeredMap.Items.IndexOf( toolStripBtnLayerObjects ), toolStripBtnObjectProperties );
              break;
            case AssetType.PARAMETER_TABLE:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.ParameterTableProps( (Assets.ParameterTable)Item );
              break;
            case AssetType.VALUE_TABLE:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.ValueTableProps( (Assets.ValueTable)Item );
              break;
            case AssetType.SCRIPT:
              _Project.m_CurrentProps = new AssetStudio.AssetProps.ScriptProps( (Assets.Script)Item );
              break;
            default:
              MessageBox.Show( "Tried to open properties for unsupported Asset Type " + Item.Type.ToString() );
              break;
          }
          _Project.m_CurrentProps.m_Renderer = Project.MainForm.Renderer;
          _Project.m_CurrentProps.m_Project = _Project;
          if ( ( _Project.MainForm.ActiveDisplayedItem != null )
          && ( _Project.MainForm.ActiveDisplayedItem.Project != _Project ) )
          {
            ReleasePreview();
            _Project.m_CurrentDisplayType = AssetDisplayType.NONE;
          }
          if ( _Project.m_CurrentDisplayType != Item.m_DisplayType )
          {
            // change display type!
            ReleasePreview();
            _Project.m_CurrentDisplayType = Item.m_DisplayType;
            CreatePreview( _Project.m_CurrentItem );
          }
          _Project.m_CurrentProps.Visible = true;
          _Project.AssetProperties.Controls.Add( _Project.m_CurrentProps );
          _Project.m_CurrentProps.Size = _Project.AssetProperties.ClientSize;

          _Project.MainForm.PanelAssets.tabProjects_SizeChanged( null, null );
        }
        if ( Item.Type != AssetType.GUI_COMPONENT )
        {
          _Project.MainForm.toolStripAsset.Visible = false;
        }
        if ( Item.Type != AssetType.TEXT_BASE )
        {
          _Project.MainForm.toolStripTextbase.Visible = false;
        }
        if ( Item.Type != AssetType.LAYEREDTILEMAP )
        {
          _Project.MainForm.toolStripLayeredMap.Visible = false;
        }

        if ( Item.Type == AssetType.LAYEREDTILEMAP )
        {
          if ( _Project.MainForm.TileSetBrowser == null )
          {
            _Project.MainForm.TileSetBrowser = new Editor.TileBrowser( Project );
            _Project.MainForm.TileSetBrowser.ShowHint = DockState.DockRight;
          }
          AssetStudio.Assets.Tileset    tileSet = null;
          AssetStudio.Assets.LayeredTileMap   map = (AssetStudio.Assets.LayeredTileMap)Item;
          Layers.TileLayer              tileLayer = null;

          int   mapLayer = map.CurrentLayer;
          if ( mapLayer == -1 )
          {
            mapLayer = 0;
          }
          if ( ( mapLayer >= 0 )
          && ( mapLayer < map.m_Layers.Count )
          && ( map.m_Layers[mapLayer] is Layers.TileLayer ) )
          {
            Layers.TileLayer layer = (Layers.TileLayer)map.m_Layers[mapLayer];
            if ( !string.IsNullOrEmpty( layer.Tileset ) )
            {
              tileSet = (AssetStudio.Assets.Tileset)Project.FindAsset( AssetType.TILESET, layer.Tileset );
              tileLayer = layer;
            }
          }

          _Project.MainForm.TileSetBrowser.RefreshFromTileSet( map, tileLayer, tileSet );
          _Project.MainForm.TileSetBrowser.Show( _Project.MainForm.panelMain );
        }
        else
        {
          if ( _Project.MainForm.TileSetBrowser != null )
          {
            _Project.MainForm.TileSetBrowser.RefreshFromTileSet( null, null, null );
            _Project.MainForm.TileSetBrowser.Hide();
          }
        }

        // call after tilebrowser stuff
        _Project.m_CurrentProps.RefreshProperties( Item );
        _Project.Invalidate();
      }
    }



    public void ReleasePreview()
    {
      if ( _Project.MainForm.ActiveDisplayedItem != null )
      {
        _Project.MainForm.ActiveDisplayedItem.ReleasePreview( _Project.MainForm.PanelView );
        _Project.MainForm.ActiveDisplayedItem = null;
      }
    }



    private void CreatePreview( Assets.Item NewItem )
    {
      if ( _Project.MainForm.ActiveDisplayedItem != null )
      {
        ReleasePreview();
      }
      _Project.MainForm.ActiveDisplayedItem = NewItem;
      NewItem.CreatePreview( _Project.MainForm.PanelView );
    }



    public TreeNode CloneNodeAndAsset( TreeNode Node )
    {
      if ( Node.Level == 2 )
      {
        var sourceItem = (Assets.Item)Node.Tag;

        GR.Strings.XMLElement xmlItem = sourceItem.ToXML();

        var targetItem = Project.CreateAsset( sourceItem.Type, sourceItem.Name );

        targetItem.ParseFromXML( xmlItem );

        sourceItem.Cloned( targetItem );

        TreeNode CopyNode = new TreeNode( targetItem.Name );

        CopyNode.Tag = targetItem;
        targetItem.m_Node = CopyNode;
        Node.Parent.Nodes.Add( CopyNode );

        targetItem.OnProjectLoadComplete();
        return CopyNode;
      }
      else if ( Node.Level > 2 )
      {
        // a child element
        Assets.Item parentItem = (Assets.Item)Node.Parent.Tag;
        Assets.Item AItem = (Assets.Item)Node.Tag;

        GR.Strings.XMLElement xmlItem = AItem.ToXML();

        Assets.Item ItemCopy = Project.CreateAsset( AItem.Type, AItem.Name, true );

        ItemCopy.ParseFromXML( xmlItem );

        parentItem.AddChild( ItemCopy );

        TreeNode CopyNode = new TreeNode( ItemCopy.Name );

        CopyNode.Tag = ItemCopy;
        ItemCopy.m_Node = CopyNode;
        Node.Parent.Nodes.Add( CopyNode );

        ItemCopy.OnProjectLoadComplete();
        ItemCopy.ReloadResource( Project.MainForm.Renderer );
        ItemCopy.OnInit();

        return CopyNode;
      }
      return null;
    }



    public void ReadjustPanelScrollbars()
    {
      _Project.MainForm.PanelView.AutoSize = false;
      _Project.MainForm.PanelView.AutoScroll = true;
      int   fullScrollWidth = _Project.MainForm.PanelView.ClientSize.Width;
      int   fullScrollHeight = _Project.MainForm.PanelView.ClientSize.Height;
      if ( _Project.m_CurrentItem != null )
      {
        _Project.m_CurrentItem.GetPreferredSize( out fullScrollWidth, out fullScrollHeight );
      }
      _Project.MainForm.PanelView.AutoScrollMinSize = new Size( fullScrollWidth, fullScrollHeight );

      //Debug.Log( "Scroll Size set to " + fullScrollWidth + "x" + fullScrollHeight );
      //Debug.Log( "  Client Size " + PanelView.ClientSize.Width + "x" + PanelView.ClientSize.Height );
      //Debug.Log( "  HScroll Range " + PanelView.HorizontalScroll.Maximum );
    }



    private void Clear()
    {
      Text = "Asset Studio";

      if ( _Project.m_CurrentProps != null )
      {
        _Project.AssetProperties.Controls.Remove( _Project.m_CurrentProps );
        _Project.m_CurrentProps.Dispose();
        _Project.m_CurrentProps = null;
      }
      if ( _Project.m_CurrentItem != null )
      {
        _Project.m_CurrentItem.UnloadResource( Project.MainForm.Renderer );
        _Project.m_CurrentItem.OnRelease();
        _Project.m_CurrentItem = null;
      }
      _Project.AssetTree.Nodes.Clear();
      Project.Clear();

      _Project.AssetTree.Nodes.Add( Project.Name );
      _Project.Invalidate();
    }



    public void OpenProject( string Filename )
    {
      Clear();
      GR.Strings.XMLParser      XMLLoader = new GR.Strings.XMLParser();
      if ( XMLLoader.Parse( GR.IO.File.ReadAllText( Filename ) ) )
      {
        _Project.AssetTree.BeginUpdate();

        GR.Strings.XMLElement elementProject = XMLLoader.FindByType( "AssetProject" );
        if ( elementProject != null )
        {
          // modify base path to point to .AssetProject path
          // <AssetProject BasePath="D:\privat\projekte\HitBlockDeluxe3d\" Name="HitBlock Deluxe">
          string    basePath = System.IO.Path.GetDirectoryName( Filename );
          if ( !basePath.EndsWith( "\\" ) )
          {
            basePath += "\\";
          }
          //Project.BasePath    = elementProject.Attribute( "BasePath" );
          Project.BasePath = basePath;
          Project.Name = elementProject.Attribute( "Name" );
          Project.BasePath = System.IO.Path.GetDirectoryName( Filename );
          Project.ProjectFile = Filename;
          _Project.AssetTree.Nodes[0].Text = Project.Name;
          foreach ( GR.Strings.XMLElement elementGroup in elementProject )
          {
            if ( elementGroup.Type == "AssetGroup" )
            {
              AssetType   type = AssetType.UNKNOWN;

              string      attType = elementGroup.Attribute( "Type" );

              foreach ( AssetStudio.AssetType eType in Enum.GetValues( typeof( AssetStudio.AssetType ) ) )
              {
                if ( attType == AssetProject.EnumDesc( eType ) )
                {
                  type = eType;
                  break;
                }
              }
              if ( type == AssetType.UNKNOWN )
              {
                MessageBox.Show( "Unhandled Asset Type: " + attType );
              }
              else
              {
                ReadGroupSettings( type, elementGroup );

                foreach ( GR.Strings.XMLElement elementAsset in elementGroup )
                {
                  AddItemFromElement( type, elementAsset, null );
                }
              }
            }
          }
        }
        RefreshGroupAssets();
        foreach ( var assetPair in Project.Items )
        {
          foreach ( var asset in assetPair.Value.Assets )
          {
            // recursive?
            if ( assetPair.Key == AssetType.GUI_COMPONENT )
            {
              RecursiveOnLoadComplete( (Assets.GUIElement)asset.Value );
            }
            else
            {
              asset.Value.OnProjectLoadComplete();
            }
          }
        }

        _Project.AssetTree.EndUpdate();
        _Project.TabPage.Text = _Project.Name;

        this.Text = "Asset Studio - " + Project.ProjectFile;
        Project.Modified = false;
        Project.MainForm.UpdateInMRU( Project.ProjectFile );
        Project.MainForm.closeToolStripMenuItem.Enabled = true;
      }
      else
      {
        Project.MainForm.RemoveFromMRU( Filename );
      }
    }



    private void RefreshGroupAssets()
    {
      for ( int i = 0; i < Project.GUIManager.TextureSectionNames.Length; ++i )
      {
        Assets.ImageSection   section = (Assets.ImageSection)Project.FindAsset( AssetType.IMAGE_SECTION, Project.GUIManager.TextureSectionNames[i] );
        if ( section != null )
        {
          Project.GUIManager.TextureSection[i] = new DecentForms.ImageX( section.Section );
        }
      }
      if ( !string.IsNullOrEmpty( Project.GUIManager.DefaultFontName ) )
      {
        var font = (Assets.Font)Project.FindAsset( AssetType.FONT, Project.GUIManager.DefaultFontName );
        if ( font != null )
        {
          Project.GUIManager.DefaultFont = new DecentForms.FontX( font.XFont );
        }
      }
    }



    private void ReadGroupSettings( AssetType AssetType, GR.Strings.XMLElement ElementGroup )
    {
      if ( AssetType == AssetType.GUI_COMPONENT )
      {
        if ( ElementGroup.HasAttribute( "Font" ) )
        {
          Project.GUIManager.DefaultFontName = ElementGroup.Attribute( "Font" );
          var font = (Assets.Font)Project.FindAsset( AssetType.FONT, Project.GUIManager.DefaultFontName );
          if ( font != null )
          {
            Project.GUIManager.DefaultFont = new DecentForms.FontX( font.XFont );
          }
        }
        if ( ElementGroup.HasAttribute( "CustomClasses" ) )
        {
          Project.GUIManager.CustomClassesFromString( ElementGroup.Attribute( "CustomClasses" ) );
        }

        if ( ElementGroup.HasAttribute( "TextAsset" ) )
        {
          Project.GUIManager.DatabaseAsset = ElementGroup.Attribute( "TextAsset" );
        }
        if ( ElementGroup.HasAttribute( "TextTable" ) )
        {
          Project.GUIManager.DatabaseTable = ElementGroup.Attribute( "TextTable" );
        }
        if ( ElementGroup.HasAttribute( "EdgeTopLeft" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_LEFT] = ElementGroup.Attribute( "EdgeTopLeft" );
        }
        if ( ElementGroup.HasAttribute( "EdgeTop" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP] = ElementGroup.Attribute( "EdgeTop" );
        }
        if ( ElementGroup.HasAttribute( "EdgeTopRight" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_RIGHT] = ElementGroup.Attribute( "EdgeTopRight" );
        }
        if ( ElementGroup.HasAttribute( "EdgeLeft" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_LEFT] = ElementGroup.Attribute( "EdgeLeft" );
        }
        if ( ElementGroup.HasAttribute( "EdgeRight" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_RIGHT] = ElementGroup.Attribute( "EdgeRight" );
        }
        if ( ElementGroup.HasAttribute( "EdgeBottomLeft" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM_LEFT] = ElementGroup.Attribute( "EdgeBottomLeft" );
        }
        if ( ElementGroup.HasAttribute( "EdgeBottom" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM] = ElementGroup.Attribute( "EdgeBottom" );
        }
        if ( ElementGroup.HasAttribute( "EdgeBottomRight" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM_RIGHT] = ElementGroup.Attribute( "EdgeBottomRight" );
        }
        if ( ElementGroup.HasAttribute( "Background" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.BACKGROUND] = ElementGroup.Attribute( "Background" );
        }

        if ( ElementGroup.HasAttribute( "SunkenEdgeTopLeft" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT] = ElementGroup.Attribute( "SunkenEdgeTopLeft" );
        }
        if ( ElementGroup.HasAttribute( "SunkenEdgeTop" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP] = ElementGroup.Attribute( "SunkenEdgeTop" );
        }
        if ( ElementGroup.HasAttribute( "SunkenEdgeTopRight" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT] = ElementGroup.Attribute( "SunkenEdgeTopRight" );
        }
        if ( ElementGroup.HasAttribute( "SunkenEdgeLeft" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_LEFT] = ElementGroup.Attribute( "SunkenEdgeLeft" );
        }
        if ( ElementGroup.HasAttribute( "SunkenEdgeRight" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_RIGHT] = ElementGroup.Attribute( "SunkenEdgeRight" );
        }
        if ( ElementGroup.HasAttribute( "SunkenEdgeBottomLeft" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] = ElementGroup.Attribute( "SunkenEdgeBottomLeft" );
        }
        if ( ElementGroup.HasAttribute( "SunkenEdgeBottom" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM] = ElementGroup.Attribute( "SunkenEdgeBottom" );
        }
        if ( ElementGroup.HasAttribute( "SunkenEdgeBottomRight" ) )
        {
          Project.GUIManager.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] = ElementGroup.Attribute( "SunkenEdgeBottomRight" );
        }

        if ( ElementGroup.HasAttribute( "CustomSection.ArrowUp" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP, ElementGroup.Attribute( "CustomSection.ArrowUp" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowUpMouseOver" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_MOUSEOVER, ElementGroup.Attribute( "CustomSection.ArrowUpMouseOver" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowUpPushed" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_PUSHED, ElementGroup.Attribute( "CustomSection.ArrowUpPushed" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowUpDisabled" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_DISABLED, ElementGroup.Attribute( "CustomSection.ArrowUpDisabled" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowDown" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN, ElementGroup.Attribute( "CustomSection.ArrowDown" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowDownMouseOver" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_MOUSEOVER, ElementGroup.Attribute( "CustomSection.ArrowDownMouseOver" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowDownPushed" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_PUSHED, ElementGroup.Attribute( "CustomSection.ArrowDownPushed" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowDownDisabled" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_DISABLED, ElementGroup.Attribute( "CustomSection.ArrowDownDisabled" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowLeft" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_LEFT, ElementGroup.Attribute( "CustomSection.ArrowLeft" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowLeftMouseOver" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_LEFT_MOUSEOVER, ElementGroup.Attribute( "CustomSection.ArrowLeftMouseOver" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowLeftPushed" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_LEFT_PUSHED, ElementGroup.Attribute( "CustomSection.ArrowLeftPushed" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowLeftDisabled" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_LEFT_DISABLED, ElementGroup.Attribute( "CustomSection.ArrowLeftDisabled" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowRight" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_RIGHT, ElementGroup.Attribute( "CustomSection.ArrowRight" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowRightMouseOver" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_RIGHT_MOUSEOVER, ElementGroup.Attribute( "CustomSection.ArrowRightMouseOver" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowRightPushed" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_RIGHT_PUSHED, ElementGroup.Attribute( "CustomSection.ArrowRightPushed" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ArrowRightDisabled" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_RIGHT_DISABLED, ElementGroup.Attribute( "CustomSection.ArrowRightDisabled" ) );
        }

        if ( ElementGroup.HasAttribute( "CustomSection.Button" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON, ElementGroup.Attribute( "CustomSection.Button" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ButtonMouseOver" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_MOUSEOVER, ElementGroup.Attribute( "CustomSection.ButtonMouseOver" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ButtonPushed" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_PUSHED, ElementGroup.Attribute( "CustomSection.ButtonPushed" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ButtonDisabled" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_DISABLED, ElementGroup.Attribute( "CustomSection.ButtonDisabled" ) );
        }

        if ( ElementGroup.HasAttribute( "CustomSection.CheckboxCheck" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.CHECKBOX_CHECK, ElementGroup.Attribute( "CustomSection.CheckboxCheck" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.CheckboxChecked" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.CHECKBOX_CHECKED, ElementGroup.Attribute( "CustomSection.CheckboxChecked" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.CheckboxUnchecked" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.CHECKBOX_UNCHECKED, ElementGroup.Attribute( "CustomSection.CheckboxUnchecked" ) );
        }

        if ( ElementGroup.HasAttribute( "CustomSection.ComboButton" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.COMBO_BUTTON, ElementGroup.Attribute( "CustomSection.ComboButton" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.RadioButtonChecked" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.RADIOBUTTON_CHECKED, ElementGroup.Attribute( "CustomSection.RadioButtonChecked" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.RadioButtonUnchecked" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.RADIOBUTTON_UNCHECKED, ElementGroup.Attribute( "CustomSection.RadioButtonUnchecked" ) );
        }

        if ( ElementGroup.HasAttribute( "CustomSection.Slider" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.SLIDER, ElementGroup.Attribute( "CustomSection.Slider" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.Slider.Top" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.SLIDER_TOP, ElementGroup.Attribute( "CustomSection.Slider.Top" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.Slider.VCenter" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.SLIDER_VCENTER, ElementGroup.Attribute( "CustomSection.Slider.VCenter" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.Slider.Bottom" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.SLIDER_BOTTOM, ElementGroup.Attribute( "CustomSection.Slider.Bottom" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.Slider.Left" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.SLIDER_LEFT, ElementGroup.Attribute( "CustomSection.Slider.Left" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.Slider.HCenter" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.SLIDER_HCENTER, ElementGroup.Attribute( "CustomSection.Slider.HCenter" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.Slider.Right" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.SLIDER_RIGHT, ElementGroup.Attribute( "CustomSection.Slider.Right" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.ToggleMinus" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.TOGGLE_MINUS, ElementGroup.Attribute( "CustomSection.ToggleMinus" ) );
        }
        if ( ElementGroup.HasAttribute( "CustomSection.TogglePlus" ) )
        {
          Project.GUIManager.SetCustomTextureSectionName( DecentForms.CustomTextureSections.TOGGLE_PLUS, ElementGroup.Attribute( "CustomSection.TogglePlus" ) );
        }

        for ( int i = 0; i < Project.GUIManager.Color.Length; ++i )
        {
          if ( ElementGroup.HasAttribute( "Color." + ( (DecentForms.ColorIndex)i ).ToString() ) )
          {
            uint color = GR.Convert.ToU32( ElementGroup.Attribute( "Color." + ( (DecentForms.ColorIndex)i ).ToString() ), 16 );
            Project.GUIManager.Color[i] = color;
          }
        }

      }
    }



    private void ReadRecursiveElements( Assets.Item assetItem, GR.Strings.XMLElement elementAsset )
    {
      foreach ( GR.Strings.XMLElement elementChild in elementAsset )
      {
        Assets.Item AItem = Project.CreateAsset( assetItem.Type, elementChild.Attribute( "Name" ), true );
        if ( AItem != null )
        {
          if ( !AItem.ParseFromXML( elementChild ) )
          {
            continue;
          }

          var GroupNode = assetItem.m_Node;
          AItem.m_Node = GroupNode.Nodes.Add( AItem.Name );
          AItem.m_Node.Tag = AItem;

          AItem.LoadResource( Project.MainForm.Renderer );
          AItem.LoadFromExternalFile();

          if ( assetItem.Type == AssetType.GUI_COMPONENT )
          {
            var guiElement = (Assets.GUIElement)AItem;
            var parentElement = (Assets.GUIElement)assetItem;

            parentElement.AddChild( guiElement );
            parentElement.Component.Controls.Add( guiElement.Component );

            // add child controls created implicitly by the component
            foreach ( var child in guiElement.Component.Controls )
            {
              if ( child.IsHiddenInDesigner )
              {
                continue;
              }
              var childElement = new GUIElement();
              childElement.Component = child;
              childElement.ComponentClass = ( (DecentForms.ControlClassAttribute)child.GetType().GetCustomAttributes( typeof( DecentForms.ControlClassAttribute ), true )[0] ).ClassName;

              var newChildNode = new TreeNode( child.Name );
              newChildNode.Tag = childElement;
              AItem.m_Node.Nodes.Add( newChildNode );
              childElement.m_Node = newChildNode;

              guiElement.AddChild( childElement );
              childElement.Project = guiElement.Project;
            }
          }
          // process childs
          ReadRecursiveElements( AItem, elementChild );
          AItem.OnProjectLoadComplete();
        }
      }

    }



    private bool HasTypeRecursiveElements( AssetType Type )
    {
      return ( Type == AssetType.GUI_COMPONENT );
    }



    private Assets.Item AddItemFromElement( AssetType type, GR.Strings.XMLElement elementAsset, Assets.Item ParentItem )
    {
      if ( ParentItem != null )
      {
        ReadRecursiveElements( ParentItem, elementAsset );
        return ParentItem;
      }

      Assets.Item AItem = Project.CreateAsset( type, elementAsset.Attribute( "Name" ) );
      if ( AItem == null )
      {
        return null;
      }
      System.Windows.Forms.TreeNode   GroupNode = null;
      if ( Project.Items[type].Assets.Count == 1 )
      {
        // item group was created new
        GroupNode = _Project.AssetTree.Nodes[0].Nodes.Add( FormAssetStudio.GetEnumDescription( type ) );
        Project.Items[type].Node = GroupNode;
        GroupNode.Tag = type;
        _Project.AssetTree.Nodes[0].Expand();
      }
      else
      {
        GroupNode = Project.Items[type].Node;
      }
      AItem.m_Node = GroupNode.Nodes.Add( AItem.Name );
      AItem.m_Node.Tag = AItem;

      AItem.ParseFromXML( elementAsset );
      AItem.LoadResource( Project.MainForm.Renderer );
      AItem.LoadFromExternalFile();

      // reuse proposed text to avoid collisions
      AItem.Name = AItem.m_Node.Text;

      if ( AItem.Type == AssetType.GUI_COMPONENT )
      {
        Assets.GUIElement   gui = (Assets.GUIElement)AItem;
        if ( gui.Component != null )
        {
          gui.Component.Name = AItem.Name;
        }
      }

      if ( HasTypeRecursiveElements( type ) )
      {
        // special, GUI has childs
        ReadRecursiveElements( AItem, elementAsset );
      }
      AItem.OnProjectLoadComplete();
      AItem.OnInit();

      GroupNode.Expand();
      return AItem;
    }



    private void RecursiveOnLoadComplete( Assets.GUIElement GUIElement )
    {
      GUIElement.OnProjectLoadComplete();

      foreach ( Assets.GUIElement child in GUIElement.Childs )
      {
        RecursiveOnLoadComplete( child );
      }
    }



    public Assets.GUIElement CreateGUIElement( string GUIClass, string ElementName )
    {
      if ( Project.Items.ContainsKey( AssetType.GUI_COMPONENT ) )
      {
        ElementName = Project.Items[AssetType.GUI_COMPONENT].ProposeName( ElementName );
      }

      if ( !( _Project.m_CurrentItem is Assets.GUIElement ) )
      {
        return null;
      }
      AssetStudio.Assets.GUIElement guiElement = new AssetStudio.Assets.GUIElement();

      guiElement.Component = Project.GUIManager.CreateComponent( GUIClass );
      if ( guiElement.Component == null )
      {
        MessageBox.Show( "Unknown GUI Component class: " + GUIClass, "Could not create component!" );
        return null;
      }
      guiElement.ComponentClass = GUIClass;
      guiElement.Project = Project;
      guiElement.Component.Width = 20;
      guiElement.Component.Height = 20;

      AssetStudio.Assets.GUIElement guiParent = _Project.AssetTree.SelectedNode.Tag as AssetStudio.Assets.GUIElement;
      if ( ( guiParent == null )
      ||   ( guiParent.Component == null ) )
      {
        if ( _Project.AssetTree.SelectedNode.Parent != null )
        {
          // a pseudo element? (e.g. tab control page)
          guiParent = _Project.AssetTree.SelectedNode.Parent.Tag as AssetStudio.Assets.GUIElement;
          if ( guiParent != null )
          {
            if ( guiParent.Component is DecentForms.TabControl )
            {
              var tab = guiParent.Component as DecentForms.TabControl;
              if ( tab.SelectedTabIndex == -1 )
              {
                return null;
              }
              tab.Tabs[tab.SelectedTabIndex].Controls.Add( guiElement.Component );
            }
          }
        }
        return null;
      }
      guiParent.AddChild( guiElement );

      guiParent.Component.Controls.Add( guiElement.Component );

      var newNode = new TreeNode( ElementName );
      newNode.Tag = guiElement;
      guiElement.m_Node = newNode;

      // auto-add implicit created childs
      foreach ( var child in guiElement.Component.Controls )
      {
        var childElement = new GUIElement();
        childElement.Component      = child;
        childElement.ComponentClass = ( (DecentForms.ControlClassAttribute)child.GetType().GetCustomAttributes( typeof( DecentForms.ControlClassAttribute ), true )[0] ).ClassName;

        var newChildNode = new TreeNode( child.Name );
        newChildNode.Tag = childElement;
        newNode.Nodes.Add( newChildNode );
        childElement.m_Node = newChildNode;

        guiElement.AddChild( childElement );
        childElement.Project = guiElement.Project;
      }

      _Project.AssetTree.SelectedNode.Nodes.Add( newNode );
      _Project.AssetTree.SelectNode( newNode );

      SelectItem( guiElement );

      _Project.Invalidate();
      Project.Modified = true;

      return guiElement;
    }



    public void DeleteItemFromNode( TreeNode Node )
    {
      Assets.Item parentItem = null;
      var item = (Assets.Item)Node.Tag;
      if ( item == null )
      {
        return;
      }

      if ( Node.Level > 2 )
      {
        // remove from parent!
        parentItem = (Assets.Item)Node.Parent.Tag;
        parentItem.RemoveChild( item );
      }
      _Project.DeleteAsset( item );
      item.UnloadResource( Project.MainForm.Renderer );
      item.OnRelease();
      TreeNode parentNode = Node.Parent;
      _Project.AssetTree.Nodes.Remove( Node );
      _Project.AssetTree.SelectedNodes.Remove( Node );
      if ( ( parentNode.Level == 1 )
      && ( parentNode.Nodes.Count == 0 ) )
      {
        _Project.AssetTree.Nodes.Remove( parentNode );
      }
      SelectItem( parentItem );
      _Project.Invalidate();
    }



    public void CopyItemInTree()
    {
      CopyItemFromTree();

      var newSelection = PasteItemInTree();

      var oldItem = _Project.AssetTree.SelectedNode;
      if ( newSelection.Count > 0 )
      {
        var newItem = newSelection[0];

        var origItem = (Assets.Item)oldItem.Tag;
        var clonedItem = (Assets.Item)newItem.Tag;

        origItem.Cloned( clonedItem );
      }

      // auto-select copy
      _Project.AssetTree.SelectedNodes = newSelection;
      if ( newSelection.Count > 0 )
      {
        TreeViewEventArgs   ea = new TreeViewEventArgs( _Project.AssetTree.SelectedNodes[0], TreeViewAction.ByMouse );
        _Project.ProjectForm.treeAssets_AfterSelect( this, ea );
      }
    }



    private void FormProject_Load( object sender, EventArgs e )
    {
      _Project.AssetTree.Nodes.Add( _Project.Name );

      //_Project.AssetExplorer.Show( mainPanel );
      //_Project.AssetProperties.Show( _Project.AssetExplorer.Pane, DockAlignment.Bottom, 0.5 );
    }



    private void treeAssets_ItemDrag( object sender, ItemDragEventArgs e )
    {
      TreeNode  node = (TreeNode)e.Item;
      if ( node.Level > 2 )
      {
        DoDragDrop( e.Item, DragDropEffects.Move | DragDropEffects.Copy );
      }
    }



    private void treeAssets_DragEnter( object sender, DragEventArgs e )
    {
      System.Drawing.Point pt = ( (TreeView)sender ).PointToClient( new System.Drawing.Point( e.X, e.Y ) );
      TreeNode DestinationNode = ( (TreeView)sender ).GetNodeAt( pt );

      if ( ( DestinationNode != null )
      && ( DestinationNode.Level >= 2 ) )
      {
        if ( ( e.KeyState & 8 ) != 0 )
        {
          e.Effect = DragDropEffects.Copy;
        }
        else
        {
          e.Effect = DragDropEffects.Move;
        }
      }
    }



    private void treeAssets_DragDrop( object sender, DragEventArgs e )
    {
      System.Drawing.Point pt = ( (TreeView)sender ).PointToClient( new System.Drawing.Point( e.X, e.Y ) );
      TreeNode DestinationNode = ( (TreeView)sender ).GetNodeAt( pt );
      //Debug.Log( "Drop at " + e.X + "," + e.Y );
    }



    private void treeAssets_DragOver( object sender, DragEventArgs e )
    {
      //dh.Log( "Drag over at " + e.X + "," + e.Y );
      System.Drawing.Point pt = ( (TreeView)sender ).PointToClient( new System.Drawing.Point( e.X, e.Y ) );
      TreeNode DestinationNode = ( (TreeView)sender ).GetNodeAt( pt );

      if ( ( DestinationNode != null )
      &&   ( DestinationNode.Level >= 3 ) )
      {
        if ( ( e.KeyState & 8 ) != 0 )
        {
          e.Effect = DragDropEffects.Copy;
        }
        else
        {
          e.Effect = DragDropEffects.Move;
        }
      }
      else
      {
        e.Effect = DragDropEffects.None;
      }
    }



    private void treeAssets_MouseClick( object sender, MouseEventArgs e )
    {
      if ( e.Button == System.Windows.Forms.MouseButtons.Right )
      {
        // context menu?
        var treeNode = treeAssets.GetNodeAt( e.Location );
        if ( treeNode != null )
        {
          Project.m_ContextNode = treeNode;
          Project.ProjectForm.HandleContextMenu( treeNode, e.Location );
        }
      }
    }



    private void treeAssets_MouseDoubleClick( object sender, MouseEventArgs e )
    {
      if ( treeAssets.SelectedNode == null )
      {
        return;
      }
      if ( e.Button != MouseButtons.Left )
      {
        return;
      }
      if ( treeAssets.SelectedNode.Level == 2 )
      {
        FormRename formRename = new FormRename( Project, (Assets.Item)treeAssets.SelectedNode.Tag );
        if ( formRename.ShowDialog() == DialogResult.OK )
        {
          Project.RenameAsset( (Assets.Item)treeAssets.SelectedNode.Tag, formRename.RenamedName );
          treeAssets.SelectedNode.Text = ( (Assets.Item)treeAssets.SelectedNode.Tag ).Name;
        }
      }
      else if ( treeAssets.SelectedNode.Level == 0 )
      {
        FormRename formRename = new FormRename( Project, null );
        if ( formRename.ShowDialog() == DialogResult.OK )
        {
          Project.Name = formRename.RenamedName;
          treeAssets.SelectedNode.Text = Project.Name;
          Project.MainForm.PanelAssets.tabProjects.TabPages[Project.MainForm.PanelAssets.tabProjects.SelectedIndex].Text = Project.Name;
          Project.MainForm.UpdateCaption();
        }
      }
    }



    public void treeAssets_AfterSelect( object sender, TreeViewEventArgs e )
    {
      if ( e.Node.Level >= 2 )
      {
        if ( e.Node.Tag is Assets.Item )
        {
          Assets.Item AItem = (Assets.Item)e.Node.Tag;

          if ( HasTabControlInAncestry( e.Node, out var tab, out var tabIndex ) )
          {
            tab.SelectedTabIndex = tabIndex;
          }
          Project.ProjectForm.SelectItem( AItem );
        }
        /*
        else if ( e.Node.Tag is int )
        {
          // a pseudo sub element (e.g. tab control tab)
          Assets.Item AItem = (Assets.Item)e.Node.Parent.Tag;
          Project.ProjectForm.SelectItem( AItem );

          if ( AItem is GUIElement )
          {
            var element = AItem as GUIElement;
            if ( element.Component is GUITabControl )
            {
              var tab = element.Component as GUITabControl;

              if ( tab.SelectedTabIndex != (int)e.Node.Tag )
              {
                tab.SelectedTabIndex = (int)e.Node.Tag;
                Project.Invalidate();
              }
            }
          }
        }*/
      }
      else if ( e.Node.Level == 1 )
      {
        if ( Project.m_CurrentDisplayType != AssetDisplayType.NONE )
        {
          // TODO - change display type!
          Project.ProjectForm.ReleasePreview();
          Project.m_CurrentDisplayType = AssetDisplayType.NONE;
        }
        if ( Project.m_CurrentItem != null )
        {
          Project.m_CurrentItem = null;
        }
        if ( Project.m_CurrentProps != null )
        {
          Project.AssetProperties.Controls.Remove( Project.m_CurrentProps );
          Project.m_CurrentProps.Hide();
          Project.m_CurrentProps.Dispose();
          Project.m_CurrentProps = null;
        }
        if ( ( e.Node.Tag != null )
        && ( (AssetType)e.Node.Tag == AssetType.GUI_COMPONENT ) )
        {
          // 
          Project.m_CurrentProps = new AssetStudio.AssetProps.GUIGeneralProps( Project );
          Project.m_CurrentProps.m_Renderer = Project.MainForm.Renderer;
          Project.m_CurrentProps.m_Project = Project;
          Project.m_CurrentProps.Visible = true;
          Project.AssetProperties.Controls.Add( Project.m_CurrentProps );
          Project.m_CurrentProps.Size = Project.AssetProperties.ClientSize;
          Project.m_CurrentProps.Dock = DockStyle.Fill;

          Project.MainForm.toolStripAsset.Visible = false;
          Project.m_CurrentProps.RefreshProperties( null );
          Project.Invalidate();
        }
      }
      else if ( e.Node.Level == 0 )
      {
        // project properties
        if ( Project.m_CurrentDisplayType != AssetDisplayType.NONE )
        {
          // TODO - change display type!
          Project.ProjectForm.ReleasePreview();
          Project.m_CurrentDisplayType = AssetDisplayType.NONE;
        }

        if ( Project.m_CurrentItem != null )
        {
          Project.m_CurrentItem = null;
        }
        if ( Project.m_CurrentProps != null )
        {
          Project.AssetProperties.Controls.Remove( Project.m_CurrentProps );
          Project.m_CurrentProps.Hide();
          Project.m_CurrentProps.Dispose();
          Project.m_CurrentProps = null;
        }
        Project.m_CurrentProps = new AssetStudio.AssetProps.ProjectProps( Project );
        Project.m_CurrentProps.m_Renderer = Project.MainForm.Renderer;
        Project.m_CurrentProps.m_Project = Project;
        Project.m_CurrentProps.Visible = true;
        Project.AssetProperties.Controls.Add( Project.m_CurrentProps );
        Project.m_CurrentProps.Size = Project.AssetProperties.ClientSize;
        Project.m_CurrentProps.Dock = DockStyle.Fill;
        Project.MainForm.toolStripAsset.Visible = false;
        Project.m_CurrentProps.RefreshProperties( null );
        Project.Invalidate();
      }
    }



    private bool HasTabControlInAncestry( TreeNode node, out DecentForms.TabControl tab, out int tabIndex )
    {
      var curNode = node;
      var prevNode = node;
      tab = null;
      tabIndex = -1;

      while ( curNode.Parent != null )
      {
        curNode = curNode.Parent;
        if ( curNode.Level < 2 )
        {
          return false;
        }
        Assets.Item item = (Assets.Item)curNode.Tag;
        if ( item is GUIElement )
        {
          var element = item as GUIElement;
          if ( element.Component is DecentForms.TabControl )
          {
            tab = element.Component as DecentForms.TabControl;
            tabIndex = tab.Tabs.IndexOf( ( (GUIElement)(Assets.Item)prevNode.Tag ).Component );
            return true;
          }
        }
        prevNode = curNode;
      }
      return false;
    }



    void treeAssets_KeyDown( object sender, KeyEventArgs e )
    {
      if ( Project.m_CurrentItem != null )
      {
        //Debug.Log( "KeyCode " + e.KeyCode.ToString() );
        if ( e.KeyCode == Keys.F2 )
        {
          if ( treeAssets.SelectedNode.Level == 2 )
          {
            FormRename formRename = new FormRename( Project, (Assets.Item)treeAssets.SelectedNode.Tag );
            if ( formRename.ShowDialog() == DialogResult.OK )
            {
              Project.RenameAsset( (Assets.Item)treeAssets.SelectedNode.Tag, formRename.RenamedName );
              treeAssets.SelectedNode.Text = ( (Assets.Item)treeAssets.SelectedNode.Tag ).Name;
            }
          }
          else if ( treeAssets.SelectedNode.Level == 0 )
          {
            FormRename formRename = new FormRename( Project, null );
            if ( formRename.ShowDialog() == DialogResult.OK )
            {
              Project.Name = formRename.RenamedName;
              treeAssets.SelectedNode.Text = Project.Name;
            }
          }
        }
      }
    }



    private void panelProps_SizeChanged( object sender, EventArgs e )
    {
      if ( panelProps.Controls.Count > 0 )
      {
        panelProps.Controls[0].Size = panelProps.ClientSize;
      }
    }



    private void contextMenuAssets_Opening( object sender, CancelEventArgs e )
    {
      contextMenuAssets.Items.Clear();  

      if ( ( Project.m_ContextNode == null )
      ||   ( Project.m_ContextNode.Level <= 2 ) )
      {
        e.Cancel = true;
        return;
      }

      if ( ( Project.m_ContextNode != null )
      &&   ( Project.m_CurrentItem != null )
      &&   ( Project.m_CurrentItem.Type == AssetType.GUI_COMPONENT ) )
      {
        var node = Project.m_CurrentItem.m_Node;
        if ( node.PrevNode != null )
        {
          contextMenuAssets.Items.Add( "Move Up" );
        }
        if ( node.NextNode != null )
        {
          contextMenuAssets.Items.Add( "Move Down" );
        }
      }
    }


  }
}
