namespace AssetStudio
{
  namespace AssetProps
  {
    partial class MeshProps : AssetProps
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
        this.groupMesh = new System.Windows.Forms.GroupBox();
        this.btnBrowseFile = new System.Windows.Forms.Button();
        this.editFilename = new System.Windows.Forms.TextBox();
        this.labelFile = new System.Windows.Forms.Label();
        this.groupMesh.SuspendLayout();
        this.SuspendLayout();
        // 
        // groupMesh
        // 
        this.groupMesh.Controls.Add( this.btnBrowseFile );
        this.groupMesh.Controls.Add( this.editFilename );
        this.groupMesh.Controls.Add( this.labelFile );
        this.groupMesh.Location = new System.Drawing.Point( 4, 4 );
        this.groupMesh.Name = "groupMesh";
        this.groupMesh.Size = new System.Drawing.Size( 212, 62 );
        this.groupMesh.TabIndex = 0;
        this.groupMesh.TabStop = false;
        this.groupMesh.Text = "Mesh Properties";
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
        // labelFile
        // 
        this.labelFile.AutoSize = true;
        this.labelFile.Location = new System.Drawing.Point( 7, 20 );
        this.labelFile.Name = "labelFile";
        this.labelFile.Size = new System.Drawing.Size( 26, 13 );
        this.labelFile.TabIndex = 0;
        this.labelFile.Text = "File:";
        // 
        // MeshProps
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add( this.groupMesh );
        this.Name = "MeshProps";
        this.groupMesh.ResumeLayout( false );
        this.groupMesh.PerformLayout();
        this.ResumeLayout( false );

      }

      #endregion

      private System.Windows.Forms.GroupBox groupMesh;
      private System.Windows.Forms.Label labelFile;
      private System.Windows.Forms.Button btnBrowseFile;
      private System.Windows.Forms.TextBox editFilename;
    }
  }
}
