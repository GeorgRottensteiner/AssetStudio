using AssetStudio.AssetProps;
using AssetStudio.PropertyGrid;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;



namespace AssetStudio.Editor
{
  public class UIBrowseGenericListEditor : PropertyEditorBase
  {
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

    protected AssetPropsContext                   _context = null;

    private System.Windows.Forms.Design.IWindowsFormsEditorService  edSvc = null;

    private bool                                  _selectedViaKeyboard = false;
    private bool                                  _selectedViaMouse = false;
    private bool                                  _cancelledViaEscape = false;



    public UIBrowseGenericListEditor()
    {
      Cancelled = true;
    }



    public override bool IsModal
    {
      get
      {
        return false;
      }
    }



    protected virtual void AddItemsToList( AssetProject project, Assets.Item currentItem, ListBox list )
    {

    }



    protected virtual void PreselectItem( System.Windows.Forms.ListBox ItemList, object value )
    {
      ItemList.SelectedItem = value;
    }



    protected virtual void OnItemSelected( AssetProject project, Assets.Item editedObject, ListBox itemList )
    {
      if ( Cancelled )
      {
        OnEditorClosed( null );
        return;
      }
      OnEditorClosed( (string)itemList.SelectedItem );
    }



    protected virtual void ItemList_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( _popupControl != null )
      {
        if ( ( !_selectedViaMouse )
        &&   ( !_selectedViaKeyboard ) )
        {
          // Ignore this event if it was not user triggered
          return;
        }
        var list = (ListBox)sender;

        //_context.Property.Value = (string)list.SelectedItem;
        //_context.PropsDialog.OnChangeValue( _context, (string)list.SelectedItem );
        Cancelled = false;
        OnItemSelected( _context.Project, _context.Asset, list );

        ClosePopup();
        return;
      }
      edSvc?.CloseDropDown();
    }



    public override object EditValue( CustomPropertyGrid.CustomPropertyGridStartEditorEventArgs args )
    {
      var ItemList = new ListBox()
      {
        Visible = false
      };

      ItemList.MouseDown += ( s, e ) =>
      {
        _selectedViaMouse = true;
        _selectedViaKeyboard = false;
        if ( ItemList.Items.Count == 0 )
        {
          Cancelled = true;
          _cancelledViaEscape = true;
          OnItemSelected( _context.Project, _context.Asset, ItemList );
          ClosePopup();
        }
      };

      ItemList.KeyDown += ( s, e ) =>
      {
        _selectedViaKeyboard = false;
        _selectedViaMouse = false;
        if ( e.KeyCode == Keys.Enter )
        {
          _selectedViaKeyboard = true;
          ItemList_SelectedIndexChanged( s, EventArgs.Empty );
          e.Handled = true;
        }
        else if ( e.KeyCode == Keys.Escape )
        {
          Cancelled = true;
          _cancelledViaEscape = true;
          OnItemSelected( _context.Project, _context.Asset, ItemList );
          ClosePopup();
          e.Handled = true;
        }
      };

      _context = (AssetPropsContext)args.Tag;
      _context.Property = args.Property;

      AddItemsToList( _context.Project, (Assets.Item)args.EditedObject, ItemList );

      PreselectItem( ItemList, args.Value );
      ItemList.SelectedIndexChanged += new EventHandler( ItemList_SelectedIndexChanged );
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

      // toolstrip dropdown approach
      // Create popup container
      var host = new FocusableToolStripControlHost( ItemList )
      {
        Margin = Padding.Empty,
        Padding = Padding.Empty,
        AutoSize = false
      };
      
      _popupControl = new ToolStripDropDown
      {
        Padding = Padding.Empty
      };
      _popupControl.Items.Add( host );
      _popupControl.Closed += Popup_HandleDestroyed;
      _popupControl.Show( args.Bounds.Location.X, yPos );

      ItemList.SizeChanged += ItemList_SizeChanged;
      ItemList.Visible = true;

      ItemList.Focus();
      return args.Value;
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
        _popupControl?.Close();
        _popupControl?.Dispose();
        _popupControl = null;
      }
    }



    private void Popup_HandleDestroyed( object sender, EventArgs e )
    {
      if ( _popupControl != null )
      {
        if ( ( !_cancelledViaEscape )
        &&   ( !_selectedViaMouse )
        &&   ( !_selectedViaKeyboard ) )
        {
          // If the popup was closed without user interaction, treat it as cancelled
          Cancelled = true;
          OnEditorClosed( null );
        }
      }
      _popupControl = null;
    }



    public override void Close()
    {
      ClosePopup();
    }



  }

}
