using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace AssetStudio.PropertyGrid
{
  public class PropertyEditorBase : IPropertyEditor
  {
    public bool Cancelled { get; set; } = false;



    public virtual bool CustomPaintAvailable 
    {
      get
      {
        return false;
      }
    }



    public virtual bool IsModal
    {
      get
      {
        return true;
      }
    }



    public virtual void Close()
    {
    }



    public virtual object EditValue( CustomPropertyGrid.CustomPropertyGridStartEditorEventArgs args )
    {
      throw new NotImplementedException();
    }



    public virtual void PaintValue( PaintValueArgs e )
    {
    }



    protected void OnEditorClosed( object newValue )
    {
      EditorClosed?.Invoke( newValue, Cancelled );
    }



    public event IPropertyEditor.delEditorClosed EditorClosed;


  }



}
