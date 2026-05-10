using WeifenLuo.WinFormsUI.Docking;

namespace AssetStudio
{
  partial class FormProject
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose( bool disposing )
    {
      if ( disposing && ( components != null ) )
      {
        components.Dispose();
      }
      base.Dispose( disposing );
    }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormProject));
            panelProps = new System.Windows.Forms.Panel();
            splitContainerV = new System.Windows.Forms.SplitContainer();
            treeAssets = new MultiSelectTreeview.MultiSelectTreeview();
            contextMenuAssets = new System.Windows.Forms.ContextMenuStrip( components );
            ( (System.ComponentModel.ISupportInitialize)splitContainerV ).BeginInit();
            splitContainerV.Panel1.SuspendLayout();
            splitContainerV.Panel2.SuspendLayout();
            splitContainerV.SuspendLayout();
            SuspendLayout();
            // 
            // panelProps
            // 
            panelProps.Dock = System.Windows.Forms.DockStyle.Fill;
            panelProps.Location = new System.Drawing.Point( 0, 0 );
            panelProps.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
            panelProps.Name = "panelProps";
            panelProps.Size = new System.Drawing.Size( 415, 438 );
            panelProps.TabIndex = 3;
            panelProps.SizeChanged +=  panelProps_SizeChanged ;
            // 
            // splitContainerV
            // 
            splitContainerV.Anchor =    System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Bottom   |  System.Windows.Forms.AnchorStyles.Left   |  System.Windows.Forms.AnchorStyles.Right ;
            splitContainerV.Location = new System.Drawing.Point( 0, 0 );
            splitContainerV.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
            splitContainerV.Name = "splitContainerV";
            splitContainerV.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerV.Panel1
            // 
            splitContainerV.Panel1.Controls.Add( treeAssets );
            // 
            // splitContainerV.Panel2
            // 
            splitContainerV.Panel2.Controls.Add( panelProps );
            splitContainerV.Size = new System.Drawing.Size( 415, 729 );
            splitContainerV.SplitterDistance = 286;
            splitContainerV.SplitterWidth = 5;
            splitContainerV.TabIndex = 4;
            // 
            // treeAssets
            // 
            treeAssets.AllowDrop = true;
            treeAssets.ContextMenuStrip = contextMenuAssets;
            treeAssets.Dock = System.Windows.Forms.DockStyle.Fill;
            treeAssets.Location = new System.Drawing.Point( 0, 0 );
            treeAssets.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
            treeAssets.Name = "treeAssets";
            treeAssets.SelectedNodes = (System.Collections.Generic.List<System.Windows.Forms.TreeNode>)resources.GetObject( "treeAssets.SelectedNodes" );
            treeAssets.Size = new System.Drawing.Size( 415, 286 );
            treeAssets.TabIndex = 1;
            treeAssets.AfterSelect +=  treeAssets_AfterSelect ;
            treeAssets.DragDrop +=  treeAssets_DragDrop ;
            treeAssets.DragEnter +=  treeAssets_DragEnter ;
            treeAssets.DragOver +=  treeAssets_DragOver ;
            treeAssets.KeyDown +=  treeAssets_KeyDown ;
            treeAssets.MouseClick +=  treeAssets_MouseClick ;
            treeAssets.MouseDoubleClick +=  treeAssets_MouseDoubleClick ;
            // 
            // contextMenuAssets
            // 
            contextMenuAssets.Name = "contextMenuAssets";
            contextMenuAssets.Size = new System.Drawing.Size( 61, 4 );
            contextMenuAssets.Opening +=  contextMenuAssets_Opening ;
            // 
            // FormProject
            // 
            AutoScaleDimensions = new System.Drawing.SizeF( 7F, 15F );
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size( 415, 729 );
            Controls.Add( splitContainerV );
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormProject";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            Text = "FormProject";
            Load +=  FormProject_Load ;
            splitContainerV.Panel1.ResumeLayout( false );
            splitContainerV.Panel2.ResumeLayout( false );
            ( (System.ComponentModel.ISupportInitialize)splitContainerV ).EndInit();
            splitContainerV.ResumeLayout( false );
            ResumeLayout( false );
        }
        #endregion

        public MultiSelectTreeview.MultiSelectTreeview treeAssets;
    public System.Windows.Forms.Panel panelProps;
    private System.Windows.Forms.SplitContainer splitContainerV;
        private System.Windows.Forms.ContextMenuStrip contextMenuAssets;
    }
}