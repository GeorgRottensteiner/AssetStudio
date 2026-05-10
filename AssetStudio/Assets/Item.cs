using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Assets
{
  public class Item 
  {
    protected string          m_Desc = "New Item";
    protected AssetType       m_Type = AssetType.UNKNOWN;
    public TreeNode           m_Node = null;
    private AssetProject      m_Project = null;
    public AssetDisplayType   m_DisplayType = AssetDisplayType.UNKNOWN;
    public int                m_RenderZoomBy1024 = 1 * 1024;
    public int                m_CameraDistanceBy100 = 10 * 100;
    protected bool            _UsesClipboard = false;
    public Cursor             Cursor = Cursors.Default;



    public Item()
    {
      CanZoom = false;
    }



    public bool UsesClipboard
    {
      get
      {
        return _UsesClipboard;
      }
    }



    public string Name
    {
      get
      {
        return m_Desc;
      }
      set
      {
        m_Desc = value;
      }
    }



    public virtual void Copy()
    {
    }



    public virtual void Paste()
    {
    }



    public AssetType Type
    {
      get
      {
        return m_Type;
      }
    }



    public bool Modified
    {
      set
      {
        m_Project.Modified = value;
      }
    }


    
    public AssetProject Project
    {
      get
      {
        return m_Project;
      }
      set
      {
        m_Project = value;
      }
    }



    public bool CanZoom
    {
      get;
      set;
    }



    public int RenderZoomBy1024
    {
      get
      {
        return m_RenderZoomBy1024 * Project.m_GlobalZoomBy1024 / 1024; 
      }
    }



    public virtual void OnInit()
    {
    }



    public virtual void OnRelease()
    {
    }



    public virtual GR.Math.Point ScreenToLocal( int X, int Y )
    {
      return new GR.Math.Point( X, Y );
    }



    public virtual void Display( RenderContext Context, Xtreme.XMMatrix MatrixParent )
    {
      Display( Context, 0, 0, MatrixParent );
    }



    public virtual void Display( RenderContext Context, int X, int Y, Xtreme.XMMatrix MatrixParent )
    {
    }



    public virtual bool LoadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }



    public virtual bool UnloadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }



    public bool ReloadResource( Xtreme.XMRenderer Renderer )
    {
      UnloadResource( Renderer );
      return LoadResource( Renderer );
    }



    public virtual void GetPreferredSize( out int Width, out int Height )
    {
      Width = -1;
      Height = -1;
    }



    public void Invalidate()
    {
      m_Project.Invalidate();
      m_Project.MainForm.PanelView.Update();
    }



    public virtual void CreatePreview( DXPanel panelView )
    {
    }



    public virtual void ReleasePreview( DXPanel panelView )
    {
    }



    public virtual bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      return true;
    }



    public virtual GR.Strings.XMLElement ToXML()
    {
      return null;
    }



    public void ZoomIn()
    {
      if ( CanZoom )
      {
        if ( m_RenderZoomBy1024 >= 2 )
        {
          m_RenderZoomBy1024 /= 2;
          Project.ProjectForm.ReadjustPanelScrollbars();
          Invalidate();
        }
      }
    }



    [DllImport( "user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Winapi )]
    internal static extern IntPtr GetFocus();

    private Control GetFocusedControl()
    {
      Control focusedControl = null;
      // To get hold of the focused control:
      IntPtr focusedHandle = GetFocus();
      if ( focusedHandle != IntPtr.Zero )
        // Note that if the focused Control is not a .Net control, then this will return null.
        focusedControl = Control.FromHandle( focusedHandle );
      return focusedControl;
    }



    public virtual void OnSetCursor( int x, int y )
    {
    }



    public virtual void OnMouse( int X, int Y, int Buttons, int Delta )
    {
      if ( ( Buttons & 3 ) != 0 )
      {
        if ( GetFocusedControl() != Project.MainForm.PanelView )
        {
          //Project.PanelView.Select();
          Project.MainForm.PanelView.Activate();
          if ( GetFocusedControl() != Project.MainForm.PanelView )
          {
            Debug.Log( "focus failed" );
          }
        }
      }
      if ( CanZoom )
      {
        if ( ( System.Windows.Forms.Control.ModifierKeys & System.Windows.Forms.Keys.Control ) != 0 )
        {
          if ( Delta > 0 )
          {
            ZoomIn();
          }
          else if ( Delta < 0 )
          {
            ZoomOut();
          }
        }
      }
    }



    public void ZoomOut()
    {
      if ( CanZoom )
      {
        if ( m_RenderZoomBy1024 < 65536 )
        {
          m_RenderZoomBy1024 *= 2;
          Project.ProjectForm.ReadjustPanelScrollbars();
          Invalidate();
        }
      }
    }



    public virtual void OnKeyDown( KeyEventArgs e )
    {
    }



    public virtual void OnKeyUp( KeyEventArgs e )
    {
    }



    public virtual void Update( float ElapsedTime )
    {
    }



    public virtual void SaveToExternalFile()
    {
    }



    public virtual bool LoadFromExternalFile()
    {
      return true;
    }



    public virtual void AddChild( Item NewChild )
    {
    }



    public virtual void RemoveChild( Item NewChild )
    {
    }



    public virtual void OnProjectLoadComplete()
    {
    }



    public virtual GR.Image.MemoryImage GenerateDisplayImage()
    {
      return null;
    }



    // override to clone external data
    public virtual void Cloned( Item TargetItem )
    {
    }



  }
}
