namespace AssetStudio
{
  partial class RangeEdit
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

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.editValue = new System.Windows.Forms.TextBox();
      this.SuspendLayout();
      // 
      // editValue
      // 
      this.editValue.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.editValue.Location = new System.Drawing.Point(0, 0);
      this.editValue.Name = "editValue";
      this.editValue.Size = new System.Drawing.Size(99, 20);
      this.editValue.TabIndex = 0;
      this.editValue.TextChanged += new System.EventHandler(this.editValue_TextChanged);
      // 
      // RangeEdit
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.editValue);
      this.DoubleBuffered = true;
      this.MaximumSize = new System.Drawing.Size(1000, 24);
      this.MinimumSize = new System.Drawing.Size(20, 24);
      this.Name = "RangeEdit";
      this.Size = new System.Drawing.Size(120, 24);
      this.Paint += new System.Windows.Forms.PaintEventHandler(this.RangeEdit_Paint);
      this.Leave += new System.EventHandler(this.RangeEdit_Leave);
      this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.RangeEdit_MouseDown);
      this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.RangeEdit_MouseMove);
      this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.RangeEdit_MouseUp);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.TextBox editValue;
  }
}
