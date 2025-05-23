namespace AssetStudio
{
  partial class FormAutoSection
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
      this.label1 = new System.Windows.Forms.Label();
      this.editOffsetX = new System.Windows.Forms.TextBox();
      this.label2 = new System.Windows.Forms.Label();
      this.editOffsetY = new System.Windows.Forms.TextBox();
      this.label3 = new System.Windows.Forms.Label();
      this.editWidth = new System.Windows.Forms.TextBox();
      this.label4 = new System.Windows.Forms.Label();
      this.editHeight = new System.Windows.Forms.TextBox();
      this.label5 = new System.Windows.Forms.Label();
      this.editSectionWidth = new System.Windows.Forms.TextBox();
      this.label6 = new System.Windows.Forms.Label();
      this.editSectionHeight = new System.Windows.Forms.TextBox();
      this.btnCancel = new System.Windows.Forms.Button();
      this.btnOK = new System.Windows.Forms.Button();
      this.label7 = new System.Windows.Forms.Label();
      this.editAssetPrefix = new System.Windows.Forms.TextBox();
      this.SuspendLayout();
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point( 12, 9 );
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size( 45, 13 );
      this.label1.TabIndex = 0;
      this.label1.Text = "OffsetX:";
      // 
      // editOffsetX
      // 
      this.editOffsetX.Location = new System.Drawing.Point( 99, 6 );
      this.editOffsetX.Name = "editOffsetX";
      this.editOffsetX.Size = new System.Drawing.Size( 100, 20 );
      this.editOffsetX.TabIndex = 1;
      this.editOffsetX.TextChanged += new System.EventHandler( this.editOffsetX_TextChanged );
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point( 12, 35 );
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size( 45, 13 );
      this.label2.TabIndex = 0;
      this.label2.Text = "OffsetY:";
      // 
      // editOffsetY
      // 
      this.editOffsetY.Location = new System.Drawing.Point( 99, 32 );
      this.editOffsetY.Name = "editOffsetY";
      this.editOffsetY.Size = new System.Drawing.Size( 100, 20 );
      this.editOffsetY.TabIndex = 1;
      this.editOffsetY.TextChanged += new System.EventHandler( this.editOffsetY_TextChanged );
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point( 12, 61 );
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size( 38, 13 );
      this.label3.TabIndex = 0;
      this.label3.Text = "Width:";
      // 
      // editWidth
      // 
      this.editWidth.Location = new System.Drawing.Point( 99, 58 );
      this.editWidth.Name = "editWidth";
      this.editWidth.Size = new System.Drawing.Size( 100, 20 );
      this.editWidth.TabIndex = 1;
      this.editWidth.TextChanged += new System.EventHandler( this.editWidth_TextChanged );
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Location = new System.Drawing.Point( 12, 87 );
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size( 41, 13 );
      this.label4.TabIndex = 0;
      this.label4.Text = "Height:";
      // 
      // editHeight
      // 
      this.editHeight.Location = new System.Drawing.Point( 99, 84 );
      this.editHeight.Name = "editHeight";
      this.editHeight.Size = new System.Drawing.Size( 100, 20 );
      this.editHeight.TabIndex = 1;
      this.editHeight.TextChanged += new System.EventHandler( this.editHeight_TextChanged );
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Location = new System.Drawing.Point( 12, 113 );
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size( 77, 13 );
      this.label5.TabIndex = 0;
      this.label5.Text = "Section Width:";
      // 
      // editSectionWidth
      // 
      this.editSectionWidth.Location = new System.Drawing.Point( 99, 110 );
      this.editSectionWidth.Name = "editSectionWidth";
      this.editSectionWidth.Size = new System.Drawing.Size( 100, 20 );
      this.editSectionWidth.TabIndex = 1;
      this.editSectionWidth.TextChanged += new System.EventHandler( this.editSectionWidth_TextChanged );
      // 
      // label6
      // 
      this.label6.AutoSize = true;
      this.label6.Location = new System.Drawing.Point( 12, 139 );
      this.label6.Name = "label6";
      this.label6.Size = new System.Drawing.Size( 80, 13 );
      this.label6.TabIndex = 0;
      this.label6.Text = "Section Height:";
      // 
      // editSectionHeight
      // 
      this.editSectionHeight.Location = new System.Drawing.Point( 99, 136 );
      this.editSectionHeight.Name = "editSectionHeight";
      this.editSectionHeight.Size = new System.Drawing.Size( 100, 20 );
      this.editSectionHeight.TabIndex = 1;
      this.editSectionHeight.TextChanged += new System.EventHandler( this.editSectionHeight_TextChanged );
      // 
      // btnCancel
      // 
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point( 282, 185 );
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size( 75, 23 );
      this.btnCancel.TabIndex = 2;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler( this.btnCancel_Click );
      // 
      // btnOK
      // 
      this.btnOK.Location = new System.Drawing.Point( 201, 185 );
      this.btnOK.Name = "btnOK";
      this.btnOK.Size = new System.Drawing.Size( 75, 23 );
      this.btnOK.TabIndex = 2;
      this.btnOK.Text = "OK";
      this.btnOK.UseVisualStyleBackColor = true;
      this.btnOK.Click += new System.EventHandler( this.btnOK_Click );
      // 
      // label7
      // 
      this.label7.AutoSize = true;
      this.label7.Location = new System.Drawing.Point( 210, 9 );
      this.label7.Name = "label7";
      this.label7.Size = new System.Drawing.Size( 36, 13 );
      this.label7.TabIndex = 0;
      this.label7.Text = "Prefix:";
      // 
      // editAssetPrefix
      // 
      this.editAssetPrefix.Location = new System.Drawing.Point( 257, 6 );
      this.editAssetPrefix.Name = "editAssetPrefix";
      this.editAssetPrefix.Size = new System.Drawing.Size( 100, 20 );
      this.editAssetPrefix.TabIndex = 1;
      this.editAssetPrefix.TextChanged += new System.EventHandler( this.editAssetPrefix_TextChanged );
      // 
      // FormAutoSection
      // 
      this.AcceptButton = this.btnOK;
      this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnCancel;
      this.ClientSize = new System.Drawing.Size( 369, 220 );
      this.Controls.Add( this.btnOK );
      this.Controls.Add( this.btnCancel );
      this.Controls.Add( this.editSectionHeight );
      this.Controls.Add( this.label6 );
      this.Controls.Add( this.editSectionWidth );
      this.Controls.Add( this.label5 );
      this.Controls.Add( this.editHeight );
      this.Controls.Add( this.label4 );
      this.Controls.Add( this.editWidth );
      this.Controls.Add( this.label3 );
      this.Controls.Add( this.editOffsetY );
      this.Controls.Add( this.label2 );
      this.Controls.Add( this.editAssetPrefix );
      this.Controls.Add( this.label7 );
      this.Controls.Add( this.editOffsetX );
      this.Controls.Add( this.label1 );
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "FormAutoSection";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.Text = "Auto Section";
      this.ResumeLayout( false );
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox editOffsetX;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox editOffsetY;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.TextBox editWidth;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.TextBox editHeight;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.TextBox editSectionWidth;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.TextBox editSectionHeight;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.TextBox editAssetPrefix;
  }
}