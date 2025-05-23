using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    public partial class LayeredTileMapProps : AssetPropsBase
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
        if ( disposing && ( components != null ) )
        {
          components.Dispose();
        }
        base.Dispose( disposing );
      }

      #region Vom Komponenten-Designer generierter Code

      /// <summary> 
      /// Erforderliche Methode für die Designerunterstützung. 
      /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
      /// </summary>
      private void InitializeComponent()
      {
      this.components = new System.ComponentModel.Container();
      this.groupLayer = new System.Windows.Forms.GroupBox();
      this.groupLayers = new System.Windows.Forms.GroupBox();
      this.listLayers = new System.Windows.Forms.ListView();
      this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.btnMoveDown = new System.Windows.Forms.Button();
      this.btnRemoveFrame = new System.Windows.Forms.Button();
      this.btnMoveUp = new System.Windows.Forms.Button();
      this.btnCopyFrame = new System.Windows.Forms.Button();
      this.btnAddFrame = new System.Windows.Forms.Button();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.btnBrowseFile = new System.Windows.Forms.Button();
      this.editFilename = new System.Windows.Forms.TextBox();
      this.label1 = new System.Windows.Forms.Label();
      this.m_ToolTip = new System.Windows.Forms.ToolTip(this.components);
      this.groupLayers.SuspendLayout();
      this.groupBox1.SuspendLayout();
      this.SuspendLayout();
      // 
      // groupLayer
      // 
      this.groupLayer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.groupLayer.Location = new System.Drawing.Point(3, 289);
      this.groupLayer.Name = "groupLayer";
      this.groupLayer.Size = new System.Drawing.Size(311, 232);
      this.groupLayer.TabIndex = 4;
      this.groupLayer.TabStop = false;
      this.groupLayer.Text = "Current Layer";
      // 
      // groupLayers
      // 
      this.groupLayers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.groupLayers.Controls.Add(this.listLayers);
      this.groupLayers.Controls.Add(this.btnMoveDown);
      this.groupLayers.Controls.Add(this.btnRemoveFrame);
      this.groupLayers.Controls.Add(this.btnMoveUp);
      this.groupLayers.Controls.Add(this.btnCopyFrame);
      this.groupLayers.Controls.Add(this.btnAddFrame);
      this.groupLayers.Location = new System.Drawing.Point(3, 55);
      this.groupLayers.Name = "groupLayers";
      this.groupLayers.Size = new System.Drawing.Size(311, 228);
      this.groupLayers.TabIndex = 5;
      this.groupLayers.TabStop = false;
      this.groupLayers.Text = "Layers";
      // 
      // listLayers
      // 
      this.listLayers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.listLayers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader4,
            this.columnHeader1,
            this.columnHeader5,
            this.columnHeader2,
            this.columnHeader3});
      this.listLayers.FullRowSelect = true;
      this.listLayers.HideSelection = false;
      this.listLayers.Location = new System.Drawing.Point(7, 101);
      this.listLayers.MultiSelect = false;
      this.listLayers.Name = "listLayers";
      this.listLayers.Size = new System.Drawing.Size(298, 110);
      this.listLayers.TabIndex = 1;
      this.listLayers.UseCompatibleStateImageBehavior = false;
      this.listLayers.View = System.Windows.Forms.View.Details;
      this.listLayers.ItemActivate += new System.EventHandler(this.listLayers_ItemActivate);
      this.listLayers.SelectedIndexChanged += new System.EventHandler(this.listFrames_SelectedIndexChanged);
      this.listLayers.MouseClick += new System.Windows.Forms.MouseEventHandler(this.listLayers_MouseClick);
      // 
      // columnHeader4
      // 
      this.columnHeader4.Text = "V";
      this.columnHeader4.Width = 20;
      // 
      // columnHeader1
      // 
      this.columnHeader1.Text = "Type";
      this.columnHeader1.Width = 41;
      // 
      // columnHeader5
      // 
      this.columnHeader5.Text = "L";
      this.columnHeader5.Width = 20;
      // 
      // columnHeader2
      // 
      this.columnHeader2.Text = "Name";
      this.columnHeader2.Width = 100;
      // 
      // columnHeader3
      // 
      this.columnHeader3.Text = "Tileset";
      // 
      // btnMoveDown
      // 
      this.btnMoveDown.Enabled = false;
      this.btnMoveDown.Location = new System.Drawing.Point(149, 48);
      this.btnMoveDown.Name = "btnMoveDown";
      this.btnMoveDown.Size = new System.Drawing.Size(56, 23);
      this.btnMoveDown.TabIndex = 0;
      this.btnMoveDown.Text = "Down";
      this.btnMoveDown.UseVisualStyleBackColor = true;
      this.btnMoveDown.Click += new System.EventHandler(this.btnMoveDown_Click);
      // 
      // btnRemoveFrame
      // 
      this.btnRemoveFrame.Enabled = false;
      this.btnRemoveFrame.Location = new System.Drawing.Point(149, 19);
      this.btnRemoveFrame.Name = "btnRemoveFrame";
      this.btnRemoveFrame.Size = new System.Drawing.Size(56, 23);
      this.btnRemoveFrame.TabIndex = 0;
      this.btnRemoveFrame.Text = "Remove";
      this.btnRemoveFrame.UseVisualStyleBackColor = true;
      this.btnRemoveFrame.Click += new System.EventHandler(this.btnRemoveFrame_Click);
      // 
      // btnMoveUp
      // 
      this.btnMoveUp.Enabled = false;
      this.btnMoveUp.Location = new System.Drawing.Point(78, 48);
      this.btnMoveUp.Name = "btnMoveUp";
      this.btnMoveUp.Size = new System.Drawing.Size(56, 23);
      this.btnMoveUp.TabIndex = 0;
      this.btnMoveUp.Text = "Up";
      this.btnMoveUp.UseVisualStyleBackColor = true;
      this.btnMoveUp.Click += new System.EventHandler(this.btnMoveUp_Click);
      // 
      // btnCopyFrame
      // 
      this.btnCopyFrame.Enabled = false;
      this.btnCopyFrame.Location = new System.Drawing.Point(78, 19);
      this.btnCopyFrame.Name = "btnCopyFrame";
      this.btnCopyFrame.Size = new System.Drawing.Size(56, 23);
      this.btnCopyFrame.TabIndex = 0;
      this.btnCopyFrame.Text = "Copy";
      this.btnCopyFrame.UseVisualStyleBackColor = true;
      this.btnCopyFrame.Click += new System.EventHandler(this.btnCopyFrame_Click);
      // 
      // btnAddFrame
      // 
      this.btnAddFrame.Location = new System.Drawing.Point(7, 19);
      this.btnAddFrame.Name = "btnAddFrame";
      this.btnAddFrame.Size = new System.Drawing.Size(56, 23);
      this.btnAddFrame.TabIndex = 0;
      this.btnAddFrame.Text = "Add";
      this.btnAddFrame.UseVisualStyleBackColor = true;
      this.btnAddFrame.Click += new System.EventHandler(this.btnAddFrame_Click);
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.btnBrowseFile);
      this.groupBox1.Controls.Add(this.editFilename);
      this.groupBox1.Controls.Add(this.label1);
      this.groupBox1.Location = new System.Drawing.Point(3, 4);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(243, 45);
      this.groupBox1.TabIndex = 6;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Map";
      // 
      // btnBrowseFile
      // 
      this.btnBrowseFile.Location = new System.Drawing.Point(212, 13);
      this.btnBrowseFile.Name = "btnBrowseFile";
      this.btnBrowseFile.Size = new System.Drawing.Size(25, 20);
      this.btnBrowseFile.TabIndex = 2;
      this.btnBrowseFile.Text = "...";
      this.btnBrowseFile.UseVisualStyleBackColor = true;
      this.btnBrowseFile.Click += new System.EventHandler(this.btnBrowseFile_Click);
      // 
      // editFilename
      // 
      this.editFilename.Enabled = false;
      this.editFilename.Location = new System.Drawing.Point(78, 13);
      this.editFilename.Name = "editFilename";
      this.editFilename.Size = new System.Drawing.Size(128, 20);
      this.editFilename.TabIndex = 1;
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(7, 16);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(52, 13);
      this.label1.TabIndex = 0;
      this.label1.Text = "Filename:";
      // 
      // LayeredTileMapProps
      // 
      this.ClientSize = new System.Drawing.Size(326, 524);
      this.Controls.Add(this.groupBox1);
      this.Controls.Add(this.groupLayer);
      this.Controls.Add(this.groupLayers);
      this.Name = "LayeredTileMapProps";
      this.groupLayers.ResumeLayout(false);
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.ResumeLayout(false);

      }

      #endregion

      private GroupBox groupLayer;
      private GroupBox groupLayers;
      private ColumnHeader columnHeader1;
      private ColumnHeader columnHeader2;
      private Button btnMoveDown;
      private Button btnRemoveFrame;
      private Button btnMoveUp;
      private Button btnCopyFrame;
      private Button btnAddFrame;
      private ColumnHeader columnHeader3;
      private GroupBox groupBox1;
      private Label label1;
      private Button btnBrowseFile;
      private TextBox editFilename;
      private ColumnHeader columnHeader4;
      private ToolTip m_ToolTip;
      private ColumnHeader columnHeader5;
      public ListView listLayers;
    }
  }
}
