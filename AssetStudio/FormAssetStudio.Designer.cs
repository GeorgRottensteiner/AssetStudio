using WeifenLuo.WinFormsUI.Docking;
namespace AssetStudio
{
  partial class FormAssetStudio
  {
    /// <summary>
    /// Erforderliche Designervariable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Verwendete Ressourcen bereinigen.
    /// </summary>
    /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
    protected override void Dispose( bool disposing )
    {
      if ( Renderer != null )
      {
        Renderer.Release();
        Renderer = null;
      }
      if ( disposing && ( components != null ) )
      {
        components.Dispose();
      }
      base.Dispose( disposing );
    }

    #region Vom Windows Form-Designer generierter Code

    /// <summary>
    /// Erforderliche Methode für die Designerunterstützung.
    /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
    /// </summary>
    private void InitializeComponent()
    {
      components = new System.ComponentModel.Container();
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAssetStudio));
      timerDisplay = new System.Windows.Forms.Timer( components );
      BottomToolStripPanel = new System.Windows.Forms.ToolStripPanel();
      statusBar = new System.Windows.Forms.StatusStrip();
      statusLabelFunctionInfo = new System.Windows.Forms.ToolStripStatusLabel();
      statusLabelFunctionDetails = new System.Windows.Forms.ToolStripStatusLabel();
      TopToolStripPanel = new System.Windows.Forms.ToolStripPanel();
      toolStripLayeredMap = new System.Windows.Forms.ToolStrip();
      toolStripBtnTileMode = new System.Windows.Forms.ToolStripButton();
      toolStripBtnBrushMode = new System.Windows.Forms.ToolStripButton();
      toolStripBtnObjectMode = new System.Windows.Forms.ToolStripButton();
      toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
      toolStripBtnObjectSnap = new System.Windows.Forms.ToolStripButton();
      toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
      toolStripBtnObjectProperties = new System.Windows.Forms.ToolStripButton();
      toolStripBtnLayerObjects = new System.Windows.Forms.ToolStripButton();
      toolStripBtnMapScripts = new System.Windows.Forms.ToolStripButton();
      toolStripBtnMapRegions = new System.Windows.Forms.ToolStripButton();
      toolStripBtnMapTrigger = new System.Windows.Forms.ToolStripButton();
      toolStripBtnPathEditor = new System.Windows.Forms.ToolStripButton();
      toolStripBtnToggleCollisionLayer = new System.Windows.Forms.ToolStripButton();
      toolStripAsset = new System.Windows.Forms.ToolStrip();
      toolStripBtnCreateScreen = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateLabel = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateEdit = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateCombo = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateButton = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateCheckbox = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateRadioButton = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateTree = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateListBox = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateImageListBox = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateListView = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateDialog = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateTabControl = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateSlider = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateScrollbar = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCreateImage = new System.Windows.Forms.ToolStripButton();
      toolStripBtnSplitterPanel = new System.Windows.Forms.ToolStripButton();
      toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
      toolStripBtnLayoutCenterHorz = new System.Windows.Forms.ToolStripButton();
      toolStripBtnLayoutCenterVert = new System.Windows.Forms.ToolStripButton();
      toolStripBtnLayoutCenterBoth = new System.Windows.Forms.ToolStripButton();
      toolStripTextbase = new System.Windows.Forms.ToolStrip();
      tsbtnAddEntry = new System.Windows.Forms.ToolStripButton();
      tsbtnRemoveEntry = new System.Windows.Forms.ToolStripButton();
      tsbtnAddTable = new System.Windows.Forms.ToolStripButton();
      tsbtnRemoveTable = new System.Windows.Forms.ToolStripButton();
      tsbtnAddLanguage = new System.Windows.Forms.ToolStripButton();
      tsbtnChangeLanguage = new System.Windows.Forms.ToolStripButton();
      tsbtnRemoveLanguage = new System.Windows.Forms.ToolStripButton();
      toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
      toolStripComboTables = new System.Windows.Forms.ToolStripComboBox();
      toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
      toolStripComboLanguage = new System.Windows.Forms.ToolStripComboBox();
      tsBtnExport = new System.Windows.Forms.ToolStripButton();
      toolBar = new System.Windows.Forms.ToolStrip();
      toolStripBtnNewAsset = new System.Windows.Forms.ToolStripButton();
      toolStripBtnOpenProject = new System.Windows.Forms.ToolStripButton();
      toolStripBtnSave = new System.Windows.Forms.ToolStripButton();
      toolStripBtnRefresh = new System.Windows.Forms.ToolStripButton();
      toolStripBtnCopy = new System.Windows.Forms.ToolStripButton();
      toolStripBtnZoomOut = new System.Windows.Forms.ToolStripButton();
      toolStripBtnZoomIn = new System.Windows.Forms.ToolStripButton();
      toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
      toolStripBtnZoomOutGlobal = new System.Windows.Forms.ToolStripButton();
      toolStripBtnZoomInGlobal = new System.Windows.Forms.ToolStripButton();
      menuMain = new System.Windows.Forms.MenuStrip();
      fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
      saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      saveasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      toolStripSeparatorAboveMRU = new System.Windows.Forms.ToolStripSeparator();
      toolStripSeparatorBelowMRU = new System.Windows.Forms.ToolStripSeparator();
      exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      autoSectionsFromImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      trstColorPickerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      importXMLTiledMapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      RightToolStripPanel = new System.Windows.Forms.ToolStripPanel();
      LeftToolStripPanel = new System.Windows.Forms.ToolStripPanel();
      ContentPanel = new System.Windows.Forms.ToolStripContentPanel();
      panelMain = new DockPanel();
      statusBar.SuspendLayout();
      toolStripLayeredMap.SuspendLayout();
      toolStripAsset.SuspendLayout();
      toolStripTextbase.SuspendLayout();
      toolBar.SuspendLayout();
      menuMain.SuspendLayout();
      SuspendLayout();
      // 
      // timerDisplay
      // 
      timerDisplay.Tick +=  timerDisplay_Tick ;
      // 
      // BottomToolStripPanel
      // 
      BottomToolStripPanel.Location = new System.Drawing.Point( 0, 0 );
      BottomToolStripPanel.Name = "BottomToolStripPanel";
      BottomToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
      BottomToolStripPanel.RowMargin = new System.Windows.Forms.Padding( 3, 0, 0, 0 );
      BottomToolStripPanel.Size = new System.Drawing.Size( 0, 0 );
      // 
      // statusBar
      // 
      statusBar.Items.AddRange( new System.Windows.Forms.ToolStripItem[] { statusLabelFunctionInfo, statusLabelFunctionDetails } );
      statusBar.Location = new System.Drawing.Point( 0, 653 );
      statusBar.Name = "statusBar";
      statusBar.Padding = new System.Windows.Forms.Padding( 1, 0, 16, 0 );
      statusBar.Size = new System.Drawing.Size( 1250, 22 );
      statusBar.TabIndex = 0;
      // 
      // statusLabelFunctionInfo
      // 
      statusLabelFunctionInfo.AutoSize = false;
      statusLabelFunctionInfo.Name = "statusLabelFunctionInfo";
      statusLabelFunctionInfo.Size = new System.Drawing.Size( 500, 17 );
      statusLabelFunctionInfo.Text = "Ready.";
      // 
      // statusLabelFunctionDetails
      // 
      statusLabelFunctionDetails.AutoSize = false;
      statusLabelFunctionDetails.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
      statusLabelFunctionDetails.Name = "statusLabelFunctionDetails";
      statusLabelFunctionDetails.Size = new System.Drawing.Size( 400, 17 );
      statusLabelFunctionDetails.Text = "toolStripStatusLabel1";
      statusLabelFunctionDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // TopToolStripPanel
      // 
      TopToolStripPanel.Location = new System.Drawing.Point( 0, 0 );
      TopToolStripPanel.Name = "TopToolStripPanel";
      TopToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
      TopToolStripPanel.RowMargin = new System.Windows.Forms.Padding( 3, 0, 0, 0 );
      TopToolStripPanel.Size = new System.Drawing.Size( 0, 0 );
      // 
      // toolStripLayeredMap
      // 
      toolStripLayeredMap.AllowClickThrough = true;
      toolStripLayeredMap.Dock = System.Windows.Forms.DockStyle.None;
      toolStripLayeredMap.Items.AddRange( new System.Windows.Forms.ToolStripItem[] { toolStripBtnTileMode, toolStripBtnBrushMode, toolStripBtnObjectMode, toolStripSeparator2, toolStripBtnObjectSnap, toolStripSeparator3, toolStripBtnObjectProperties, toolStripBtnLayerObjects, toolStripBtnMapScripts, toolStripBtnMapRegions, toolStripBtnMapTrigger, toolStripBtnPathEditor, toolStripBtnToggleCollisionLayer } );
      toolStripLayeredMap.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
      toolStripLayeredMap.Location = new System.Drawing.Point( 770, 28 );
      toolStripLayeredMap.Name = "toolStripLayeredMap";
      toolStripLayeredMap.Size = new System.Drawing.Size( 266, 23 );
      toolStripLayeredMap.TabIndex = 3;
      toolStripLayeredMap.Text = "ToolBar LayeredMap";
      // 
      // toolStripBtnTileMode
      // 
      toolStripBtnTileMode.Checked = true;
      toolStripBtnTileMode.CheckOnClick = true;
      toolStripBtnTileMode.CheckState = System.Windows.Forms.CheckState.Checked;
      toolStripBtnTileMode.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnTileMode.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnTileMode.Image" );
      toolStripBtnTileMode.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnTileMode.Name = "toolStripBtnTileMode";
      toolStripBtnTileMode.Size = new System.Drawing.Size( 23, 20 );
      toolStripBtnTileMode.Text = "Edit Mode";
      toolStripBtnTileMode.Click +=  toolStripBtnTileMode_Click ;
      // 
      // toolStripBtnBrushMode
      // 
      toolStripBtnBrushMode.CheckOnClick = true;
      toolStripBtnBrushMode.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnBrushMode.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnBrushMode.Image" );
      toolStripBtnBrushMode.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnBrushMode.Name = "toolStripBtnBrushMode";
      toolStripBtnBrushMode.Size = new System.Drawing.Size( 23, 20 );
      toolStripBtnBrushMode.Text = "Brush Mode";
      toolStripBtnBrushMode.Click +=  toolStripBtnBrushMode_Click ;
      // 
      // toolStripBtnObjectMode
      // 
      toolStripBtnObjectMode.CheckOnClick = true;
      toolStripBtnObjectMode.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnObjectMode.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnObjectMode.Image" );
      toolStripBtnObjectMode.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnObjectMode.Name = "toolStripBtnObjectMode";
      toolStripBtnObjectMode.Size = new System.Drawing.Size( 23, 20 );
      toolStripBtnObjectMode.Text = "Object Mode";
      toolStripBtnObjectMode.Click +=  toolStripBtnObjectMode_Click ;
      // 
      // toolStripSeparator2
      // 
      toolStripSeparator2.Name = "toolStripSeparator2";
      toolStripSeparator2.Size = new System.Drawing.Size( 6, 23 );
      // 
      // toolStripBtnObjectSnap
      // 
      toolStripBtnObjectSnap.CheckOnClick = true;
      toolStripBtnObjectSnap.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnObjectSnap.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnObjectSnap.Image" );
      toolStripBtnObjectSnap.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnObjectSnap.Name = "toolStripBtnObjectSnap";
      toolStripBtnObjectSnap.Size = new System.Drawing.Size( 23, 20 );
      toolStripBtnObjectSnap.Text = "Snap objects to tiles";
      toolStripBtnObjectSnap.Click +=  toolStripBtnObjectSnap_Click ;
      // 
      // toolStripSeparator3
      // 
      toolStripSeparator3.Name = "toolStripSeparator3";
      toolStripSeparator3.Size = new System.Drawing.Size( 6, 23 );
      // 
      // toolStripBtnObjectProperties
      // 
      toolStripBtnObjectProperties.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnObjectProperties.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnObjectProperties.Image" );
      toolStripBtnObjectProperties.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnObjectProperties.Name = "toolStripBtnObjectProperties";
      toolStripBtnObjectProperties.Size = new System.Drawing.Size( 23, 20 );
      toolStripBtnObjectProperties.Text = "Object Properties";
      toolStripBtnObjectProperties.Click +=  toolStripBtnObjectProperties_Click ;
      // 
      // toolStripBtnLayerObjects
      // 
      toolStripBtnLayerObjects.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnLayerObjects.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnLayerObjects.Image" );
      toolStripBtnLayerObjects.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnLayerObjects.Name = "toolStripBtnLayerObjects";
      toolStripBtnLayerObjects.Size = new System.Drawing.Size( 23, 20 );
      toolStripBtnLayerObjects.Text = "Layer Objects";
      toolStripBtnLayerObjects.Click +=  toolStripBtnLayerObjects_Click ;
      // 
      // toolStripBtnMapScripts
      // 
      toolStripBtnMapScripts.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnMapScripts.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnMapScripts.Image" );
      toolStripBtnMapScripts.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnMapScripts.Name = "toolStripBtnMapScripts";
      toolStripBtnMapScripts.Size = new System.Drawing.Size( 23, 20 );
      toolStripBtnMapScripts.Text = "Map Scripts";
      toolStripBtnMapScripts.Click +=  toolStripBtnMapScripts_Click ;
      // 
      // toolStripBtnMapRegions
      // 
      toolStripBtnMapRegions.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnMapRegions.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnMapRegions.Image" );
      toolStripBtnMapRegions.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnMapRegions.Name = "toolStripBtnMapRegions";
      toolStripBtnMapRegions.Size = new System.Drawing.Size( 23, 20 );
      toolStripBtnMapRegions.Text = "Regions";
      toolStripBtnMapRegions.Click +=  toolStripBtnMapRegions_Click ;
      // 
      // toolStripBtnMapTrigger
      // 
      toolStripBtnMapTrigger.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnMapTrigger.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnMapTrigger.Image" );
      toolStripBtnMapTrigger.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnMapTrigger.Name = "toolStripBtnMapTrigger";
      toolStripBtnMapTrigger.Size = new System.Drawing.Size( 23, 20 );
      toolStripBtnMapTrigger.Text = "Trigger";
      toolStripBtnMapTrigger.Click +=  toolStripBtnMapTrigger_Click ;
      // 
      // toolStripBtnPathEditor
      // 
      toolStripBtnPathEditor.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnPathEditor.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnPathEditor.Image" );
      toolStripBtnPathEditor.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnPathEditor.Name = "toolStripBtnPathEditor";
      toolStripBtnPathEditor.Size = new System.Drawing.Size( 23, 20 );
      toolStripBtnPathEditor.Text = "Path Editor";
      toolStripBtnPathEditor.Click +=  toolStripBtnPathEditor_Click ;
      // 
      // toolStripBtnToggleCollisionLayer
      // 
      toolStripBtnToggleCollisionLayer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnToggleCollisionLayer.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnToggleCollisionLayer.Image" );
      toolStripBtnToggleCollisionLayer.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnToggleCollisionLayer.Name = "toolStripBtnToggleCollisionLayer";
      toolStripBtnToggleCollisionLayer.Size = new System.Drawing.Size( 23, 20 );
      toolStripBtnToggleCollisionLayer.Text = "Toggle Collision Layer";
      toolStripBtnToggleCollisionLayer.Click +=  toolStripBtnToggleCollisionLayer_Click ;
      // 
      // toolStripAsset
      // 
      toolStripAsset.AllowClickThrough = true;
      toolStripAsset.Dock = System.Windows.Forms.DockStyle.None;
      toolStripAsset.Items.AddRange( new System.Windows.Forms.ToolStripItem[] { toolStripBtnCreateScreen, toolStripBtnCreateLabel, toolStripBtnCreateEdit, toolStripBtnCreateCombo, toolStripBtnCreateButton, toolStripBtnCreateCheckbox, toolStripBtnCreateRadioButton, toolStripBtnCreateTree, toolStripBtnCreateListBox, toolStripBtnCreateImageListBox, toolStripBtnCreateListView, toolStripBtnCreateDialog, toolStripBtnCreateTabControl, toolStripBtnCreateSlider, toolStripBtnCreateScrollbar, toolStripBtnCreateImage, toolStripBtnSplitterPanel, toolStripSeparator4, toolStripBtnLayoutCenterHorz, toolStripBtnLayoutCenterVert, toolStripBtnLayoutCenterBoth } );
      toolStripAsset.Location = new System.Drawing.Point( 262, 28 );
      toolStripAsset.Name = "toolStripAsset";
      toolStripAsset.Size = new System.Drawing.Size( 478, 25 );
      toolStripAsset.TabIndex = 1;
      toolStripAsset.Text = "ToolBar GUI";
      // 
      // toolStripBtnCreateScreen
      // 
      toolStripBtnCreateScreen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateScreen.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateScreen.Image" );
      toolStripBtnCreateScreen.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateScreen.Name = "toolStripBtnCreateScreen";
      toolStripBtnCreateScreen.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateScreen.Text = "Screen";
      toolStripBtnCreateScreen.Click +=  toolStripBtnCreateScreen_Click ;
      // 
      // toolStripBtnCreateLabel
      // 
      toolStripBtnCreateLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateLabel.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateLabel.Image" );
      toolStripBtnCreateLabel.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateLabel.Name = "toolStripBtnCreateLabel";
      toolStripBtnCreateLabel.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateLabel.Text = "Label";
      toolStripBtnCreateLabel.Click +=  toolStripBtnCreateLabel_Click ;
      // 
      // toolStripBtnCreateEdit
      // 
      toolStripBtnCreateEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateEdit.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateEdit.Image" );
      toolStripBtnCreateEdit.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateEdit.Name = "toolStripBtnCreateEdit";
      toolStripBtnCreateEdit.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateEdit.Text = "Edit";
      toolStripBtnCreateEdit.Click +=  toolStripBtnCreateEdit_Click ;
      // 
      // toolStripBtnCreateCombo
      // 
      toolStripBtnCreateCombo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateCombo.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateCombo.Image" );
      toolStripBtnCreateCombo.ImageTransparentColor = System.Drawing.Color.White;
      toolStripBtnCreateCombo.Name = "toolStripBtnCreateCombo";
      toolStripBtnCreateCombo.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateCombo.Text = "Combobox";
      toolStripBtnCreateCombo.Click +=  toolStripBtnCreateCombo_Click ;
      // 
      // toolStripBtnCreateButton
      // 
      toolStripBtnCreateButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateButton.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateButton.Image" );
      toolStripBtnCreateButton.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateButton.Name = "toolStripBtnCreateButton";
      toolStripBtnCreateButton.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateButton.Text = "Button";
      toolStripBtnCreateButton.Click +=  toolStripBtnCreateButton_Click ;
      // 
      // toolStripBtnCreateCheckbox
      // 
      toolStripBtnCreateCheckbox.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateCheckbox.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateCheckbox.Image" );
      toolStripBtnCreateCheckbox.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateCheckbox.Name = "toolStripBtnCreateCheckbox";
      toolStripBtnCreateCheckbox.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateCheckbox.Text = "Checkbox";
      toolStripBtnCreateCheckbox.Click +=  toolStripBtnCreateCheckbox_Click ;
      // 
      // toolStripBtnCreateRadioButton
      // 
      toolStripBtnCreateRadioButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateRadioButton.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateRadioButton.Image" );
      toolStripBtnCreateRadioButton.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateRadioButton.Name = "toolStripBtnCreateRadioButton";
      toolStripBtnCreateRadioButton.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateRadioButton.Text = "Radiobutton";
      toolStripBtnCreateRadioButton.Click +=  toolStripBtnCreateRadioButton_Click ;
      // 
      // toolStripBtnCreateTree
      // 
      toolStripBtnCreateTree.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateTree.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateTree.Image" );
      toolStripBtnCreateTree.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateTree.Name = "toolStripBtnCreateTree";
      toolStripBtnCreateTree.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateTree.Text = "Treeview";
      toolStripBtnCreateTree.Click +=  toolStripBtnCreateTree_Click ;
      // 
      // toolStripBtnCreateListBox
      // 
      toolStripBtnCreateListBox.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateListBox.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateListBox.Image" );
      toolStripBtnCreateListBox.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateListBox.Name = "toolStripBtnCreateListBox";
      toolStripBtnCreateListBox.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateListBox.Text = "Listbox";
      toolStripBtnCreateListBox.Click +=  toolStripBtnCreateListBox_Click ;
      // 
      // toolStripBtnCreateImageListBox
      // 
      toolStripBtnCreateImageListBox.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateImageListBox.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateImageListBox.Image" );
      toolStripBtnCreateImageListBox.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateImageListBox.Name = "toolStripBtnCreateImageListBox";
      toolStripBtnCreateImageListBox.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateImageListBox.Text = "ImageList";
      toolStripBtnCreateImageListBox.Click +=  toolStripBtnCreateImageListBox_Click ;
      // 
      // toolStripBtnCreateListView
      // 
      toolStripBtnCreateListView.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateListView.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateListView.Image" );
      toolStripBtnCreateListView.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateListView.Name = "toolStripBtnCreateListView";
      toolStripBtnCreateListView.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateListView.Text = "ListControl";
      toolStripBtnCreateListView.Click +=  toolStripBtnCreateListView_Click ;
      // 
      // toolStripBtnCreateDialog
      // 
      toolStripBtnCreateDialog.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateDialog.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateDialog.Image" );
      toolStripBtnCreateDialog.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateDialog.Name = "toolStripBtnCreateDialog";
      toolStripBtnCreateDialog.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateDialog.Text = "Create Screen/Dialog";
      toolStripBtnCreateDialog.Click +=  toolStripBtnCreateDialog_Click ;
      // 
      // toolStripBtnCreateTabControl
      // 
      toolStripBtnCreateTabControl.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateTabControl.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateTabControl.Image" );
      toolStripBtnCreateTabControl.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateTabControl.Name = "toolStripBtnCreateTabControl";
      toolStripBtnCreateTabControl.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateTabControl.Text = "Create Tab Control";
      toolStripBtnCreateTabControl.Click +=  toolStripBtnCreateTabControl_Click ;
      // 
      // toolStripBtnCreateSlider
      // 
      toolStripBtnCreateSlider.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateSlider.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateSlider.Image" );
      toolStripBtnCreateSlider.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateSlider.Name = "toolStripBtnCreateSlider";
      toolStripBtnCreateSlider.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateSlider.Text = "Slider";
      toolStripBtnCreateSlider.Click +=  toolStripBtnCreateSlider_Click ;
      // 
      // toolStripBtnCreateScrollbar
      // 
      toolStripBtnCreateScrollbar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateScrollbar.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateScrollbar.Image" );
      toolStripBtnCreateScrollbar.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateScrollbar.Name = "toolStripBtnCreateScrollbar";
      toolStripBtnCreateScrollbar.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateScrollbar.Text = "Scrollbar";
      toolStripBtnCreateScrollbar.Click +=  toolStripBtnCreateScrollbar_Click ;
      // 
      // toolStripBtnCreateImage
      // 
      toolStripBtnCreateImage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCreateImage.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCreateImage.Image" );
      toolStripBtnCreateImage.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnCreateImage.Name = "toolStripBtnCreateImage";
      toolStripBtnCreateImage.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCreateImage.Text = "Image";
      toolStripBtnCreateImage.Click +=  toolStripBtnCreateImage_Click ;
      // 
      // toolStripBtnSplitterPanel
      // 
      toolStripBtnSplitterPanel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnSplitterPanel.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnSplitterPanel.Image" );
      toolStripBtnSplitterPanel.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnSplitterPanel.Name = "toolStripBtnSplitterPanel";
      toolStripBtnSplitterPanel.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnSplitterPanel.Text = "SplitterPanel";
      toolStripBtnSplitterPanel.Click +=  toolStripBtnSplitterPanel_Click ;
      // 
      // toolStripSeparator4
      // 
      toolStripSeparator4.Name = "toolStripSeparator4";
      toolStripSeparator4.Size = new System.Drawing.Size( 6, 25 );
      // 
      // toolStripBtnLayoutCenterHorz
      // 
      toolStripBtnLayoutCenterHorz.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnLayoutCenterHorz.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnLayoutCenterHorz.Image" );
      toolStripBtnLayoutCenterHorz.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnLayoutCenterHorz.Name = "toolStripBtnLayoutCenterHorz";
      toolStripBtnLayoutCenterHorz.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnLayoutCenterHorz.Text = "Center Horizontally";
      toolStripBtnLayoutCenterHorz.Click +=  toolStripBtnLayoutCenterHorz_Click ;
      // 
      // toolStripBtnLayoutCenterVert
      // 
      toolStripBtnLayoutCenterVert.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnLayoutCenterVert.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnLayoutCenterVert.Image" );
      toolStripBtnLayoutCenterVert.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnLayoutCenterVert.Name = "toolStripBtnLayoutCenterVert";
      toolStripBtnLayoutCenterVert.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnLayoutCenterVert.Text = "Center Vertically";
      toolStripBtnLayoutCenterVert.Click +=  toolStripBtnLayoutCenterVert_Click ;
      // 
      // toolStripBtnLayoutCenterBoth
      // 
      toolStripBtnLayoutCenterBoth.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnLayoutCenterBoth.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnLayoutCenterBoth.Image" );
      toolStripBtnLayoutCenterBoth.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnLayoutCenterBoth.Name = "toolStripBtnLayoutCenterBoth";
      toolStripBtnLayoutCenterBoth.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnLayoutCenterBoth.Text = "Center";
      toolStripBtnLayoutCenterBoth.Click +=  toolStripBtnLayoutCenterBoth_Click ;
      // 
      // toolStripTextbase
      // 
      toolStripTextbase.Dock = System.Windows.Forms.DockStyle.None;
      toolStripTextbase.Items.AddRange( new System.Windows.Forms.ToolStripItem[] { tsbtnAddEntry, tsbtnRemoveEntry, tsbtnAddTable, tsbtnRemoveTable, tsbtnAddLanguage, tsbtnChangeLanguage, tsbtnRemoveLanguage, toolStripLabel1, toolStripComboTables, toolStripLabel2, toolStripComboLanguage, tsBtnExport } );
      toolStripTextbase.Location = new System.Drawing.Point( 266, 28 );
      toolStripTextbase.Name = "toolStripTextbase";
      toolStripTextbase.Size = new System.Drawing.Size( 554, 25 );
      toolStripTextbase.TabIndex = 2;
      toolStripTextbase.Visible = false;
      // 
      // tsbtnAddEntry
      // 
      tsbtnAddEntry.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      tsbtnAddEntry.Image = (System.Drawing.Image)resources.GetObject( "tsbtnAddEntry.Image" );
      tsbtnAddEntry.ImageTransparentColor = System.Drawing.Color.Magenta;
      tsbtnAddEntry.Name = "tsbtnAddEntry";
      tsbtnAddEntry.Size = new System.Drawing.Size( 23, 22 );
      tsbtnAddEntry.Text = "Add Entry";
      // 
      // tsbtnRemoveEntry
      // 
      tsbtnRemoveEntry.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      tsbtnRemoveEntry.Image = (System.Drawing.Image)resources.GetObject( "tsbtnRemoveEntry.Image" );
      tsbtnRemoveEntry.ImageTransparentColor = System.Drawing.Color.Magenta;
      tsbtnRemoveEntry.Name = "tsbtnRemoveEntry";
      tsbtnRemoveEntry.Size = new System.Drawing.Size( 23, 22 );
      tsbtnRemoveEntry.Text = "Remove Entry";
      // 
      // tsbtnAddTable
      // 
      tsbtnAddTable.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      tsbtnAddTable.Image = (System.Drawing.Image)resources.GetObject( "tsbtnAddTable.Image" );
      tsbtnAddTable.ImageTransparentColor = System.Drawing.Color.Magenta;
      tsbtnAddTable.Name = "tsbtnAddTable";
      tsbtnAddTable.Size = new System.Drawing.Size( 23, 22 );
      tsbtnAddTable.Text = "New Table";
      // 
      // tsbtnRemoveTable
      // 
      tsbtnRemoveTable.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      tsbtnRemoveTable.Image = (System.Drawing.Image)resources.GetObject( "tsbtnRemoveTable.Image" );
      tsbtnRemoveTable.ImageTransparentColor = System.Drawing.Color.Magenta;
      tsbtnRemoveTable.Name = "tsbtnRemoveTable";
      tsbtnRemoveTable.Size = new System.Drawing.Size( 23, 22 );
      tsbtnRemoveTable.Text = "Remove Table";
      // 
      // tsbtnAddLanguage
      // 
      tsbtnAddLanguage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      tsbtnAddLanguage.Image = (System.Drawing.Image)resources.GetObject( "tsbtnAddLanguage.Image" );
      tsbtnAddLanguage.ImageTransparentColor = System.Drawing.Color.Magenta;
      tsbtnAddLanguage.Name = "tsbtnAddLanguage";
      tsbtnAddLanguage.Size = new System.Drawing.Size( 23, 22 );
      tsbtnAddLanguage.Text = "Add Language";
      // 
      // tsbtnChangeLanguage
      // 
      tsbtnChangeLanguage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      tsbtnChangeLanguage.Image = (System.Drawing.Image)resources.GetObject( "tsbtnChangeLanguage.Image" );
      tsbtnChangeLanguage.ImageTransparentColor = System.Drawing.Color.Magenta;
      tsbtnChangeLanguage.Name = "tsbtnChangeLanguage";
      tsbtnChangeLanguage.Size = new System.Drawing.Size( 23, 22 );
      tsbtnChangeLanguage.Text = "Change Language";
      // 
      // tsbtnRemoveLanguage
      // 
      tsbtnRemoveLanguage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      tsbtnRemoveLanguage.Image = (System.Drawing.Image)resources.GetObject( "tsbtnRemoveLanguage.Image" );
      tsbtnRemoveLanguage.ImageTransparentColor = System.Drawing.Color.Magenta;
      tsbtnRemoveLanguage.Name = "tsbtnRemoveLanguage";
      tsbtnRemoveLanguage.Size = new System.Drawing.Size( 23, 22 );
      tsbtnRemoveLanguage.Text = "Remove Language";
      // 
      // toolStripLabel1
      // 
      toolStripLabel1.Name = "toolStripLabel1";
      toolStripLabel1.Size = new System.Drawing.Size( 38, 22 );
      toolStripLabel1.Text = "Table:";
      // 
      // toolStripComboTables
      // 
      toolStripComboTables.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      toolStripComboTables.Name = "toolStripComboTables";
      toolStripComboTables.Size = new System.Drawing.Size( 140, 25 );
      // 
      // toolStripLabel2
      // 
      toolStripLabel2.Name = "toolStripLabel2";
      toolStripLabel2.Size = new System.Drawing.Size( 36, 22 );
      toolStripLabel2.Text = "Lang:";
      // 
      // toolStripComboLanguage
      // 
      toolStripComboLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      toolStripComboLanguage.Name = "toolStripComboLanguage";
      toolStripComboLanguage.Size = new System.Drawing.Size( 140, 25 );
      // 
      // tsBtnExport
      // 
      tsBtnExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      tsBtnExport.Image = (System.Drawing.Image)resources.GetObject( "tsBtnExport.Image" );
      tsBtnExport.ImageTransparentColor = System.Drawing.Color.Magenta;
      tsBtnExport.Name = "tsBtnExport";
      tsBtnExport.Size = new System.Drawing.Size( 23, 22 );
      tsBtnExport.Text = "Export";
      // 
      // toolBar
      // 
      toolBar.AllowClickThrough = true;
      toolBar.Dock = System.Windows.Forms.DockStyle.None;
      toolBar.Items.AddRange( new System.Windows.Forms.ToolStripItem[] { toolStripBtnNewAsset, toolStripBtnOpenProject, toolStripBtnSave, toolStripBtnRefresh, toolStripBtnCopy, toolStripBtnZoomOut, toolStripBtnZoomIn, toolStripSeparator5, toolStripBtnZoomOutGlobal, toolStripBtnZoomInGlobal } );
      toolBar.Location = new System.Drawing.Point( 0, 28 );
      toolBar.Name = "toolBar";
      toolBar.Size = new System.Drawing.Size( 225, 25 );
      toolBar.TabIndex = 1;
      toolBar.Text = "ToolBarMain";
      // 
      // toolStripBtnNewAsset
      // 
      toolStripBtnNewAsset.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnNewAsset.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnNewAsset.Image" );
      toolStripBtnNewAsset.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnNewAsset.Name = "toolStripBtnNewAsset";
      toolStripBtnNewAsset.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnNewAsset.Text = "Create new Asset";
      toolStripBtnNewAsset.Click +=  toolStripBtnNewAsset_Click ;
      // 
      // toolStripBtnOpenProject
      // 
      toolStripBtnOpenProject.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnOpenProject.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnOpenProject.Image" );
      toolStripBtnOpenProject.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnOpenProject.Name = "toolStripBtnOpenProject";
      toolStripBtnOpenProject.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnOpenProject.Text = "Open Asset Project";
      toolStripBtnOpenProject.Click +=  toolStripBtnOpenProject_Click ;
      // 
      // toolStripBtnSave
      // 
      toolStripBtnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnSave.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnSave.Image" );
      toolStripBtnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnSave.Name = "toolStripBtnSave";
      toolStripBtnSave.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnSave.Text = "Save";
      toolStripBtnSave.Click +=  toolStripBtnSave_Click ;
      // 
      // toolStripBtnRefresh
      // 
      toolStripBtnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnRefresh.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnRefresh.Image" );
      toolStripBtnRefresh.ImageTransparentColor = System.Drawing.Color.Silver;
      toolStripBtnRefresh.Name = "toolStripBtnRefresh";
      toolStripBtnRefresh.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnRefresh.Text = "Reload external resources";
      toolStripBtnRefresh.Click +=  toolStripBtnRefresh_Click ;
      // 
      // toolStripBtnCopy
      // 
      toolStripBtnCopy.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnCopy.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnCopy.Image" );
      toolStripBtnCopy.ImageTransparentColor = System.Drawing.Color.Silver;
      toolStripBtnCopy.Name = "toolStripBtnCopy";
      toolStripBtnCopy.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnCopy.Text = "Copy asset";
      toolStripBtnCopy.Click +=  toolStripBtnCopy_Click ;
      // 
      // toolStripBtnZoomOut
      // 
      toolStripBtnZoomOut.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnZoomOut.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnZoomOut.Image" );
      toolStripBtnZoomOut.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnZoomOut.Name = "toolStripBtnZoomOut";
      toolStripBtnZoomOut.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnZoomOut.Text = "toolStripButton1";
      toolStripBtnZoomOut.ToolTipText = "Zoom Out Current Item";
      toolStripBtnZoomOut.Click +=  toolStripBtnZoomOut_Click ;
      // 
      // toolStripBtnZoomIn
      // 
      toolStripBtnZoomIn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnZoomIn.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnZoomIn.Image" );
      toolStripBtnZoomIn.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnZoomIn.Name = "toolStripBtnZoomIn";
      toolStripBtnZoomIn.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnZoomIn.Text = "toolStripButton1";
      toolStripBtnZoomIn.ToolTipText = "Zoom into current item";
      toolStripBtnZoomIn.Click +=  toolStripBtnZoomIn_Click ;
      // 
      // toolStripSeparator5
      // 
      toolStripSeparator5.Name = "toolStripSeparator5";
      toolStripSeparator5.Size = new System.Drawing.Size( 6, 25 );
      // 
      // toolStripBtnZoomOutGlobal
      // 
      toolStripBtnZoomOutGlobal.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnZoomOutGlobal.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnZoomOutGlobal.Image" );
      toolStripBtnZoomOutGlobal.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnZoomOutGlobal.Name = "toolStripBtnZoomOutGlobal";
      toolStripBtnZoomOutGlobal.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnZoomOutGlobal.Text = "toolStripButton1";
      toolStripBtnZoomOutGlobal.ToolTipText = "Zoom Out";
      toolStripBtnZoomOutGlobal.Click +=  toolStripBtnZoomOutGlobal_Click ;
      // 
      // toolStripBtnZoomInGlobal
      // 
      toolStripBtnZoomInGlobal.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnZoomInGlobal.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnZoomInGlobal.Image" );
      toolStripBtnZoomInGlobal.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnZoomInGlobal.Name = "toolStripBtnZoomInGlobal";
      toolStripBtnZoomInGlobal.Size = new System.Drawing.Size( 23, 22 );
      toolStripBtnZoomInGlobal.Text = "toolStripButton1";
      toolStripBtnZoomInGlobal.ToolTipText = "Zoom In";
      toolStripBtnZoomInGlobal.Click +=  toolStripBtnZoomInGlobal_Click ;
      // 
      // menuMain
      // 
      menuMain.Items.AddRange( new System.Windows.Forms.ToolStripItem[] { fileToolStripMenuItem, toolsToolStripMenuItem } );
      menuMain.Location = new System.Drawing.Point( 0, 0 );
      menuMain.Name = "menuMain";
      menuMain.Padding = new System.Windows.Forms.Padding( 7, 2, 0, 2 );
      menuMain.Size = new System.Drawing.Size( 1250, 24 );
      menuMain.TabIndex = 0;
      menuMain.Text = "menuStrip1";
      // 
      // fileToolStripMenuItem
      // 
      fileToolStripMenuItem.DropDownItems.AddRange( new System.Windows.Forms.ToolStripItem[] { newToolStripMenuItem, openToolStripMenuItem, toolStripSeparator1, saveToolStripMenuItem, saveasToolStripMenuItem, closeToolStripMenuItem, toolStripSeparatorAboveMRU, toolStripSeparatorBelowMRU, exitToolStripMenuItem } );
      fileToolStripMenuItem.Name = "fileToolStripMenuItem";
      fileToolStripMenuItem.Size = new System.Drawing.Size( 37, 20 );
      fileToolStripMenuItem.Text = "&File";
      // 
      // newToolStripMenuItem
      // 
      newToolStripMenuItem.Name = "newToolStripMenuItem";
      newToolStripMenuItem.Size = new System.Drawing.Size( 121, 22 );
      newToolStripMenuItem.Text = "&New";
      newToolStripMenuItem.Click +=  newToolStripMenuItem_Click ;
      // 
      // openToolStripMenuItem
      // 
      openToolStripMenuItem.Name = "openToolStripMenuItem";
      openToolStripMenuItem.Size = new System.Drawing.Size( 121, 22 );
      openToolStripMenuItem.Text = "&Open...";
      openToolStripMenuItem.Click +=  openToolStripMenuItem_Click ;
      // 
      // toolStripSeparator1
      // 
      toolStripSeparator1.Name = "toolStripSeparator1";
      toolStripSeparator1.Size = new System.Drawing.Size( 118, 6 );
      // 
      // saveToolStripMenuItem
      // 
      saveToolStripMenuItem.Name = "saveToolStripMenuItem";
      saveToolStripMenuItem.Size = new System.Drawing.Size( 121, 22 );
      saveToolStripMenuItem.Text = "&Save";
      saveToolStripMenuItem.Click +=  saveToolStripMenuItem_Click ;
      // 
      // saveasToolStripMenuItem
      // 
      saveasToolStripMenuItem.Name = "saveasToolStripMenuItem";
      saveasToolStripMenuItem.Size = new System.Drawing.Size( 121, 22 );
      saveasToolStripMenuItem.Text = "Save &as...";
      saveasToolStripMenuItem.Click +=  saveasToolStripMenuItem_Click ;
      // 
      // closeToolStripMenuItem
      // 
      closeToolStripMenuItem.Enabled = false;
      closeToolStripMenuItem.Name = "closeToolStripMenuItem";
      closeToolStripMenuItem.Size = new System.Drawing.Size( 121, 22 );
      closeToolStripMenuItem.Text = "&Close";
      closeToolStripMenuItem.Click +=  closeToolStripMenuItem_Click ;
      // 
      // toolStripSeparatorAboveMRU
      // 
      toolStripSeparatorAboveMRU.Name = "toolStripSeparatorAboveMRU";
      toolStripSeparatorAboveMRU.Size = new System.Drawing.Size( 118, 6 );
      // 
      // toolStripSeparatorBelowMRU
      // 
      toolStripSeparatorBelowMRU.Name = "toolStripSeparatorBelowMRU";
      toolStripSeparatorBelowMRU.Size = new System.Drawing.Size( 118, 6 );
      // 
      // exitToolStripMenuItem
      // 
      exitToolStripMenuItem.Name = "exitToolStripMenuItem";
      exitToolStripMenuItem.Size = new System.Drawing.Size( 121, 22 );
      exitToolStripMenuItem.Text = "E&xit";
      exitToolStripMenuItem.Click +=  exitToolStripMenuItem_Click ;
      // 
      // toolsToolStripMenuItem
      // 
      toolsToolStripMenuItem.DropDownItems.AddRange( new System.Windows.Forms.ToolStripItem[] { autoSectionsFromImageToolStripMenuItem, trstColorPickerToolStripMenuItem, importXMLTiledMapToolStripMenuItem } );
      toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
      toolsToolStripMenuItem.Size = new System.Drawing.Size( 47, 20 );
      toolsToolStripMenuItem.Text = "&Tools";
      // 
      // autoSectionsFromImageToolStripMenuItem
      // 
      autoSectionsFromImageToolStripMenuItem.Name = "autoSectionsFromImageToolStripMenuItem";
      autoSectionsFromImageToolStripMenuItem.Size = new System.Drawing.Size( 211, 22 );
      autoSectionsFromImageToolStripMenuItem.Text = "Auto sections from image";
      autoSectionsFromImageToolStripMenuItem.Click +=  autoSectionsFromImageToolStripMenuItem_Click ;
      // 
      // trstColorPickerToolStripMenuItem
      // 
      trstColorPickerToolStripMenuItem.Name = "trstColorPickerToolStripMenuItem";
      trstColorPickerToolStripMenuItem.Size = new System.Drawing.Size( 211, 22 );
      trstColorPickerToolStripMenuItem.Text = "Test Color Picker";
      trstColorPickerToolStripMenuItem.Click +=  trstColorPickerToolStripMenuItem_Click ;
      // 
      // importXMLTiledMapToolStripMenuItem
      // 
      importXMLTiledMapToolStripMenuItem.Name = "importXMLTiledMapToolStripMenuItem";
      importXMLTiledMapToolStripMenuItem.Size = new System.Drawing.Size( 211, 22 );
      importXMLTiledMapToolStripMenuItem.Text = "Import XML TiledMap";
      importXMLTiledMapToolStripMenuItem.Click +=  importXMLTiledMapToolStripMenuItem_Click ;
      // 
      // RightToolStripPanel
      // 
      RightToolStripPanel.Location = new System.Drawing.Point( 0, 0 );
      RightToolStripPanel.Name = "RightToolStripPanel";
      RightToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
      RightToolStripPanel.RowMargin = new System.Windows.Forms.Padding( 3, 0, 0, 0 );
      RightToolStripPanel.Size = new System.Drawing.Size( 0, 0 );
      // 
      // LeftToolStripPanel
      // 
      LeftToolStripPanel.Location = new System.Drawing.Point( 0, 0 );
      LeftToolStripPanel.Name = "LeftToolStripPanel";
      LeftToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
      LeftToolStripPanel.RowMargin = new System.Windows.Forms.Padding( 3, 0, 0, 0 );
      LeftToolStripPanel.Size = new System.Drawing.Size( 0, 0 );
      // 
      // ContentPanel
      // 
      ContentPanel.Size = new System.Drawing.Size( 200, 100 );
      // 
      // panelMain
      // 
      panelMain.Anchor =    System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Bottom   |  System.Windows.Forms.AnchorStyles.Left   |  System.Windows.Forms.AnchorStyles.Right ;
      panelMain.Location = new System.Drawing.Point( 0, 60 );
      panelMain.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      panelMain.Name = "panelMain";
      panelMain.Size = new System.Drawing.Size( 1250, 586 );
      panelMain.TabIndex = 8;
      // 
      // FormAssetStudio
      // 
      AutoScaleDimensions = new System.Drawing.SizeF( 7F, 15F );
      AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      ClientSize = new System.Drawing.Size( 1250, 675 );
      Controls.Add( panelMain );
      Controls.Add( menuMain );
      Controls.Add( toolBar );
      Controls.Add( toolStripAsset );
      Controls.Add( toolStripLayeredMap );
      Controls.Add( toolStripTextbase );
      Controls.Add( statusBar );
      Icon = (System.Drawing.Icon)resources.GetObject( "$this.Icon" );
      IsMdiContainer = true;
      KeyPreview = true;
      Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      Name = "FormAssetStudio";
      Text = "Asset Studio";
      FormClosing +=  FormAssetStudio_FormClosing ;
      Load +=  FormAssetStudio_Load ;
      statusBar.ResumeLayout( false );
      statusBar.PerformLayout();
      toolStripLayeredMap.ResumeLayout( false );
      toolStripLayeredMap.PerformLayout();
      toolStripAsset.ResumeLayout( false );
      toolStripAsset.PerformLayout();
      toolStripTextbase.ResumeLayout( false );
      toolStripTextbase.PerformLayout();
      toolBar.ResumeLayout( false );
      toolBar.PerformLayout();
      menuMain.ResumeLayout( false );
      menuMain.PerformLayout();
      ResumeLayout( false );
      PerformLayout();
    }

    #endregion

    private System.Windows.Forms.StatusStrip statusBar;
    private System.Windows.Forms.ToolStripStatusLabel statusLabelFunctionInfo;
    private System.Windows.Forms.ToolStripStatusLabel statusLabelFunctionDetails;
    public System.Windows.Forms.ToolStrip toolStripLayeredMap;
    private System.Windows.Forms.ToolStripButton toolStripBtnTileMode;
    private System.Windows.Forms.ToolStripButton toolStripBtnBrushMode;
    private System.Windows.Forms.ToolStripButton toolStripBtnObjectMode;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    private System.Windows.Forms.ToolStripButton toolStripBtnObjectSnap;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
    private System.Windows.Forms.ToolStripButton toolStripBtnObjectProperties;
    private System.Windows.Forms.ToolStripButton toolStripBtnLayerObjects;
    private System.Windows.Forms.ToolStripButton toolStripBtnMapScripts;
    private System.Windows.Forms.ToolStripButton toolStripBtnMapRegions;
    private System.Windows.Forms.ToolStripButton toolStripBtnMapTrigger;
    public System.Windows.Forms.ToolStrip toolStripAsset;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateScreen;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateLabel;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateEdit;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateCombo;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateButton;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateCheckbox;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateRadioButton;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateTree;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateListBox;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateImageListBox;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateListView;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateDialog;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateSlider;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateScrollbar;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateImage;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
    private System.Windows.Forms.ToolStripButton toolStripBtnLayoutCenterHorz;
    private System.Windows.Forms.ToolStripButton toolStripBtnLayoutCenterVert;
    private System.Windows.Forms.ToolStripButton toolStripBtnLayoutCenterBoth;
    public System.Windows.Forms.ToolStrip toolStripTextbase;
    public System.Windows.Forms.ToolStripButton tsbtnAddEntry;
    public System.Windows.Forms.ToolStripButton tsbtnRemoveEntry;
    public System.Windows.Forms.ToolStripButton tsbtnAddTable;
    public System.Windows.Forms.ToolStripButton tsbtnRemoveTable;
    public System.Windows.Forms.ToolStripButton tsbtnAddLanguage;
    public System.Windows.Forms.ToolStripButton tsbtnChangeLanguage;
    public System.Windows.Forms.ToolStripButton tsbtnRemoveLanguage;
    private System.Windows.Forms.ToolStripLabel toolStripLabel1;
    public System.Windows.Forms.ToolStripComboBox toolStripComboTables;
    private System.Windows.Forms.ToolStripLabel toolStripLabel2;
    public System.Windows.Forms.ToolStripComboBox toolStripComboLanguage;
    private System.Windows.Forms.ToolStrip toolBar;
    private System.Windows.Forms.ToolStripButton toolStripBtnNewAsset;
    private System.Windows.Forms.ToolStripButton toolStripBtnOpenProject;
    private System.Windows.Forms.ToolStripButton toolStripBtnSave;
    private System.Windows.Forms.ToolStripButton toolStripBtnRefresh;
    private System.Windows.Forms.ToolStripButton toolStripBtnCopy;
    private System.Windows.Forms.ToolStripButton toolStripBtnZoomOut;
    private System.Windows.Forms.ToolStripButton toolStripBtnZoomIn;
    private System.Windows.Forms.MenuStrip menuMain;
    private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem saveasToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparatorAboveMRU;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparatorBelowMRU;
    private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem autoSectionsFromImageToolStripMenuItem;
    private System.Windows.Forms.ToolStripPanel BottomToolStripPanel;
    private System.Windows.Forms.ToolStripPanel TopToolStripPanel;
    private System.Windows.Forms.ToolStripPanel RightToolStripPanel;
    private System.Windows.Forms.ToolStripPanel LeftToolStripPanel;
    private System.Windows.Forms.ToolStripContentPanel ContentPanel;
    public System.Windows.Forms.ToolStripButton tsBtnExport;
    private System.Windows.Forms.ToolStripMenuItem trstColorPickerToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
    private System.Windows.Forms.ToolStripButton toolStripBtnZoomOutGlobal;
    private System.Windows.Forms.ToolStripButton toolStripBtnZoomInGlobal;
    private System.Windows.Forms.ToolStripButton toolStripBtnPathEditor;
    private System.Windows.Forms.ToolStripMenuItem importXMLTiledMapToolStripMenuItem;
    private System.Windows.Forms.ToolStripButton toolStripBtnToggleCollisionLayer;
    private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
    public System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem;
    private System.Windows.Forms.Timer timerDisplay;
    public DockPanel panelMain;
    private System.Windows.Forms.ToolStripButton toolStripBtnCreateTabControl;
    private System.Windows.Forms.ToolStripButton toolStripBtnSplitterPanel;
  }
}

