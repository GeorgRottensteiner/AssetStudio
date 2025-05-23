namespace AssetStudio
{
  partial class FormNewTable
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
      this.editNewName = new System.Windows.Forms.TextBox();
      this.btnCancel = new System.Windows.Forms.Button();
      this.btnOK = new System.Windows.Forms.Button();
      this.comboTableType = new System.Windows.Forms.ComboBox();
      this.SuspendLayout();
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point( 13, 13 );
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size( 64, 13 );
      this.label1.TabIndex = 0;
      this.label1.Text = "Table Type:";
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point( 13, 45 );
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size( 38, 13 );
      this.label2.TabIndex = 0;
      this.label2.Text = "Name:";
      // 
      // editNewName
      // 
      this.editNewName.Location = new System.Drawing.Point( 112, 42 );
      this.editNewName.Name = "editNewName";
      this.editNewName.Size = new System.Drawing.Size( 325, 20 );
      this.editNewName.TabIndex = 1;
      this.editNewName.TextChanged += new System.EventHandler( this.editNewName_TextChanged );
      // 
      // btnCancel
      // 
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point( 362, 123 );
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size( 75, 23 );
      this.btnCancel.TabIndex = 3;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      // 
      // btnOK
      // 
      this.btnOK.Location = new System.Drawing.Point( 281, 123 );
      this.btnOK.Name = "btnOK";
      this.btnOK.Size = new System.Drawing.Size( 75, 23 );
      this.btnOK.TabIndex = 2;
      this.btnOK.Text = "OK";
      this.btnOK.UseVisualStyleBackColor = true;
      this.btnOK.Click += new System.EventHandler( this.btnOK_Click );
      // 
      // comboTableType
      // 
      this.comboTableType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboTableType.FormattingEnabled = true;
      this.comboTableType.Location = new System.Drawing.Point( 112, 10 );
      this.comboTableType.Name = "comboTableType";
      this.comboTableType.Size = new System.Drawing.Size( 325, 21 );
      this.comboTableType.TabIndex = 4;
      // 
      // FormNewTable
      // 
      this.AcceptButton = this.btnOK;
      this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnCancel;
      this.ClientSize = new System.Drawing.Size( 449, 158 );
      this.Controls.Add( this.comboTableType );
      this.Controls.Add( this.btnOK );
      this.Controls.Add( this.btnCancel );
      this.Controls.Add( this.editNewName );
      this.Controls.Add( this.label2 );
      this.Controls.Add( this.label1 );
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "FormNewTable";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.Text = "Create Table";
      this.Load += new System.EventHandler( this.FormRename_Load );
      this.ResumeLayout( false );
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox editNewName;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.ComboBox comboTableType;
  }
}