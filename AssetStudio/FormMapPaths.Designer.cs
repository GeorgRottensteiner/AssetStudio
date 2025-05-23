namespace AssetStudio
{
  partial class FormMapPaths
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
      this.listPaths = new System.Windows.Forms.ListView();
      this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.btnOK = new System.Windows.Forms.Button();
      this.label1 = new System.Windows.Forms.Label();
      this.editPathName = new System.Windows.Forms.TextBox();
      this.label2 = new System.Windows.Forms.Label();
      this.editX = new System.Windows.Forms.TextBox();
      this.btnAddPath = new System.Windows.Forms.Button();
      this.btnDeletePath = new System.Windows.Forms.Button();
      this.comboPathType = new System.Windows.Forms.ComboBox();
      this.label5 = new System.Windows.Forms.Label();
      this.listPathSteps = new System.Windows.Forms.ListView();
      this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.label6 = new System.Windows.Forms.Label();
      this.editY = new System.Windows.Forms.TextBox();
      this.label7 = new System.Windows.Forms.Label();
      this.editDuration = new System.Windows.Forms.TextBox();
      this.btnClonePath = new System.Windows.Forms.Button();
      this.groupStepValues = new System.Windows.Forms.GroupBox();
      this.btnDeleteStep = new System.Windows.Forms.Button();
      this.btnMoveDown = new System.Windows.Forms.Button();
      this.btnMoveUp = new System.Windows.Forms.Button();
      this.btnCloneStep = new System.Windows.Forms.Button();
      this.btnAddStep = new System.Windows.Forms.Button();
      this.groupStepValues.SuspendLayout();
      this.SuspendLayout();
      // 
      // listPaths
      // 
      this.listPaths.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
      this.listPaths.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
      this.listPaths.FullRowSelect = true;
      this.listPaths.HideSelection = false;
      this.listPaths.Location = new System.Drawing.Point(12, 12);
      this.listPaths.Name = "listPaths";
      this.listPaths.Size = new System.Drawing.Size(241, 598);
      this.listPaths.TabIndex = 0;
      this.listPaths.UseCompatibleStateImageBehavior = false;
      this.listPaths.View = System.Windows.Forms.View.Details;
      this.listPaths.SelectedIndexChanged += new System.EventHandler(this.listPaths_SelectedIndexChanged);
      this.listPaths.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listPaths_KeyDown);
      // 
      // columnHeader1
      // 
      this.columnHeader1.Text = "Path Name";
      this.columnHeader1.Width = 200;
      // 
      // btnOK
      // 
      this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btnOK.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnOK.Location = new System.Drawing.Point(602, 587);
      this.btnOK.Name = "btnOK";
      this.btnOK.Size = new System.Drawing.Size(75, 23);
      this.btnOK.TabIndex = 1;
      this.btnOK.Text = "OK";
      this.btnOK.UseVisualStyleBackColor = true;
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(397, 17);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(38, 13);
      this.label1.TabIndex = 2;
      this.label1.Text = "Name:";
      // 
      // editPathName
      // 
      this.editPathName.Location = new System.Drawing.Point(445, 12);
      this.editPathName.Name = "editPathName";
      this.editPathName.Size = new System.Drawing.Size(121, 20);
      this.editPathName.TabIndex = 3;
      this.editPathName.TextChanged += new System.EventHandler(this.editPathName_TextChanged);
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(5, 48);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(37, 13);
      this.label2.TabIndex = 2;
      this.label2.Text = "X/DX:";
      // 
      // editX
      // 
      this.editX.Location = new System.Drawing.Point(43, 45);
      this.editX.Name = "editX";
      this.editX.Size = new System.Drawing.Size(94, 20);
      this.editX.TabIndex = 3;
      this.editX.TextChanged += new System.EventHandler(this.editX_TextChanged);
      // 
      // btnAddPath
      // 
      this.btnAddPath.Enabled = false;
      this.btnAddPath.Location = new System.Drawing.Point(259, 12);
      this.btnAddPath.Name = "btnAddPath";
      this.btnAddPath.Size = new System.Drawing.Size(132, 23);
      this.btnAddPath.TabIndex = 4;
      this.btnAddPath.Text = "Add New";
      this.btnAddPath.UseVisualStyleBackColor = true;
      this.btnAddPath.Click += new System.EventHandler(this.btnAddPath_Click);
      // 
      // btnDeletePath
      // 
      this.btnDeletePath.Enabled = false;
      this.btnDeletePath.Location = new System.Drawing.Point(259, 72);
      this.btnDeletePath.Name = "btnDeletePath";
      this.btnDeletePath.Size = new System.Drawing.Size(132, 23);
      this.btnDeletePath.TabIndex = 4;
      this.btnDeletePath.Text = "Remove";
      this.btnDeletePath.UseVisualStyleBackColor = true;
      this.btnDeletePath.Click += new System.EventHandler(this.btnDeletePath_Click);
      // 
      // comboPathType
      // 
      this.comboPathType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboPathType.FormattingEnabled = true;
      this.comboPathType.Location = new System.Drawing.Point(44, 19);
      this.comboPathType.Name = "comboPathType";
      this.comboPathType.Size = new System.Drawing.Size(121, 21);
      this.comboPathType.TabIndex = 5;
      this.comboPathType.SelectedIndexChanged += new System.EventHandler(this.comboPathType_SelectedIndexChanged);
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Location = new System.Drawing.Point(6, 22);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(34, 13);
      this.label5.TabIndex = 2;
      this.label5.Text = "Type:";
      // 
      // listPathSteps
      // 
      this.listPathSteps.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
      this.listPathSteps.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader2});
      this.listPathSteps.FullRowSelect = true;
      this.listPathSteps.HideSelection = false;
      this.listPathSteps.Location = new System.Drawing.Point(6, 123);
      this.listPathSteps.Name = "listPathSteps";
      this.listPathSteps.Size = new System.Drawing.Size(390, 319);
      this.listPathSteps.TabIndex = 0;
      this.listPathSteps.UseCompatibleStateImageBehavior = false;
      this.listPathSteps.View = System.Windows.Forms.View.Details;
      this.listPathSteps.SelectedIndexChanged += new System.EventHandler(this.listPathSteps_SelectedIndexChanged);
      // 
      // columnHeader4
      // 
      this.columnHeader4.Text = "Type";
      // 
      // columnHeader5
      // 
      this.columnHeader5.Text = "Pos/Delta";
      this.columnHeader5.Width = 200;
      // 
      // columnHeader2
      // 
      this.columnHeader2.Text = "Duration";
      this.columnHeader2.Width = 80;
      // 
      // label6
      // 
      this.label6.AutoSize = true;
      this.label6.Location = new System.Drawing.Point(144, 48);
      this.label6.Name = "label6";
      this.label6.Size = new System.Drawing.Size(37, 13);
      this.label6.TabIndex = 2;
      this.label6.Text = "Y/DY:";
      // 
      // editY
      // 
      this.editY.Location = new System.Drawing.Point(182, 45);
      this.editY.Name = "editY";
      this.editY.Size = new System.Drawing.Size(94, 20);
      this.editY.TabIndex = 3;
      this.editY.TextChanged += new System.EventHandler(this.editY_TextChanged);
      // 
      // label7
      // 
      this.label7.AutoSize = true;
      this.label7.Location = new System.Drawing.Point(283, 48);
      this.label7.Name = "label7";
      this.label7.Size = new System.Drawing.Size(33, 13);
      this.label7.TabIndex = 2;
      this.label7.Text = "Time:";
      // 
      // editDuration
      // 
      this.editDuration.Location = new System.Drawing.Point(321, 45);
      this.editDuration.Name = "editDuration";
      this.editDuration.Size = new System.Drawing.Size(75, 20);
      this.editDuration.TabIndex = 3;
      this.editDuration.TextChanged += new System.EventHandler(this.editDuration_TextChanged);
      // 
      // btnClonePath
      // 
      this.btnClonePath.Enabled = false;
      this.btnClonePath.Location = new System.Drawing.Point(259, 43);
      this.btnClonePath.Name = "btnClonePath";
      this.btnClonePath.Size = new System.Drawing.Size(132, 23);
      this.btnClonePath.TabIndex = 4;
      this.btnClonePath.Text = "Clone";
      this.btnClonePath.UseVisualStyleBackColor = true;
      this.btnClonePath.Click += new System.EventHandler(this.btnClonePath_Click);
      // 
      // groupStepValues
      // 
      this.groupStepValues.Controls.Add(this.btnDeleteStep);
      this.groupStepValues.Controls.Add(this.btnMoveDown);
      this.groupStepValues.Controls.Add(this.btnMoveUp);
      this.groupStepValues.Controls.Add(this.btnCloneStep);
      this.groupStepValues.Controls.Add(this.btnAddStep);
      this.groupStepValues.Controls.Add(this.editY);
      this.groupStepValues.Controls.Add(this.comboPathType);
      this.groupStepValues.Controls.Add(this.listPathSteps);
      this.groupStepValues.Controls.Add(this.label5);
      this.groupStepValues.Controls.Add(this.label2);
      this.groupStepValues.Controls.Add(this.editX);
      this.groupStepValues.Controls.Add(this.editDuration);
      this.groupStepValues.Controls.Add(this.label6);
      this.groupStepValues.Controls.Add(this.label7);
      this.groupStepValues.Location = new System.Drawing.Point(262, 123);
      this.groupStepValues.Name = "groupStepValues";
      this.groupStepValues.Size = new System.Drawing.Size(402, 448);
      this.groupStepValues.TabIndex = 6;
      this.groupStepValues.TabStop = false;
      this.groupStepValues.Text = "Path Values";
      // 
      // btnDeleteStep
      // 
      this.btnDeleteStep.Enabled = false;
      this.btnDeleteStep.Location = new System.Drawing.Point(171, 94);
      this.btnDeleteStep.Name = "btnDeleteStep";
      this.btnDeleteStep.Size = new System.Drawing.Size(75, 23);
      this.btnDeleteStep.TabIndex = 9;
      this.btnDeleteStep.Text = "Delete";
      this.btnDeleteStep.UseVisualStyleBackColor = true;
      this.btnDeleteStep.Click += new System.EventHandler(this.btnDeleteStep_Click);
      // 
      // btnMoveDown
      // 
      this.btnMoveDown.Enabled = false;
      this.btnMoveDown.Location = new System.Drawing.Point(310, 94);
      this.btnMoveDown.Name = "btnMoveDown";
      this.btnMoveDown.Size = new System.Drawing.Size(42, 23);
      this.btnMoveDown.TabIndex = 6;
      this.btnMoveDown.Text = "▼";
      this.btnMoveDown.UseVisualStyleBackColor = true;
      this.btnMoveDown.Click += new System.EventHandler(this.btnMoveDown_Click);
      // 
      // btnMoveUp
      // 
      this.btnMoveUp.Enabled = false;
      this.btnMoveUp.Location = new System.Drawing.Point(264, 94);
      this.btnMoveUp.Name = "btnMoveUp";
      this.btnMoveUp.Size = new System.Drawing.Size(40, 23);
      this.btnMoveUp.TabIndex = 7;
      this.btnMoveUp.Text = "▲";
      this.btnMoveUp.UseVisualStyleBackColor = true;
      this.btnMoveUp.Click += new System.EventHandler(this.btnMoveUp_Click);
      // 
      // btnCloneStep
      // 
      this.btnCloneStep.Enabled = false;
      this.btnCloneStep.Location = new System.Drawing.Point(90, 94);
      this.btnCloneStep.Name = "btnCloneStep";
      this.btnCloneStep.Size = new System.Drawing.Size(75, 23);
      this.btnCloneStep.TabIndex = 8;
      this.btnCloneStep.Text = "Clone";
      this.btnCloneStep.UseVisualStyleBackColor = true;
      this.btnCloneStep.Click += new System.EventHandler(this.btnCloneStep_Click);
      // 
      // btnAddStep
      // 
      this.btnAddStep.Location = new System.Drawing.Point(9, 94);
      this.btnAddStep.Name = "btnAddStep";
      this.btnAddStep.Size = new System.Drawing.Size(75, 23);
      this.btnAddStep.TabIndex = 8;
      this.btnAddStep.Text = "Add";
      this.btnAddStep.UseVisualStyleBackColor = true;
      this.btnAddStep.Click += new System.EventHandler(this.btnAddStep_Click);
      // 
      // FormMapPaths
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnOK;
      this.ClientSize = new System.Drawing.Size(689, 622);
      this.Controls.Add(this.groupStepValues);
      this.Controls.Add(this.btnDeletePath);
      this.Controls.Add(this.btnClonePath);
      this.Controls.Add(this.btnAddPath);
      this.Controls.Add(this.editPathName);
      this.Controls.Add(this.label1);
      this.Controls.Add(this.btnOK);
      this.Controls.Add(this.listPaths);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "FormMapPaths";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.Text = "Trigger";
      this.groupStepValues.ResumeLayout(false);
      this.groupStepValues.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.ListView listPaths;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.ColumnHeader columnHeader1;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox editPathName;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox editX;
    private System.Windows.Forms.Button btnAddPath;
    private System.Windows.Forms.Button btnDeletePath;
    private System.Windows.Forms.ComboBox comboPathType;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.ListView listPathSteps;
    private System.Windows.Forms.ColumnHeader columnHeader4;
    private System.Windows.Forms.ColumnHeader columnHeader5;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.TextBox editY;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.TextBox editDuration;
    private System.Windows.Forms.Button btnClonePath;
    private System.Windows.Forms.ColumnHeader columnHeader2;
    private System.Windows.Forms.GroupBox groupStepValues;
    private System.Windows.Forms.Button btnDeleteStep;
    private System.Windows.Forms.Button btnMoveDown;
    private System.Windows.Forms.Button btnMoveUp;
    private System.Windows.Forms.Button btnAddStep;
    private System.Windows.Forms.Button btnCloneStep;
  }
}