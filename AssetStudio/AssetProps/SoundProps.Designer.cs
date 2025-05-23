using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    partial class SoundProps : AssetPropsBase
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
        this.groupSound = new System.Windows.Forms.GroupBox();
        this.labelFile = new System.Windows.Forms.Label();
        this.groupActions = new System.Windows.Forms.GroupBox();
        this.btnPlay = new System.Windows.Forms.Button();
        this.btnBrowse = new System.Windows.Forms.Button();
        this.labelSoundFile = new System.Windows.Forms.Label();
        this.groupSound.SuspendLayout();
        this.groupActions.SuspendLayout();
        this.SuspendLayout();
        // 
        // groupSound
        // 
        this.groupSound.Controls.Add( this.labelSoundFile );
        this.groupSound.Controls.Add( this.btnBrowse );
        this.groupSound.Controls.Add( this.labelFile );
        this.groupSound.Location = new System.Drawing.Point( 4, 4 );
        this.groupSound.Name = "groupSound";
        this.groupSound.Size = new System.Drawing.Size( 212, 49 );
        this.groupSound.TabIndex = 0;
        this.groupSound.TabStop = false;
        this.groupSound.Text = "Sound";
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
        // groupActions
        // 
        this.groupActions.Controls.Add( this.btnPlay );
        this.groupActions.Location = new System.Drawing.Point( 4, 59 );
        this.groupActions.Name = "groupActions";
        this.groupActions.Size = new System.Drawing.Size( 212, 338 );
        this.groupActions.TabIndex = 1;
        this.groupActions.TabStop = false;
        this.groupActions.Text = "Actions";
        // 
        // btnPlay
        // 
        this.btnPlay.Location = new System.Drawing.Point( 10, 20 );
        this.btnPlay.Name = "btnPlay";
        this.btnPlay.Size = new System.Drawing.Size( 56, 23 );
        this.btnPlay.TabIndex = 3;
        this.btnPlay.Text = "Play";
        this.btnPlay.Click += new System.EventHandler( this.btnPlay_Click );
        // 
        // btnBrowse
        // 
        this.btnBrowse.Location = new System.Drawing.Point( 181, 15 );
        this.btnBrowse.Name = "btnBrowse";
        this.btnBrowse.Size = new System.Drawing.Size( 25, 23 );
        this.btnBrowse.TabIndex = 1;
        this.btnBrowse.Text = "..";
        this.btnBrowse.UseVisualStyleBackColor = true;
        this.btnBrowse.Click += new System.EventHandler( this.btnBrowse_Click );
        // 
        // labelSoundFile
        // 
        this.labelSoundFile.Location = new System.Drawing.Point( 31, 20 );
        this.labelSoundFile.Name = "labelSoundFile";
        this.labelSoundFile.Size = new System.Drawing.Size( 144, 23 );
        this.labelSoundFile.TabIndex = 2;
        this.labelSoundFile.Text = "label1";
        // 
        // AnimationProps
        // 
        this.Controls.Add( this.groupSound );
        this.Controls.Add( this.groupActions );
        this.Name = "AnimationProps";
        this.Size = new System.Drawing.Size( 223, 524 );
        this.groupSound.ResumeLayout( false );
        this.groupSound.PerformLayout();
        this.groupActions.ResumeLayout( false );
        this.ResumeLayout( false );

      }

      #endregion

      private GroupBox groupSound;
      private Label labelFile;
      private GroupBox groupActions;
      private Button btnPlay;
      private Button btnBrowse;
      private Label labelSoundFile;
    }
  }
}
