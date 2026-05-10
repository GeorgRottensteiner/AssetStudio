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
    private DecentForms.ListControl     listControl = null;
    private System.Windows.Forms.ComboBox comboDBText;
    private System.Windows.Forms.CheckBox checkColumnNameFromDB;
    private System.Windows.Forms.Button btnMoveUp;
    private System.Windows.Forms.Button btnMoveDown;
    private System.Windows.Forms.CheckBox checkSizable;
    private System.Windows.Forms.CheckBox checkSortable;
    private AssetProject Project = null;



    public ColumnEditor( AssetProject project, object value, object tag )
    {
      Project = project;
      listControl = (DecentForms.ListControl)( (Assets.GUIElement)tag ).Component;
      InitializeComponent();

      comboAlignment.Items.Add( "Left" );
      comboAlignment.Items.Add( "Center" );
      comboAlignment.Items.Add( "Right" );
      comboAlignment.SelectedItem = "Left";

      Assets.AssetTextbase textAsset = (Assets.AssetTextbase)project.FindAsset( AssetType.TEXT_BASE, project.GUIManager.DatabaseAsset );
      GR.Text.Textbase.Table table = null;
      if ( textAsset != null )
      {
        table = textAsset.m_Textbase.FindTable( project.GUIManager.DatabaseTable );
      }

      foreach ( var column in listControl.Columns )
      {
        if ( ( column.DBTextID != -1 )
        && ( table != null ) )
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
        && ( table.LangCount > 0 ) )
        {
          table.LangID = table.Language( 0 );
        }

        for ( int i = 0; i < table.EntryCount; ++i )
        {
          comboDBText.Items.Add( i.ToString() + ":" + table.Entry( i ) );
        }
      }

      checkColumnNameFromDB.Checked = ( ( listControl.Flags & DecentForms.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 );
    }



    private void InitializeComponent()
    {
      listColumns = new System.Windows.Forms.ListView();
      columnHeader1 = new System.Windows.Forms.ColumnHeader();
      columnHeader2 = new System.Windows.Forms.ColumnHeader();
      columnHeader3 = new System.Windows.Forms.ColumnHeader();
      btnCreate = new System.Windows.Forms.Button();
      btnDelete = new System.Windows.Forms.Button();
      label1 = new System.Windows.Forms.Label();
      editName = new System.Windows.Forms.TextBox();
      label2 = new System.Windows.Forms.Label();
      editWidth = new System.Windows.Forms.TextBox();
      label3 = new System.Windows.Forms.Label();
      comboAlignment = new System.Windows.Forms.ComboBox();
      btnClose = new System.Windows.Forms.Button();
      comboDBText = new System.Windows.Forms.ComboBox();
      checkColumnNameFromDB = new System.Windows.Forms.CheckBox();
      btnMoveUp = new System.Windows.Forms.Button();
      btnMoveDown = new System.Windows.Forms.Button();
      checkSizable = new System.Windows.Forms.CheckBox();
      checkSortable = new System.Windows.Forms.CheckBox();
      SuspendLayout();
      // 
      // listColumns
      // 
      listColumns.Columns.AddRange( new System.Windows.Forms.ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 } );
      listColumns.FullRowSelect = true;
      listColumns.Location = new System.Drawing.Point( 12, 12 );
      listColumns.Name = "listColumns";
      listColumns.Size = new System.Drawing.Size( 250, 341 );
      listColumns.TabIndex = 0;
      listColumns.UseCompatibleStateImageBehavior = false;
      listColumns.View = System.Windows.Forms.View.Details;
      listColumns.SelectedIndexChanged += listColumns_SelectedIndexChanged;
      // 
      // columnHeader1
      // 
      columnHeader1.Text = "Column";
      // 
      // columnHeader2
      // 
      columnHeader2.Text = "Width";
      columnHeader2.Width = 75;
      // 
      // columnHeader3
      // 
      columnHeader3.Text = "Align";
      columnHeader3.Width = 111;
      // 
      // btnCreate
      // 
      btnCreate.Location = new System.Drawing.Point( 12, 359 );
      btnCreate.Name = "btnCreate";
      btnCreate.Size = new System.Drawing.Size( 75, 23 );
      btnCreate.TabIndex = 4;
      btnCreate.Text = "Add";
      btnCreate.UseVisualStyleBackColor = true;
      btnCreate.Click += btnCreate_Click;
      // 
      // btnDelete
      // 
      btnDelete.Enabled = false;
      btnDelete.Location = new System.Drawing.Point( 93, 359 );
      btnDelete.Name = "btnDelete";
      btnDelete.Size = new System.Drawing.Size( 75, 23 );
      btnDelete.TabIndex = 5;
      btnDelete.Text = "Delete";
      btnDelete.UseVisualStyleBackColor = true;
      btnDelete.Click += btnDelete_Click;
      // 
      // label1
      // 
      label1.AutoSize = true;
      label1.Location = new System.Drawing.Point( 268, 15 );
      label1.Name = "label1";
      label1.Size = new System.Drawing.Size( 42, 15 );
      label1.TabIndex = 2;
      label1.Text = "Name:";
      // 
      // editName
      // 
      editName.Location = new System.Drawing.Point( 404, 12 );
      editName.Name = "editName";
      editName.Size = new System.Drawing.Size( 192, 23 );
      editName.TabIndex = 1;
      editName.TextChanged += editName_TextChanged;
      // 
      // label2
      // 
      label2.AutoSize = true;
      label2.Location = new System.Drawing.Point( 268, 68 );
      label2.Name = "label2";
      label2.Size = new System.Drawing.Size( 42, 15 );
      label2.TabIndex = 2;
      label2.Text = "Width:";
      // 
      // editWidth
      // 
      editWidth.Location = new System.Drawing.Point( 331, 65 );
      editWidth.Name = "editWidth";
      editWidth.Size = new System.Drawing.Size( 146, 23 );
      editWidth.TabIndex = 2;
      editWidth.TextChanged += editWidth_TextChanged;
      // 
      // label3
      // 
      label3.AutoSize = true;
      label3.Location = new System.Drawing.Point( 268, 94 );
      label3.Name = "label3";
      label3.Size = new System.Drawing.Size( 66, 15 );
      label3.TabIndex = 2;
      label3.Text = "Alignment:";
      // 
      // comboAlignment
      // 
      comboAlignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      comboAlignment.FormattingEnabled = true;
      comboAlignment.Location = new System.Drawing.Point( 331, 91 );
      comboAlignment.Name = "comboAlignment";
      comboAlignment.Size = new System.Drawing.Size( 146, 23 );
      comboAlignment.TabIndex = 3;
      comboAlignment.SelectedIndexChanged += comboAlignment_SelectedIndexChanged;
      // 
      // btnClose
      // 
      btnClose.Location = new System.Drawing.Point( 521, 359 );
      btnClose.Name = "btnClose";
      btnClose.Size = new System.Drawing.Size( 75, 23 );
      btnClose.TabIndex = 6;
      btnClose.Text = "Close";
      btnClose.UseVisualStyleBackColor = true;
      btnClose.Click += btnClose_Click;
      // 
      // comboDBText
      // 
      comboDBText.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      comboDBText.Enabled = false;
      comboDBText.FormattingEnabled = true;
      comboDBText.Location = new System.Drawing.Point( 404, 38 );
      comboDBText.Name = "comboDBText";
      comboDBText.Size = new System.Drawing.Size( 192, 23 );
      comboDBText.TabIndex = 7;
      comboDBText.SelectedIndexChanged += comboDBText_SelectedIndexChanged;
      // 
      // checkColumnNameFromDB
      // 
      checkColumnNameFromDB.AutoSize = true;
      checkColumnNameFromDB.Location = new System.Drawing.Point( 331, 14 );
      checkColumnNameFromDB.Name = "checkColumnNameFromDB";
      checkColumnNameFromDB.Size = new System.Drawing.Size( 72, 19 );
      checkColumnNameFromDB.TabIndex = 8;
      checkColumnNameFromDB.Text = "From DB";
      checkColumnNameFromDB.UseVisualStyleBackColor = true;
      checkColumnNameFromDB.CheckedChanged += checkColumnNameFromDB_CheckedChanged;
      // 
      // btnMoveUp
      // 
      btnMoveUp.Enabled = false;
      btnMoveUp.Location = new System.Drawing.Point( 174, 359 );
      btnMoveUp.Name = "btnMoveUp";
      btnMoveUp.Size = new System.Drawing.Size( 40, 23 );
      btnMoveUp.TabIndex = 4;
      btnMoveUp.Text = "Up";
      btnMoveUp.UseVisualStyleBackColor = true;
      btnMoveUp.Click += btnMoveUp_Click;
      // 
      // btnMoveDown
      // 
      btnMoveDown.Enabled = false;
      btnMoveDown.Location = new System.Drawing.Point( 220, 359 );
      btnMoveDown.Name = "btnMoveDown";
      btnMoveDown.Size = new System.Drawing.Size( 42, 23 );
      btnMoveDown.TabIndex = 4;
      btnMoveDown.Text = "Down";
      btnMoveDown.UseVisualStyleBackColor = true;
      btnMoveDown.Click += btnMoveDown_Click;
      // 
      // checkSizable
      // 
      checkSizable.AutoSize = true;
      checkSizable.Location = new System.Drawing.Point( 268, 120 );
      checkSizable.Name = "checkSizable";
      checkSizable.Size = new System.Drawing.Size( 62, 19 );
      checkSizable.TabIndex = 8;
      checkSizable.Text = "Sizable";
      checkSizable.UseVisualStyleBackColor = true;
      checkSizable.CheckedChanged += checkSizable_CheckedChanged;
      // 
      // checkSortable
      // 
      checkSortable.AutoSize = true;
      checkSortable.Location = new System.Drawing.Point( 268, 145 );
      checkSortable.Name = "checkSortable";
      checkSortable.Size = new System.Drawing.Size( 69, 19 );
      checkSortable.TabIndex = 8;
      checkSortable.Text = "Sortable";
      checkSortable.UseVisualStyleBackColor = true;
      checkSortable.CheckedChanged += checkSortable_CheckedChanged;
      // 
      // ColumnEditor
      // 
      ClientSize = new System.Drawing.Size( 608, 394 );
      Controls.Add( checkSortable );
      Controls.Add( checkSizable );
      Controls.Add( checkColumnNameFromDB );
      Controls.Add( comboDBText );
      Controls.Add( comboAlignment );
      Controls.Add( editWidth );
      Controls.Add( editName );
      Controls.Add( label3 );
      Controls.Add( label2 );
      Controls.Add( label1 );
      Controls.Add( btnClose );
      Controls.Add( btnDelete );
      Controls.Add( btnMoveDown );
      Controls.Add( btnMoveUp );
      Controls.Add( btnCreate );
      Controls.Add( listColumns );
      FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      MaximizeBox = false;
      MinimizeBox = false;
      Name = "ColumnEditor";
      ShowIcon = false;
      ShowInTaskbar = false;
      Text = "Column Editor";
      ResumeLayout( false );
      PerformLayout();

    }



    private void btnClose_Click( object sender, EventArgs e )
    {
      Close();
    }



    private void btnCreate_Click( object sender, EventArgs e )
    {
      var column = new DecentForms.ListControl.Column();

      column.Name = editName.Text;
      column.Width = GR.Convert.ToI32( editWidth.Text );
      switch ( comboAlignment.SelectedIndex )
      {
        case 0:
          column.Alignment = DecentForms.TextAlignment.LEFT;
          break;
        case 1:
          column.Alignment = DecentForms.TextAlignment.CENTERED_H;
          break;
        case 2:
          column.Alignment = DecentForms.TextAlignment.RIGHT;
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
      var column = (DecentForms.ListControl.Column)listColumns.SelectedItems[0].Tag;

      if ( column.Name != editName.Text )
      {
        column.Name = editName.Text;
        listColumns.SelectedItems[0].Text = column.Name;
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
      var column = (DecentForms.ListControl.Column)listColumns.SelectedItems[0].Tag;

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
      var column = (DecentForms.ListControl.Column)listColumns.SelectedItems[0].Tag;

      DecentForms.TextAlignment alignment = DecentForms.TextAlignment.LEFT;
      switch ( comboAlignment.SelectedIndex )
      {
        case 0:
          alignment = DecentForms.TextAlignment.LEFT;
          break;
        case 1:
          alignment = DecentForms.TextAlignment.CENTERED_H;
          break;
        case 2:
          alignment = DecentForms.TextAlignment.RIGHT;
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
      var column = (DecentForms.ListControl.Column)listColumns.SelectedItems[0].Tag;

      editName.Text = column.Name;
      editWidth.Text = column.Width.ToString();
      checkSizable.Checked = column.Sizable;
      checkSortable.Checked = column.Sortable;

      switch ( column.Alignment )
      {
        case DecentForms.TextAlignment.LEFT:
          comboAlignment.SelectedIndex = 0;
          break;
        case DecentForms.TextAlignment.CENTERED_H:
          comboAlignment.SelectedIndex = 1;
          break;
        case DecentForms.TextAlignment.RIGHT:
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

      var column = (DecentForms.ListControl.Column)listColumns.SelectedItems[0].Tag;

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
          Assets.AssetTextbase textAsset = (Assets.AssetTextbase)Project.FindAsset( AssetType.TEXT_BASE, Project.GUIManager.DatabaseAsset );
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
      var column = (DecentForms.ListControl.Column)listColumns.SelectedItems[0].Tag;


      if ( checkColumnNameFromDB.Checked )
      {
        column.DBTextID = comboDBText.SelectedIndex;

        Assets.AssetTextbase textAsset = (Assets.AssetTextbase)Project.FindAsset( AssetType.TEXT_BASE, Project.GUIManager.DatabaseAsset );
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



    private void btnDelete_Click( object sender, EventArgs e )
    {
      if ( listColumns.SelectedItems.Count == 0 )
      {
        return;
      }
      var column = (DecentForms.ListControl.Column)listColumns.SelectedItems[0].Tag;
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
      var column = (DecentForms.ListControl.Column)listColumns.SelectedItems[0].Tag;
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
      var column =(DecentForms.ListControl.Column) listColumns.SelectedItems[0].Tag;
      listControl.Columns.RemoveAt( oldIndex );
      listControl.Columns.Insert( newIndex, column );

      System.Windows.Forms.ListViewItem item = listColumns.SelectedItems[0];
      listColumns.Items.RemoveAt( oldIndex );
      listColumns.Items.Insert( newIndex, item );

      Project.Modified = true;
      Project.MainForm.InvalidateAssetPreview();
    }



    private void checkSizable_CheckedChanged( object sender, EventArgs e )
    {
      if ( listColumns.SelectedItems.Count == 0 )
      {
        return;
      }

      var column = (DecentForms.ListControl.Column)listColumns.SelectedItems[0].Tag;

      if ( column.Sizable != checkSizable.Checked )
      {
        column.Sizable = checkSizable.Checked;
        Project.Modified = true;
        Project.MainForm.InvalidateAssetPreview();
      }
    }



    private void checkSortable_CheckedChanged( object sender, EventArgs e )
    {
      if ( listColumns.SelectedItems.Count == 0 )
      {
        return;
      }

      var column = (DecentForms.ListControl.Column)listColumns.SelectedItems[0].Tag;

      if ( column.Sortable != checkSortable.Checked )
      {
        column.Sortable = checkSortable.Checked;
        Project.Modified = true;
        Project.MainForm.InvalidateAssetPreview();
      }
    }



  }
}
