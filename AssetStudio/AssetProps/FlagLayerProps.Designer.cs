using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    public partial class FlagLayerProps : LayerProps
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
        this.components = new System.ComponentModel.Container();
        this.m_ToolTip = new System.Windows.Forms.ToolTip( this.components );
        this.checkFlag1 = new System.Windows.Forms.CheckBox();
        this.checkFlag2 = new System.Windows.Forms.CheckBox();
        this.editFlagValue = new System.Windows.Forms.TextBox();
        this.SuspendLayout();
        // 
        // checkFlag1
        // 
        this.checkFlag1.AutoSize = true;
        this.checkFlag1.Location = new System.Drawing.Point( 4, 31 );
        this.checkFlag1.Name = "checkFlag1";
        this.checkFlag1.Size = new System.Drawing.Size( 55, 17 );
        this.checkFlag1.TabIndex = 0;
        this.checkFlag1.Text = "Flag 1";
        this.checkFlag1.UseVisualStyleBackColor = true;
        // 
        // checkFlag2
        // 
        this.checkFlag2.AutoSize = true;
        this.checkFlag2.Location = new System.Drawing.Point( 65, 31 );
        this.checkFlag2.Name = "checkFlag2";
        this.checkFlag2.Size = new System.Drawing.Size( 55, 17 );
        this.checkFlag2.TabIndex = 0;
        this.checkFlag2.Text = "Flag 2";
        this.checkFlag2.UseVisualStyleBackColor = true;
        // 
        // editFlagValue
        // 
        this.editFlagValue.Location = new System.Drawing.Point( 4, 5 );
        this.editFlagValue.Name = "editFlagValue";
        this.editFlagValue.Size = new System.Drawing.Size( 116, 20 );
        this.editFlagValue.TabIndex = 1;
        this.editFlagValue.Text = "0";
        this.editFlagValue.TextChanged += new System.EventHandler( this.editFlagValue_TextChanged );
        // 
        // FlagLayerProps
        // 
        this.Controls.Add( this.editFlagValue );
        this.Controls.Add( this.checkFlag2 );
        this.Controls.Add( this.checkFlag1 );
        this.Name = "FlagLayerProps";
        this.Size = new System.Drawing.Size( 254, 210 );
        this.ResumeLayout( false );
        this.PerformLayout();

      }

      #endregion

      private ToolTip m_ToolTip;
      private CheckBox checkFlag1;
      private CheckBox checkFlag2;
      private TextBox editFlagValue;
    }
  }
}
