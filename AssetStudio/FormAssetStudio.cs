using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using AssetStudio.Editor;
using WeifenLuo.WinFormsUI.Docking;
using GR.Memory;
using Xtreme;
using System.Text.RegularExpressions;
using AssetStudio.PropertyGrid;

namespace AssetStudio
{
  public partial class FormAssetStudio : Form, IMessageFilter
  {
    [DllImport( "user32.dll" )]
    private static extern IntPtr WindowFromPoint( Point pt );

    [DllImport( "user32.dll" )]
    private static extern IntPtr SendMessage( IntPtr hWnd, int msg, IntPtr wp, IntPtr lp );



    private List<string>            m_MRU = new List<string>();

    public Xtreme.XMRenderer        Renderer = null;
    public Xtreme.XMFont            m_DefaultFont = null;
    public DXPanel                  PanelView = null;
    public PanelAssets              PanelAssets = null;
    public TileBrowser              TileSetBrowser = null;

    private System.Diagnostics.Stopwatch  m_Watch = new System.Diagnostics.Stopwatch();
    public Assets.Item              ActiveDisplayedItem = null;



    public AssetProject ActiveProject
    {
      get
      {
        if ( PanelAssets.tabProjects.TabCount == 0 )
        {
          return null;
        }
        return (AssetProject)PanelAssets.tabProjects.SelectedTab.Tag;
      }
    }



    public List<AssetProject> AllProjects
    {
      get
      {
        var list = new List<AssetProject>();
        foreach ( TabPage tab in PanelAssets.tabProjects.TabPages )
        {
          list.Add( (AssetProject)tab.Tag );
        }
        return list;
      }
    }



    public FormAssetStudio()
    {
      InitializeComponent();
      PanelView = new DXPanel();

      panelMain.Theme = new VS2005Theme();

      Application.AddMessageFilter( this );
    }



    public bool PreFilterMessage( ref Message m )
    {
      if ( m.Msg == 0x20a )
      {
        // WM_MOUSEWHEEL, find the control at screen position m.LParam
        Point pos = new Point( m.LParam.ToInt32() & 0xffff, m.LParam.ToInt32() >> 16 );

        IntPtr hWnd = WindowFromPoint( pos );

        if ( ( hWnd != IntPtr.Zero )
        && ( hWnd != m.HWnd )
        && ( Control.FromHandle( hWnd ) != null ) )
        {
          SendMessage( hWnd, m.Msg, m.WParam, m.LParam );
          return true;
        }
      }
      return false;
    }



    private void UpdateMenuMRU()
    {
      int     indexTop = fileToolStripMenuItem.DropDownItems.IndexOf( toolStripSeparatorAboveMRU );
      int     index = fileToolStripMenuItem.DropDownItems.IndexOf( toolStripSeparatorBelowMRU );
      while ( indexTop + 1 < index )
      {
        fileToolStripMenuItem.DropDownItems[index - 1].Click -= menuMRUItem_Click;
        fileToolStripMenuItem.DropDownItems.RemoveAt( index - 1 );
        index = fileToolStripMenuItem.DropDownItems.IndexOf( toolStripSeparatorBelowMRU );
      }
      foreach ( string entry in m_MRU )
      {
        ToolStripMenuItem   menuItem = new ToolStripMenuItem( entry );
        menuItem.Click += new EventHandler( menuMRUItem_Click );
        fileToolStripMenuItem.DropDownItems.Insert( index, menuItem );
        ++index;
      }

    }



    void menuMRUItem_Click( object sender, EventArgs e )
    {
      OpenProject( sender.ToString() );
    }



    private void OpenProject( string Filename )
    {
      var page              = new TabPage();
      var project           = new AssetProject( this );
      var formProject       = new FormProject( project );
      formProject.TopLevel = false;
      page.Size = PanelAssets.tabProjects.ClientSize;
      formProject.Size = page.ClientSize;
      page.Controls.Add( formProject );
      formProject.Visible = true;
      page.Tag = project;
      project.TabPage = page;

      project.GUIManager.NoFontDefinedFallbackFont = new DecentForms.FontX( m_DefaultFont );

      formProject.OpenProject( Filename );

      PanelAssets.tabProjects.TabPages.Add( page );
      PanelAssets.tabProjects.SelectedIndex = PanelAssets.tabProjects.TabCount - 1;

      UpdateCaption();
      OnActiveProjectChanged();
    }



    public static string GetEnumDescription( Enum value )
    {
      var fi = value.GetType().GetField( value.ToString() );
      var attributes = (DescriptionAttribute[])fi.GetCustomAttributes( typeof( DescriptionAttribute ), false );
      if ( attributes.Length > 0 )
      {
        return attributes[0].Description;
      }
      return "";
    }



    private void toolStripBtnNewAsset_Click( object sender, EventArgs e )
    {
      if ( ActiveProject == null )
      {
        return;
      }

      FormChooseAsset   formChoose = new FormChooseAsset();

      if ( formChoose.ShowDialog() == DialogResult.OK )
      {
        var item = CreateAsset( formChoose.Asset, "New " + GetEnumDescription( formChoose.Asset ) );

        ActiveProject.AssetTree.SelectedNode = item.m_Node;
      }
    }



    private Assets.Item CreateAsset( AssetType Asset, string Description )
    {
      Assets.Item AItem = ActiveProject.CreateAsset( Asset, Description );
      if ( AItem != null )
      {
        System.Windows.Forms.TreeNode   GroupNode = null;
        if ( ActiveProject.Items[Asset].Assets.Count == 1 )
        {
          // item group was created new
          GroupNode = ActiveProject.AssetTree.Nodes[0].Nodes.Add( FormAssetStudio.GetEnumDescription( Asset ) );
          ActiveProject.Items[Asset].Node = GroupNode;
          GroupNode.Tag = Asset;
          ActiveProject.AssetTree.Nodes[0].Expand();
        }
        else
        {
          GroupNode = ActiveProject.Items[Asset].Node;
        }
        AItem.m_Node = GroupNode.Nodes.Add( AItem.Name );
        AItem.m_Node.Tag = AItem;

        return AItem;
      }
      return null;
    }



    private void exitToolStripMenuItem_Click( object sender, EventArgs e )
    {
      Close();
    }



    private void Clear()
    {
      Text = "Asset Studio";
    }



    private void openToolStripMenuItem_Click( object sender, EventArgs e )
    {
      OpenProject();
    }



    private void toolStripBtnOpenProject_Click( object sender, EventArgs e )
    {
      OpenProject();
    }



    private void OpenProject()
    {
      OpenFileDialog    openFile = new OpenFileDialog();
      openFile.Filter = "Asset Project Files|*.AssetProject|All Files|*.*";
      if ( openFile.ShowDialog() == DialogResult.OK )
      {
        OpenProject( openFile.FileName );
      }
    }



    private void toolStripBtnSave_Click( object sender, EventArgs e )
    {
      if ( ActiveProject != null )
      {
        ActiveProject.SaveProject();
      }
    }



    private void saveToolStripMenuItem_Click( object sender, EventArgs e )
    {
      if ( ActiveProject != null )
      {
        ActiveProject.SaveProject();
      }
    }



    private void saveasToolStripMenuItem_Click( object sender, EventArgs e )
    {
      if ( ActiveProject != null )
      {
        ActiveProject.SaveProjectAs();
      }
    }



    public void UpdateInMRU( string Filename )
    {
      for ( int i = 0; i < m_MRU.Count; ++i )
      {
        if ( m_MRU[i] == Filename )
        {
          if ( i > 0 )
          {
            m_MRU.RemoveAt( i );
            m_MRU.Insert( 0, Filename );
            SaveMRU();
            UpdateMenuMRU();
          }
          return;
        }
      }
      m_MRU.Insert( 0, Filename );
      if ( m_MRU.Count > 4 )
      {
        m_MRU.RemoveAt( 4 );
      }
      SaveMRU();
      UpdateMenuMRU();
    }



    public void RemoveFromMRU( string Filename )
    {
      for ( int i = 0; i < m_MRU.Count; ++i )
      {
        if ( m_MRU[i] == Filename )
        {
          m_MRU.RemoveAt( i );
          SaveMRU();
          UpdateMenuMRU();
          return;
        }
      }
    }



    private void ReadMRU()
    {
      m_MRU.Clear();

      Microsoft.Win32.RegistryKey   Key = Application.UserAppDataRegistry.OpenSubKey( "MRU.File" );
      if ( Key != null )
      {
        for ( int i = 1; i <= 4; ++i )
        {
          if ( Key != null )
          {
            object value = Key.GetValue( i.ToString() );
            if ( value != null )
            {
              m_MRU.Add( value.ToString() );
            }
          }
        }
        Key.Close();
      }
    }



    private void SaveMRU()
    {
      Microsoft.Win32.RegistryKey   Key = Application.UserAppDataRegistry.OpenSubKey( "MRU.File", true );
      if ( Key == null )
      {
        Key = Application.UserAppDataRegistry.CreateSubKey( "MRU.File" );
      }
      if ( Key != null )
      {
        for ( int i = 1; i <= 4; ++i )
        {
          if ( Key.GetValue( i.ToString() ) != null )
          {
            Key.DeleteValue( i.ToString() );
          }
        }

        for ( int i = 0; i < m_MRU.Count; ++i )
        {
          Key.SetValue( ( i + 1 ).ToString(), m_MRU[i] );
        }
        Key.Close();
      }
    }



    public string AssetHierarchyToXML( TreeNode Node )
    {
      if ( Node.Level < 2 )
      {
        return "";
      }
      Assets.Item AItem = (Assets.Item)Node.Tag;

      GR.Strings.XMLElement  xmlItemContainer = new GR.Strings.XMLElement( "ClipboardContainer" );
      xmlItemContainer.AddAttribute( "Type", AssetProject.EnumDesc( AItem.Type ) );
      xmlItemContainer.AddAttribute( "Node.Level", Node.Level.ToString() );
      xmlItemContainer.AddChild( AItem.ToXML() );

      GR.Strings.XMLParser    xmlParser = new GR.Strings.XMLParser();
      xmlParser.AddChild( xmlItemContainer );
      return xmlParser.ToText();
    }



    private void toolStripBtnCopy_Click( object sender, EventArgs e )
    {
      if ( ActiveProject != null )
      {
        ActiveProject.ProjectForm.CopyItemInTree();
      }
    }



    private void toolStripBtnRefresh_Click( object sender, EventArgs e )
    {
      if ( ActiveProject != null )
      {
        ActiveProject.RefreshAssets();
        ActiveProject.Invalidate();
      }
    }



    public void StatusInfo( string text )
    {
      statusLabelFunctionInfo.Text = text;
    }



    public void StatusDetails( string text )
    {
      statusLabelFunctionDetails.Text = text;
    }



    private void FormAssetStudio_FormClosing( object sender, FormClosingEventArgs e )
    {
      foreach ( var project in AllProjects )
      {
        if ( project.Modified )
        {
          DialogResult  result = MessageBox.Show( $"There are unsaved changes in {project.Name}. Do you want to save them now?", "Save changes?", MessageBoxButtons.YesNoCancel );
          if ( result == DialogResult.Cancel )
          {
            e.Cancel = true;
            return;
          }
          if ( result == DialogResult.Yes )
          {
            project.SaveProject();
          }
        }
      }
      ToolStripManager.SaveSettings( this );

      Properties.Settings.Default.WindowGeometry = GR.Forms.WindowStateManager.GeometryToString( this );
      Properties.Settings.Default.Save();
    }



    private void toolStripBtnCreateDialog_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "Dialog", "New Dialog" );
    }



    private void toolStripBtnCreateScreen_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "Screen", "New Screen" );
    }



    private void toolStripBtnCreateLabel_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "Label", "New Label" );
    }



    private void toolStripBtnCreateEdit_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "Edit", "New Edit" );
    }



    private void toolStripBtnCreateButton_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "Button", "New Button" );
    }



    private void toolStripBtnCreateCheckbox_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "Checkbox", "New Checkbox" );
    }



    private void toolStripBtnCreateRadioButton_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "RadioButton", "New Radio Button" );
    }



    private void toolStripBtnCreateTree_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "TreeControl", "New Tree Control" );
    }



    private void toolStripBtnCreateListBox_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "Listbox", "New Listbox" );
    }



    private void toolStripBtnCreateImageListBox_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "ImageList", "New ImageList" );
    }



    private void toolStripBtnCreateListView_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "ListControl", "New ListControl" );
    }



    private void toolStripBtnCreateSlider_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "Slider", "New Slider" );
    }



    private void toolStripBtnCreateScrollbar_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "Scrollbar", "New Scrollbar" );
    }



    private void toolStripBtnCreateImage_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "Image", "New Image" );
    }



    private void toolStripBtnCreateCombo_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "Combobox", "New Combobox" );
    }



    public void InvalidateAssetPreview()
    {
      ActiveProject.Invalidate();
    }



    private void toolStripBtnTileMode_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem is Assets.LayeredTileMap )
      {
        toolStripBtnBrushMode.Checked = false;
        toolStripBtnObjectMode.Checked = false;
        Assets.LayeredTileMap   layerMap = (Assets.LayeredTileMap)ActiveProject.m_CurrentItem;
        layerMap.ToolStripButtonPushed( Assets.LayeredTileMap.ToolStripEffect.MODE_SET );
      }
    }



    private void toolStripBtnBrushMode_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem is Assets.LayeredTileMap )
      {
        toolStripBtnTileMode.Checked = false;
        toolStripBtnObjectMode.Checked = false;
        Assets.LayeredTileMap   layerMap = (Assets.LayeredTileMap)ActiveProject.m_CurrentItem;
        layerMap.ToolStripButtonPushed( Assets.LayeredTileMap.ToolStripEffect.MODE_BRUSH );
      }
    }



    private void toolStripBtnObjectMode_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem is Assets.LayeredTileMap )
      {
        toolStripBtnTileMode.Checked = false;
        toolStripBtnBrushMode.Checked = false;
        Assets.LayeredTileMap   layerMap = (Assets.LayeredTileMap)ActiveProject.m_CurrentItem;
        layerMap.ToolStripButtonPushed( Assets.LayeredTileMap.ToolStripEffect.MODE_OBJECTS );
      }
    }



    private void toolStripBtnLayerObjects_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem is Assets.LayeredTileMap )
      {
        Assets.LayeredTileMap layerMap = (Assets.LayeredTileMap)ActiveProject.m_CurrentItem;
        layerMap.ToolStripButtonPushed( Assets.LayeredTileMap.ToolStripEffect.LAYER_OBJECTS );
      }
    }



    private void toolStripBtnMapScripts_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem is Assets.LayeredTileMap )
      {
        Assets.LayeredTileMap layerMap = (Assets.LayeredTileMap)ActiveProject.m_CurrentItem;
        layerMap.ToolStripButtonPushed( Assets.LayeredTileMap.ToolStripEffect.MAP_SCRIPTS );
      }
    }



    private void toolStripBtnMapRegions_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem is Assets.LayeredTileMap )
      {
        Assets.LayeredTileMap layerMap = (Assets.LayeredTileMap)ActiveProject.m_CurrentItem;
        layerMap.ToolStripButtonPushed( Assets.LayeredTileMap.ToolStripEffect.MAP_REGIONS );
      }
    }



    private void toolStripBtnMapTrigger_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem is Assets.LayeredTileMap )
      {
        Assets.LayeredTileMap layerMap = (Assets.LayeredTileMap)ActiveProject.m_CurrentItem;
        layerMap.ToolStripButtonPushed( Assets.LayeredTileMap.ToolStripEffect.MAP_TRIGGER );
      }
    }



    private void toolStripBtnObjectSnap_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem is Assets.LayeredTileMap )
      {
        Assets.LayeredTileMap layerMap = (Assets.LayeredTileMap)ActiveProject.m_CurrentItem;
        layerMap.ToolStripButtonPushed( Assets.LayeredTileMap.ToolStripEffect.MAP_SNAP_OBJECTS );
      }
    }



    private void toolStripBtnLayoutCenterHorz_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem is Assets.GUIElement )
      {
        Assets.GUIElement guiElement = (Assets.GUIElement)ActiveProject.m_CurrentItem;
        guiElement.ToolStripButtonPushed( Assets.GUIElement.ToolStripEffect.LAYOUT_CENTER_HORZ );
      }
    }



    private void toolStripBtnLayoutCenterVert_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem is Assets.GUIElement )
      {
        Assets.GUIElement guiElement = (Assets.GUIElement)ActiveProject.m_CurrentItem;
        guiElement.ToolStripButtonPushed( Assets.GUIElement.ToolStripEffect.LAYOUT_CENTER_VERT );
      }
    }



    private void toolStripBtnLayoutCenterBoth_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem is Assets.GUIElement )
      {
        Assets.GUIElement guiElement = (Assets.GUIElement)ActiveProject.m_CurrentItem;
        guiElement.ToolStripButtonPushed( Assets.GUIElement.ToolStripEffect.LAYOUT_CENTER_BOTH );
      }
    }



    private void toolStripBtnZoomOut_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem != null )
      {
        ActiveProject.m_CurrentItem.ZoomOut();
      }
    }



    private void toolStripBtnZoomIn_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem != null )
      {
        ActiveProject.m_CurrentItem.ZoomIn();
      }
    }



    private void autoSectionsFromImageToolStripMenuItem_Click( object sender, EventArgs e )
    {
      ActiveProject.AutoSectionsFromImage();
    }



    private void FormAssetStudio_Load( object sender, EventArgs e )
    {
      ReadMRU();

      UpdateMenuMRU();

      GR.Forms.WindowStateManager.GeometryFromString( Properties.Settings.Default.WindowGeometry, this );

      // comment this line once when new buttons do not appear at in the middle of the toolbar, but at the end of the toolbar
      ToolStripManager.LoadSettings( this );
      toolStripAsset.Visible = false;
      toolStripTextbase.Visible = false;
      toolStripLayeredMap.Visible = false;

      PanelAssets = new PanelAssets();
      PanelAssets.MainForm = this;
      PanelAssets.Show( panelMain );

      PanelView.MainForm = this;
      PanelView.IsMdiContainer = false;

      PanelView.Paint += new System.Windows.Forms.PaintEventHandler( this.panelView_Paint );
      PanelView.MouseClick += new System.Windows.Forms.MouseEventHandler( this.panelView_MouseClick );
      PanelView.MouseDown += new System.Windows.Forms.MouseEventHandler( this.panelView_MouseDown );
      PanelView.MouseMove += new System.Windows.Forms.MouseEventHandler( this.panelView_MouseMove );
      PanelView.MouseUp += new System.Windows.Forms.MouseEventHandler( this.panelView_MouseUp );
      PanelView.MouseWheel += new System.Windows.Forms.MouseEventHandler( this.panelView_MouseWheel );
      PanelView.Resize += new System.EventHandler( this.panelView_Resize );

      PanelView.KeyDown += new KeyEventHandler( panelView_KeyDown );
      PanelView.KeyUp += panelView_KeyUp;

      Renderer = new Xtreme.XMRenderer();
      Renderer.InitFromFile( "dx8renderer.dll" );

      System.IntPtr   handle = new IntPtr( PanelView.Handle.ToInt32() );
      if ( !Renderer.Initialize( PanelView.ClientRectangle.Width, PanelView.ClientRectangle.Height, 32, handle, 0 ) )
      {
        Renderer = null;
        System.Windows.Forms.MessageBox.Show( "Init failed" );
        return;
      }

      m_DefaultFont = Renderer.LoadFont( "Arial14.igf" );

      int     x = PanelAssets.tabProjects.Location.X + PanelAssets.tabProjects.Width;

      PanelView.Show( panelMain, DockState.Document );
      //PanelView.Location  = new Point( x, PanelAssets.tabProjects.Location.Y );
      //PanelView.Size      = new Size( ClientSize.Width - x, PanelAssets.tabProjects.ClientSize.Height );

      //Controls.Add( PanelView );
      //PanelView.Visible = true;

      timerDisplay.Start();
      m_Watch.Start();

      OnActiveProjectChanged();
    }



    private void trstColorPickerToolStripMenuItem_Click( object sender, EventArgs e )
    {
      ColorPicker   picker = new ColorPicker();

      picker.ShowDialog();
    }



    private void toolStripBtnZoomOutGlobal_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_GlobalZoomBy1024 < 65536 )
      {
        ActiveProject.m_GlobalZoomBy1024 *= 2;
        if ( ActiveProject.m_CurrentItem != null )
        {
          ActiveProject.ProjectForm.ReadjustPanelScrollbars();
          ActiveProject.m_CurrentItem.Invalidate();
        }
      }
    }



    private void toolStripBtnZoomInGlobal_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_GlobalZoomBy1024 >= 2 )
      {
        ActiveProject.m_GlobalZoomBy1024 /= 2;
        if ( ActiveProject.m_CurrentItem != null )
        {
          ActiveProject.ProjectForm.ReadjustPanelScrollbars();
          ActiveProject.m_CurrentItem.Invalidate();
        }
      }
    }



    private void toolStripBtnPathEditor_Click( object sender, EventArgs e )
    {
      if ( ActiveProject?.m_CurrentItem is Assets.LayeredTileMap )
      {
        Assets.LayeredTileMap layerMap = (Assets.LayeredTileMap) ActiveProject.m_CurrentItem;
        layerMap.ToolStripButtonPushed( Assets.LayeredTileMap.ToolStripEffect.MAP_PATHS );
      }
    }



    private void importXMLTiledMapToolStripMenuItem_Click( object sender, EventArgs e )
    {
      if ( ActiveProject == null )
      {
        return;
      }

      string    content = Clipboard.GetText();

      var xml = new GR.Strings.XMLParser();

      xml.Parse( content );

      var xmlImages = xml.FindByTypeRecursive( "TileSets" );
      int   imageIndex = 0;
      if ( xmlImages != null )
      {
        foreach ( var xmlImage in xmlImages )
        {
          var item =  ActiveProject.CreateAsset( AssetType.IMAGE, "Image" + imageIndex.ToString() );

          var image = (Assets.Image)item;
          image.Filename = xmlImage.Attribute( "Image" );
          image.Colorkey = 0xffff00ff;

          ++imageIndex;
        }
      }
      var xmlTemplates = xml.FindByTypeRecursive( "KnownObjects" );
      if ( xmlTemplates != null )
      {
        foreach ( var xmlTemplate in xmlTemplates )
        {
          var item = (Assets.ParameterTable) ActiveProject.CreateAsset( AssetType.PARAMETER_TABLE, xmlTemplate.Attribute( "Name" ) );

          item.Values.Add( "Bounds.Left", xmlTemplate.Attribute( "CollisionX" ) );
          item.Values.Add( "Bounds.Top", xmlTemplate.Attribute( "CollisionY" ) );
          item.Values.Add( "Bounds.W", xmlTemplate.Attribute( "CollisionW" ) );
          item.Values.Add( "Bounds.H", xmlTemplate.Attribute( "CollisionH" ) );
          if ( xmlTemplate.HasAttribute( "Animation" ) )
          {
            item.Values.Add( "Animation", xmlTemplate.Attribute( "Animation" ) );
          }
          if ( xmlTemplate.HasAttribute( "Floating" ) )
          {
            item.Values.Add( "Floating", "Yes" );
          }
          if ( xmlTemplate.HasAttribute( "AlignHCenter" ) )
          {
            item.Values.Add( "AlignHCenter", "1" );
          }
          if ( xmlTemplate.HasAttribute( "AlignHRight" ) )
          {
            item.Values.Add( "AlignHRight", "1" );
          }
          if ( xmlTemplate.HasAttribute( "AlignVCenter" ) )
          {
            item.Values.Add( "AlignVCenter", "1" );
          }
          if ( xmlTemplate.HasAttribute( "AlignVBottom" ) )
          {
            item.Values.Add( "AlignVBottom", "1" );
          }
          if ( xmlTemplate.HasAttribute( "Platform" ) )
          {
            item.Values.Add( "Platform", "1" );
          }
          if ( xmlTemplate.HasAttribute( "NoCollision" ) )
          {
            item.Values.Add( "NoCollision", "1" );
          }
          if ( xmlTemplate.HasAttribute( "Decoration" ) )
          {
            item.Values.Add( "Decoration", "1" );
          }
        }
      }

      var xmlCImages = xml.FindByTypeRecursive( "CollisionTileSets" );
      imageIndex = 0;
      if ( xmlCImages != null )
      {
        foreach ( var xmlImage in xmlCImages )
        {
          var item = ActiveProject.CreateAsset( AssetType.IMAGE, "CollisionImage" + imageIndex.ToString() );

          var image = (Assets.Image)item;
          image.Filename = xmlImage.Attribute( "Image" );
          image.Colorkey = 0xff000000;

          ++imageIndex;
        }
      }
      var tileset = (Assets.Tileset)ActiveProject.CreateAsset( AssetType.TILESET, "Tiles" );
      var collisionTileset = (Assets.Tileset)ActiveProject.CreateAsset( AssetType.TILESET, "CollisionTiles" );

      var xmlTiles = xml.FindByTypeRecursive( "Tiles" );
      int tileIndex = 0;
      if ( xmlTiles != null )
      {
        foreach ( var xmlTile in xmlTiles )
        {
          var tile = (Assets.ImageSection)ActiveProject.CreateAsset( AssetType.IMAGE_SECTION, "Tile." + ( tileIndex + 1 ).ToString() );

          tile.AssetImageName = "Image" + GR.Convert.ToI32( xmlTile.Attribute( "Tileset" ) ).ToString();
          tile.AssetImage = (Assets.Image)ActiveProject.FindAsset( AssetType.IMAGE, tile.AssetImageName );
          tile.Section = new Xtreme.XMTextureSection();
          tile.Section.m_XOffset = GR.Convert.ToI32( xmlTile.Attribute( "X" ) );
          tile.Section.m_YOffset = GR.Convert.ToI32( xmlTile.Attribute( "Y" ) );
          tile.Section.m_Width = GR.Convert.ToI32( xmlTile.Attribute( "W" ) );
          tile.Section.m_Height = GR.Convert.ToI32( xmlTile.Attribute( "H" ) );
          ++tileIndex;

          var tileInfo = new Assets.Tileset.TileInfo();
          tileInfo.Section = tile.Name;
          //tileInfo.CollisionTileIndex = 
          tileset.Tiles.Add( tileInfo );
        }
      }
      xmlTiles = xml.FindByTypeRecursive( "CollisionTiles" );
      tileIndex = 0;
      if ( xmlTiles != null )
      {
        foreach ( var xmlTile in xmlTiles )
        {
          var tile = (Assets.ImageSection)ActiveProject.CreateAsset( AssetType.IMAGE_SECTION, "CollisionTile." + ( tileIndex + 1 ).ToString() );

          tile.AssetImageName = "CollisionImage" + GR.Convert.ToI32( xmlTile.Attribute( "Tileset" ) ).ToString();
          tile.AssetImage = (Assets.Image)ActiveProject.FindAsset( AssetType.IMAGE, tile.AssetImageName );
          tile.Section = new Xtreme.XMTextureSection();
          tile.Section.m_XOffset = GR.Convert.ToI32( xmlTile.Attribute( "X" ) );
          tile.Section.m_YOffset = GR.Convert.ToI32( xmlTile.Attribute( "Y" ) );
          tile.Section.m_Width = GR.Convert.ToI32( xmlTile.Attribute( "W" ) );
          tile.Section.m_Height = GR.Convert.ToI32( xmlTile.Attribute( "H" ) );
          ++tileIndex;

          var tileInfo = new Assets.Tileset.TileInfo();
          tileInfo.Section = tile.Name;
          //tileInfo.CollisionTileIndex = 
          collisionTileset.Tiles.Add( tileInfo );
        }
      }

      var xmlAnimations = xml.FindByTypeRecursive( "Animations" );
      if ( xmlAnimations != null )
      {
        foreach ( var xmlAnim in xmlAnimations )
        {
          var anim = (Assets.Animation)ActiveProject.CreateAsset( AssetType.ANIMATION, xmlAnim.Attribute( "Name" ) );
          anim.Name = xmlAnim.Attribute( "Name" );

          foreach ( var xmlFrame in xmlAnim )
          {
            var frame = new Assets.Animation.Frame();
            frame.Image = "Tile." + ( GR.Convert.ToI32( xmlFrame.Attribute( "Image" ) ) + 1 ).ToString();
            frame.Length = (int)( GR.Convert.ToF32( xmlFrame.Attribute( "Length" ) ) * 1000.0f );
            anim.Frames.Add( frame );
          }
        }
      }

      foreach ( var xmlMap in xml.FindByType( "xmlmap" ) )
      {
        if ( xmlMap.Type == "Map" )
        {
          var map = (Assets.LayeredTileMap)ActiveProject.CreateAsset( AssetType.LAYEREDTILEMAP, xmlMap.Attribute( "Name" ) );

          var xmlPaths = xmlMap.FindByTypeRecursive( "Paths" );
          if ( xmlPaths != null )
          {
            foreach ( var xmlPath in xmlPaths )
            {
              var path = new Assets.MapContent.MovementPath();

              path.Name = xmlPath.Attribute( "Name" );

              foreach ( var xmlPathStep in xmlPath )
              {
                var step = new Assets.MapContent.MovementPath.Step();
                step.FrameLength = GR.Convert.ToF32( xmlPathStep.Attribute( "Duration" ) );
                if ( xmlPathStep.Attribute( "Type" ) == "Relative" )
                {
                  step.Type = Assets.MapContent.MovementPath.Type.RELATIVE;
                }
                else
                {
                  step.Type = Assets.MapContent.MovementPath.Type.ABSOLUTE;
                }

                step.StartPos.X = GR.Convert.ToF32( xmlPathStep.Attribute( "StartX" ) );
                step.StartPos.Y = GR.Convert.ToF32( xmlPathStep.Attribute( "StartY" ) );
                step.StartPos.Z = GR.Convert.ToF32( xmlPathStep.Attribute( "StartZ" ) );
                path.Steps.Add( step );
              }
              map.m_MovementPaths.Add( path.Name, path );
            }
          }
          var xmlEDs = xmlMap.FindByTypeRecursive( "ExtraDatas" );
          if ( xmlEDs != null )
          {
            foreach ( var xmlED in xmlEDs )
            {
              var ed = new Assets.MapContent.ExtraData();
              ed.ID = GR.Convert.ToI32( xmlED.Attribute( "ID" ) );
              ed.Param1 = GR.Convert.ToI32( xmlED.Attribute( "Param1" ) );
              ed.Param2 = GR.Convert.ToI32( xmlED.Attribute( "Param2" ) );
              ed.Param3 = GR.Convert.ToI32( xmlED.Attribute( "Param3" ) );
              ed.Param4 = GR.Convert.ToI32( xmlED.Attribute( "Param4" ) );
              ed.Param = xmlED.Content;

              switch ( xmlED.Attribute( "Type" ) )
              {
                case "":
                  ed.ExtraDataType = Assets.MapContent.ExtraData.Type.UNKNOWN;
                  break;
                case "Path":
                  ed.ExtraDataType = Assets.MapContent.ExtraData.Type.PATH;
                  break;
                case "Script":
                  ed.ExtraDataType = Assets.MapContent.ExtraData.Type.SCRIPT;
                  break;
              }
              map.m_ExtraData.Add( ed.ID, ed );
            }
          }

          foreach ( var xmlLayer in xmlMap )
          {
            var newLayer = new Layers.TileLayer();
            map.AddLayer( newLayer );

            newLayer.Resize( GR.Convert.ToI32( xmlLayer.Attribute( "Width" ) ), GR.Convert.ToI32( xmlLayer.Attribute( "Height" ) ) );
            newLayer.Name = xmlLayer.Attribute( "Name" );
            if ( xmlLayer.HasAttribute( "TileSpacingX" ) )
            {
              newLayer.TileSpacingX = GR.Convert.ToI32( xmlLayer.Attribute( "TileSpacingX" ) );
            }
            if ( xmlLayer.HasAttribute( "TileSpacingY" ) )
            {
              newLayer.TileSpacingY = GR.Convert.ToI32( xmlLayer.Attribute( "TileSpacingY" ) );
            }
            if ( newLayer.Name == "Collision" )
            {
              newLayer.Tileset = "CollisionTiles";
            }
            else
            {
              newLayer.Tileset = "Tiles";
            }
            foreach ( var xmlChild in xmlLayer )
            {
              if ( xmlChild.Type == "Data" )
              {
                var data = new GR.Memory.ByteBuffer( xmlChild.Content.Trim() );

                newLayer.FromData( data );
              }
              else if ( xmlChild.Type == "Object" )
              {
                var objInfo = newLayer.AddObject( xmlChild.Attribute( "Type" ), (int)( GR.Convert.ToF32( xmlChild.Attribute( "X" ) ) ), (int)( GR.Convert.ToF32( xmlChild.Attribute( "Y" ) ) ) );
                objInfo.ExtraDataID = GR.Convert.ToI32( xmlChild.Attribute( "ExtraDataID" ) );
              }
            }
          }
        }
      }
      ActiveProject.RefreshAssets();
    }



    private void toolStripBtnToggleCollisionLayer_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem is Assets.LayeredTileMap )
      {
        var map = ActiveProject.m_CurrentItem as Assets.LayeredTileMap;
        var mapProps = ActiveProject.m_CurrentProps as AssetProps.LayeredTileMapProps;

        int layerIndex = 0;
        foreach ( var layer in map.m_Layers )
        {
          if ( layer.Type == Layers.LayerType.COLLISION )
          {
            layer.Visible = !layer.Visible;

            mapProps.listLayers.Items[layerIndex].SubItems[(int)AssetProps.LayeredTileMapProps.ColumnIndex.VISIBLE].Text = layer.Visible ? "X" : "";
          }
          ++layerIndex;
        }
        map.Modified = true;
        map.Invalidate();
      }
    }



    private void toolStripBtnObjectProperties_Click( object sender, EventArgs e )
    {
      if ( ActiveProject.m_CurrentItem is Assets.LayeredTileMap )
      {
        Assets.LayeredTileMap layerMap = (Assets.LayeredTileMap)ActiveProject.m_CurrentItem;
        layerMap.ToolStripButtonPushed( Assets.LayeredTileMap.ToolStripEffect.LAYER_OBJECT );
      }
    }



    private void newToolStripMenuItem_Click( object sender, EventArgs e )
    {
      Clear();

      var page = new TabPage();

      page.Text = "*";

      var project = new AssetProject( this );
      var formProject = new FormProject( project );
      formProject.TopLevel = false;
      page.ClientSize = PanelAssets.tabProjects.ClientSize;
      formProject.Size = page.ClientSize;
      page.Controls.Add( formProject );
      formProject.Visible = true;
      page.Tag = project;
      project.TabPage = page;

      PanelAssets.tabProjects.TabPages.Add( page );
    }



    private void closeToolStripMenuItem_Click( object sender, EventArgs e )
    {
      if ( ActiveProject != null )
      {
        CloseProject( ActiveProject );
      }
      closeToolStripMenuItem.Enabled = false;
    }



    public void UpdateCaption()
    {
      if ( PanelAssets.tabProjects.SelectedIndex == -1 )
      {
        Text = "Asset Studio";
      }
      else
      {
        Text = "Asset Studio - " + ActiveProject.Name;
        if ( ActiveProject.Modified )
        {
          Text += " *";
        }
      }
    }



    private void panelView_Paint( object sender, PaintEventArgs e )
    {
      var project = ActiveProject;
      if ( ( project == null )
      || ( project.m_CurrentDisplayType == AssetDisplayType.NONE ) )
      {
        e.Graphics.FillRectangle( new SolidBrush( SystemColors.AppWorkspace ), e.ClipRectangle );
        return;
      }
      if ( project.m_CurrentDisplayType != AssetDisplayType.ACCELLERATED )
      {
        return;
      }
      if ( ( Renderer == null )
      || ( !Renderer.BeginScene() ) )
      {
        return;
      }
      Renderer.Clear( true, true );
      Renderer.SetState( Xtreme.RenderState.RS_LIGHTING, Xtreme.RenderStateValue.RSV_DISABLE );
      Renderer.SetState( Xtreme.RenderState.RS_MAGFILTER, Xtreme.RenderStateValue.RSV_FILTER_POINT );
      Renderer.SetState( Xtreme.RenderState.RS_MINFILTER, Xtreme.RenderStateValue.RSV_FILTER_POINT );
      Renderer.SetState( Xtreme.RenderState.RS_MIPFILTER, Xtreme.RenderStateValue.RSV_FILTER_POINT );

      if ( project.m_CurrentItem != null )
      {
        Xtreme.XMMatrix matWorld = new Xtreme.XMMatrix().Identity();
        matWorld = new Xtreme.XMMatrix().Scaling( 1024.0f / project.m_CurrentItem.RenderZoomBy1024, 1024.0f / project.m_CurrentItem.RenderZoomBy1024, 1.0f );
        Xtreme.XMMatrix matProjection = new Xtreme.XMMatrix().OrthoLH( (float)Renderer.Width, (float)Renderer.Height, 0.01f, 100.0f );
        Xtreme.XMMatrix matView = new Xtreme.XMMatrix().LookAtLH( new GR.Math.Vector( (float)Renderer.Width * 0.5f, (float)Renderer.Height * 0.5f, 10.0f ),
                                                                      new GR.Math.Vector( (float)Renderer.Width * 0.5f, (float)Renderer.Height * 0.5f, 0 ),
                                                                      new GR.Math.Vector( 0, -1, 0 ) );
        Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, matWorld );
        Renderer.SetTransform( Xtreme.TransformType.TT_VIEW, matView );
        Renderer.SetTransform( Xtreme.TransformType.TT_PROJECTION, matProjection );

        RenderContext context = new RenderContext();

        context.RenderZoomBy1024 = project.m_CurrentItem.RenderZoomBy1024;
        context.Renderer = Renderer;
        context.Font = m_DefaultFont;

        project.m_CurrentItem.Display( context, matWorld );
      }
      Renderer.EndScene();
      Renderer.PresentScene();
    }



    private void panelView_Resize( object sender, EventArgs e )
    {
      if ( Renderer != null )
      {
        Renderer.OnSurfaceResized();
      }
      if ( ActiveProject?.m_CurrentItem != null )
      {
        ActiveProject.ProjectForm.ReadjustPanelScrollbars();
      }
    }



    void panelView_KeyUp( object sender, KeyEventArgs e )
    {
      if ( ActiveProject?.m_CurrentItem != null )
      {
        ActiveProject.m_CurrentItem.OnKeyUp( e );
      }
    }



    public void panelView_KeyDown( object sender, KeyEventArgs e )
    {
      if ( ActiveProject?.m_CurrentItem != null )
      {
        var currentItem = ActiveProject.m_CurrentItem;

        currentItem.OnKeyDown( e );
        if ( !e.Handled )
        {
          if ( e.KeyCode == Keys.Delete )
          {
            DeleteItemByNode( ActiveProject.m_CurrentItem.m_Node );
          }
          else if ( e.KeyData == (Keys)( Keys.Control | Keys.C ) )
          {
            currentItem.Copy();
            e.Handled = true;
          }
          else if ( e.KeyData == (Keys)( Keys.Control | Keys.V ) )
          {
            if ( currentItem.UsesClipboard )
            {
              currentItem.Paste();
            }
            e.Handled = true;
          }
          else
          {
            currentItem.OnKeyDown( e );
          }
        }
      }
    }



    public void DeleteItemByNode( TreeNode m_Node )
    {
      string    displayName = ActiveProject.m_CurrentItem.m_Node.Text;
      if ( MessageBox.Show( $"Delete asset {displayName} ({ActiveProject.m_CurrentItem.Type}) ?", "Delete Asset", MessageBoxButtons.YesNo ) == DialogResult.Yes )
      {
        TreeNode   newNode = null;
        if ( ActiveProject.m_CurrentItem.m_Node.NextNode != null )
        {
          newNode = ActiveProject.m_CurrentItem.m_Node.NextNode;
        }
        else if ( ActiveProject.m_CurrentItem.m_Node.PrevNode != null )
        {
          newNode = ActiveProject.m_CurrentItem.m_Node.PrevNode;
        }
        ActiveProject.ProjectForm.DeleteItemFromNode( ActiveProject.m_CurrentItem.m_Node );

        // auto-select next or prev sibling
        if ( newNode != null )
        {
          ActiveProject.AssetTree.SelectedNode = newNode;
        }
      }
    }



    private void panelView_MouseDown( object sender, MouseEventArgs e )
    {
      DelegateMouse( e );
      ActiveProject?.MainForm.PanelView.Focus();
    }



    private void panelView_MouseMove( object sender, MouseEventArgs e )
    {
      DelegateMouse( e );
    }



    private void panelView_MouseUp( object sender, MouseEventArgs e )
    {
      DelegateMouse( e );
    }



    private void panelView_MouseClick( object sender, MouseEventArgs e )
    {
      DelegateMouse( e );
    }



    public void panelView_MouseWheel( object sender, System.Windows.Forms.MouseEventArgs e )
    {
      DelegateMouse( e );
    }



    private void DelegateMouse( MouseEventArgs e )
    {
      if ( ActiveProject?.m_CurrentItem != null )
      {
        int   Buttons = 0;
        if ( e.Button == MouseButtons.Left )
        {
          Buttons |= 1;
        }
        if ( e.Button == MouseButtons.Right )
        {
          Buttons |= 2;
        }
        ActiveProject.m_CurrentItem.OnMouse( e.X, e.Y, Buttons, e.Delta );
      }
    }



    private void timerDisplay_Tick( object sender, EventArgs e )
    {
      if ( ActiveProject?.m_CurrentItem != null )
      {
        float     elapsedTime = ( m_Watch.ElapsedMilliseconds - ActiveProject.m_ElapsedTime ) * 0.001f;

        ActiveProject.m_ElapsedTime = m_Watch.ElapsedMilliseconds;

        ActiveProject.m_CurrentItem.Update( elapsedTime );
      }
    }



    internal void CloseProject( AssetProject Project )
    {
      Project.Clear();
    }



    internal void OnActiveProjectChanged()
    {
      // adapt helper dialog/toolbar states


      bool  hasProject = PanelAssets.tabProjects.TabCount > 0;

      closeToolStripMenuItem.Enabled = hasProject;
      toolStripBtnCopy.Enabled = hasProject;
      toolStripBtnBrushMode.Enabled = hasProject;
      toolStripBtnCreateButton.Enabled = hasProject;
      toolStripBtnCreateCheckbox.Enabled = hasProject;
      toolStripBtnCreateCombo.Enabled = hasProject;
      toolStripBtnCreateDialog.Enabled = hasProject;
      toolStripBtnCreateEdit.Enabled = hasProject;
      toolStripBtnCreateImage.Enabled = hasProject;
      toolStripBtnCreateImageListBox.Enabled = hasProject;
      toolStripBtnCreateLabel.Enabled = hasProject;
      toolStripBtnCreateListBox.Enabled = hasProject;
      toolStripBtnCreateListView.Enabled = hasProject;
      toolStripBtnCreateRadioButton.Enabled = hasProject;
      toolStripBtnCreateScreen.Enabled = hasProject;
      toolStripBtnCreateScrollbar.Enabled = hasProject;
      toolStripBtnCreateSlider.Enabled = hasProject;
      toolStripBtnCreateTree.Enabled = hasProject;
      toolStripBtnLayerObjects.Enabled = hasProject;
      toolStripBtnLayoutCenterBoth.Enabled = hasProject;
      toolStripBtnLayoutCenterHorz.Enabled = hasProject;
      toolStripBtnLayoutCenterVert.Enabled = hasProject;
      toolStripBtnMapRegions.Enabled = hasProject;
      toolStripBtnMapScripts.Enabled = hasProject;
      toolStripBtnMapTrigger.Enabled = hasProject;
      toolStripBtnNewAsset.Enabled = hasProject;
      toolStripBtnObjectMode.Enabled = hasProject;
      toolStripBtnObjectProperties.Enabled = hasProject;
      toolStripBtnObjectSnap.Enabled = hasProject;
      toolStripBtnOpenProject.Enabled = true;
      toolStripBtnPathEditor.Enabled = hasProject;
      toolStripBtnRefresh.Enabled = hasProject;
      toolStripBtnSave.Enabled = hasProject;
      toolStripBtnTileMode.Enabled = hasProject;
      toolStripBtnToggleCollisionLayer.Enabled = hasProject;
      toolStripBtnZoomIn.Enabled = hasProject;
      toolStripBtnZoomInGlobal.Enabled = hasProject;
      toolStripBtnZoomOut.Enabled = hasProject;
      toolStripBtnZoomOutGlobal.Enabled = hasProject;
      toolStripComboLanguage.Enabled = hasProject;
      toolStripComboTables.Enabled = hasProject;

      if ( ( !hasProject )
      || ( ActiveProject.m_CurrentItem == null ) )
      {
        toolStripLayeredMap.Visible = false;
        toolStripTextbase.Visible = false;
        toolStripAsset.Visible = false;

        if ( TileSetBrowser != null )
        {
          TileSetBrowser.RefreshFromTileSet( null, null, null );
          TileSetBrowser.Hide();
        }
      }
      else
      {
        toolStripLayeredMap.Visible = ( ActiveProject.m_CurrentItem.Type == AssetType.LAYEREDTILEMAP );
        toolStripAsset.Visible = ( ActiveProject.m_CurrentItem.Type == AssetType.GUI_COMPONENT );
        toolStripTextbase.Visible = ( ActiveProject.m_CurrentItem.Type == AssetType.TEXT_BASE );

        if ( TileSetBrowser != null )
        {
          if ( ActiveProject.m_CurrentItem.Type == AssetType.LAYEREDTILEMAP )
          {
            if ( TileSetBrowser.Project != ActiveProject )
            {
              TileSetBrowser = new TileBrowser( ActiveProject );

              AssetStudio.Assets.Tileset    tileSet = null;
              AssetStudio.Assets.LayeredTileMap   map = (AssetStudio.Assets.LayeredTileMap)ActiveProject.m_CurrentItem;
              Layers.TileLayer              tileLayer = null;
              if ( ( map.CurrentLayer >= 0 )
              && ( map.CurrentLayer < map.m_Layers.Count )
              && ( map.m_Layers[map.CurrentLayer] is Layers.TileLayer ) )
              {
                Layers.TileLayer layer = (Layers.TileLayer)map.m_Layers[map.CurrentLayer];
                if ( !string.IsNullOrEmpty( layer.Tileset ) )
                {
                  tileSet = (AssetStudio.Assets.Tileset)ActiveProject.FindAsset( AssetType.TILESET, layer.Tileset );
                  tileLayer = layer;
                }
              }
              TileSetBrowser.RefreshFromTileSet( map, tileLayer, tileSet );
            }
            if ( TileSetBrowser.IsHidden )
            {
              TileSetBrowser.Show();
            }
          }
          else
          {
            TileSetBrowser.RefreshFromTileSet( null, null, null );
            TileSetBrowser.Hide();
          }
        }
      }

      // redraw
      UpdateCaption();
      PanelView.Invalidate();
    }



    private void toolStripBtnCreateTabControl_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "TabControl", "New TabControl" );
    }



    public void OnSetCursor( int x, int y )
    {
      if ( ActiveProject?.m_CurrentItem != null )
      {
        ActiveProject.m_CurrentItem.Cursor = Cursors.Default;
        ActiveProject.m_CurrentItem.OnSetCursor( x, y );

        panelMain.Cursor = ActiveProject.m_CurrentItem.Cursor;
      }
    }



    private void toolStripBtnSplitterPanel_Click( object sender, EventArgs e )
    {
      ActiveProject.ProjectForm.CreateGUIElement( "SplitterPanel", "New Splitter Panel" );
    }



    protected override void WndProc( ref Message m )
    {
      base.WndProc( ref m );
      if ( PopupWindowHelper.Instance != null )
      {
        PopupWindowHelper.Instance.ForwardWndProc( ref m );
      }
    }



  }
}
