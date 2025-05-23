namespace AssetStudio
{
  namespace AssetProps
  {
    partial class ImageSectionProps : AssetProps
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
        this.groupImage = new System.Windows.Forms.GroupBox();
        this.btnBrowseFile = new System.Windows.Forms.Button();
        this.editImageAsset = new System.Windows.Forms.TextBox();
        this.editH = new System.Windows.Forms.TextBox();
        this.editY = new System.Windows.Forms.TextBox();
        this.editW = new System.Windows.Forms.TextBox();
        this.labelH = new System.Windows.Forms.Label();
        this.editX = new System.Windows.Forms.TextBox();
        this.labelY = new System.Windows.Forms.Label();
        this.labelW = new System.Windows.Forms.Label();
        this.labelX = new System.Windows.Forms.Label();
        this.groupBox1 = new System.Windows.Forms.GroupBox();
        this.groupBox2 = new System.Windows.Forms.GroupBox();
        this.comboRotation = new System.Windows.Forms.ComboBox();
        this.label1 = new System.Windows.Forms.Label();
        this.checkAlignBottom = new System.Windows.Forms.CheckBox();
        this.checkAlignRight = new System.Windows.Forms.CheckBox();
        this.checkVMirror = new System.Windows.Forms.CheckBox();
        this.checkVWrap = new System.Windows.Forms.CheckBox();
        this.checkHWrap = new System.Windows.Forms.CheckBox();
        this.checkVCenter = new System.Windows.Forms.CheckBox();
        this.checkHCenter = new System.Windows.Forms.CheckBox();
        this.checkHMirror = new System.Windows.Forms.CheckBox();
        this.groupImage.SuspendLayout();
        this.groupBox1.SuspendLayout();
        this.groupBox2.SuspendLayout();
        this.SuspendLayout();
        // 
        // groupImage
        // 
        this.groupImage.Controls.Add( this.btnBrowseFile );
        this.groupImage.Controls.Add( this.editImageAsset );
        this.groupImage.Location = new System.Drawing.Point( 4, 4 );
        this.groupImage.Name = "groupImage";
        this.groupImage.Size = new System.Drawing.Size( 212, 48 );
        this.groupImage.TabIndex = 0;
        this.groupImage.TabStop = false;
        this.groupImage.Text = "Image";
        // 
        // btnBrowseFile
        // 
        this.btnBrowseFile.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        this.btnBrowseFile.Location = new System.Drawing.Point( 185, 17 );
        this.btnBrowseFile.Name = "btnBrowseFile";
        this.btnBrowseFile.Size = new System.Drawing.Size( 21, 20 );
        this.btnBrowseFile.TabIndex = 1;
        this.btnBrowseFile.Text = "..";
        this.btnBrowseFile.UseVisualStyleBackColor = true;
        this.btnBrowseFile.Click += new System.EventHandler( this.btnBrowseFile_Click );
        // 
        // editImageAsset
        // 
        this.editImageAsset.Location = new System.Drawing.Point( 6, 17 );
        this.editImageAsset.Name = "editImageAsset";
        this.editImageAsset.ReadOnly = true;
        this.editImageAsset.Size = new System.Drawing.Size( 173, 20 );
        this.editImageAsset.TabIndex = 0;
        // 
        // editH
        // 
        this.editH.Location = new System.Drawing.Point( 148, 43 );
        this.editH.Name = "editH";
        this.editH.Size = new System.Drawing.Size( 58, 20 );
        this.editH.TabIndex = 5;
        this.editH.TextChanged += new System.EventHandler( this.editH_TextChanged );
        // 
        // editY
        // 
        this.editY.Location = new System.Drawing.Point( 30, 43 );
        this.editY.Name = "editY";
        this.editY.Size = new System.Drawing.Size( 58, 20 );
        this.editY.TabIndex = 3;
        this.editY.TextChanged += new System.EventHandler( this.editY_TextChanged );
        // 
        // editW
        // 
        this.editW.Location = new System.Drawing.Point( 148, 17 );
        this.editW.Name = "editW";
        this.editW.Size = new System.Drawing.Size( 58, 20 );
        this.editW.TabIndex = 4;
        this.editW.TextChanged += new System.EventHandler( this.editW_TextChanged );
        // 
        // labelH
        // 
        this.labelH.AutoSize = true;
        this.labelH.Location = new System.Drawing.Point( 125, 46 );
        this.labelH.Name = "labelH";
        this.labelH.Size = new System.Drawing.Size( 18, 13 );
        this.labelH.TabIndex = 0;
        this.labelH.Text = "H:";
        // 
        // editX
        // 
        this.editX.Location = new System.Drawing.Point( 30, 17 );
        this.editX.Name = "editX";
        this.editX.Size = new System.Drawing.Size( 58, 20 );
        this.editX.TabIndex = 2;
        this.editX.TextChanged += new System.EventHandler( this.editX_TextChanged );
        // 
        // labelY
        // 
        this.labelY.AutoSize = true;
        this.labelY.Location = new System.Drawing.Point( 7, 46 );
        this.labelY.Name = "labelY";
        this.labelY.Size = new System.Drawing.Size( 17, 13 );
        this.labelY.TabIndex = 0;
        this.labelY.Text = "Y:";
        // 
        // labelW
        // 
        this.labelW.AutoSize = true;
        this.labelW.Location = new System.Drawing.Point( 125, 20 );
        this.labelW.Name = "labelW";
        this.labelW.Size = new System.Drawing.Size( 21, 13 );
        this.labelW.TabIndex = 0;
        this.labelW.Text = "W:";
        // 
        // labelX
        // 
        this.labelX.AutoSize = true;
        this.labelX.Location = new System.Drawing.Point( 7, 20 );
        this.labelX.Name = "labelX";
        this.labelX.Size = new System.Drawing.Size( 17, 13 );
        this.labelX.TabIndex = 0;
        this.labelX.Text = "X:";
        // 
        // groupBox1
        // 
        this.groupBox1.Controls.Add( this.editH );
        this.groupBox1.Controls.Add( this.editX );
        this.groupBox1.Controls.Add( this.labelY );
        this.groupBox1.Controls.Add( this.editY );
        this.groupBox1.Controls.Add( this.labelH );
        this.groupBox1.Controls.Add( this.labelX );
        this.groupBox1.Controls.Add( this.labelW );
        this.groupBox1.Controls.Add( this.editW );
        this.groupBox1.Location = new System.Drawing.Point( 4, 59 );
        this.groupBox1.Name = "groupBox1";
        this.groupBox1.Size = new System.Drawing.Size( 212, 75 );
        this.groupBox1.TabIndex = 6;
        this.groupBox1.TabStop = false;
        this.groupBox1.Text = "Coordinates";
        // 
        // groupBox2
        // 
        this.groupBox2.Controls.Add( this.comboRotation );
        this.groupBox2.Controls.Add( this.label1 );
        this.groupBox2.Controls.Add( this.checkAlignBottom );
        this.groupBox2.Controls.Add( this.checkAlignRight );
        this.groupBox2.Controls.Add( this.checkVMirror );
        this.groupBox2.Controls.Add( this.checkVWrap );
        this.groupBox2.Controls.Add( this.checkHWrap );
        this.groupBox2.Controls.Add( this.checkVCenter );
        this.groupBox2.Controls.Add( this.checkHCenter );
        this.groupBox2.Controls.Add( this.checkHMirror );
        this.groupBox2.Location = new System.Drawing.Point( 4, 141 );
        this.groupBox2.Name = "groupBox2";
        this.groupBox2.Size = new System.Drawing.Size( 212, 142 );
        this.groupBox2.TabIndex = 7;
        this.groupBox2.TabStop = false;
        this.groupBox2.Text = "Flags";
        // 
        // comboRotation
        // 
        this.comboRotation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.comboRotation.FormattingEnabled = true;
        this.comboRotation.Items.AddRange( new object[] {
            "None",
            "90°",
            "180°",
            "270°"} );
        this.comboRotation.Location = new System.Drawing.Point( 58, 110 );
        this.comboRotation.Name = "comboRotation";
        this.comboRotation.Size = new System.Drawing.Size( 148, 21 );
        this.comboRotation.TabIndex = 2;
        this.comboRotation.SelectedIndexChanged += new System.EventHandler( this.comboRotation_SelectedIndexChanged );
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point( 6, 113 );
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size( 50, 13 );
        this.label1.TabIndex = 1;
        this.label1.Text = "Rotation:";
        // 
        // checkAlignBottom
        // 
        this.checkAlignBottom.AutoSize = true;
        this.checkAlignBottom.Location = new System.Drawing.Point( 6, 89 );
        this.checkAlignBottom.Name = "checkAlignBottom";
        this.checkAlignBottom.Size = new System.Drawing.Size( 85, 17 );
        this.checkAlignBottom.TabIndex = 0;
        this.checkAlignBottom.Text = "Align Bottom";
        this.checkAlignBottom.UseVisualStyleBackColor = true;
        this.checkAlignBottom.CheckedChanged += new System.EventHandler( this.OnFlagsChanged );
        // 
        // checkAlignRight
        // 
        this.checkAlignRight.AutoSize = true;
        this.checkAlignRight.Location = new System.Drawing.Point( 6, 66 );
        this.checkAlignRight.Name = "checkAlignRight";
        this.checkAlignRight.Size = new System.Drawing.Size( 77, 17 );
        this.checkAlignRight.TabIndex = 0;
        this.checkAlignRight.Text = "Align Right";
        this.checkAlignRight.UseVisualStyleBackColor = true;
        this.checkAlignRight.CheckedChanged += new System.EventHandler( this.OnFlagsChanged );
        // 
        // checkVMirror
        // 
        this.checkVMirror.AutoSize = true;
        this.checkVMirror.Location = new System.Drawing.Point( 6, 43 );
        this.checkVMirror.Name = "checkVMirror";
        this.checkVMirror.Size = new System.Drawing.Size( 74, 17 );
        this.checkVMirror.TabIndex = 0;
        this.checkVMirror.Text = "V-Mirrored";
        this.checkVMirror.UseVisualStyleBackColor = true;
        this.checkVMirror.CheckedChanged += new System.EventHandler( this.OnFlagsChanged );
        // 
        // checkVWrap
        // 
        this.checkVWrap.AutoSize = true;
        this.checkVWrap.Location = new System.Drawing.Point( 104, 89 );
        this.checkVWrap.Name = "checkVWrap";
        this.checkVWrap.Size = new System.Drawing.Size( 80, 17 );
        this.checkVWrap.TabIndex = 0;
        this.checkVWrap.Text = "V-Wrapped";
        this.checkVWrap.UseVisualStyleBackColor = true;
        this.checkVWrap.CheckedChanged += new System.EventHandler( this.OnFlagsChanged );
        // 
        // checkHWrap
        // 
        this.checkHWrap.AutoSize = true;
        this.checkHWrap.Location = new System.Drawing.Point( 104, 66 );
        this.checkHWrap.Name = "checkHWrap";
        this.checkHWrap.Size = new System.Drawing.Size( 81, 17 );
        this.checkHWrap.TabIndex = 0;
        this.checkHWrap.Text = "H-Wrapped";
        this.checkHWrap.UseVisualStyleBackColor = true;
        this.checkHWrap.CheckedChanged += new System.EventHandler( this.OnFlagsChanged );
        // 
        // checkVCenter
        // 
        this.checkVCenter.AutoSize = true;
        this.checkVCenter.Location = new System.Drawing.Point( 104, 43 );
        this.checkVCenter.Name = "checkVCenter";
        this.checkVCenter.Size = new System.Drawing.Size( 79, 17 );
        this.checkVCenter.TabIndex = 0;
        this.checkVCenter.Text = "V-Centered";
        this.checkVCenter.UseVisualStyleBackColor = true;
        this.checkVCenter.CheckedChanged += new System.EventHandler( this.OnFlagsChanged );
        // 
        // checkHCenter
        // 
        this.checkHCenter.AutoSize = true;
        this.checkHCenter.Location = new System.Drawing.Point( 104, 20 );
        this.checkHCenter.Name = "checkHCenter";
        this.checkHCenter.Size = new System.Drawing.Size( 80, 17 );
        this.checkHCenter.TabIndex = 0;
        this.checkHCenter.Text = "H-Centered";
        this.checkHCenter.UseVisualStyleBackColor = true;
        this.checkHCenter.CheckedChanged += new System.EventHandler( this.OnFlagsChanged );
        // 
        // checkHMirror
        // 
        this.checkHMirror.AutoSize = true;
        this.checkHMirror.Location = new System.Drawing.Point( 6, 20 );
        this.checkHMirror.Name = "checkHMirror";
        this.checkHMirror.Size = new System.Drawing.Size( 75, 17 );
        this.checkHMirror.TabIndex = 0;
        this.checkHMirror.Text = "H-Mirrored";
        this.checkHMirror.UseVisualStyleBackColor = true;
        this.checkHMirror.CheckedChanged += new System.EventHandler( this.OnFlagsChanged );
        // 
        // ImageSectionProps
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add( this.groupBox2 );
        this.Controls.Add( this.groupBox1 );
        this.Controls.Add( this.groupImage );
        this.Name = "ImageSectionProps";
        this.groupImage.ResumeLayout( false );
        this.groupImage.PerformLayout();
        this.groupBox1.ResumeLayout( false );
        this.groupBox1.PerformLayout();
        this.groupBox2.ResumeLayout( false );
        this.groupBox2.PerformLayout();
        this.ResumeLayout( false );

      }

      #endregion

      private System.Windows.Forms.GroupBox groupImage;
      private System.Windows.Forms.Button btnBrowseFile;
      private System.Windows.Forms.TextBox editImageAsset;
      private System.Windows.Forms.TextBox editX;
      private System.Windows.Forms.Label labelX;
      private System.Windows.Forms.TextBox editY;
      private System.Windows.Forms.Label labelY;
      private System.Windows.Forms.TextBox editH;
      private System.Windows.Forms.TextBox editW;
      private System.Windows.Forms.Label labelH;
      private System.Windows.Forms.Label labelW;
      private System.Windows.Forms.GroupBox groupBox1;
      private System.Windows.Forms.GroupBox groupBox2;
      private System.Windows.Forms.CheckBox checkHMirror;
      private System.Windows.Forms.CheckBox checkAlignBottom;
      private System.Windows.Forms.CheckBox checkAlignRight;
      private System.Windows.Forms.CheckBox checkVMirror;
      private System.Windows.Forms.CheckBox checkVWrap;
      private System.Windows.Forms.CheckBox checkHWrap;
      private System.Windows.Forms.CheckBox checkVCenter;
      private System.Windows.Forms.CheckBox checkHCenter;
      private System.Windows.Forms.ComboBox comboRotation;
      private System.Windows.Forms.Label label1;
    }
  }
}
