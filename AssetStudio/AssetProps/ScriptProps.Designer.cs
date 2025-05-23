using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    partial class ScriptProps : AssetPropsBase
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
      this.groupScript = new System.Windows.Forms.GroupBox();
      this.labelSoundFile = new System.Windows.Forms.Label();
      this.btnBrowse = new System.Windows.Forms.Button();
      this.labelFile = new System.Windows.Forms.Label();
      this.groupScript.SuspendLayout();
      this.SuspendLayout();
      // 
      // groupScript
      // 
      this.groupScript.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.groupScript.Controls.Add(this.labelSoundFile);
      this.groupScript.Controls.Add(this.btnBrowse);
      this.groupScript.Controls.Add(this.labelFile);
      this.groupScript.Location = new System.Drawing.Point(4, 4);
      this.groupScript.Name = "groupScript";
      this.groupScript.Size = new System.Drawing.Size(212, 49);
      this.groupScript.TabIndex = 0;
      this.groupScript.TabStop = false;
      this.groupScript.Text = "Script";
      // 
      // labelSoundFile
      // 
      this.labelSoundFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.labelSoundFile.Location = new System.Drawing.Point(31, 20);
      this.labelSoundFile.Name = "labelSoundFile";
      this.labelSoundFile.Size = new System.Drawing.Size(144, 23);
      this.labelSoundFile.TabIndex = 2;
      this.labelSoundFile.Text = "label1";
      // 
      // btnBrowse
      // 
      this.btnBrowse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
      this.btnBrowse.Location = new System.Drawing.Point(181, 15);
      this.btnBrowse.Name = "btnBrowse";
      this.btnBrowse.Size = new System.Drawing.Size(25, 23);
      this.btnBrowse.TabIndex = 1;
      this.btnBrowse.Text = "..";
      this.btnBrowse.UseVisualStyleBackColor = true;
      this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
      // 
      // labelFile
      // 
      this.labelFile.AutoSize = true;
      this.labelFile.Location = new System.Drawing.Point(7, 20);
      this.labelFile.Name = "labelFile";
      this.labelFile.Size = new System.Drawing.Size(26, 13);
      this.labelFile.TabIndex = 0;
      this.labelFile.Text = "File:";
      // 
      // ScriptProps
      // 
      this.ClientSize = new System.Drawing.Size(223, 524);
      this.Controls.Add(this.groupScript);
      this.Name = "ScriptProps";
      this.groupScript.ResumeLayout(false);
      this.groupScript.PerformLayout();
      this.ResumeLayout(false);

      }

      #endregion

      private GroupBox groupScript;
      private Label labelFile;
      private Button btnBrowse;
      private Label labelSoundFile;
    }
  }
}
