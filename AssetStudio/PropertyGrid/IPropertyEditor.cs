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
  public interface IPropertyEditor
  {
    public delegate void delEditorClosed( object newValue, bool cancelled );


    public event delEditorClosed    EditorClosed;

    public bool CustomPaintAvailable { get; }
    public bool IsModal { get; }

    public void PaintValue( PaintValueArgs e );

    public object EditValue( CustomPropertyGrid.CustomPropertyGridStartEditorEventArgs args );

    public void Close();
  }



}
