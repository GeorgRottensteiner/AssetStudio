namespace AssetStudio
{
  partial class FormLayerObjects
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
      this.listObjects = new System.Windows.Forms.ListView();
      this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
      this.btnOK = new System.Windows.Forms.Button();
      this.checkObjSpawnable = new System.Windows.Forms.CheckBox();
      this.checkObjRespawnOffscreen = new System.Windows.Forms.CheckBox();
      this.panelChild = new System.Windows.Forms.Panel();
      this.checkHasExtraData = new System.Windows.Forms.CheckBox();
      this.label1 = new System.Windows.Forms.Label();
      this.editObjectID = new System.Windows.Forms.TextBox();
      this.SuspendLayout();
      // 
      // listObjects
      // 
      this.listObjects.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
      this.listObjects.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6});
      this.listObjects.FullRowSelect = true;
      this.listObjects.HideSelection = false;
      this.listObjects.Location = new System.Drawing.Point(12, 12);
      this.listObjects.Name = "listObjects";
      this.listObjects.Size = new System.Drawing.Size(460, 673);
      this.listObjects.TabIndex = 0;
      this.listObjects.UseCompatibleStateImageBehavior = false;
      this.listObjects.View = System.Windows.Forms.View.Details;
      this.listObjects.ItemActivate += new System.EventHandler(this.listObjects_ItemActivate);
      this.listObjects.SelectedIndexChanged += new System.EventHandler(this.listObjects_SelectedIndexChanged);
      this.listObjects.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listObjects_KeyDown);
      // 
      // columnHeader1
      // 
      this.columnHeader1.Text = "Nr";
      // 
      // columnHeader2
      // 
      this.columnHeader2.Text = "Type";
      // 
      // columnHeader3
      // 
      this.columnHeader3.Text = "Pos";
      this.columnHeader3.Width = 88;
      // 
      // columnHeader4
      // 
      this.columnHeader4.Text = "Flags";
      this.columnHeader4.Width = 52;
      // 
      // columnHeader5
      // 
      this.columnHeader5.Text = "ID";
      // 
      // columnHeader6
      // 
      this.columnHeader6.Text = "ExtraData";
      // 
      // btnOK
      // 
      this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btnOK.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnOK.Location = new System.Drawing.Point(1067, 662);
      this.btnOK.Name = "btnOK";
      this.btnOK.Size = new System.Drawing.Size(75, 23);
      this.btnOK.TabIndex = 1;
      this.btnOK.Text = "OK";
      this.btnOK.UseVisualStyleBackColor = true;
      // 
      // checkObjSpawnable
      // 
      this.checkObjSpawnable.Location = new System.Drawing.Point(478, 12);
      this.checkObjSpawnable.Name = "checkObjSpawnable";
      this.checkObjSpawnable.Size = new System.Drawing.Size(198, 24);
      this.checkObjSpawnable.TabIndex = 2;
      this.checkObjSpawnable.Text = "Spawnable";
      this.checkObjSpawnable.UseVisualStyleBackColor = true;
      this.checkObjSpawnable.CheckedChanged += new System.EventHandler(this.checkObjSpawnable_CheckedChanged);
      // 
      // checkObjRespawnOffscreen
      // 
      this.checkObjRespawnOffscreen.Location = new System.Drawing.Point(478, 42);
      this.checkObjRespawnOffscreen.Name = "checkObjRespawnOffscreen";
      this.checkObjRespawnOffscreen.Size = new System.Drawing.Size(198, 24);
      this.checkObjRespawnOffscreen.TabIndex = 2;
      this.checkObjRespawnOffscreen.Text = "Respawn if offscreen";
      this.checkObjRespawnOffscreen.UseVisualStyleBackColor = true;
      this.checkObjRespawnOffscreen.CheckedChanged += new System.EventHandler(this.checkObjRespawnOffscreen_CheckedChanged);
      // 
      // panelChild
      // 
      this.panelChild.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.panelChild.Location = new System.Drawing.Point(478, 112);
      this.panelChild.Name = "panelChild";
      this.panelChild.Size = new System.Drawing.Size(664, 481);
      this.panelChild.TabIndex = 6;
      // 
      // checkHasExtraData
      // 
      this.checkHasExtraData.Location = new System.Drawing.Point(478, 72);
      this.checkHasExtraData.Name = "checkHasExtraData";
      this.checkHasExtraData.Size = new System.Drawing.Size(157, 24);
      this.checkHasExtraData.TabIndex = 7;
      this.checkHasExtraData.Text = "Extra Data: not set";
      this.checkHasExtraData.UseVisualStyleBackColor = true;
      this.checkHasExtraData.CheckedChanged += new System.EventHandler(this.checkHasExtraData_CheckedChanged);
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(641, 17);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(21, 13);
      this.label1.TabIndex = 8;
      this.label1.Text = "ID:";
      // 
      // editObjectID
      // 
      this.editObjectID.Location = new System.Drawing.Point(668, 14);
      this.editObjectID.Name = "editObjectID";
      this.editObjectID.Size = new System.Drawing.Size(70, 20);
      this.editObjectID.TabIndex = 9;
      this.editObjectID.TextChanged += new System.EventHandler(this.editObjectID_TextChanged);
      // 
      // FormLayerObjects
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnOK;
      this.ClientSize = new System.Drawing.Size(1154, 712);
      this.Controls.Add(this.editObjectID);
      this.Controls.Add(this.label1);
      this.Controls.Add(this.checkHasExtraData);
      this.Controls.Add(this.panelChild);
      this.Controls.Add(this.checkObjRespawnOffscreen);
      this.Controls.Add(this.checkObjSpawnable);
      this.Controls.Add(this.btnOK);
      this.Controls.Add(this.listObjects);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "FormLayerObjects";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.Text = "Layer Objects";
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.ListView listObjects;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.ColumnHeader columnHeader1;
    private System.Windows.Forms.ColumnHeader columnHeader2;
    private System.Windows.Forms.ColumnHeader columnHeader3;
    private System.Windows.Forms.ColumnHeader columnHeader4;
    private System.Windows.Forms.CheckBox checkObjSpawnable;
    private System.Windows.Forms.CheckBox checkObjRespawnOffscreen;
    private System.Windows.Forms.Panel panelChild;
    private System.Windows.Forms.CheckBox checkHasExtraData;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox editObjectID;
    private System.Windows.Forms.ColumnHeader columnHeader5;
    private System.Windows.Forms.ColumnHeader columnHeader6;
  }
}