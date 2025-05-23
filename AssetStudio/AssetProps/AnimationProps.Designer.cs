using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    partial class AnimationProps : AssetPropsBase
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
        this.groupAnimation = new System.Windows.Forms.GroupBox();
        this.labelImage = new System.Windows.Forms.Label();
        this.groupFrames = new System.Windows.Forms.GroupBox();
        this.btnAddFrame = new System.Windows.Forms.Button();
        this.comboImages = new System.Windows.Forms.ComboBox();
        this.label1 = new System.Windows.Forms.Label();
        this.editFrameLength = new System.Windows.Forms.TextBox();
        this.listFrames = new System.Windows.Forms.ListView();
        this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
        this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
        this.btnMoveDown = new System.Windows.Forms.Button();
        this.btnRemoveFrame = new System.Windows.Forms.Button();
        this.btnMoveUp = new System.Windows.Forms.Button();
        this.btnCopyFrame = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // groupAnimation
        // 
        this.groupAnimation.Controls.Add( this.comboImages );
        this.groupAnimation.Controls.Add( this.labelImage );
        this.groupAnimation.Controls.Add( this.label1 );
        this.groupAnimation.Controls.Add( this.editFrameLength );
        this.groupAnimation.Location = new System.Drawing.Point( 4, 4 );
        this.groupAnimation.Name = "groupAnimation";
        this.groupAnimation.Size = new System.Drawing.Size( 212, 75 );
        this.groupAnimation.TabIndex = 0;
        this.groupAnimation.TabStop = false;
        this.groupAnimation.Text = "Current Frame";
        // 
        // comboImages
        // 
        this.comboImages.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.comboImages.FormattingEnabled = true;
        this.comboImages.Location = new System.Drawing.Point( 78, 17 );
        this.comboImages.Name = "comboImages";
        this.comboImages.Size = new System.Drawing.Size( 128, 21 );
        this.comboImages.TabIndex = 2;
        this.comboImages.SelectedIndexChanged += new System.EventHandler( this.comboImages_SelectedIndexChanged );
        // 
        // labelImage
        // 
        this.labelImage.AutoSize = true;
        this.labelImage.Location = new System.Drawing.Point( 7, 20 );
        this.labelImage.Name = "labelImage";
        this.labelImage.Size = new System.Drawing.Size( 39, 13 );
        this.labelImage.TabIndex = 0;
        this.labelImage.Text = "Image:";
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point( 7, 45 );
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size( 65, 13 );
        this.label1.TabIndex = 0;
        this.label1.Text = "Length (ms):";
        // 
        // editFrameLength
        // 
        this.editFrameLength.Location = new System.Drawing.Point( 78, 42 );
        this.editFrameLength.Name = "editFrameLength";
        this.editFrameLength.Size = new System.Drawing.Size( 128, 20 );
        this.editFrameLength.TabIndex = 1;
        this.editFrameLength.TextChanged += new System.EventHandler( this.editFrameLength_TextChanged );
        // 
        // groupFrames
        // 
        this.groupFrames.Controls.Add( this.listFrames );
        this.groupFrames.Controls.Add( this.btnMoveDown );
        this.groupFrames.Controls.Add( this.btnRemoveFrame );
        this.groupFrames.Controls.Add( this.btnMoveUp );
        this.groupFrames.Controls.Add( this.btnCopyFrame );
        this.groupFrames.Controls.Add( this.btnAddFrame );
        this.groupFrames.Location = new System.Drawing.Point( 4, 86 );
        this.groupFrames.Name = "groupFrames";
        this.groupFrames.Size = new System.Drawing.Size( 212, 311 );
        this.groupFrames.TabIndex = 1;
        this.groupFrames.TabStop = false;
        this.groupFrames.Text = "Frames";
        // 
        // listFrames
        // 
        this.listFrames.Columns.AddRange( new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2} );
        this.listFrames.FullRowSelect = true;
        this.listFrames.Location = new System.Drawing.Point( 6, 78 );
        this.listFrames.Name = "listFrames";
        this.listFrames.Size = new System.Drawing.Size( 199, 227 );
        this.listFrames.TabIndex = 1;
        this.listFrames.UseCompatibleStateImageBehavior = false;
        this.listFrames.View = System.Windows.Forms.View.Details;
        this.listFrames.SelectedIndexChanged += new System.EventHandler( this.listFrames_SelectedIndexChanged );
        // 
        // columnHeader1
        // 
        this.columnHeader1.Text = "Length";
        this.columnHeader1.Width = 50;
        // 
        // columnHeader2
        // 
        this.columnHeader2.Text = "Section";
        this.columnHeader2.Width = 180;
        // 
        // btnMoveDown
        // 
        this.btnMoveDown.Enabled = false;
        this.btnMoveDown.Location = new System.Drawing.Point( 149, 49 );
        this.btnMoveDown.Name = "btnMoveDown";
        this.btnMoveDown.Size = new System.Drawing.Size( 56, 23 );
        this.btnMoveDown.TabIndex = 0;
        this.btnMoveDown.Text = "Down";
        this.btnMoveDown.UseVisualStyleBackColor = true;
        this.btnMoveDown.Click += new System.EventHandler( this.btnMoveDown_Click );
        // 
        // btnRemoveFrame
        // 
        this.btnRemoveFrame.Enabled = false;
        this.btnRemoveFrame.Location = new System.Drawing.Point( 149, 20 );
        this.btnRemoveFrame.Name = "btnRemoveFrame";
        this.btnRemoveFrame.Size = new System.Drawing.Size( 56, 23 );
        this.btnRemoveFrame.TabIndex = 0;
        this.btnRemoveFrame.Text = "Remove";
        this.btnRemoveFrame.UseVisualStyleBackColor = true;
        this.btnRemoveFrame.Click += new System.EventHandler( this.btnRemoveFrame_Click );
        // 
        // btnMoveUp
        // 
        this.btnMoveUp.Enabled = false;
        this.btnMoveUp.Location = new System.Drawing.Point( 78, 49 );
        this.btnMoveUp.Name = "btnMoveUp";
        this.btnMoveUp.Size = new System.Drawing.Size( 56, 23 );
        this.btnMoveUp.TabIndex = 0;
        this.btnMoveUp.Text = "Up";
        this.btnMoveUp.Click += new System.EventHandler( this.btnMoveUp_Click );
        // 
        // btnCopyFrame
        // 
        this.btnCopyFrame.Location = new System.Drawing.Point( 78, 20 );
        this.btnCopyFrame.Name = "btnCopyFrame";
        this.btnCopyFrame.Size = new System.Drawing.Size( 56, 23 );
        this.btnCopyFrame.TabIndex = 2;
        this.btnCopyFrame.Text = "Copy";
        this.btnCopyFrame.Click += new System.EventHandler( this.btnCopyFrame_Click );
        // 
        // btnAddFrame
        // 
        this.btnAddFrame.Location = new System.Drawing.Point( 10, 20 );
        this.btnAddFrame.Name = "btnAddFrame";
        this.btnAddFrame.Size = new System.Drawing.Size( 56, 23 );
        this.btnAddFrame.TabIndex = 3;
        this.btnAddFrame.Text = "Add";
        this.btnAddFrame.Click += new System.EventHandler( this.btnAddFrame_Click );
        // 
        // AnimationProps
        // 
        this.Controls.Add( this.groupAnimation );
        this.Controls.Add( this.groupFrames );
        this.Name = "AnimationProps";
        this.Size = new System.Drawing.Size( 223, 524 );
        this.groupAnimation.ResumeLayout( false );
        this.groupAnimation.PerformLayout();
        this.groupFrames.ResumeLayout( false );
        this.ResumeLayout( false );

      }

      #endregion

      private GroupBox groupAnimation;
      private ComboBox comboImages;
      private Label labelImage;
      private Label label1;
      private TextBox editFrameLength;
      private GroupBox groupFrames;
      private ListView listFrames;
      private ColumnHeader columnHeader1;
      private ColumnHeader columnHeader2;
      private Button btnMoveDown;
      private Button btnRemoveFrame;
      private Button btnMoveUp;
      private Button btnCopyFrame;
      private Button btnAddFrame;
    }
  }
}
