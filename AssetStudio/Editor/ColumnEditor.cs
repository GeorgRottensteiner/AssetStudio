using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.Editor
{
  public class ColumnEditor : ModalForm
  {
    private System.Windows.Forms.ListView listColumns;
    private System.Windows.Forms.ColumnHeader columnHeader1;
    private System.Windows.Forms.ColumnHeader columnHeader2;
    private System.Windows.Forms.Button btnCreate;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox editName;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox editWidth;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.ComboBox comboAlignment;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.ColumnHeader columnHeader3;
    private GUI.Components.GUIListControl     listControl = null;
    private System.Windows.Forms.ComboBox comboDBText;
    private System.Windows.Forms.CheckBox checkColumnNameFromDB;
    private System.Windows.Forms.Button btnMoveUp;
    private System.Windows.Forms.Button btnMoveDown;
    private AssetProject Project = null;
  


    public ColumnEditor( AssetProject project, object value, object tag )
    {
      Project = project;
      listControl = (GUI.Components.GUIListControl)( ( Assets.GUIElement)tag ).Component;
      InitializeComponent();

      comboAlignment.Items.Add( "Left" );
      comboAlignment.Items.Add( "Center" );
      comboAlignment.Items.Add( "Right" );
      comboAlignment.SelectedItem = "Left";

      Assets.Textbase textAsset = (Assets.Textbase)project.FindAsset( AssetType.TEXT_BASE, project.GUIManager.DatabaseAsset );
      GR.Text.Textbase.Table table = null;
      if ( textAsset != null )
      {
        table = textAsset.m_Textbase.FindTable( project.GUIManager.DatabaseTable );
      }

      foreach ( GUI.Components.GUIListControl.Column column in listControl.Columns )
      {
        if ( ( column.DBTextID != -1 )
        &&   ( table != null ) )
        {
          column.Name = table.Entry( column.DBTextID );
        }

        System.Windows.Forms.ListViewItem  item = new System.Windows.Forms.ListViewItem( column.Name );
        item.SubItems.Add( column.Width.ToString() );
        item.SubItems.Add( column.Alignment.ToString() );
        item.Tag = column;



        listColumns.Items.Add( item );
      }
      if ( table != null )
      {
        if ( ( table.LangID == 0 )
        &&   ( table.LangCount > 0 ) )
        {
          table.LangID = table.Language( 0 );
        }

        for ( int i = 0; i < table.EntryCount; ++i )
        {
          comboDBText.Items.Add( i.ToString() + ":" + table.Entry( i ) );
        }
      }

      checkColumnNameFromDB.Checked = ( ( listControl.Flags & AssetStudio.GUI.GUIConstants.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 );
    }



    private void InitializeComponent()
    {
      this.listColumns = new System.Windows.Forms.ListView();
      this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
      this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
      this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
      this.btnCreate = new System.Windows.Forms.Button();
      this.btnDelete = new System.Windows.Forms.Button();
      this.label1 = new System.Windows.Forms.Label();
      this.editName = new System.Windows.Forms.TextBox();
      this.label2 = new System.Windows.Forms.Label();
      this.editWidth = new System.Windows.Forms.TextBox();
      this.label3 = new System.Windows.Forms.Label();
      this.comboAlignment = new System.Windows.Forms.ComboBox();
      this.btnClose = new System.Windows.Forms.Button();
      this.comboDBText = new System.Windows.Forms.ComboBox();
      this.checkColumnNameFromDB = new System.Windows.Forms.CheckBox();
      this.btnMoveUp = new System.Windows.Forms.Button();
      this.btnMoveDown = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // listColumns
      // 
      this.listColumns.Columns.AddRange( new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3} );
      this.listColumns.FullRowSelect = true;
      this.listColumns.HideSelection = false;
      this.listColumns.Location = new System.Drawing.Point( 12, 12 );
      this.listColumns.Name = "listColumns";
      this.listColumns.Size = new System.Drawing.Size( 250, 341 );
      this.listColumns.TabIndex = 0;
      this.listColumns.UseCompatibleStateImageBehavior = false;
      this.listColumns.View = System.Windows.Forms.View.Details;
      this.listColumns.SelectedIndexChanged += new System.EventHandler( this.listColumns_SelectedIndexChanged );
      // 
      // columnHeader1
      // 
      this.columnHeader1.Text = "Column";
      // 
      // columnHeader2
      // 
      this.columnHeader2.Text = "Width";
      this.columnHeader2.Width = 75;
      // 
      // columnHeader3
      // 
      this.columnHeader3.Text = "Align";
      this.columnHeader3.Width = 111;
      // 
      // btnCreate
      // 
      this.btnCreate.Location = new System.Drawing.Point( 12, 359 );
      this.btnCreate.Name = "btnCreate";
      this.btnCreate.Size = new System.Drawing.Size( 75, 23 );
      this.btnCreate.TabIndex = 4;
      this.btnCreate.Text = "Add";
      this.btnCreate.UseVisualStyleBackColor = true;
      this.btnCreate.Click += new System.EventHandler( this.btnCreate_Click );
      // 
      // btnDelete
      // 
      this.btnDelete.Enabled = false;
      this.btnDelete.Location = new System.Drawing.Point( 93, 359 );
      this.btnDelete.Name = "btnDelete";
      this.btnDelete.Size = new System.Drawing.Size( 75, 23 );
      this.btnDelete.TabIndex = 5;
      this.btnDelete.Text = "Delete";
      this.btnDelete.UseVisualStyleBackColor = true;
      this.btnDelete.Click += new System.EventHandler( this.btnDelete_Click );
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point( 268, 15 );
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size( 38, 13 );
      this.label1.TabIndex = 2;
      this.label1.Text = "Name:";
      // 
      // editName
      // 
      this.editName.Location = new System.Drawing.Point( 404, 12 );
      this.editName.Name = "editName";
      this.editName.Size = new System.Drawing.Size( 192, 20 );
      this.editName.TabIndex = 1;
      this.editName.TextChanged += new System.EventHandler( this.editName_TextChanged );
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point( 268, 68 );
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size( 38, 13 );
      this.label2.TabIndex = 2;
      this.label2.Text = "Width:";
      // 
      // editWidth
      // 
      this.editWidth.Location = new System.Drawing.Point( 331, 65 );
      this.editWidth.Name = "editWidth";
      this.editWidth.Size = new System.Drawing.Size( 146, 20 );
      this.editWidth.TabIndex = 2;
      this.editWidth.TextChanged += new System.EventHandler( this.editWidth_TextChanged );
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point( 268, 94 );
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size( 56, 13 );
      this.label3.TabIndex = 2;
      this.label3.Text = "Alignment:";
      // 
      // comboAlignment
      // 
      this.comboAlignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboAlignment.FormattingEnabled = true;
      this.comboAlignment.Location = new System.Drawing.Point( 331, 91 );
      this.comboAlignment.Name = "comboAlignment";
      this.comboAlignment.Size = new System.Drawing.Size( 146, 21 );
      this.comboAlignment.TabIndex = 3;
      this.comboAlignment.SelectedIndexChanged += new System.EventHandler( this.comboAlignment_SelectedIndexChanged );
      // 
      // btnClose
      // 
      this.btnClose.Location = new System.Drawing.Point( 521, 359 );
      this.btnClose.Name = "btnClose";
      this.btnClose.Size = new System.Drawing.Size( 75, 23 );
      this.btnClose.TabIndex = 6;
      this.btnClose.Text = "Close";
      this.btnClose.UseVisualStyleBackColor = true;
      this.btnClose.Click += new System.EventHandler( this.btnClose_Click );
      // 
      // comboDBText
      // 
      this.comboDBText.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboDBText.Enabled = false;
      this.comboDBText.FormattingEnabled = true;
      this.comboDBText.Location = new System.Drawing.Point( 404, 38 );
      this.comboDBText.Name = "comboDBText";
      this.comboDBText.Size = new System.Drawing.Size( 192, 21 );
      this.comboDBText.TabIndex = 7;
      this.comboDBText.SelectedIndexChanged += new System.EventHandler( this.comboDBText_SelectedIndexChanged );
      // 
      // checkColumnNameFromDB
      // 
      this.checkColumnNameFromDB.AutoSize = true;
      this.checkColumnNameFromDB.Location = new System.Drawing.Point( 331, 14 );
      this.checkColumnNameFromDB.Name = "checkColumnNameFromDB";
      this.checkColumnNameFromDB.Size = new System.Drawing.Size( 67, 17 );
      this.checkColumnNameFromDB.TabIndex = 8;
      this.checkColumnNameFromDB.Text = "From DB";
      this.checkColumnNameFromDB.UseVisualStyleBackColor = true;
      this.checkColumnNameFromDB.CheckedChanged += new System.EventHandler( this.checkColumnNameFromDB_CheckedChanged );
      // 
      // btnMoveUp
      // 
      this.btnMoveUp.Enabled = false;
      this.btnMoveUp.Location = new System.Drawing.Point( 174, 359 );
      this.btnMoveUp.Name = "btnMoveUp";
      this.btnMoveUp.Size = new System.Drawing.Size( 40, 23 );
      this.btnMoveUp.TabIndex = 4;
      this.btnMoveUp.Text = "Up";
      this.btnMoveUp.UseVisualStyleBackColor = true;
      this.btnMoveUp.Click += new System.EventHandler( this.btnMoveUp_Click );
      // 
      // btnMoveDown
      // 
      this.btnMoveDown.Enabled = false;
      this.btnMoveDown.Location = new System.Drawing.Point( 220, 359 );
      this.btnMoveDown.Name = "btnMoveDown";
      this.btnMoveDown.Size = new System.Drawing.Size( 42, 23 );
      this.btnMoveDown.TabIndex = 4;
      this.btnMoveDown.Text = "Down";
      this.btnMoveDown.UseVisualStyleBackColor = true;
      this.btnMoveDown.Click += new System.EventHandler( this.btnMoveDown_Click );
      // 
      // ColumnEditor
      // 
      this.ClientSize = new System.Drawing.Size( 608, 394 );
      this.Controls.Add( this.checkColumnNameFromDB );
      this.Controls.Add( this.comboDBText );
      this.Controls.Add( this.comboAlignment );
      this.Controls.Add( this.editWidth );
      this.Controls.Add( this.editName );
      this.Controls.Add( this.label3 );
      this.Controls.Add( this.label2 );
      this.Controls.Add( this.label1 );
      this.Controls.Add( this.btnClose );
      this.Controls.Add( this.btnDelete );
      this.Controls.Add( this.btnMoveDown );
      this.Controls.Add( this.btnMoveUp );
      this.Controls.Add( this.btnCreate );
      this.Controls.Add( this.listColumns );
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "ColumnEditor";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.Text = "Column Editor";
      this.ResumeLayout( false );
      this.PerformLayout();

    }



    private void btnClose_Click( object sender, EventArgs e )
    {
      Close();
    }



    private void btnCreate_Click( object sender, EventArgs e )
    {
      GUI.Components.GUIListControl.Column column = new AssetStudio.GUI.Components.GUIListControl.Column();

      column.Name       = editName.Text;
      column.Width      = GR.Convert.ToI32( editWidth.Text );
      switch ( comboAlignment.SelectedIndex )
      {
        case 0:
          column.Alignment = AssetStudio.GUI.GUIConstants.AlignmentFlagType.LEFT;
          break;
        case 1:
          column.Alignment = AssetStudio.GUI.GUIConstants.AlignmentFlagType.CENTER;
          break;
        case 2:
          column.Alignment = AssetStudio.GUI.GUIConstants.AlignmentFlagType.RIGHT;
          break;
      }
      listControl.Columns.Add( column );

      System.Windows.Forms.ListViewItem  item = new System.Windows.Forms.ListViewItem( column.Name );
      item.SubItems.Add( column.Width.ToString() );
      item.SubItems.Add( column.Alignment.ToString() );
      item.Tag = column;

      listColumns.Items.Add( item );

      Project.Modified = true;
      Project.MainForm.InvalidateAssetPreview();
    }



    private void editName_TextChanged( object sender, EventArgs e )
    {
      if ( listColumns.SelectedItems.Count == 0 )
      {
        return;
      }
      GUI.Components.GUIListControl.Column column = (GUI.Components.GUIListControl.Column)listColumns.SelectedItems[0].Tag;

      if ( column.Name != editName.Text )
      {
        column.Name = editName.Text;
        Project.Modified = true;
        Project.MainForm.InvalidateAssetPreview();
      }
    }



    private void editWidth_TextChanged( object sender, EventArgs e )
    {
      if ( listColumns.SelectedItems.Count == 0 )
      {
        return;
      }
      GUI.Components.GUIListControl.Column column = (GUI.Components.GUIListControl.Column)listColumns.SelectedItems[0].Tag;

      int     colWidth = GR.Convert.ToI32( editWidth.Text );
      if ( column.Width != colWidth )
      {
        column.Width = colWidth;

        listColumns.SelectedItems[0].SubItems[1].Text = colWidth.ToString();
        Project.Modified = true;
        Project.MainForm.InvalidateAssetPreview();
      }
    }



    private void comboAlignment_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( listColumns.SelectedItems.Count == 0 )
      {
        return;
      }
      GUI.Components.GUIListControl.Column column = (GUI.Components.GUIListControl.Column)listColumns.SelectedItems[0].Tag;

      AssetStudio.GUI.GUIConstants.AlignmentFlagType  alignment = AssetStudio.GUI.GUIConstants.AlignmentFlagType.LEFT;
      switch ( comboAlignment.SelectedIndex )
      {
        case 0:
          alignment = AssetStudio.GUI.GUIConstants.AlignmentFlagType.LEFT;
          break;
        case 1:
          alignment = AssetStudio.GUI.GUIConstants.AlignmentFlagType.CENTER;
          break;
        case 2:
          alignment = AssetStudio.GUI.GUIConstants.AlignmentFlagType.RIGHT;
          break;
      }
      if ( column.Alignment != alignment )
      {
        column.Alignment = alignment;

        listColumns.SelectedItems[0].SubItems[2].Text = column.Alignment.ToString();

        Project.Modified = true;
        Project.MainForm.InvalidateAssetPreview();
      }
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
      GUI.Components.GUIListControl.Column column = (GUI.Components.GUIListControl.Column)listColumns.SelectedItems[0].Tag;

      editName.Text = column.Name;
      editWidth.Text = column.Width.ToString();

      switch ( column.Alignment )
      {
        case AssetStudio.GUI.GUIConstants.AlignmentFlagType.LEFT:
          comboAlignment.SelectedIndex = 0;
          break;
        case AssetStudio.GUI.GUIConstants.AlignmentFlagType.CENTER:
          comboAlignment.SelectedIndex = 1;
          break;
        case AssetStudio.GUI.GUIConstants.AlignmentFlagType.RIGHT:
          comboAlignment.SelectedIndex = 2;
          break;
      }
      if ( column.DBTextID != -1 )
      {
        comboDBText.SelectedIndex = column.DBTextID;
      }
      checkColumnNameFromDB.Checked = ( column.DBTextID != -1 );
    }



    private void checkColumnNameFromDB_CheckedChanged( object sender, EventArgs e )
    {
      if ( listColumns.SelectedItems.Count == 0 )
      {
        return;
      }

      GUI.Components.GUIListControl.Column column = (GUI.Components.GUIListControl.Column)listColumns.SelectedItems[0].Tag;

      comboDBText.Enabled = checkColumnNameFromDB.Checked;
      editName.Enabled = !checkColumnNameFromDB.Checked;

      if ( !checkColumnNameFromDB.Checked )
      {
        column.DBTextID = -1;
      }
      else
      {
        column.DBTextID = comboDBText.SelectedIndex;
        if ( column.DBTextID != -1 )
        {
          Assets.Textbase textAsset = (Assets.Textbase)Project.FindAsset( AssetType.TEXT_BASE, Project.GUIManager.DatabaseAsset );
          if ( textAsset != null )
          {
            GR.Text.Textbase.Table table = textAsset.m_Textbase.FindTable( Project.GUIManager.DatabaseTable );
            if ( table != null )
            {
              if ( ( table.LangID == 0 )
              && ( table.LangCount > 0 ) )
              {
                table.LangID = table.Language( 0 );
              }
              column.Name = table.Entry( column.DBTextID );
              listColumns.SelectedItems[0].SubItems[0].Text = column.Name;
            }
          }
        }
      }
    }



    private void comboDBText_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( listColumns.SelectedItems.Count == 0 )
      {
        return;
      }
      GUI.Components.GUIListControl.Column column = (GUI.Components.GUIListControl.Column)listColumns.SelectedItems[0].Tag;

      
      if ( checkColumnNameFromDB.Checked )
      {
        column.DBTextID = comboDBText.SelectedIndex;

        Assets.Textbase textAsset = (Assets.Textbase)Project.FindAsset( AssetType.TEXT_BASE, Project.GUIManager.DatabaseAsset );
        if ( textAsset != null )
        {
          GR.Text.Textbase.Table table = textAsset.m_Textbase.FindTable( Project.GUIManager.DatabaseTable );
          if ( table != null )
          {
            if ( ( table.LangID == 0 )
            &&   ( table.LangCount > 0 ) )
            {
              table.LangID = table.Language( 0 );
            }
            column.Name = table.Entry( column.DBTextID );
            listColumns.SelectedItems[0].SubItems[0].Text = column.Name;
          }
        }
      }
    }



    private void btnDelete_Click( object sender, EventArgs e )
    {
      if ( listColumns.SelectedItems.Count == 0 )
      {
        return;
      }
      GUI.Components.GUIListControl.Column column = (GUI.Components.GUIListControl.Column)listColumns.SelectedItems[0].Tag;
      listControl.Columns.Remove( column );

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
      GUI.Components.GUIListControl.Column column = (GUI.Components.GUIListControl.Column)listColumns.SelectedItems[0].Tag;
      listControl.Columns.RemoveAt( oldIndex );
      listControl.Columns.Insert( newIndex, column );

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
      GUI.Components.GUIListControl.Column column = (GUI.Components.GUIListControl.Column)listColumns.SelectedItems[0].Tag;
      listControl.Columns.RemoveAt( oldIndex );
      listControl.Columns.Insert( newIndex, column );

      System.Windows.Forms.ListViewItem item = listColumns.SelectedItems[0];
      listColumns.Items.RemoveAt( oldIndex );
      listColumns.Items.Insert( newIndex, item );

      Project.Modified = true;
      Project.MainForm.InvalidateAssetPreview();
    }

  }
}
