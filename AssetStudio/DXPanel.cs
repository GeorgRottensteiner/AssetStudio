using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI.Docking;

namespace AssetStudio
{
  public partial class DXPanel : DockContent
  {
    public FormAssetStudio  MainForm = null;

    private Int32           m_DXHandle = 0;
  


    public DXPanel() 
      : base()
    {
      SetStyle( System.Windows.Forms.ControlStyles.AllPaintingInWmPaint | System.Windows.Forms.ControlStyles.Opaque | System.Windows.Forms.ControlStyles.Selectable, true );

      TopLevel = false;

      InitializeComponent();

      m_DXHandle = Handle.ToInt32();

      SizeChanged += DXPanel_SizeChanged;
      HandleCreated += new EventHandler( panelX_HandleCreated );
      HandleDestroyed += new EventHandler( panelX_HandleDestroyed );
    }



    void panelX_HandleDestroyed( object sender, EventArgs e )
    {
      MouseWheel -= new System.Windows.Forms.MouseEventHandler( this.panelX_MouseWheel );
      /*
      if ( renderer != null )
      {
        renderer.Release();
        renderer = null;
      }
      */
    }



    private void panelX_MouseWheel( object sender, System.Windows.Forms.MouseEventArgs e )
    {
    }



    void panelX_HandleCreated( object sender, EventArgs e )
    {
      MouseWheel += new System.Windows.Forms.MouseEventHandler( this.panelX_MouseWheel );
    }



    void DXPanel_SizeChanged( object sender, EventArgs e )
    {
      if ( !IsHandleCreated )
      {
        return;
      }
      if ( MainForm.Renderer != null )
      {
        if ( m_DXHandle != Handle.ToInt32() )
        {
          MainForm.Renderer.Release();
          MainForm.Renderer.InitFromFile( "dx8renderer.dll" );
          System.IntPtr   handle = new IntPtr( Handle.ToInt32() );
          if ( MainForm.Renderer.Initialize( ClientRectangle.Width, ClientRectangle.Height, 32, handle, 0 ) )
          {
            m_DXHandle = handle.ToInt32();
            MainForm.m_DefaultFont = MainForm.Renderer.LoadFont( "Arial14.igf" );
          }
          else
          {
            Debug.Log( "Failed to re-init in size change" );
            return;
          }
          MainForm.Renderer.OnSurfaceResized();
          MainForm.ActiveProject?.RefreshAssets();
        }
      }
    }


    // Override the window message pump to intercept WM_SETCURSOR.
    protected override void WndProc( ref Message m )
    {
      const int WM_SETCURSOR = 0x0020;
      if ( m.Msg == WM_SETCURSOR )
      {
        try
        {
          var pos = PointToClient( Cursor.Position );

          MainForm.OnSetCursor( pos.X, pos.Y );
        }
        catch
        {
          // Swallow exceptions from overrides to avoid breaking message processing.
        }
      }

      base.WndProc( ref m );
    }



    private void InitializeComponent()
    {
      this.SuspendLayout();
      // 
      // DXPanel
      // 
      this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
      this.ClientSize = new System.Drawing.Size(292, 273);
      this.CloseButton = false;
      this.ControlBox = false;
      this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "DXPanel";
      this.ShowHint = WeifenLuo.WinFormsUI.Docking.DockState.Document;
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
      this.TabText = "Asset View";
      this.Text = "Editor View";
      this.ResumeLayout(false);

    }



  }
}
