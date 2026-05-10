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
                groupParameter = new GroupBox();
                labelParamName = new Label();
                labelParamValue = new Label();
                editParamName = new TextBox();
                editParamValue = new TextBox();
                groupParameters = new GroupBox();
                listParameter = new ListView();
                columnHeader1 = new ColumnHeader();
                columnHeader2 = new ColumnHeader();
                btnRemoveParam = new Button();
                btnAddParam = new Button();
                groupParameter.SuspendLayout();
                groupParameters.SuspendLayout();
                SuspendLayout();
                // 
                // groupParameter
                // 
                groupParameter.Anchor =   AnchorStyles.Top  |  AnchorStyles.Left   |  AnchorStyles.Right ;
                groupParameter.Controls.Add( labelParamName );
                groupParameter.Controls.Add( labelParamValue );
                groupParameter.Controls.Add( editParamName );
                groupParameter.Controls.Add( editParamValue );
                groupParameter.Location = new System.Drawing.Point( 4, 4 );
                groupParameter.Name = "groupParameter";
                groupParameter.Size = new System.Drawing.Size( 228, 75 );
                groupParameter.TabIndex = 0;
                groupParameter.TabStop = false;
                groupParameter.Text = "Parameter";
                // 
                // labelParamName
                // 
                labelParamName.AutoSize = true;
                labelParamName.Location = new System.Drawing.Point( 7, 20 );
                labelParamName.Name = "labelParamName";
                labelParamName.Size = new System.Drawing.Size( 42, 15 );
                labelParamName.TabIndex = 0;
                labelParamName.Text = "Name:";
                // 
                // labelParamValue
                // 
                labelParamValue.AutoSize = true;
                labelParamValue.Location = new System.Drawing.Point( 7, 45 );
                labelParamValue.Name = "labelParamValue";
                labelParamValue.Size = new System.Drawing.Size( 38, 15 );
                labelParamValue.TabIndex = 0;
                labelParamValue.Text = "Value:";
                // 
                // editParamName
                // 
                editParamName.Anchor =   AnchorStyles.Top  |  AnchorStyles.Left   |  AnchorStyles.Right ;
                editParamName.Location = new System.Drawing.Point( 51, 17 );
                editParamName.Name = "editParamName";
                editParamName.Size = new System.Drawing.Size( 170, 23 );
                editParamName.TabIndex = 1;
                // 
                // editParamValue
                // 
                editParamValue.Anchor =   AnchorStyles.Top  |  AnchorStyles.Left   |  AnchorStyles.Right ;
                editParamValue.Location = new System.Drawing.Point( 50, 42 );
                editParamValue.Name = "editParamValue";
                editParamValue.Size = new System.Drawing.Size( 171, 23 );
                editParamValue.TabIndex = 1;
                // 
                // groupParameters
                // 
                groupParameters.Anchor =    AnchorStyles.Top  |  AnchorStyles.Bottom   |  AnchorStyles.Left   |  AnchorStyles.Right ;
                groupParameters.Controls.Add( listParameter );
                groupParameters.Controls.Add( btnRemoveParam );
                groupParameters.Controls.Add( btnAddParam );
                groupParameters.Location = new System.Drawing.Point( 4, 86 );
                groupParameters.Name = "groupParameters";
                groupParameters.Size = new System.Drawing.Size( 228, 410 );
                groupParameters.TabIndex = 1;
                groupParameters.TabStop = false;
                groupParameters.Text = "Parameter List";
                // 
                // listParameter
                // 
                listParameter.Anchor =    AnchorStyles.Top  |  AnchorStyles.Bottom   |  AnchorStyles.Left   |  AnchorStyles.Right ;
                listParameter.Columns.AddRange( new ColumnHeader[] { columnHeader1, columnHeader2 } );
                listParameter.FullRowSelect = true;
                listParameter.Location = new System.Drawing.Point( 6, 49 );
                listParameter.Name = "listParameter";
                listParameter.Size = new System.Drawing.Size( 215, 355 );
                listParameter.TabIndex = 1;
                listParameter.UseCompatibleStateImageBehavior = false;
                listParameter.View = View.Details;
                listParameter.SelectedIndexChanged +=  listParameters_SelectedIndexChanged ;
                // 
                // columnHeader1
                // 
                columnHeader1.Text = "Name";
                columnHeader1.Width = 95;
                // 
                // columnHeader2
                // 
                columnHeader2.Text = "Value";
                columnHeader2.Width = 100;
                // 
                // btnRemoveParam
                // 
                btnRemoveParam.Enabled = false;
                btnRemoveParam.Location = new System.Drawing.Point( 72, 20 );
                btnRemoveParam.Name = "btnRemoveParam";
                btnRemoveParam.Size = new System.Drawing.Size( 56, 23 );
                btnRemoveParam.TabIndex = 0;
                btnRemoveParam.Text = "Remove";
                btnRemoveParam.UseVisualStyleBackColor = true;
                btnRemoveParam.Click +=  btnRemoveParam_Click ;
                // 
                // btnAddParam
                // 
                btnAddParam.Location = new System.Drawing.Point( 10, 20 );
                btnAddParam.Name = "btnAddParam";
                btnAddParam.Size = new System.Drawing.Size( 56, 23 );
                btnAddParam.TabIndex = 3;
                btnAddParam.Text = "Add";
                btnAddParam.Click +=  btnAddParam_Click ;
                // 
                // ParameterTableProps
                // 
                ClientSize = new System.Drawing.Size( 239, 508 );
                Controls.Add( groupParameter );
                Controls.Add( groupParameters );
                Name = "ParameterTableProps";
                groupParameter.ResumeLayout( false );
                groupParameter.PerformLayout();
                groupParameters.ResumeLayout( false );
                ResumeLayout( false );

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
