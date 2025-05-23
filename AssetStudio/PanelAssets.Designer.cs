namespace AssetStudio
{
  partial class PanelAssets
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
      this.tabProjects = new System.Windows.Forms.TabControl();
      this.SuspendLayout();
      // 
      // tabProjects
      // 
      this.tabProjects.Dock = System.Windows.Forms.DockStyle.Fill;
      this.tabProjects.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
      this.tabProjects.Location = new System.Drawing.Point(0, 0);
      this.tabProjects.Name = "tabProjects";
      this.tabProjects.Padding = new System.Drawing.Point(12, 4);
      this.tabProjects.SelectedIndex = 0;
      this.tabProjects.Size = new System.Drawing.Size(284, 590);
      this.tabProjects.TabIndex = 7;
      this.tabProjects.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tabProjects_DrawItem);
      this.tabProjects.SelectedIndexChanged += new System.EventHandler(this.tabProjects_SelectedIndexChanged);
      this.tabProjects.SizeChanged += new System.EventHandler(this.tabProjects_SizeChanged);
      this.tabProjects.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tabProjects_MouseDown);
      // 
      // PanelAssets
      // 
      this.ClientSize = new System.Drawing.Size(284, 590);
      this.CloseButton = false;
      this.CloseButtonVisible = false;
      this.Controls.Add(this.tabProjects);
      this.HideOnClose = true;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "PanelAssets";
      this.ShowHint = WeifenLuo.WinFormsUI.Docking.DockState.DockLeft;
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.Text = "Projects";
      this.ResumeLayout(false);

    }

    #endregion
  }
}
