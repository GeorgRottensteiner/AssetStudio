using AssetStudio.AssetProps;
using AssetStudio.PropertyGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIAnchorEditor : PropertyEditorBase
  {
    protected AssetPropsContext           _context = null;

    private SingleActionPopupControl      _popupControl = null;

    private AnchorEditor                  _popupEditor = null;



    public override bool IsModal => false;



    public override object EditValue( CustomPropertyGrid.CustomPropertyGridStartEditorEventArgs args )
    {
      _context = (AssetPropsContext)args.Tag;

      _popupEditor = new AnchorEditor( _context.Project, args.Property.Value, ( (Assets.GUIElement)args.EditedObject ).Component );

      int yPos = args.Bounds.Location.Y;
      if ( args.Bounds.Location.Y + _popupEditor.Height > Screen.PrimaryScreen.WorkingArea.Height - 20 )
      {
        // can display above?
        if ( args.Bounds.Location.Y >= _popupEditor.Height )
        {
          yPos = Math.Max( 0, args.Bounds.Location.Y - _popupEditor.Height );
        }
        else
        {
          yPos = Math.Max( 0, Screen.PrimaryScreen.WorkingArea.Height - _popupEditor.Height - 20 );
        }
      }

      _popupEditor.StartPosition = FormStartPosition.Manual;
      _popupEditor.Location = new System.Drawing.Point( 0, 0 );
      _popupEditor.Visible = true;

      _popupControl = new SingleActionPopupControl( _popupEditor );
      _popupControl.Location = new System.Drawing.Point( args.Bounds.Location.X, yPos );
      _popupControl.ClientSize = _popupEditor.Size;
      _popupControl.HandleDestroyed += Popup_HandleDestroyed;

      _popupControl.Show();

      object owner = new object(); // The owner object to prevent GC
      UIBrowseGenericListEditor.SetWindowLongPtr( new HandleRef( owner, _popupControl.Handle ), (int)UIBrowseGenericListEditor.WindowLongFlags.GWLP_HWNDPARENT, args.Owner.Handle );

      _popupEditor.Focus();

      return _popupEditor.AnchorValue;
    }



    protected void ClosePopup()
    {
      if ( _popupControl != null )
      {
        _popupControl.Dispose();
        _popupControl = null;
      }
    }



    private void Popup_HandleDestroyed( object sender, EventArgs e )
    {
      if ( _popupEditor != null )
      {
        OnEditorClosed( _popupEditor.AnchorValue );
        _popupEditor = null;
      }
      _popupControl = null;
    }



    public override void Close()
    {
      ClosePopup();
    }



  }

}
