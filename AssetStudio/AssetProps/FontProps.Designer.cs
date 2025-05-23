namespace AssetStudio
{
  namespace AssetProps
  {
    partial class FontProps : AssetProps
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

      #region Vom Komponenten-Designer generierter Code

      /// <summary> 
      /// Erforderliche Methode für die Designerunterstützung. 
      /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
      /// </summary>
      private void InitializeComponent()
      {
        this.groupFont = new System.Windows.Forms.GroupBox();
        this.comboAlpha = new System.Windows.Forms.ComboBox();
        this.comboFormat = new System.Windows.Forms.ComboBox();
        this.btnBrowseFile = new System.Windows.Forms.Button();
        this.editFilename = new System.Windows.Forms.TextBox();
        this.label3 = new System.Windows.Forms.Label();
        this.labelFile = new System.Windows.Forms.Label();
        this.label2 = new System.Windows.Forms.Label();
        this.label1 = new System.Windows.Forms.Label();
        this.editColorKey = new System.Windows.Forms.TextBox();
        this.groupFont.SuspendLayout();
        this.SuspendLayout();
        // 
        // groupFont
        // 
        this.groupFont.Controls.Add( this.comboAlpha );
        this.groupFont.Controls.Add( this.comboFormat );
        this.groupFont.Controls.Add( this.btnBrowseFile );
        this.groupFont.Controls.Add( this.editFilename );
        this.groupFont.Controls.Add( this.label3 );
        this.groupFont.Controls.Add( this.labelFile );
        this.groupFont.Controls.Add( this.label2 );
        this.groupFont.Controls.Add( this.label1 );
        this.groupFont.Controls.Add( this.editColorKey );
        this.groupFont.Location = new System.Drawing.Point( 4, 4 );
        this.groupFont.Name = "groupFont";
        this.groupFont.Size = new System.Drawing.Size( 212, 141 );
        this.groupFont.TabIndex = 0;
        this.groupFont.TabStop = false;
        this.groupFont.Text = "Font Properties";
        // 
        // comboAlpha
        // 
        this.comboAlpha.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.comboAlpha.FormattingEnabled = true;
        this.comboAlpha.Location = new System.Drawing.Point( 66, 95 );
        this.comboAlpha.Name = "comboAlpha";
        this.comboAlpha.Size = new System.Drawing.Size( 140, 21 );
        this.comboAlpha.TabIndex = 3;
        this.comboAlpha.SelectedIndexChanged += new System.EventHandler( this.comboAlpha_SelectedIndexChanged );
        // 
        // comboFormat
        // 
        this.comboFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.comboFormat.FormattingEnabled = true;
        this.comboFormat.Location = new System.Drawing.Point( 66, 68 );
        this.comboFormat.Name = "comboFormat";
        this.comboFormat.Size = new System.Drawing.Size( 140, 21 );
        this.comboFormat.TabIndex = 3;
        this.comboFormat.SelectedIndexChanged += new System.EventHandler( this.comboFormat_SelectedIndexChanged );
        // 
        // btnBrowseFile
        // 
        this.btnBrowseFile.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        this.btnBrowseFile.Location = new System.Drawing.Point( 185, 17 );
        this.btnBrowseFile.Name = "btnBrowseFile";
        this.btnBrowseFile.Size = new System.Drawing.Size( 21, 20 );
        this.btnBrowseFile.TabIndex = 2;
        this.btnBrowseFile.Text = "..";
        this.btnBrowseFile.UseVisualStyleBackColor = true;
        this.btnBrowseFile.Click += new System.EventHandler( this.btnBrowseFile_Click );
        // 
        // editFilename
        // 
        this.editFilename.Location = new System.Drawing.Point( 39, 17 );
        this.editFilename.Name = "editFilename";
        this.editFilename.Size = new System.Drawing.Size( 140, 20 );
        this.editFilename.TabIndex = 1;
        // 
        // label3
        // 
        this.label3.AutoSize = true;
        this.label3.Location = new System.Drawing.Point( 7, 98 );
        this.label3.Name = "label3";
        this.label3.Size = new System.Drawing.Size( 37, 13 );
        this.label3.TabIndex = 0;
        this.label3.Text = "Alpha:";
        // 
        // labelFile
        // 
        this.labelFile.AutoSize = true;
        this.labelFile.Location = new System.Drawing.Point( 7, 20 );
        this.labelFile.Name = "labelFile";
        this.labelFile.Size = new System.Drawing.Size( 26, 13 );
        this.labelFile.TabIndex = 0;
        this.labelFile.Text = "File:";
        // 
        // label2
        // 
        this.label2.AutoSize = true;
        this.label2.Location = new System.Drawing.Point( 7, 71 );
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size( 42, 13 );
        this.label2.TabIndex = 0;
        this.label2.Text = "Format:";
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point( 7, 45 );
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size( 55, 13 );
        this.label1.TabIndex = 0;
        this.label1.Text = "Color-Key:";
        // 
        // editColorKey
        // 
        this.editColorKey.Location = new System.Drawing.Point( 66, 42 );
        this.editColorKey.Name = "editColorKey";
        this.editColorKey.Size = new System.Drawing.Size( 140, 20 );
        this.editColorKey.TabIndex = 1;
        this.editColorKey.TextChanged += new System.EventHandler( this.editColorKey_TextChanged );
        // 
        // FontProps
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add( this.groupFont );
        this.Name = "FontProps";
        this.groupFont.ResumeLayout( false );
        this.groupFont.PerformLayout();
        this.ResumeLayout( false );

      }

      #endregion

      private System.Windows.Forms.GroupBox groupFont;
      private System.Windows.Forms.Label labelFile;
      private System.Windows.Forms.Button btnBrowseFile;
      private System.Windows.Forms.TextBox editFilename;
      private System.Windows.Forms.TextBox editColorKey;
      private System.Windows.Forms.Label label1;
      private System.Windows.Forms.Label label2;
      private System.Windows.Forms.ComboBox comboAlpha;
      private System.Windows.Forms.ComboBox comboFormat;
      private System.Windows.Forms.Label label3;
    }
  }
}
