namespace AssetStudio
{
  partial class FormLayerProperties
  {
    /// <summary>
    /// Erforderliche Designervariable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Verwendete Ressourcen bereinigen.
    /// </summary>
    /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
    protected override void Dispose( bool disposing )
    {
      if ( disposing && ( components != null ) )
      {
        components.Dispose();
      }
      base.Dispose( disposing );
    }

    #region Vom Windows Form-Designer generierter Code

    /// <summary>
    /// Erforderliche Methode für die Designerunterstützung.
    /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
    /// </summary>
    private void InitializeComponent()
    {
      this.label1 = new System.Windows.Forms.Label();
      this.label2 = new System.Windows.Forms.Label();
      this.editName = new System.Windows.Forms.TextBox();
      this.editWidth = new System.Windows.Forms.TextBox();
      this.btnCancel = new System.Windows.Forms.Button();
      this.btnOK = new System.Windows.Forms.Button();
      this.editHeight = new System.Windows.Forms.TextBox();
      this.label3 = new System.Windows.Forms.Label();
      this.comboLayerType = new System.Windows.Forms.ComboBox();
      this.label4 = new System.Windows.Forms.Label();
      this.editTileWidth = new System.Windows.Forms.TextBox();
      this.editTileHeight = new System.Windows.Forms.TextBox();
      this.checkRelativeSpeed = new System.Windows.Forms.CheckBox();
      this.label5 = new System.Windows.Forms.Label();
      this.comboLayerVisibility = new System.Windows.Forms.ComboBox();
      this.SuspendLayout();
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point( 13, 13 );
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size( 38, 13 );
      this.label1.TabIndex = 0;
      this.label1.Text = "Name:";
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point( 13, 38 );
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size( 74, 13 );
      this.label2.TabIndex = 0;
      this.label2.Text = "Width/Height:";
      // 
      // editName
      // 
      this.editName.Location = new System.Drawing.Point( 112, 10 );
      this.editName.Name = "editName";
      this.editName.Size = new System.Drawing.Size( 325, 20 );
      this.editName.TabIndex = 0;
      // 
      // editWidth
      // 
      this.editWidth.Location = new System.Drawing.Point( 112, 35 );
      this.editWidth.Name = "editWidth";
      this.editWidth.Size = new System.Drawing.Size( 73, 20 );
      this.editWidth.TabIndex = 1;
      // 
      // btnCancel
      // 
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point( 362, 186 );
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size( 75, 23 );
      this.btnCancel.TabIndex = 7;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      // 
      // btnOK
      // 
      this.btnOK.Location = new System.Drawing.Point( 281, 186 );
      this.btnOK.Name = "btnOK";
      this.btnOK.Size = new System.Drawing.Size( 75, 23 );
      this.btnOK.TabIndex = 6;
      this.btnOK.Text = "OK";
      this.btnOK.UseVisualStyleBackColor = true;
      this.btnOK.Click += new System.EventHandler( this.btnOK_Click );
      // 
      // editHeight
      // 
      this.editHeight.Location = new System.Drawing.Point( 191, 35 );
      this.editHeight.Name = "editHeight";
      this.editHeight.Size = new System.Drawing.Size( 73, 20 );
      this.editHeight.TabIndex = 2;
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point( 12, 90 );
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size( 34, 13 );
      this.label3.TabIndex = 0;
      this.label3.Text = "Type:";
      // 
      // comboLayerType
      // 
      this.comboLayerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboLayerType.FormattingEnabled = true;
      this.comboLayerType.Location = new System.Drawing.Point( 112, 87 );
      this.comboLayerType.Name = "comboLayerType";
      this.comboLayerType.Size = new System.Drawing.Size( 325, 21 );
      this.comboLayerType.TabIndex = 5;
      this.comboLayerType.SelectedIndexChanged += new System.EventHandler( this.comboLayerType_SelectedIndexChanged );
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Location = new System.Drawing.Point( 13, 64 );
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size( 50, 13 );
      this.label4.TabIndex = 0;
      this.label4.Text = "Tile Size:";
      // 
      // editTileWidth
      // 
      this.editTileWidth.Location = new System.Drawing.Point( 112, 61 );
      this.editTileWidth.Name = "editTileWidth";
      this.editTileWidth.Size = new System.Drawing.Size( 73, 20 );
      this.editTileWidth.TabIndex = 3;
      // 
      // editTileHeight
      // 
      this.editTileHeight.Location = new System.Drawing.Point( 191, 61 );
      this.editTileHeight.Name = "editTileHeight";
      this.editTileHeight.Size = new System.Drawing.Size( 73, 20 );
      this.editTileHeight.TabIndex = 4;
      // 
      // checkRelativeSpeed
      // 
      this.checkRelativeSpeed.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
      this.checkRelativeSpeed.Location = new System.Drawing.Point( 12, 114 );
      this.checkRelativeSpeed.Name = "checkRelativeSpeed";
      this.checkRelativeSpeed.Size = new System.Drawing.Size( 114, 24 );
      this.checkRelativeSpeed.TabIndex = 8;
      this.checkRelativeSpeed.Text = "Relative Speed";
      this.checkRelativeSpeed.UseVisualStyleBackColor = true;
      this.checkRelativeSpeed.CheckedChanged += new System.EventHandler( this.checkRelativeSpeed_CheckedChanged );
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Location = new System.Drawing.Point( 12, 147 );
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size( 46, 13 );
      this.label5.TabIndex = 0;
      this.label5.Text = "Visibility:";
      // 
      // comboLayerVisibility
      // 
      this.comboLayerVisibility.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboLayerVisibility.FormattingEnabled = true;
      this.comboLayerVisibility.Location = new System.Drawing.Point( 112, 144 );
      this.comboLayerVisibility.Name = "comboLayerVisibility";
      this.comboLayerVisibility.Size = new System.Drawing.Size( 325, 21 );
      this.comboLayerVisibility.TabIndex = 5;
      this.comboLayerVisibility.SelectedIndexChanged += new System.EventHandler( this.comboLayerVisibility_SelectedIndexChanged );
      // 
      // FormLayerProperties
      // 
      this.AcceptButton = this.btnOK;
      this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnCancel;
      this.ClientSize = new System.Drawing.Size( 449, 221 );
      this.Controls.Add( this.checkRelativeSpeed );
      this.Controls.Add( this.comboLayerVisibility );
      this.Controls.Add( this.comboLayerType );
      this.Controls.Add( this.btnOK );
      this.Controls.Add( this.btnCancel );
      this.Controls.Add( this.editTileHeight );
      this.Controls.Add( this.editTileWidth );
      this.Controls.Add( this.editHeight );
      this.Controls.Add( this.editWidth );
      this.Controls.Add( this.label4 );
      this.Controls.Add( this.editName );
      this.Controls.Add( this.label5 );
      this.Controls.Add( this.label2 );
      this.Controls.Add( this.label3 );
      this.Controls.Add( this.label1 );
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "FormLayerProperties";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.Text = "Layer Properties";
      this.ResumeLayout( false );
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox editName;
    private System.Windows.Forms.TextBox editWidth;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.TextBox editHeight;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.ComboBox comboLayerType;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.TextBox editTileWidth;
    private System.Windows.Forms.TextBox editTileHeight;
    private System.Windows.Forms.CheckBox checkRelativeSpeed;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.ComboBox comboLayerVisibility;
  }
}