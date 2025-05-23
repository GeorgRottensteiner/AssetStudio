namespace AssetStudio
{
  namespace AssetProps
  {
    partial class GUIComponentProps : AssetProps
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
        this.groupGUIScreen = new System.Windows.Forms.GroupBox();
        this.propertyGUI = new System.Windows.Forms.PropertyGrid();
        this.groupGUIScreen.SuspendLayout();
        this.SuspendLayout();
        // 
        // groupGUIScreen
        // 
        this.groupGUIScreen.Controls.Add( this.propertyGUI );
        this.groupGUIScreen.Location = new System.Drawing.Point( 4, 4 );
        this.groupGUIScreen.Name = "groupGUIScreen";
        this.groupGUIScreen.Size = new System.Drawing.Size( 212, 404 );
        this.groupGUIScreen.TabIndex = 0;
        this.groupGUIScreen.TabStop = false;
        this.groupGUIScreen.Text = "Screen Properties";
        // 
        // propertyGUI
        // 
        this.propertyGUI.Location = new System.Drawing.Point( 7, 20 );
        this.propertyGUI.Name = "propertyGUI";
        this.propertyGUI.PropertySort = System.Windows.Forms.PropertySort.Categorized;
        this.propertyGUI.Size = new System.Drawing.Size( 199, 378 );
        this.propertyGUI.TabIndex = 0;
        // 
        // GUIScreenProps
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add( this.groupGUIScreen );
        this.Name = "GUIScreenProps";
        this.groupGUIScreen.ResumeLayout( false );
        this.ResumeLayout( false );

      }

      #endregion

      private System.Windows.Forms.GroupBox groupGUIScreen;
      private System.Windows.Forms.PropertyGrid propertyGUI;
    }
  }
}
