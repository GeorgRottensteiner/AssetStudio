using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class MipMapListEditor : ModalForm
  {
    private System.Windows.Forms.ListView listColumns;
    private System.Windows.Forms.ColumnHeader columnHeader1;
    private System.Windows.Forms.ColumnHeader columnHeader2;
    private System.Windows.Forms.Button btnCreate;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnClose;
    private List<string>     fileList = new List<string>();
    private System.Windows.Forms.Button btnMoveUp;
    private System.Windows.Forms.Button btnMoveDown;
    private AssetProject Project = null;
  


    public MipMapListEditor( AssetProject project, object value, object tag )
    {
      Project = project;
      fileList = ( (GR.Generic.Tupel<string, List<string>> )value ).second;
      InitializeComponent();

      Assets.AssetTextbase textAsset = (Assets.AssetTextbase)project.FindAsset( AssetType.TEXT_BASE, project.GUIManager.DatabaseAsset );
      GR.Text.Textbase.Table table = null;
      if ( textAsset != null )
      {
        table = textAsset.m_Textbase.FindTable( project.GUIManager.DatabaseTable );
      }

      foreach ( var file in fileList )
      {
        System.Windows.Forms.ListViewItem  item = new System.Windows.Forms.ListViewItem( file );
        item.SubItems.Add( "0x0" );
        item.Tag = file;

        listColumns.Items.Add( item );
      }
      if ( table != null )
      {
        if ( ( table.LangID == 0 )
        &&   ( table.LangCount > 0 ) )
        {
          table.LangID = table.Language( 0 );
        }
      }
    }



    private void InitializeComponent()
    {
      this.listColumns = new System.Windows.Forms.ListView();
      this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.btnCreate = new System.Windows.Forms.Button();
      this.btnDelete = new System.Windows.Forms.Button();
      this.btnClose = new System.Windows.Forms.Button();
      this.btnMoveUp = new System.Windows.Forms.Button();
      this.btnMoveDown = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // listColumns
      // 
      this.listColumns.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
      this.listColumns.FullRowSelect = true;
      this.listColumns.HideSelection = false;
      this.listColumns.Location = new System.Drawing.Point(12, 12);
      this.listColumns.Name = "listColumns";
      this.listColumns.Size = new System.Drawing.Size(477, 341);
      this.listColumns.TabIndex = 0;
      this.listColumns.UseCompatibleStateImageBehavior = false;
      this.listColumns.View = System.Windows.Forms.View.Details;
      this.listColumns.SelectedIndexChanged += new System.EventHandler(this.listColumns_SelectedIndexChanged);
      // 
      // columnHeader1
      // 
      this.columnHeader1.Text = "Images";
      this.columnHeader1.Width = 296;
      // 
      // columnHeader2
      // 
      this.columnHeader2.Text = "Size";
      this.columnHeader2.Width = 145;
      // 
      // btnCreate
      // 
      this.btnCreate.Location = new System.Drawing.Point(12, 359);
      this.btnCreate.Name = "btnCreate";
      this.btnCreate.Size = new System.Drawing.Size(75, 23);
      this.btnCreate.TabIndex = 4;
      this.btnCreate.Text = "Add";
      this.btnCreate.UseVisualStyleBackColor = true;
      this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
      // 
      // btnDelete
      // 
      this.btnDelete.Enabled = false;
      this.btnDelete.Location = new System.Drawing.Point(93, 359);
      this.btnDelete.Name = "btnDelete";
      this.btnDelete.Size = new System.Drawing.Size(75, 23);
      this.btnDelete.TabIndex = 5;
      this.btnDelete.Text = "Delete";
      this.btnDelete.UseVisualStyleBackColor = true;
      this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
      // 
      // btnClose
      // 
      this.btnClose.Location = new System.Drawing.Point(521, 359);
      this.btnClose.Name = "btnClose";
      this.btnClose.Size = new System.Drawing.Size(75, 23);
      this.btnClose.TabIndex = 6;
      this.btnClose.Text = "Close";
      this.btnClose.UseVisualStyleBackColor = true;
      this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
      // 
      // btnMoveUp
      // 
      this.btnMoveUp.Enabled = false;
      this.btnMoveUp.Location = new System.Drawing.Point(174, 359);
      this.btnMoveUp.Name = "btnMoveUp";
      this.btnMoveUp.Size = new System.Drawing.Size(40, 23);
      this.btnMoveUp.TabIndex = 4;
      this.btnMoveUp.Text = "▲";
      this.btnMoveUp.UseVisualStyleBackColor = true;
      this.btnMoveUp.Click += new System.EventHandler(this.btnMoveUp_Click);
      // 
      // btnMoveDown
      // 
      this.btnMoveDown.Enabled = false;
      this.btnMoveDown.Location = new System.Drawing.Point(220, 359);
      this.btnMoveDown.Name = "btnMoveDown";
      this.btnMoveDown.Size = new System.Drawing.Size(42, 23);
      this.btnMoveDown.TabIndex = 4;
      this.btnMoveDown.Text = "▼";
      this.btnMoveDown.UseVisualStyleBackColor = true;
      this.btnMoveDown.Click += new System.EventHandler(this.btnMoveDown_Click);
      // 
      // MipMapListEditor
      // 
      this.ClientSize = new System.Drawing.Size(608, 394);
      this.Controls.Add(this.btnClose);
      this.Controls.Add(this.btnDelete);
      this.Controls.Add(this.btnMoveDown);
      this.Controls.Add(this.btnMoveUp);
      this.Controls.Add(this.btnCreate);
      this.Controls.Add(this.listColumns);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "MipMapListEditor";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.Text = "MipMap List Editor";
      this.ResumeLayout(false);

    }



    private void btnClose_Click( object sender, EventArgs e )
    {
      Close();
    }



    private void btnCreate_Click( object sender, EventArgs e )
    {
      OpenFileDialog      openFile = new OpenFileDialog();

      openFile.Filter     = "Image Files|*.png;*.igf;*.tga;*.bmp;*.gri|All Files|*.*"; ;

      openFile.InitialDirectory = Project.BasePath;
      openFile.CheckFileExists = false;

      if ( openFile.ShowDialog() != DialogResult.OK )
      {
        return;
      }

      string    fileName = openFile.FileName;

      fileName = GR.Path.RelativePathTo( Project.BasePath, true, fileName, false );
      fileName = fileName.Replace( '\\', '/' );
      System.Windows.Forms.ListViewItem  item = new System.Windows.Forms.ListViewItem( fileName );
      item.SubItems.Add( "0x0" );
      item.Tag = fileName;

      listColumns.Items.Add( item );

      fileList.Add( fileName );

      Project.Modified = true;
      Project.MainForm.InvalidateAssetPreview();
    }



    private void listColumns_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( listColumns.SelectedItems.Count == 0 )
      {
        btnDelete.Enabled = false;
        btnMoveDown.Enabled = false;
        btnMoveUp.Enabled = false;
        return;
      }
      btnMoveDown.Enabled = ( listColumns.SelectedIndices[0] + 1 < listColumns.Items.Count );
      btnMoveUp.Enabled = ( listColumns.SelectedIndices[0] > 0 );
      btnDelete.Enabled = true;
    }



    private void btnDelete_Click( object sender, EventArgs e )
    {
      if ( listColumns.SelectedItems.Count == 0 )
      {
        return;
      }
      var file = (string)listColumns.SelectedItems[0].Tag;
      fileList.Remove( file );

      listColumns.Items.RemoveAt( listColumns.SelectedIndices[0] );
      Project.Modified = true;
      Project.MainForm.InvalidateAssetPreview();
    }



    private void btnMoveDown_Click( object sender, EventArgs e )
    {
      if ( listColumns.SelectedItems.Count == 0 )
      {
        return;
      }
      if ( listColumns.SelectedIndices[0] + 1 >= listColumns.Items.Count )
      {
        return;
      }
      int     oldIndex = listColumns.SelectedIndices[0];
      int     newIndex = listColumns.SelectedIndices[0] + 1;
      var file = (string)listColumns.SelectedItems[0].Tag;

      fileList.RemoveAt( oldIndex );
      fileList.Insert( newIndex, file );

      System.Windows.Forms.ListViewItem item = listColumns.SelectedItems[0];
      listColumns.Items.RemoveAt( oldIndex );
      listColumns.Items.Insert( newIndex, item );

      Project.Modified = true;
      Project.MainForm.InvalidateAssetPreview();
    }



    private void btnMoveUp_Click( object sender, EventArgs e )
    {
      if ( listColumns.SelectedItems.Count == 0 )
      {
        return;
      }
      if ( listColumns.SelectedIndices[0] == 0 )
      {
        return;
      }
      int oldIndex = listColumns.SelectedIndices[0];
      int newIndex = listColumns.SelectedIndices[0] - 1;
      var file = (string)listColumns.SelectedItems[0].Tag;

      fileList.RemoveAt( oldIndex );
      fileList.Insert( newIndex, file );

      System.Windows.Forms.ListViewItem item = listColumns.SelectedItems[0];
      listColumns.Items.RemoveAt( oldIndex );
      listColumns.Items.Insert( newIndex, item );

      Project.Modified = true;
      Project.MainForm.InvalidateAssetPreview();
    }

  }
}
