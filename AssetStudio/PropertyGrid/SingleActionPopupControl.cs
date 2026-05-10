using GR.Image;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;



namespace AssetStudio.PropertyGrid
{
  public class SingleActionPopupControl : Control, IMessageFilter, IDisposable
  {
    public delegate void delClicked( int X, int Y );



    public SingleActionPopupControl()
    {
      SetTopLevel( true );
      Application.AddMessageFilter( this );
    }



    ~SingleActionPopupControl()
    {
      this.Dispose( false );
    }



    public SingleActionPopupControl( Control ChildControl )
    {
      SetTopLevel( true );
      Controls.Add( ChildControl );
      Application.AddMessageFilter( this );
    }



    protected override void OnLostFocus( EventArgs e )
    {
      // kill myself if no child control has focus
      foreach ( Control control in Controls )
      {
        if ( control.Focused )
        {
          return;
        }
      }
      DestroyHandle();
    }



    protected override CreateParams CreateParams
    {
      get
      {
        CreateParams p = base.CreateParams;

        // WS_CAPTION | WS_SYSMENU
        p.Style &= ~( 0x00C00000 | 0x00080000 );

        // WS_BORDER | WS_POPUP
        p.Style |= 0x00800000 | unchecked((int)0x80000000);

        //private const int WS_EX_APPWINDOW = 0x40000;
        //private const int WS_EX_TOOLWINDOW = 0x80;
        p.ExStyle |= 0x00000080;  // WS_EX_TOOLWINDOW

        return p;
      }
    }



    protected override void OnMouseLeave( EventArgs e )
    {
      base.OnMouseLeave( e );
      DestroyHandle();
    }



    bool entered;
    public bool PreFilterMessage( ref Message m )
    {
      // WM_MOUSELEAVE
      if ( m.Msg == 0x2a3 && entered ) return true;//discard the default MouseLeave inside         

      if ( m.Msg == 0x0201 )
      {
        // WM_LBUTTONDOWN
        Control c = Control.FromHandle( m.HWnd );
        if ( ( c != null )
        &&   ( c != this ) )
        {
          return false;
        }
        Focus();
        return true;
      }
      /*
      if ( m.Msg == 0x0202 )
      {
        // WM_LBUTTONUP
        int x = unchecked( (short)(long)m.LParam );
        int y = unchecked( (short)( (ulong)m.LParam >> 16 ) );

        Control c = Control.FromHandle( m.HWnd );
        if ( c != null )
        {
          var p = c.PointToScreen( new Point( x, y ) );
          this.Invoke( new Action( () =>
          {
            p = this.PointToClient( p );
          } ) );
          //p = this.PointToClient( p );
          if ( Clicked != null )
          {
            Clicked( p.X, p.Y );
          }
          return false;
        }
        Dispose();
        return false;
      }*/

      if ( m.Msg == 0x200 )
      {
        // WM_MOUSEMOVE
        Control c = Control.FromHandle(m.HWnd);
        if ( Contains( c ) || c == this )
        {
          if ( !entered )
          {
            OnMouseEnter( EventArgs.Empty );
            entered = true;
          }
        }
        else if ( entered )
        {
          OnMouseLeave( EventArgs.Empty );
          entered = false;
        }
      }
      return false;
    }



    /*
    [DllImport( "user32", CharSet = CharSet.Auto )]
    private extern static int SendMessage( IntPtr handle, int msg, int wParam, IntPtr lParam );

    [DllImport( "user32", CharSet = CharSet.Auto )]
    private extern static int PostMessage( IntPtr handle, int msg, int wParam, IntPtr lParam );

    private const int WM_ACTIVATE = 0x006;
    private const int WM_ACTIVATEAPP = 0x01C;
    private const int WM_NCACTIVATE = 0x086;

    protected override void WndProc( ref Message m )
    {
      base.WndProc( ref m );
      if ( m.Msg == WM_NCACTIVATE )
      {
        // Check if the title bar will made inactive:
        if ( ( (int)m.WParam ) == 0 )
        {
          // If so reactivate it.
          SendMessage( this.Handle, WM_NCACTIVATE, 1, IntPtr.Zero );

          // Note it's no good to try and consume this message;
          // if you try to do that you'll end up with windows
          // that don't respond.
        }
        else if ( m.Msg == WM_ACTIVATEAPP )
        {
          // Check if the application is being deactivated.
          if ( (int)m.WParam == 0 )
          {
            // It is so cancel the popup:
            DestroyHandle();
            // And put the title bar into the inactive state:
            PostMessage( this.Handle, WM_NCACTIVATE, 0, IntPtr.Zero );
          }
        }
      }
    }*/



    protected override void Dispose( bool disposing )
    {
      Application.RemoveMessageFilter( this );
      base.Dispose( disposing );
    }



  }



}
