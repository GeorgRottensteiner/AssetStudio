namespace AssetStudio.AssetProps
{
  partial class AssetPropsGrid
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
    protected void InitializeComponent()
    {
      customPropertyGrid = new AssetStudio.PropertyGrid.CustomPropertyGrid();
      SuspendLayout();
      // 
      // customPropertyGrid
      // 
      customPropertyGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      customPropertyGrid.Dock = System.Windows.Forms.DockStyle.Fill;
      customPropertyGrid.Location = new System.Drawing.Point( 0, 0 );
      customPropertyGrid.Name = "customPropertyGrid";
      customPropertyGrid.Size = new System.Drawing.Size( 309, 487 );
      customPropertyGrid.TabIndex = 1;
      customPropertyGrid.EditItem +=  customPropertyGrid_EditItem ;
      customPropertyGrid.PropertyValueChanged +=  customPropertyGrid_PropertyValueChanged ;
      customPropertyGrid.CategoryToggled +=  customPropertyGrid_CategoryToggled ;
      // 
      // AssetPropsGrid
      // 
      AutoScaleDimensions = new System.Drawing.SizeF( 7F, 15F );
      AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      ClientSize = new System.Drawing.Size( 309, 487 );
      Controls.Add( customPropertyGrid );
      Margin = new System.Windows.Forms.Padding( 4, 3, 4, 3 );
      Name = "AssetPropsGrid";
      ResumeLayout( false );

    }

    #endregion
    protected PropertyGrid.CustomPropertyGrid customPropertyGrid;
  }
}
