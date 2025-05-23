namespace AssetStudio
{
  partial class FormLayerRegions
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
      this.listRegions = new System.Windows.Forms.ListView();
      this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
      this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
      this.btnOK = new System.Windows.Forms.Button();
      this.label1 = new System.Windows.Forms.Label();
      this.editRegionX = new System.Windows.Forms.TextBox();
      this.label2 = new System.Windows.Forms.Label();
      this.editRegionY = new System.Windows.Forms.TextBox();
      this.label3 = new System.Windows.Forms.Label();
      this.editRegionWidth = new System.Windows.Forms.TextBox();
      this.label4 = new System.Windows.Forms.Label();
      this.editRegionHeight = new System.Windows.Forms.TextBox();
      this.btnAddRegion = new System.Windows.Forms.Button();
      this.btnRemoveRegion = new System.Windows.Forms.Button();
      this.btnRegionFromSelection = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // listRegions
      // 
      this.listRegions.Anchor = ( (System.Windows.Forms.AnchorStyles)( ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom )
                  | System.Windows.Forms.AnchorStyles.Left ) ) );
      this.listRegions.Columns.AddRange( new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader3} );
      this.listRegions.FullRowSelect = true;
      this.listRegions.Location = new System.Drawing.Point( 12, 12 );
      this.listRegions.Name = "listRegions";
      this.listRegions.Size = new System.Drawing.Size( 241, 441 );
      this.listRegions.TabIndex = 0;
      this.listRegions.UseCompatibleStateImageBehavior = false;
      this.listRegions.View = System.Windows.Forms.View.Details;
      this.listRegions.ItemActivate += new System.EventHandler( this.listRegions_ItemActivate );
      this.listRegions.SelectedIndexChanged += new System.EventHandler( this.listRegions_SelectedIndexChanged );
      this.listRegions.KeyDown += new System.Windows.Forms.KeyEventHandler( this.listObjects_KeyDown );
      // 
      // columnHeader1
      // 
      this.columnHeader1.Text = "Nr";
      // 
      // columnHeader3
      // 
      this.columnHeader3.Text = "Pos";
      this.columnHeader3.Width = 170;
      // 
      // btnOK
      // 
      this.btnOK.Anchor = ( (System.Windows.Forms.AnchorStyles)( ( System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right ) ) );
      this.btnOK.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnOK.Location = new System.Drawing.Point( 519, 430 );
      this.btnOK.Name = "btnOK";
      this.btnOK.Size = new System.Drawing.Size( 75, 23 );
      this.btnOK.TabIndex = 1;
      this.btnOK.Text = "OK";
      this.btnOK.UseVisualStyleBackColor = true;
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point( 397, 17 );
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size( 17, 13 );
      this.label1.TabIndex = 2;
      this.label1.Text = "X:";
      // 
      // editRegionX
      // 
      this.editRegionX.Location = new System.Drawing.Point( 420, 14 );
      this.editRegionX.Name = "editRegionX";
      this.editRegionX.Size = new System.Drawing.Size( 100, 20 );
      this.editRegionX.TabIndex = 3;
      this.editRegionX.TextChanged += new System.EventHandler( this.editRegionX_TextChanged );
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point( 397, 43 );
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size( 17, 13 );
      this.label2.TabIndex = 2;
      this.label2.Text = "Y:";
      // 
      // editRegionY
      // 
      this.editRegionY.Location = new System.Drawing.Point( 420, 40 );
      this.editRegionY.Name = "editRegionY";
      this.editRegionY.Size = new System.Drawing.Size( 100, 20 );
      this.editRegionY.TabIndex = 3;
      this.editRegionY.TextChanged += new System.EventHandler( this.editRegionY_TextChanged );
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point( 397, 69 );
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size( 21, 13 );
      this.label3.TabIndex = 2;
      this.label3.Text = "W:";
      // 
      // editRegionWidth
      // 
      this.editRegionWidth.Location = new System.Drawing.Point( 420, 66 );
      this.editRegionWidth.Name = "editRegionWidth";
      this.editRegionWidth.Size = new System.Drawing.Size( 100, 20 );
      this.editRegionWidth.TabIndex = 3;
      this.editRegionWidth.TextChanged += new System.EventHandler( this.editRegionWidth_TextChanged );
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Location = new System.Drawing.Point( 397, 95 );
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size( 18, 13 );
      this.label4.TabIndex = 2;
      this.label4.Text = "H:";
      // 
      // editRegionHeight
      // 
      this.editRegionHeight.Location = new System.Drawing.Point( 420, 92 );
      this.editRegionHeight.Name = "editRegionHeight";
      this.editRegionHeight.Size = new System.Drawing.Size( 100, 20 );
      this.editRegionHeight.TabIndex = 3;
      this.editRegionHeight.TextChanged += new System.EventHandler( this.editRegionHeight_TextChanged );
      // 
      // btnAddRegion
      // 
      this.btnAddRegion.Location = new System.Drawing.Point( 259, 12 );
      this.btnAddRegion.Name = "btnAddRegion";
      this.btnAddRegion.Size = new System.Drawing.Size( 132, 23 );
      this.btnAddRegion.TabIndex = 4;
      this.btnAddRegion.Text = "Add New";
      this.btnAddRegion.UseVisualStyleBackColor = true;
      this.btnAddRegion.Click += new System.EventHandler( this.btnAddRegion_Click );
      // 
      // btnRemoveRegion
      // 
      this.btnRemoveRegion.Location = new System.Drawing.Point( 259, 43 );
      this.btnRemoveRegion.Name = "btnRemoveRegion";
      this.btnRemoveRegion.Size = new System.Drawing.Size( 132, 23 );
      this.btnRemoveRegion.TabIndex = 4;
      this.btnRemoveRegion.Text = "Remove";
      this.btnRemoveRegion.UseVisualStyleBackColor = true;
      this.btnRemoveRegion.Click += new System.EventHandler( this.btnRemoveRegion_Click );
      // 
      // btnRegionFromSelection
      // 
      this.btnRegionFromSelection.Location = new System.Drawing.Point( 259, 72 );
      this.btnRegionFromSelection.Name = "btnRegionFromSelection";
      this.btnRegionFromSelection.Size = new System.Drawing.Size( 132, 23 );
      this.btnRegionFromSelection.TabIndex = 4;
      this.btnRegionFromSelection.Text = "From Selection";
      this.btnRegionFromSelection.UseVisualStyleBackColor = true;
      this.btnRegionFromSelection.Click += new System.EventHandler( this.btnRegionFromSelection_Click );
      // 
      // FormLayerRegions
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnOK;
      this.ClientSize = new System.Drawing.Size( 606, 480 );
      this.Controls.Add( this.btnRegionFromSelection );
      this.Controls.Add( this.btnRemoveRegion );
      this.Controls.Add( this.btnAddRegion );
      this.Controls.Add( this.editRegionY );
      this.Controls.Add( this.label2 );
      this.Controls.Add( this.editRegionHeight );
      this.Controls.Add( this.label4 );
      this.Controls.Add( this.editRegionWidth );
      this.Controls.Add( this.label3 );
      this.Controls.Add( this.editRegionX );
      this.Controls.Add( this.label1 );
      this.Controls.Add( this.btnOK );
      this.Controls.Add( this.listRegions );
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "FormLayerRegions";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.Text = "Regions";
      this.ResumeLayout( false );
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.ListView listRegions;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.ColumnHeader columnHeader1;
    private System.Windows.Forms.ColumnHeader columnHeader3;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox editRegionX;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox editRegionY;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.TextBox editRegionWidth;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.TextBox editRegionHeight;
    private System.Windows.Forms.Button btnAddRegion;
    private System.Windows.Forms.Button btnRemoveRegion;
    private System.Windows.Forms.Button btnRegionFromSelection;
  }
}