namespace AssetStudio
{
  namespace AssetProps
  {
    partial class ImageProps : AssetProps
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
        this.btnBrowseFile = new System.Windows.Forms.Button();
        this.editFilename = new System.Windows.Forms.TextBox();
        this.editColorKey = new System.Windows.Forms.TextBox();
        this.labelFile = new System.Windows.Forms.Label();
        this.groupImage = new System.Windows.Forms.GroupBox();
        this.label1 = new System.Windows.Forms.Label();
        this.groupImage.SuspendLayout();
        this.SuspendLayout();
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
        this.editFilename.Location = new System.Drawing.Point( 66, 17 );
        this.editFilename.Name = "editFilename";
        this.editFilename.Size = new System.Drawing.Size( 113, 20 );
        this.editFilename.TabIndex = 1;
        // 
        // editColorKey
        // 
        this.editColorKey.Location = new System.Drawing.Point( 66, 42 );
        this.editColorKey.Name = "editColorKey";
        this.editColorKey.Size = new System.Drawing.Size( 140, 20 );
        this.editColorKey.TabIndex = 1;
        this.editColorKey.TextChanged += new System.EventHandler( this.editColorKey_TextChanged );
        // 
        // labelFile
        // 
        this.labelFile.AutoSize = true;
        this.labelFile.Location = new System.Drawing.Point( 7, 45 );
        this.labelFile.Name = "labelFile";
        this.labelFile.Size = new System.Drawing.Size( 55, 13 );
        this.labelFile.TabIndex = 0;
        this.labelFile.Text = "Color-Key:";
        // 
        // groupImage
        // 
        this.groupImage.Controls.Add( this.btnBrowseFile );
        this.groupImage.Controls.Add( this.editFilename );
        this.groupImage.Controls.Add( this.label1 );
        this.groupImage.Controls.Add( this.labelFile );
        this.groupImage.Controls.Add( this.editColorKey );
        this.groupImage.Location = new System.Drawing.Point( 4, 4 );
        this.groupImage.Name = "groupImage";
        this.groupImage.Size = new System.Drawing.Size( 212, 75 );
        this.groupImage.TabIndex = 0;
        this.groupImage.TabStop = false;
        this.groupImage.Text = "Image";
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point( 6, 20 );
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size( 26, 13 );
        this.label1.TabIndex = 0;
        this.label1.Text = "File:";
        // 
        // ImageProps
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add( this.groupImage );
        this.Name = "ImageProps";
        this.groupImage.ResumeLayout( false );
        this.groupImage.PerformLayout();
        this.ResumeLayout( false );

      }

      #endregion

      private System.Windows.Forms.GroupBox groupImage;
      private System.Windows.Forms.Label labelFile;
      private System.Windows.Forms.Button btnBrowseFile;
      private System.Windows.Forms.TextBox editFilename;
      private System.Windows.Forms.TextBox editColorKey;
      private System.Windows.Forms.Label label1;
    }
  }
}
