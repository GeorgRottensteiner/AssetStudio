using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI.Docking;

namespace AssetStudio
{
  public partial class PanelAssets : DockContent
  {
    public System.Windows.Forms.TabControl tabProjects;
    public FormAssetStudio  MainForm = null;



    public PanelAssets() 
      : base()
    {
      InitializeComponent();
    }



    private void TabProjects_HandleCreated( object sender, EventArgs e )
    {
    }



    private void tabProjects_DrawItem( object sender, System.Windows.Forms.DrawItemEventArgs e )
    {
      var tabPage = tabProjects.TabPages[e.Index];
      var tabRect = tabProjects.GetTabRect( e.Index );
      tabRect.Inflate( -2, -2 );
      /*
      if ( e.Index == this.tabProjects.TabCount - 1 )
      {
        var addImage = Properties.Resources.AddButton_Image;
        e.Graphics.DrawImage( addImage,
            tabRect.Left + ( tabRect.Width - addImage.Width ) / 2,
            tabRect.Top + ( tabRect.Height - addImage.Height ) / 2 );
      }
      else*/
      {
        e.Graphics.DrawIcon( Properties.Resources.close, tabRect.Right - Properties.Resources.close.Width, tabRect.Top );
        TextRenderer.DrawText( e.Graphics, tabPage.Text, tabPage.Font, tabRect, tabPage.ForeColor, TextFormatFlags.Left );
      }
    }



    private void tabProjects_MouseDown( object sender, System.Windows.Forms.MouseEventArgs e )
    {
      var lastIndex = tabProjects.TabCount - 1;
      /*
      if ( this.tabControl1.GetTabRect( lastIndex ).Contains( e.Location ) )
      {
        this.tabControl1.TabPages.Insert( lastIndex, "New Tab" );
        this.tabControl1.SelectedIndex = lastIndex;
      }
      else*/
      {
        for ( var i = 0; i < tabProjects.TabPages.Count; i++ )
        {
          var tabRect = tabProjects.GetTabRect( i );
          tabRect.Inflate( -2, -2 );
          var closeImage = Properties.Resources.close;
          var imageRect = new Rectangle( tabRect.Right - closeImage.Width,
                                         tabRect.Top + ( tabRect.Height - closeImage.Height ) / 2,
                                         closeImage.Width,
                                         closeImage.Height );
          if ( imageRect.Contains( e.Location ) )
          {
            if ( MessageBox.Show( $"The asset project {TabText} will be closed. Are you sure you want to do this?", "Really close asset project?", MessageBoxButtons.YesNo ) == DialogResult.Yes )
            {
              MainForm.CloseProject( (AssetProject)tabProjects.TabPages[i].Tag );
            }
            break;
          }
        }
      }
    }



    public void RemoveProject( AssetProject Project )
    {
      foreach ( TabPage page in tabProjects.TabPages )
      {
        if ( (AssetProject)page.Tag == Project )
        {
          tabProjects.TabPages.Remove( page );
          return;
        }
      }
    }



    private void tabProjects_SelectedIndexChanged( object sender, EventArgs e )
    {
      MainForm.OnActiveProjectChanged();
    }



    public void tabProjects_SizeChanged( object sender, EventArgs e )
    {
      foreach ( TabPage page in tabProjects.TabPages )
      {
        page.Controls[0].Size = page.ClientSize;
      }
    }



  }
}
