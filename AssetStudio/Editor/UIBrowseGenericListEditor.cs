using AssetStudio.AssetProps;
using AssetStudio.PropertyGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace AssetStudio.Editor
{
  public class UIBrowseGenericListEditor : PropertyEditorBase
  {
    /*
    public class FocusableToolStripControlHost : ToolStripControlHost
    {
      public FocusableToolStripControlHost( Control c ) : base( c )
      {
        c.MouseDown += ( s, e ) =>
        {
          if ( !c.Focused )
            c.Focus();
        };
      }
    }

    private volatile ToolStripDropDown              _popupControl = null;
    */

    private volatile PopupWindowHelper             _popupControl = null;

    protected AssetPropsContext                   _context = null;

    private System.Windows.Forms.Design.IWindowsFormsEditorService  edSvc = null;

    private int                                   _selectedIndex = -1;        



    protected virtual void AddItemsToList( AssetProject project, Assets.Item currentItem, ListBox list )
    {

    }



    protected virtual void PreselectItem( System.Windows.Forms.ListBox ItemList, object value )
    {
      ItemList.SelectedItem = value;
    }



    protected virtual object OnItemSelected( AssetProject project, Assets.Item editedObject, ListBox itemList, object value )
    {
      if ( ( _popupControl != null )
      &&   ( itemList.SelectedIndex != -1 ) )
      {
        return itemList.SelectedItem;
      }
      return value;
    }



    protected virtual void ItemList_SelectedIndexChanged( object sender, EventArgs e )
    {
      _selectedIndex = -1;
      if ( _popupControl != null )
      {
        var list = (ListBox)sender;

        _selectedIndex = list.SelectedIndex;

        //_context.Property.Value = (string)list.SelectedItem;
        //_context.PropsDialog.OnChangeValue( _context, (string)list.SelectedItem );
        ClosePopup();
        return;
      }
      edSvc?.CloseDropDown();
    }



    // This static method is required because legacy OSes do not support
    // SetWindowLongPtr
    public static IntPtr SetWindowLongPtr( HandleRef hWnd, int nIndex, IntPtr dwNewLong )
    {
      if ( IntPtr.Size == 8 )
        return SetWindowLongPtr64( hWnd, nIndex, dwNewLong );
      else
        return new IntPtr( SetWindowLong32( hWnd, nIndex, dwNewLong.ToInt32() ) );
    }

    [DllImport( "user32.dll", EntryPoint = "SetWindowLong" )]
    private static extern int SetWindowLong32( HandleRef hWnd, int nIndex, int dwNewLong );

    [DllImport( "user32.dll", EntryPoint = "SetWindowLongPtr" )]
    private static extern IntPtr SetWindowLongPtr64( HandleRef hWnd, int nIndex, IntPtr dwNewLong );

    public enum WindowLongFlags : int
    {
      GWL_EXSTYLE = -20,
      GWLP_HINSTANCE = -6,
      GWLP_HWNDPARENT = -8,
      GWL_ID = -12,
      GWL_STYLE = -16,
      GWL_USERDATA = -21,
      GWL_WNDPROC = -4,
      DWLP_USER = 0x8,
      DWLP_MSGRESULT = 0x0,
      DWLP_DLGPROC = 0x4
    }



    public override object EditValue( CustomPropertyGrid.CustomPropertyGridStartEditorEventArgs args )
    {
      var ItemList = new ListBox()
      {
        Visible = false
      };

      _context = (AssetPropsContext)args.Tag;
      _context.Property = args.Property;

      AddItemsToList( _context.Project, (Assets.Item)args.EditedObject, ItemList );

      PreselectItem( ItemList, args.Value );
      ItemList.SelectedIndexChanged += new EventHandler( ItemList_SelectedIndexChanged );
      ItemList.MouseDown += ItemList_MouseDown;
      ItemList.Width    = args.Bounds.Width;
      if ( ItemList.PreferredHeight > Screen.PrimaryScreen.WorkingArea.Height )
      {
        ItemList.Height = Screen.PrimaryScreen.WorkingArea.Height - 20;
      }
      else
      {
        ItemList.Height = ItemList.PreferredHeight;
      }
      int yPos = args.Bounds.Location.Y;
      if ( args.Bounds.Location.Y + ItemList.Height > Screen.PrimaryScreen.WorkingArea.Height - 20 )
      {
        // can display above?
        if ( args.Bounds.Location.Y >= ItemList.Height )
        {
          yPos = Math.Max( 0, args.Bounds.Location.Y - ItemList.Height );
        }
        else
        {
          yPos = Math.Max( 0, Screen.PrimaryScreen.WorkingArea.Height - ItemList.Height - 20 );
        }
      }

      ClosePopup();
      if ( ItemList.InvokeRequired )
      {
        Debug.Log( "UIBrowseGenericListEditor: EditValue - InvokeRequired detected!" );
      }

      // Create popup container
      /*
      var host = new FocusableToolStripControlHost( ItemList )
      {
        Margin = Padding.Empty,
        Padding = Padding.Empty,
        AutoSize = false
      };
      host.MouseDown += Host_MouseDown;
      _popupControl = new ToolStripDropDown
      {
        Padding = Padding.Empty
      };
      _popupControl.Items.Add( host );
      */

      _popupControl = new PopupWindowHelper();
      _popupControl.PopupCancel += _popupControl_PopupCancel;
      _popupControl.PopupClosed += _popupControl_PopupClosed;

      ItemList.SizeChanged += ItemList_SizeChanged;
      ItemList.Visible = true;

      //_popupControl.Show( args.Bounds.Location.X, yPos );

      var form = new Form();
      form.ShowInTaskbar = false;
      form.FormBorderStyle = FormBorderStyle.None;
      form.StartPosition = FormStartPosition.Manual;
      form.KeyPreview = true;
      form.Controls.Add( ItemList );
      form.ClientSize = ItemList.Size;

      _popupControl.ShowPopup( _context.Project.MainForm, form, new System.Drawing.Point( args.Bounds.Location.X, yPos ) );

      ItemList.Focus();

      while ( _popupControl != null )
      {
        Application.DoEvents();
        Thread.Sleep( 10 );
      }

      return OnItemSelected( _context.Project, (Assets.Item)args.EditedObject, ItemList, args.Value );
    }



    private void Host_MouseDown( object sender, MouseEventArgs e )
    {
      Debug.Log( "Host_MouseDown: MouseDown event detected on host control!" );
    }



    private void ItemList_MouseDown( object sender, MouseEventArgs e )
    {
      Debug.Log( "ItemList_MouseDown: MouseDown event detected on ListBox!" );
      var listBox = (ListBox)sender;

      // Get index of item under mouse using the provided coordinates
      int index = listBox.IndexFromPoint( e.Location );
      Debug.Log( $"ItemList_MouseDown: Click at ({e.Location.X}, {e.Location.Y}), Index from point: {index}" );

      // If no match with provided coordinates, try using cursor position
      if ( index == ListBox.NoMatches )
      {
        Point cursorPos = listBox.PointToClient( Cursor.Position );
        index = listBox.IndexFromPoint( cursorPos );
        Debug.Log( $"ItemList_MouseDown: Cursor position ({cursorPos.X}, {cursorPos.Y}), Index from cursor: {index}" );
      }

      Debug.Log( $"ItemList_MouseDown: Final Index: {index}, ListBox.Focused: {listBox.Focused}, ListBox.ContainsFocus: {listBox.ContainsFocus}" );

      if ( index != ListBox.NoMatches )
      {
        Debug.Log( $"ItemList_MouseDown: Setting SelectedIndex to {index}" );
        listBox.SelectedIndex = index; // Select immediately
        Debug.Log( $"ItemList_MouseDown: SelectedIndex set, current SelectedIndex: {listBox.SelectedIndex}" );
      }
    }



    private void _popupControl_PopupCancel( object sender, PopupCancelEventArgs e )
    {
      _popupControl = null;
    }



    private void _popupControl_PopupClosed( object sender, PopupClosedEventArgs e )
    {
      _popupControl = null;
    }



    private void ItemList_SizeChanged( object sender, EventArgs e )
    {
      var list = (ListBox)sender;

      list.Parent.ClientSize = list.Size;
    }



    protected void ClosePopup()
    {
      if ( _popupControl != null )
      {
        //_popupControl?.Close();
        _popupControl?.ClosePopup();
        _popupControl?.Dispose();
        _popupControl = null;
      }
    }



    private void Popup_HandleDestroyed( object sender, EventArgs e )
    {
      _popupControl = null;
    }



    public override void Close()
    {
      ClosePopup();
    }



  }

}
