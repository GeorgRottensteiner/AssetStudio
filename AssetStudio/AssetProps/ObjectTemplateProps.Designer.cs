using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    partial class ParameterTableProps : AssetPropsBase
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
        this.labelParamName = new System.Windows.Forms.Label();
        this.labelParamValue = new System.Windows.Forms.Label();
        this.editParamName = new System.Windows.Forms.TextBox();
        this.editParamValue = new System.Windows.Forms.TextBox();
        this.groupParameters = new System.Windows.Forms.GroupBox();
        this.listParameter = new System.Windows.Forms.ListView();
        this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
        this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
        this.btnRemoveParam = new System.Windows.Forms.Button();
        this.btnAddParam = new System.Windows.Forms.Button();
        this.groupParameter.SuspendLayout();
        this.groupParameters.SuspendLayout();
        this.SuspendLayout();
        // 
        // groupParameter
        // 
        this.groupParameter.Controls.Add( this.labelParamName );
        this.groupParameter.Controls.Add( this.labelParamValue );
        this.groupParameter.Controls.Add( this.editParamName );
        this.groupParameter.Controls.Add( this.editParamValue );
        this.groupParameter.Location = new System.Drawing.Point( 4, 4 );
        this.groupParameter.Name = "groupParameter";
        this.groupParameter.Size = new System.Drawing.Size( 212, 75 );
        this.groupParameter.TabIndex = 0;
        this.groupParameter.TabStop = false;
        this.groupParameter.Text = "Parameter";
        // 
        // labelParamName
        // 
        this.labelParamName.AutoSize = true;
        this.labelParamName.Location = new System.Drawing.Point( 7, 20 );
        this.labelParamName.Name = "labelParamName";
        this.labelParamName.Size = new System.Drawing.Size( 38, 13 );
        this.labelParamName.TabIndex = 0;
        this.labelParamName.Text = "Name:";
        // 
        // labelParamValue
        // 
        this.labelParamValue.AutoSize = true;
        this.labelParamValue.Location = new System.Drawing.Point( 7, 45 );
        this.labelParamValue.Name = "labelParamValue";
        this.labelParamValue.Size = new System.Drawing.Size( 37, 13 );
        this.labelParamValue.TabIndex = 0;
        this.labelParamValue.Text = "Value:";
        // 
        // editParamName
        // 
        this.editParamName.Location = new System.Drawing.Point( 51, 17 );
        this.editParamName.Name = "editParamName";
        this.editParamName.Size = new System.Drawing.Size( 155, 20 );
        this.editParamName.TabIndex = 1;
        // 
        // editParamValue
        // 
        this.editParamValue.Location = new System.Drawing.Point( 50, 42 );
        this.editParamValue.Name = "editParamValue";
        this.editParamValue.Size = new System.Drawing.Size( 156, 20 );
        this.editParamValue.TabIndex = 1;
        // 
        // groupParameters
        // 
        this.groupParameters.Controls.Add( this.listParameter );
        this.groupParameters.Controls.Add( this.btnRemoveParam );
        this.groupParameters.Controls.Add( this.btnAddParam );
        this.groupParameters.Location = new System.Drawing.Point( 4, 86 );
        this.groupParameters.Name = "groupParameters";
        this.groupParameters.Size = new System.Drawing.Size( 212, 311 );
        this.groupParameters.TabIndex = 1;
        this.groupParameters.TabStop = false;
        this.groupParameters.Text = "Parameter List";
        // 
        // listParameter
        // 
        this.listParameter.Columns.AddRange( new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2} );
        this.listParameter.FullRowSelect = true;
        this.listParameter.Location = new System.Drawing.Point( 6, 49 );
        this.listParameter.Name = "listParameter";
        this.listParameter.Size = new System.Drawing.Size( 199, 256 );
        this.listParameter.TabIndex = 1;
        this.listParameter.UseCompatibleStateImageBehavior = false;
        this.listParameter.View = System.Windows.Forms.View.Details;
        this.listParameter.SelectedIndexChanged += new System.EventHandler( this.listParameters_SelectedIndexChanged );
        // 
        // columnHeader1
        // 
        this.columnHeader1.Text = "Name";
        this.columnHeader1.Width = 95;
        // 
        // columnHeader2
        // 
        this.columnHeader2.Text = "Value";
        this.columnHeader2.Width = 100;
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
        // ObjectTemplateProps
        // 
        this.Controls.Add( this.groupParameter );
        this.Controls.Add( this.groupParameters );
        this.Name = "ObjectTemplateProps";
        this.Size = new System.Drawing.Size( 223, 524 );
        this.groupParameter.ResumeLayout( false );
        this.groupParameter.PerformLayout();
        this.groupParameters.ResumeLayout( false );
        this.ResumeLayout( false );

      }

      #endregion

      private GroupBox groupParameter;
      private Label labelParamName;
      private Label labelParamValue;
      private TextBox editParamValue;
      private GroupBox groupParameters;
      private ListView listParameter;
      private ColumnHeader columnHeader1;
      private ColumnHeader columnHeader2;
      private Button btnRemoveParam;
      private Button btnAddParam;
      private TextBox editParamName;
    }
  }
}
