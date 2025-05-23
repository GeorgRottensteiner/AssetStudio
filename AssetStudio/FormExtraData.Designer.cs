namespace AssetStudio
{
  partial class FormExtraData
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
      this.editStringParam = new System.Windows.Forms.TextBox();
      this.labelParam1 = new System.Windows.Forms.Label();
      this.editParam1 = new System.Windows.Forms.TextBox();
      this.label1 = new System.Windows.Forms.Label();
      this.editParam3 = new System.Windows.Forms.TextBox();
      this.label2 = new System.Windows.Forms.Label();
      this.editParam2 = new System.Windows.Forms.TextBox();
      this.label3 = new System.Windows.Forms.Label();
      this.editParam4 = new System.Windows.Forms.TextBox();
      this.label4 = new System.Windows.Forms.Label();
      this.comboExtraDataType = new System.Windows.Forms.ComboBox();
      this.SuspendLayout();
      // 
      // editStringParam
      // 
      this.editStringParam.AcceptsReturn = true;
      this.editStringParam.AcceptsTab = true;
      this.editStringParam.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.editStringParam.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.editStringParam.Location = new System.Drawing.Point(12, 86);
      this.editStringParam.Multiline = true;
      this.editStringParam.Name = "editStringParam";
      this.editStringParam.ScrollBars = System.Windows.Forms.ScrollBars.Both;
      this.editStringParam.Size = new System.Drawing.Size(535, 385);
      this.editStringParam.TabIndex = 4;
      this.editStringParam.WordWrap = false;
      this.editStringParam.TextChanged += new System.EventHandler(this.editStringParam_TextChanged);
      // 
      // labelParam1
      // 
      this.labelParam1.Location = new System.Drawing.Point(9, 34);
      this.labelParam1.Name = "labelParam1";
      this.labelParam1.Size = new System.Drawing.Size(62, 23);
      this.labelParam1.TabIndex = 5;
      this.labelParam1.Text = "Param1";
      // 
      // editParam1
      // 
      this.editParam1.Location = new System.Drawing.Point(77, 31);
      this.editParam1.Name = "editParam1";
      this.editParam1.Size = new System.Drawing.Size(86, 20);
      this.editParam1.TabIndex = 6;
      this.editParam1.TextChanged += new System.EventHandler(this.editParam1_TextChanged);
      // 
      // label1
      // 
      this.label1.Location = new System.Drawing.Point(9, 60);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(62, 23);
      this.label1.TabIndex = 5;
      this.label1.Text = "Param3";
      // 
      // editParam3
      // 
      this.editParam3.Location = new System.Drawing.Point(77, 57);
      this.editParam3.Name = "editParam3";
      this.editParam3.Size = new System.Drawing.Size(86, 20);
      this.editParam3.TabIndex = 6;
      this.editParam3.TextChanged += new System.EventHandler(this.editParam3_TextChanged);
      // 
      // label2
      // 
      this.label2.Location = new System.Drawing.Point(182, 34);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(62, 23);
      this.label2.TabIndex = 5;
      this.label2.Text = "Param2";
      // 
      // editParam2
      // 
      this.editParam2.Location = new System.Drawing.Point(250, 31);
      this.editParam2.Name = "editParam2";
      this.editParam2.Size = new System.Drawing.Size(86, 20);
      this.editParam2.TabIndex = 6;
      this.editParam2.TextChanged += new System.EventHandler(this.editParam2_TextChanged);
      // 
      // label3
      // 
      this.label3.Location = new System.Drawing.Point(182, 60);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(62, 23);
      this.label3.TabIndex = 5;
      this.label3.Text = "Param4";
      // 
      // editParam4
      // 
      this.editParam4.Location = new System.Drawing.Point(250, 57);
      this.editParam4.Name = "editParam4";
      this.editParam4.Size = new System.Drawing.Size(86, 20);
      this.editParam4.TabIndex = 6;
      this.editParam4.TextChanged += new System.EventHandler(this.editParam4_TextChanged);
      // 
      // label4
      // 
      this.label4.Location = new System.Drawing.Point(9, 9);
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size(62, 23);
      this.label4.TabIndex = 5;
      this.label4.Text = "Type:";
      // 
      // comboExtraDataType
      // 
      this.comboExtraDataType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboExtraDataType.FormattingEnabled = true;
      this.comboExtraDataType.Location = new System.Drawing.Point(77, 6);
      this.comboExtraDataType.Name = "comboExtraDataType";
      this.comboExtraDataType.Size = new System.Drawing.Size(86, 21);
      this.comboExtraDataType.TabIndex = 7;
      this.comboExtraDataType.SelectedIndexChanged += new System.EventHandler(this.comboExtraDataType_SelectedIndexChanged);
      // 
      // FormExtraData
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(559, 483);
      this.ControlBox = false;
      this.Controls.Add(this.comboExtraDataType);
      this.Controls.Add(this.editParam4);
      this.Controls.Add(this.label3);
      this.Controls.Add(this.editParam2);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.editParam3);
      this.Controls.Add(this.label1);
      this.Controls.Add(this.editParam1);
      this.Controls.Add(this.label4);
      this.Controls.Add(this.labelParam1);
      this.Controls.Add(this.editStringParam);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
      this.Name = "FormExtraData";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.Text = "FormExtraData";
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.TextBox editStringParam;
    private System.Windows.Forms.Label labelParam1;
    private System.Windows.Forms.TextBox editParam1;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox editParam3;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox editParam2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.TextBox editParam4;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.ComboBox comboExtraDataType;
  }
}