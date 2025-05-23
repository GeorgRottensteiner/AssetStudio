namespace AssetStudio
{
  partial class FormMapScript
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
      this.btnOK = new System.Windows.Forms.Button();
      this.editScript = new System.Windows.Forms.TextBox();
      this.label1 = new System.Windows.Forms.Label();
      this.comboScripts = new System.Windows.Forms.ComboBox();
      this.label2 = new System.Windows.Forms.Label();
      this.editScriptName = new System.Windows.Forms.TextBox();
      this.btnAdd = new System.Windows.Forms.Button();
      this.btnRemove = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // btnOK
      // 
      this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btnOK.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnOK.Location = new System.Drawing.Point(671, 448);
      this.btnOK.Name = "btnOK";
      this.btnOK.Size = new System.Drawing.Size(75, 23);
      this.btnOK.TabIndex = 0;
      this.btnOK.Text = "OK";
      this.btnOK.UseVisualStyleBackColor = true;
      // 
      // editScript
      // 
      this.editScript.AcceptsReturn = true;
      this.editScript.AcceptsTab = true;
      this.editScript.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.editScript.Enabled = false;
      this.editScript.Font = new System.Drawing.Font("Lucida Console", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.editScript.Location = new System.Drawing.Point(12, 60);
      this.editScript.Multiline = true;
      this.editScript.Name = "editScript";
      this.editScript.Size = new System.Drawing.Size(734, 382);
      this.editScript.TabIndex = 1;
      this.editScript.TextChanged += new System.EventHandler(this.editScript_TextChanged);
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(12, 9);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(37, 13);
      this.label1.TabIndex = 2;
      this.label1.Text = "Script:";
      // 
      // comboScripts
      // 
      this.comboScripts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboScripts.FormattingEnabled = true;
      this.comboScripts.Location = new System.Drawing.Point(55, 6);
      this.comboScripts.Name = "comboScripts";
      this.comboScripts.Size = new System.Drawing.Size(175, 21);
      this.comboScripts.TabIndex = 3;
      this.comboScripts.SelectedIndexChanged += new System.EventHandler(this.comboScripts_SelectedIndexChanged);
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(12, 36);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(37, 13);
      this.label2.TabIndex = 2;
      this.label2.Text = "Script:";
      // 
      // editScriptName
      // 
      this.editScriptName.Location = new System.Drawing.Point(55, 33);
      this.editScriptName.Name = "editScriptName";
      this.editScriptName.Size = new System.Drawing.Size(175, 20);
      this.editScriptName.TabIndex = 4;
      // 
      // btnAdd
      // 
      this.btnAdd.Location = new System.Drawing.Point(236, 31);
      this.btnAdd.Name = "btnAdd";
      this.btnAdd.Size = new System.Drawing.Size(75, 23);
      this.btnAdd.TabIndex = 5;
      this.btnAdd.Text = "Add";
      this.btnAdd.UseVisualStyleBackColor = true;
      this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
      // 
      // btnRemove
      // 
      this.btnRemove.Enabled = false;
      this.btnRemove.Location = new System.Drawing.Point(317, 31);
      this.btnRemove.Name = "btnRemove";
      this.btnRemove.Size = new System.Drawing.Size(75, 23);
      this.btnRemove.TabIndex = 5;
      this.btnRemove.Text = "Del";
      this.btnRemove.UseVisualStyleBackColor = true;
      this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
      // 
      // FormMapScript
      // 
      this.AcceptButton = this.btnOK;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnOK;
      this.ClientSize = new System.Drawing.Size(758, 483);
      this.Controls.Add(this.btnRemove);
      this.Controls.Add(this.btnAdd);
      this.Controls.Add(this.editScriptName);
      this.Controls.Add(this.comboScripts);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.label1);
      this.Controls.Add(this.editScript);
      this.Controls.Add(this.btnOK);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "FormMapScript";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.Text = "Script Editor";
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.TextBox editScript;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.ComboBox comboScripts;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox editScriptName;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnRemove;
  }
}