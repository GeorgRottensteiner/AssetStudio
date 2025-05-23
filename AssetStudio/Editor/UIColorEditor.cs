using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIColorEditor : System.Drawing.Design.UITypeEditor
  {
    public override void PaintValue( System.Drawing.Design.PaintValueEventArgs e )
    {
      if ( e.Value == null )
      {
        System.Drawing.Brush brush = new System.Drawing.SolidBrush( System.Drawing.SystemColors.AppWorkspace );
        e.Graphics.FillRectangle( brush, e.Bounds );
        brush.Dispose();
      }
      else
      {
        System.Drawing.Brush brush = new System.Drawing.SolidBrush( (System.Drawing.Color)e.Value );
        e.Graphics.FillRectangle( brush, e.Bounds );
        brush.Dispose();
      }
    }

    public override bool GetPaintValueSupported( ITypeDescriptorContext context )
    {
      return true;
    }

    public override System.Drawing.Design.UITypeEditorEditStyle GetEditStyle( ITypeDescriptorContext context )
    {
      if ( context != null )
      {
        return System.Drawing.Design.UITypeEditorEditStyle.Modal;
      }
      return System.Drawing.Design.UITypeEditorEditStyle.None;
    }

    [RefreshProperties( RefreshProperties.All )]
    public override object EditValue( ITypeDescriptorContext context, IServiceProvider provider, object value )
    {
      if ( context == null || provider == null || context.Instance == null )
      {
        return base.EditValue( provider, value );
      }

      AssetProject  project = (AssetProject)( ( (Flobbster.Windows.Forms.PropertyTable)context.Instance ).UserData );

      uint  startColor = 0xffffffff;
      if ( value != null )
      {
        startColor = (uint)( (System.Drawing.Color)value ).ToArgb();
      }
      var colDlg = new ColorPicker( startColor );
      if ( colDlg.ShowDialog() == DialogResult.OK )
      {
        return System.Drawing.Color.FromArgb( (int)colDlg.SelectedColor );
      }
      /*
      System.Windows.Forms.ColorDialog    colDlg = new ColorDialog();

      if ( value != null )
      {
        colDlg.Color = (System.Drawing.Color)value;
      }
      colDlg.FullOpen = true;
      colDlg.SolidColorOnly = false;

      if ( colDlg.ShowDialog() == DialogResult.OK )
      {
        return colDlg.Color;
      }*/
      return value;
    }

  }

}
