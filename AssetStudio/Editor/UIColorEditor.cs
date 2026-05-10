using AssetStudio.AssetProps;
using AssetStudio.PropertyGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIColorEditor : PropertyEditorBase
  {
    protected AssetPropsContext           _context = null;



    public override bool CustomPaintAvailable
    {
      get
      {
        return true;
      }
    }



    public override void PaintValue( PaintValueArgs e )
    {
      var color = (System.Drawing.Color)e.Value;

      e.Graphics.FillRectangle( new System.Drawing.SolidBrush( color ), e.Bounds );
      e.DisplayText = $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";
    }



    public override object EditValue( PropertyGrid.CustomPropertyGrid.CustomPropertyGridStartEditorEventArgs args )
    {
      _context = (AssetPropsContext)args.Tag;
      _context.Property = args.Property;

      uint  startColor = 0xffffffff;
      if ( args.Value != null )
      {
        startColor = (uint)( (System.Drawing.Color)args.Value ).ToArgb();
      }
      var colDlg = new ColorPicker( startColor );
      if ( colDlg.ShowDialog() == DialogResult.OK )
      {
        var newColor = System.Drawing.Color.FromArgb( (int)colDlg.SelectedColor );

        _context.Property.Value = newColor;
        _context.PropsDialog.OnChangeValue( _context, newColor );
        return _context.Property.Value;
      }
      return args.Value;
    }



  }

}
