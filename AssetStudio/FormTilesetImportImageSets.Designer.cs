namespace AssetStudio
{
  partial class FormTilesetImportImageSets
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose( bool disposing )
    {
      if ( disposing && ( components != null ) )
      {
        components.Dispose();
      }
      base.Dispose( disposing );
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      btnCancel = new System.Windows.Forms.Button();
      btnOK = new System.Windows.Forms.Button();
      label7 = new System.Windows.Forms.Label();
      comboPrefixes = new System.Windows.Forms.ComboBox();
      SuspendLayout();
      // 
      // btnCancel
      // 
      btnCancel.Anchor =  System.Windows.Forms.AnchorStyles.Bottom  |  System.Windows.Forms.AnchorStyles.Right ;
      btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      btnCancel.Location = new System.Drawing.Point( 311, 47 );
      btnCancel.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      btnCancel.Name = "btnCancel";
      btnCancel.Size = new System.Drawing.Size( 88, 27 );
      btnCancel.TabIndex = 2;
      btnCancel.Text = "Cancel";
      btnCancel.UseVisualStyleBackColor = true;
      btnCancel.Click +=  btnCancel_Click ;
      // 
      // btnOK
      // 
      btnOK.Anchor =  System.Windows.Forms.AnchorStyles.Bottom  |  System.Windows.Forms.AnchorStyles.Right ;
      btnOK.Location = new System.Drawing.Point( 216, 47 );
      btnOK.Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      btnOK.Name = "btnOK";
      btnOK.Size = new System.Drawing.Size( 88, 27 );
      btnOK.TabIndex = 2;
      btnOK.Text = "OK";
      btnOK.UseVisualStyleBackColor = true;
      btnOK.Click +=  btnOK_Click ;
      // 
      // label7
      // 
      label7.AutoSize = true;
      label7.Location = new System.Drawing.Point( 13, 10 );
      label7.Margin = new System.Windows.Forms.Padding( 4, 0, 4, 0 );
      label7.Name = "label7";
      label7.Size = new System.Drawing.Size( 40, 15 );
      label7.TabIndex = 0;
      label7.Text = "Prefix:";
      // 
      // comboPrefixes
      // 
      comboPrefixes.Anchor =   System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Left   |  System.Windows.Forms.AnchorStyles.Right ;
      comboPrefixes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      comboPrefixes.FormattingEnabled = true;
      comboPrefixes.Location = new System.Drawing.Point( 60, 7 );
      comboPrefixes.Name = "comboPrefixes";
      comboPrefixes.Size = new System.Drawing.Size( 339, 23 );
      comboPrefixes.TabIndex = 3;
      comboPrefixes.SelectedIndexChanged +=  comboPrefixes_SelectedIndexChanged ;
      // 
      // FormTilesetImportImageSets
      // 
      AcceptButton = btnOK;
      AutoScaleDimensions = new System.Drawing.SizeF( 7F, 15F );
      AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      CancelButton = btnCancel;
      ClientSize = new System.Drawing.Size( 413, 90 );
      Controls.Add( comboPrefixes );
      Controls.Add( btnOK );
      Controls.Add( btnCancel );
      Controls.Add( label7 );
      FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      MaximizeBox = false;
      MinimizeBox = false;
      Name = "FormTilesetImportImageSets";
      ShowIcon = false;
      ShowInTaskbar = false;
      Text = "Import ImageSets";
      ResumeLayout( false );
      PerformLayout();
    }

    #endregion
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.ComboBox comboPrefixes;
  }
}