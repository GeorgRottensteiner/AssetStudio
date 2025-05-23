using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    partial class ValueTableProps : AssetPropsBase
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
        this.groupParameter = new System.Windows.Forms.GroupBox();
        this.labelParamValue = new System.Windows.Forms.Label();
        this.editParamValue = new System.Windows.Forms.TextBox();
        this.groupParameters = new System.Windows.Forms.GroupBox();
        this.listParameter = new System.Windows.Forms.ListView();
        this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
        this.btnDown = new System.Windows.Forms.Button();
        this.btnUp = new System.Windows.Forms.Button();
        this.btnRemoveParam = new System.Windows.Forms.Button();
        this.btnAddParam = new System.Windows.Forms.Button();
        this.groupParameter.SuspendLayout();
        this.groupParameters.SuspendLayout();
        this.SuspendLayout();
        // 
        // groupParameter
        // 
        this.groupParameter.Controls.Add( this.labelParamValue );
        this.groupParameter.Controls.Add( this.editParamValue );
        this.groupParameter.Location = new System.Drawing.Point( 4, 4 );
        this.groupParameter.Name = "groupParameter";
        this.groupParameter.Size = new System.Drawing.Size( 212, 48 );
        this.groupParameter.TabIndex = 0;
        this.groupParameter.TabStop = false;
        this.groupParameter.Text = "Parameter";
        // 
        // labelParamValue
        // 
        this.labelParamValue.AutoSize = true;
        this.labelParamValue.Location = new System.Drawing.Point( 7, 22 );
        this.labelParamValue.Name = "labelParamValue";
        this.labelParamValue.Size = new System.Drawing.Size( 37, 13 );
        this.labelParamValue.TabIndex = 0;
        this.labelParamValue.Text = "Value:";
        // 
        // editParamValue
        // 
        this.editParamValue.Location = new System.Drawing.Point( 50, 19 );
        this.editParamValue.Name = "editParamValue";
        this.editParamValue.Size = new System.Drawing.Size( 156, 20 );
        this.editParamValue.TabIndex = 1;
        this.editParamValue.TextChanged += new System.EventHandler( this.editParamValue_TextChanged );
        // 
        // groupParameters
        // 
        this.groupParameters.Controls.Add( this.listParameter );
        this.groupParameters.Controls.Add( this.btnDown );
        this.groupParameters.Controls.Add( this.btnUp );
        this.groupParameters.Controls.Add( this.btnRemoveParam );
        this.groupParameters.Controls.Add( this.btnAddParam );
        this.groupParameters.Location = new System.Drawing.Point( 4, 58 );
        this.groupParameters.Name = "groupParameters";
        this.groupParameters.Size = new System.Drawing.Size( 212, 339 );
        this.groupParameters.TabIndex = 1;
        this.groupParameters.TabStop = false;
        this.groupParameters.Text = "Value List";
        // 
        // listParameter
        // 
        this.listParameter.Columns.AddRange( new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader2} );
        this.listParameter.FullRowSelect = true;
        this.listParameter.Location = new System.Drawing.Point( 6, 81 );
        this.listParameter.Name = "listParameter";
        this.listParameter.Size = new System.Drawing.Size( 199, 252 );
        this.listParameter.TabIndex = 1;
        this.listParameter.UseCompatibleStateImageBehavior = false;
        this.listParameter.View = System.Windows.Forms.View.Details;
        this.listParameter.SelectedIndexChanged += new System.EventHandler( this.listParameters_SelectedIndexChanged );
        // 
        // columnHeader2
        // 
        this.columnHeader2.Text = "Value";
        this.columnHeader2.Width = 192;
        // 
        // btnDown
        // 
        this.btnDown.Enabled = false;
        this.btnDown.Location = new System.Drawing.Point( 72, 49 );
        this.btnDown.Name = "btnDown";
        this.btnDown.Size = new System.Drawing.Size( 56, 23 );
        this.btnDown.TabIndex = 0;
        this.btnDown.Text = "Down";
        this.btnDown.UseVisualStyleBackColor = true;
        this.btnDown.Click += new System.EventHandler( this.btnDown_Click );
        // 
        // btnUp
        // 
        this.btnUp.Enabled = false;
        this.btnUp.Location = new System.Drawing.Point( 10, 49 );
        this.btnUp.Name = "btnUp";
        this.btnUp.Size = new System.Drawing.Size( 56, 23 );
        this.btnUp.TabIndex = 3;
        this.btnUp.Text = "Up";
        this.btnUp.Click += new System.EventHandler( this.btnUp_Click );
        // 
        // btnRemoveParam
        // 
        this.btnRemoveParam.Enabled = false;
        this.btnRemoveParam.Location = new System.Drawing.Point( 72, 20 );
        this.btnRemoveParam.Name = "btnRemoveParam";
        this.btnRemoveParam.Size = new System.Drawing.Size( 56, 23 );
        this.btnRemoveParam.TabIndex = 0;
        this.btnRemoveParam.Text = "Remove";
        this.btnRemoveParam.UseVisualStyleBackColor = true;
        this.btnRemoveParam.Click += new System.EventHandler( this.btnRemoveParam_Click );
        // 
        // btnAddParam
        // 
        this.btnAddParam.Location = new System.Drawing.Point( 10, 20 );
        this.btnAddParam.Name = "btnAddParam";
        this.btnAddParam.Size = new System.Drawing.Size( 56, 23 );
        this.btnAddParam.TabIndex = 3;
        this.btnAddParam.Text = "Add";
        this.btnAddParam.Click += new System.EventHandler( this.btnAddParam_Click );
        // 
        // ValueTableProps
        // 
        this.Controls.Add( this.groupParameter );
        this.Controls.Add( this.groupParameters );
        this.Name = "ValueTableProps";
        this.Size = new System.Drawing.Size( 223, 524 );
        this.groupParameter.ResumeLayout( false );
        this.groupParameter.PerformLayout();
        this.groupParameters.ResumeLayout( false );
        this.ResumeLayout( false );

      }

      #endregion

      private GroupBox groupParameter;
      private Label labelParamValue;
      private TextBox editParamValue;
      private GroupBox groupParameters;
      private ListView listParameter;
      private ColumnHeader columnHeader2;
      private Button btnRemoveParam;
      private Button btnAddParam;
      private Button btnDown;
      private Button btnUp;
    }
  }
}
