namespace AssetStudio
{
  partial class FormMapTrigger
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
      listTrigger = new System.Windows.Forms.ListView();
      columnHeader1 = new System.Windows.Forms.ColumnHeader();
      columnHeader3 = new System.Windows.Forms.ColumnHeader();
      columnHeader2 = new System.Windows.Forms.ColumnHeader();
      btnOK = new System.Windows.Forms.Button();
      label1 = new System.Windows.Forms.Label();
      editTriggerX = new System.Windows.Forms.TextBox();
      label2 = new System.Windows.Forms.Label();
      editTriggerY = new System.Windows.Forms.TextBox();
      label3 = new System.Windows.Forms.Label();
      editTriggerWidth = new System.Windows.Forms.TextBox();
      label4 = new System.Windows.Forms.Label();
      editTriggerHeight = new System.Windows.Forms.TextBox();
      btnAddTrigger = new System.Windows.Forms.Button();
      btnRemoveTrigger = new System.Windows.Forms.Button();
      btnTriggerFromSelection = new System.Windows.Forms.Button();
      comboTriggerType = new System.Windows.Forms.ComboBox();
      label5 = new System.Windows.Forms.Label();
      checkTriggerOnEnter = new System.Windows.Forms.CheckBox();
      checkTriggerOnLeave = new System.Windows.Forms.CheckBox();
      checkTriggerOnInside = new System.Windows.Forms.CheckBox();
      checkTriggerOnAction = new System.Windows.Forms.CheckBox();
      checkTriggerOnce = new System.Windows.Forms.CheckBox();
      panelChild = new System.Windows.Forms.Panel();
      labelExtraDataID = new System.Windows.Forms.Label();
      checkTriggerOnFullInside = new System.Windows.Forms.CheckBox();
      SuspendLayout();
      // 
      // listTrigger
      // 
      listTrigger.Anchor =   System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Bottom   |  System.Windows.Forms.AnchorStyles.Left ;
      listTrigger.Columns.AddRange( new System.Windows.Forms.ColumnHeader[] { columnHeader1, columnHeader3, columnHeader2 } );
      listTrigger.FullRowSelect = true;
      listTrigger.Location = new System.Drawing.Point( 14, 14 );
      listTrigger.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      listTrigger.Name = "listTrigger";
      listTrigger.Size = new System.Drawing.Size( 280, 689 );
      listTrigger.TabIndex = 0;
      listTrigger.UseCompatibleStateImageBehavior = false;
      listTrigger.View = System.Windows.Forms.View.Details;
      listTrigger.ItemActivate +=  listRegions_ItemActivate ;
      listTrigger.SelectedIndexChanged +=  listTrigger_SelectedIndexChanged ;
      listTrigger.KeyDown +=  listObjects_KeyDown ;
      // 
      // columnHeader1
      // 
      columnHeader1.Text = "Nr";
      // 
      // columnHeader3
      // 
      columnHeader3.Text = "Pos";
      columnHeader3.Width = 124;
      // 
      // columnHeader2
      // 
      columnHeader2.Text = "Type";
      columnHeader2.Width = 50;
      // 
      // btnOK
      // 
      btnOK.Anchor =  System.Windows.Forms.AnchorStyles.Bottom  |  System.Windows.Forms.AnchorStyles.Right ;
      btnOK.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      btnOK.Location = new System.Drawing.Point( 702, 677 );
      btnOK.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      btnOK.Name = "btnOK";
      btnOK.Size = new System.Drawing.Size( 88, 27 );
      btnOK.TabIndex = 1;
      btnOK.Text = "OK";
      btnOK.UseVisualStyleBackColor = true;
      // 
      // label1
      // 
      label1.AutoSize = true;
      label1.Location = new System.Drawing.Point( 463, 20 );
      label1.Margin = new System.Windows.Forms.Padding( 4, 0, 4, 0 );
      label1.Name = "label1";
      label1.Size = new System.Drawing.Size( 17, 15 );
      label1.TabIndex = 2;
      label1.Text = "X:";
      // 
      // editTriggerX
      // 
      editTriggerX.Location = new System.Drawing.Point( 519, 14 );
      editTriggerX.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      editTriggerX.Name = "editTriggerX";
      editTriggerX.Size = new System.Drawing.Size( 140, 23 );
      editTriggerX.TabIndex = 3;
      editTriggerX.TextChanged +=  editRegionX_TextChanged ;
      // 
      // label2
      // 
      label2.AutoSize = true;
      label2.Location = new System.Drawing.Point( 463, 50 );
      label2.Margin = new System.Windows.Forms.Padding( 4, 0, 4, 0 );
      label2.Name = "label2";
      label2.Size = new System.Drawing.Size( 17, 15 );
      label2.TabIndex = 2;
      label2.Text = "Y:";
      // 
      // editTriggerY
      // 
      editTriggerY.Location = new System.Drawing.Point( 519, 46 );
      editTriggerY.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      editTriggerY.Name = "editTriggerY";
      editTriggerY.Size = new System.Drawing.Size( 140, 23 );
      editTriggerY.TabIndex = 3;
      editTriggerY.TextChanged +=  editRegionY_TextChanged ;
      // 
      // label3
      // 
      label3.AutoSize = true;
      label3.Location = new System.Drawing.Point( 463, 80 );
      label3.Margin = new System.Windows.Forms.Padding( 4, 0, 4, 0 );
      label3.Name = "label3";
      label3.Size = new System.Drawing.Size( 21, 15 );
      label3.TabIndex = 2;
      label3.Text = "W:";
      // 
      // editTriggerWidth
      // 
      editTriggerWidth.Location = new System.Drawing.Point( 519, 76 );
      editTriggerWidth.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      editTriggerWidth.Name = "editTriggerWidth";
      editTriggerWidth.Size = new System.Drawing.Size( 140, 23 );
      editTriggerWidth.TabIndex = 3;
      editTriggerWidth.TextChanged +=  editRegionWidth_TextChanged ;
      // 
      // label4
      // 
      label4.AutoSize = true;
      label4.Location = new System.Drawing.Point( 463, 110 );
      label4.Margin = new System.Windows.Forms.Padding( 4, 0, 4, 0 );
      label4.Name = "label4";
      label4.Size = new System.Drawing.Size( 19, 15 );
      label4.TabIndex = 2;
      label4.Text = "H:";
      // 
      // editTriggerHeight
      // 
      editTriggerHeight.Location = new System.Drawing.Point( 519, 106 );
      editTriggerHeight.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      editTriggerHeight.Name = "editTriggerHeight";
      editTriggerHeight.Size = new System.Drawing.Size( 140, 23 );
      editTriggerHeight.TabIndex = 3;
      editTriggerHeight.TextChanged +=  editRegionHeight_TextChanged ;
      // 
      // btnAddTrigger
      // 
      btnAddTrigger.Location = new System.Drawing.Point( 302, 14 );
      btnAddTrigger.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      btnAddTrigger.Name = "btnAddTrigger";
      btnAddTrigger.Size = new System.Drawing.Size( 154, 27 );
      btnAddTrigger.TabIndex = 4;
      btnAddTrigger.Text = "Add New";
      btnAddTrigger.UseVisualStyleBackColor = true;
      btnAddTrigger.Click +=  btnAddTrigger_Click ;
      // 
      // btnRemoveTrigger
      // 
      btnRemoveTrigger.Location = new System.Drawing.Point( 302, 50 );
      btnRemoveTrigger.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      btnRemoveTrigger.Name = "btnRemoveTrigger";
      btnRemoveTrigger.Size = new System.Drawing.Size( 154, 27 );
      btnRemoveTrigger.TabIndex = 4;
      btnRemoveTrigger.Text = "Remove";
      btnRemoveTrigger.UseVisualStyleBackColor = true;
      btnRemoveTrigger.Click +=  btnRemoveRegion_Click ;
      // 
      // btnTriggerFromSelection
      // 
      btnTriggerFromSelection.Location = new System.Drawing.Point( 302, 83 );
      btnTriggerFromSelection.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      btnTriggerFromSelection.Name = "btnTriggerFromSelection";
      btnTriggerFromSelection.Size = new System.Drawing.Size( 154, 27 );
      btnTriggerFromSelection.TabIndex = 4;
      btnTriggerFromSelection.Text = "From Selection";
      btnTriggerFromSelection.UseVisualStyleBackColor = true;
      btnTriggerFromSelection.Click +=  btnTriggerFromSelection_Click ;
      // 
      // comboTriggerType
      // 
      comboTriggerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      comboTriggerType.FormattingEnabled = true;
      comboTriggerType.Location = new System.Drawing.Point( 519, 134 );
      comboTriggerType.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      comboTriggerType.Name = "comboTriggerType";
      comboTriggerType.Size = new System.Drawing.Size( 140, 23 );
      comboTriggerType.TabIndex = 5;
      comboTriggerType.SelectedIndexChanged +=  comboTriggerType_SelectedIndexChanged ;
      // 
      // label5
      // 
      label5.AutoSize = true;
      label5.Location = new System.Drawing.Point( 463, 137 );
      label5.Margin = new System.Windows.Forms.Padding( 4, 0, 4, 0 );
      label5.Name = "label5";
      label5.Size = new System.Drawing.Size( 34, 15 );
      label5.TabIndex = 2;
      label5.Text = "Type:";
      // 
      // checkTriggerOnEnter
      // 
      checkTriggerOnEnter.AutoSize = true;
      checkTriggerOnEnter.Enabled = false;
      checkTriggerOnEnter.Location = new System.Drawing.Point( 309, 166 );
      checkTriggerOnEnter.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      checkTriggerOnEnter.Name = "checkTriggerOnEnter";
      checkTriggerOnEnter.Size = new System.Drawing.Size( 72, 19 );
      checkTriggerOnEnter.TabIndex = 7;
      checkTriggerOnEnter.Text = "On Enter";
      checkTriggerOnEnter.UseVisualStyleBackColor = true;
      checkTriggerOnEnter.CheckedChanged +=  checkTrigger_CheckedChanged ;
      // 
      // checkTriggerOnLeave
      // 
      checkTriggerOnLeave.AutoSize = true;
      checkTriggerOnLeave.Enabled = false;
      checkTriggerOnLeave.Location = new System.Drawing.Point( 309, 193 );
      checkTriggerOnLeave.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      checkTriggerOnLeave.Name = "checkTriggerOnLeave";
      checkTriggerOnLeave.Size = new System.Drawing.Size( 75, 19 );
      checkTriggerOnLeave.TabIndex = 7;
      checkTriggerOnLeave.Text = "On Leave";
      checkTriggerOnLeave.UseVisualStyleBackColor = true;
      checkTriggerOnLeave.CheckedChanged +=  checkTrigger_CheckedChanged ;
      // 
      // checkTriggerOnInside
      // 
      checkTriggerOnInside.AutoSize = true;
      checkTriggerOnInside.Enabled = false;
      checkTriggerOnInside.Location = new System.Drawing.Point( 405, 166 );
      checkTriggerOnInside.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      checkTriggerOnInside.Name = "checkTriggerOnInside";
      checkTriggerOnInside.Size = new System.Drawing.Size( 76, 19 );
      checkTriggerOnInside.TabIndex = 7;
      checkTriggerOnInside.Text = "On Inside";
      checkTriggerOnInside.UseVisualStyleBackColor = true;
      checkTriggerOnInside.CheckedChanged +=  checkTrigger_CheckedChanged ;
      // 
      // checkTriggerOnAction
      // 
      checkTriggerOnAction.AutoSize = true;
      checkTriggerOnAction.Enabled = false;
      checkTriggerOnAction.Location = new System.Drawing.Point( 405, 193 );
      checkTriggerOnAction.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      checkTriggerOnAction.Name = "checkTriggerOnAction";
      checkTriggerOnAction.Size = new System.Drawing.Size( 80, 19 );
      checkTriggerOnAction.TabIndex = 7;
      checkTriggerOnAction.Text = "On Action";
      checkTriggerOnAction.UseVisualStyleBackColor = true;
      checkTriggerOnAction.CheckedChanged +=  checkTrigger_CheckedChanged ;
      // 
      // checkTriggerOnce
      // 
      checkTriggerOnce.AutoSize = true;
      checkTriggerOnce.Enabled = false;
      checkTriggerOnce.Location = new System.Drawing.Point( 510, 193 );
      checkTriggerOnce.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      checkTriggerOnce.Name = "checkTriggerOnce";
      checkTriggerOnce.Size = new System.Drawing.Size( 54, 19 );
      checkTriggerOnce.TabIndex = 7;
      checkTriggerOnce.Text = "Once";
      checkTriggerOnce.UseVisualStyleBackColor = true;
      checkTriggerOnce.CheckedChanged +=  checkTrigger_CheckedChanged ;
      // 
      // panelChild
      // 
      panelChild.Location = new System.Drawing.Point( 306, 254 );
      panelChild.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      panelChild.Name = "panelChild";
      panelChild.Size = new System.Drawing.Size( 420, 415 );
      panelChild.TabIndex = 5;
      // 
      // labelExtraDataID
      // 
      labelExtraDataID.Location = new System.Drawing.Point( 667, 137 );
      labelExtraDataID.Margin = new System.Windows.Forms.Padding( 4, 0, 4, 0 );
      labelExtraDataID.Name = "labelExtraDataID";
      labelExtraDataID.Size = new System.Drawing.Size( 77, 15 );
      labelExtraDataID.TabIndex = 2;
      labelExtraDataID.Text = "not set";
      // 
      // checkTriggerOnFullInside
      // 
      checkTriggerOnFullInside.AutoSize = true;
      checkTriggerOnFullInside.Enabled = false;
      checkTriggerOnFullInside.Location = new System.Drawing.Point( 510, 166 );
      checkTriggerOnFullInside.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      checkTriggerOnFullInside.Name = "checkTriggerOnFullInside";
      checkTriggerOnFullInside.Size = new System.Drawing.Size( 98, 19 );
      checkTriggerOnFullInside.TabIndex = 7;
      checkTriggerOnFullInside.Text = "On Full Inside";
      checkTriggerOnFullInside.UseVisualStyleBackColor = true;
      checkTriggerOnFullInside.CheckedChanged +=  checkTrigger_CheckedChanged ;
      // 
      // FormMapTrigger
      // 
      AutoScaleDimensions = new System.Drawing.SizeF( 7F, 15F );
      AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      CancelButton = btnOK;
      ClientSize = new System.Drawing.Size( 804, 718 );
      Controls.Add( panelChild );
      Controls.Add( checkTriggerOnLeave );
      Controls.Add( checkTriggerOnAction );
      Controls.Add( checkTriggerOnFullInside );
      Controls.Add( checkTriggerOnce );
      Controls.Add( checkTriggerOnInside );
      Controls.Add( checkTriggerOnEnter );
      Controls.Add( comboTriggerType );
      Controls.Add( btnTriggerFromSelection );
      Controls.Add( btnRemoveTrigger );
      Controls.Add( btnAddTrigger );
      Controls.Add( editTriggerY );
      Controls.Add( label2 );
      Controls.Add( editTriggerHeight );
      Controls.Add( labelExtraDataID );
      Controls.Add( label5 );
      Controls.Add( label4 );
      Controls.Add( editTriggerWidth );
      Controls.Add( label3 );
      Controls.Add( editTriggerX );
      Controls.Add( label1 );
      Controls.Add( btnOK );
      Controls.Add( listTrigger );
      Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      MaximizeBox = false;
      MinimizeBox = false;
      Name = "FormMapTrigger";
      ShowIcon = false;
      ShowInTaskbar = false;
      Text = "Trigger";
      ResumeLayout( false );
      PerformLayout();
    }

    #endregion

    private System.Windows.Forms.ListView listTrigger;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.ColumnHeader columnHeader1;
    private System.Windows.Forms.ColumnHeader columnHeader3;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox editTriggerX;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox editTriggerY;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.TextBox editTriggerWidth;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.TextBox editTriggerHeight;
    private System.Windows.Forms.Button btnAddTrigger;
    private System.Windows.Forms.Button btnRemoveTrigger;
    private System.Windows.Forms.Button btnTriggerFromSelection;
    private System.Windows.Forms.ColumnHeader columnHeader2;
    private System.Windows.Forms.ComboBox comboTriggerType;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.CheckBox checkTriggerOnEnter;
    private System.Windows.Forms.CheckBox checkTriggerOnLeave;
    private System.Windows.Forms.CheckBox checkTriggerOnInside;
    private System.Windows.Forms.CheckBox checkTriggerOnAction;
    private System.Windows.Forms.CheckBox checkTriggerOnce;
    private System.Windows.Forms.Panel panelChild;
    private System.Windows.Forms.Label labelExtraDataID;
    private System.Windows.Forms.CheckBox checkTriggerOnFullInside;
  }
}