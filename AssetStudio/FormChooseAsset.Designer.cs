namespace AssetStudio
{
  partial class FormChooseAsset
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
      labelChoose =  new System.Windows.Forms.Label() ;
      comboAssetTypes =  new System.Windows.Forms.ComboBox() ;
      btnCancel =  new System.Windows.Forms.Button() ;
      btnOK =  new System.Windows.Forms.Button() ;
      SuspendLayout();
      // 
      // labelChoose
      // 
      labelChoose.AutoSize =  true ;
      labelChoose.Location =  new System.Drawing.Point( 15, 15 ) ;
      labelChoose.Margin =  new System.Windows.Forms.Padding( 4, 0, 4, 0 ) ;
      labelChoose.Name =  "labelChoose" ;
      labelChoose.Size =  new System.Drawing.Size( 90, 15 ) ;
      labelChoose.TabIndex =  0 ;
      labelChoose.Text =  "Available Types:" ;
      // 
      // comboAssetTypes
      // 
      comboAssetTypes.DropDownStyle =  System.Windows.Forms.ComboBoxStyle.DropDownList ;
      comboAssetTypes.FormattingEnabled =  true ;
      comboAssetTypes.Location =  new System.Drawing.Point( 121, 12 ) ;
      comboAssetTypes.Margin =  new System.Windows.Forms.Padding( 4, 3, 4, 3 ) ;
      comboAssetTypes.Name =  "comboAssetTypes" ;
      comboAssetTypes.Size =  new System.Drawing.Size( 447, 23 ) ;
      comboAssetTypes.TabIndex =  1 ;
      // 
      // btnCancel
      // 
      btnCancel.DialogResult =  System.Windows.Forms.DialogResult.Cancel ;
      btnCancel.Location =  new System.Drawing.Point( 482, 61 ) ;
      btnCancel.Margin =  new System.Windows.Forms.Padding( 4, 3, 4, 3 ) ;
      btnCancel.Name =  "btnCancel" ;
      btnCancel.Size =  new System.Drawing.Size( 88, 27 ) ;
      btnCancel.TabIndex =  2 ;
      btnCancel.Text =  "Cancel" ;
      btnCancel.UseVisualStyleBackColor =  true ;
      // 
      // btnOK
      // 
      btnOK.Location =  new System.Drawing.Point( 386, 61 ) ;
      btnOK.Margin =  new System.Windows.Forms.Padding( 4, 3, 4, 3 ) ;
      btnOK.Name =  "btnOK" ;
      btnOK.Size =  new System.Drawing.Size( 88, 27 ) ;
      btnOK.TabIndex =  2 ;
      btnOK.Text =  "OK" ;
      btnOK.UseVisualStyleBackColor =  true ;
      btnOK.Click +=  btnOK_Click ;
      // 
      // FormChooseAsset
      // 
      AcceptButton =  btnOK ;
      AutoScaleDimensions =  new System.Drawing.SizeF( 7F, 15F ) ;
      AutoScaleMode =  System.Windows.Forms.AutoScaleMode.Font ;
      CancelButton =  btnCancel ;
      ClientSize =  new System.Drawing.Size( 583, 100 ) ;
      ControlBox =  false ;
      Controls.Add( btnOK );
      Controls.Add( btnCancel );
      Controls.Add( comboAssetTypes );
      Controls.Add( labelChoose );
      FormBorderStyle =  System.Windows.Forms.FormBorderStyle.FixedDialog ;
      Margin =  new System.Windows.Forms.Padding( 4, 3, 4, 3 ) ;
      MaximizeBox =  false ;
      MinimizeBox =  false ;
      Name =  "FormChooseAsset" ;
      ShowIcon =  false ;
      ShowInTaskbar =  false ;
      StartPosition =  System.Windows.Forms.FormStartPosition.CenterParent ;
      Text =  "Choose an Asset Type" ;
      ResumeLayout( false );
      PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label labelChoose;
    private System.Windows.Forms.ComboBox comboAssetTypes;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnOK;
  }
}