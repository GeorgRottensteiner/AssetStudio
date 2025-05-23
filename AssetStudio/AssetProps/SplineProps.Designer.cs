using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    partial class SplineProps : AssetPropsBase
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
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.listPoints = new System.Windows.Forms.ListBox();
      this.btnAddPoint = new System.Windows.Forms.Button();
      this.btnDeletePoint = new System.Windows.Forms.Button();
      this.groupBox1.SuspendLayout();
      this.SuspendLayout();
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.btnDeletePoint);
      this.groupBox1.Controls.Add(this.btnAddPoint);
      this.groupBox1.Controls.Add(this.listPoints);
      this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
      this.groupBox1.Location = new System.Drawing.Point(0, 0);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(223, 524);
      this.groupBox1.TabIndex = 0;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Points";
      // 
      // listPoints
      // 
      this.listPoints.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.listPoints.FormattingEnabled = true;
      this.listPoints.Location = new System.Drawing.Point(12, 19);
      this.listPoints.Name = "listPoints";
      this.listPoints.Size = new System.Drawing.Size(199, 459);
      this.listPoints.TabIndex = 0;
      // 
      // btnAddPoint
      // 
      this.btnAddPoint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.btnAddPoint.Location = new System.Drawing.Point(12, 489);
      this.btnAddPoint.Name = "btnAddPoint";
      this.btnAddPoint.Size = new System.Drawing.Size(100, 23);
      this.btnAddPoint.TabIndex = 1;
      this.btnAddPoint.Text = "Add";
      this.btnAddPoint.UseVisualStyleBackColor = true;
      this.btnAddPoint.Click += new System.EventHandler(this.btnAddPoint_Click);
      // 
      // btnDeletePoint
      // 
      this.btnDeletePoint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btnDeletePoint.Location = new System.Drawing.Point(118, 489);
      this.btnDeletePoint.Name = "btnDeletePoint";
      this.btnDeletePoint.Size = new System.Drawing.Size(93, 23);
      this.btnDeletePoint.TabIndex = 1;
      this.btnDeletePoint.Text = "Del";
      this.btnDeletePoint.UseVisualStyleBackColor = true;
      this.btnDeletePoint.Click += new System.EventHandler(this.btnDeletePoint_Click);
      // 
      // SplineProps
      // 
      this.ClientSize = new System.Drawing.Size(223, 524);
      this.Controls.Add(this.groupBox1);
      this.Name = "SplineProps";
      this.groupBox1.ResumeLayout(false);
      this.ResumeLayout(false);

      }

      #endregion

      private GroupBox groupBox1;
      private Button btnDeletePoint;
      private Button btnAddPoint;
      private ListBox listPoints;
    }
  }
}
