namespace AssetStudio
{
  namespace AssetProps
  {
    partial class TextbaseProps : AssetProps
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
        this.groupTextbase = new System.Windows.Forms.GroupBox();
        this.label1 = new System.Windows.Forms.Label();
        this.groupTextbase.SuspendLayout();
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
        // groupTextbase
        // 
        this.groupTextbase.Controls.Add( this.btnBrowseFile );
        this.groupTextbase.Controls.Add( this.editFilename );
        this.groupTextbase.Controls.Add( this.label1 );
        this.groupTextbase.Location = new System.Drawing.Point( 4, 4 );
        this.groupTextbase.Name = "groupTextbase";
        this.groupTextbase.Size = new System.Drawing.Size( 212, 49 );
        this.groupTextbase.TabIndex = 0;
        this.groupTextbase.TabStop = false;
        this.groupTextbase.Text = "Text Database";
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
        // TextbaseProps
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add( this.groupTextbase );
        this.Name = "TextbaseProps";
        this.groupTextbase.ResumeLayout( false );
        this.groupTextbase.PerformLayout();
        this.ResumeLayout( false );

      }

      #endregion

      private System.Windows.Forms.GroupBox groupTextbase;
      private System.Windows.Forms.Button btnBrowseFile;
      private System.Windows.Forms.TextBox editFilename;
      private System.Windows.Forms.Label label1;
    }
  }
}
