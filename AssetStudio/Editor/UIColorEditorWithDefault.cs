using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIColorEditorWithDefault : UIBrowseGenericListEditor
  {
    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ref ListBox list )
    {
      list.Items.Add( Constants.ASSET_DEFAULT );
      list.Items.Add( "Change color" );
    }



    public override void PaintValue( System.Drawing.Design.PaintValueEventArgs e )
    {
      GUI.Component.ColorHolder colorHolder = (GUI.Component.ColorHolder)e.Value;
      System.Drawing.Brush brush = null;
      if ( colorHolder == null )
      {
        brush = new System.Drawing.SolidBrush( System.Drawing.SystemColors.AppWorkspace );
      }
      else if ( colorHolder.UseDefault )
      {
        //brush = new System.Drawing.SolidBrush( System.Drawing.SystemColors.AppWorkspace );
        AssetProject  project = (AssetProject)( ( (Flobbster.Windows.Forms.PropertyTable)e.Context.Instance ).UserData );

        brush = new System.Drawing.SolidBrush( System.Drawing.Color.FromArgb( (int)project.GUIManager.Color[(int)colorHolder.ColorIndex] ) );
      }
      else
      {
        brush = new System.Drawing.SolidBrush( System.Drawing.Color.FromArgb( (int)colorHolder.ColorValue ) );
      }
      e.Graphics.FillRectangle( brush, e.Bounds );
      brush.Dispose();
    }



    public override bool GetPaintValueSupported( ITypeDescriptorContext context )
    {
      AssetProject  project = (AssetProject)( ( (Flobbster.Windows.Forms.PropertyTable)context.Instance ).UserData );

      Assets.GUIElement guiElement = (Assets.GUIElement)( (Flobbster.Windows.Forms.PropertyTable)context.Instance ).EditingObject;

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



    protected override void PreselectItem( System.Windows.Forms.ListBox ItemList, object value )
    {
      GUI.Component.ColorHolder  colorHolder = (GUI.Component.ColorHolder)value;

      if ( colorHolder.UseDefault )
      {
        ItemList.SelectedItem = Constants.ASSET_DEFAULT;
      }
      else
      {
        ItemList.SelectedIndex = 1;
      }
    }



    protected override object OnItemSelected( System.Windows.Forms.ListBox ItemList, ITypeDescriptorContext context, IServiceProvider provider, object value )
    {
      Assets.GUIElement guiElement = (Assets.GUIElement)( ( (Flobbster.Windows.Forms.PropertyTable)context.Instance ).EditingObject );
      AssetProject      project = (AssetProject)( ( (Flobbster.Windows.Forms.PropertyTable)context.Instance ).UserData );
      GUI.Component.ColorHolder colorHolder = (AssetStudio.GUI.Component.ColorHolder)value;
      if ( ItemList.SelectedIndex == 0 )
      {
        colorHolder.UseDefault = true;
        colorHolder.ColorValue = 0;
        guiElement.Invalidate();
        project.Modified = true;
        return colorHolder;
      }

      uint  startColor = 0xffffffff;
      if ( !colorHolder.UseDefault )
      {
        startColor = colorHolder.ColorValue;
      }
      else
      {
        startColor = project.GUIManager.Color[(int)colorHolder.ColorIndex];
      }

      var colDlg = new ColorPicker( startColor );
      if ( colDlg.ShowDialog() == DialogResult.OK )
      {
        colorHolder.UseDefault = false;
        colorHolder.ColorValue = (uint)colDlg.SelectedColor;
      }
      /*
      System.Windows.Forms.ColorDialog    colDlg = new ColorDialog();

      if ( !colorHolder.UseDefault )
      {
        colDlg.Color = System.Drawing.Color.FromArgb( (int)colorHolder.ColorValue );
      }
      colDlg.FullOpen = true;
      colDlg.SolidColorOnly = false;
      
      if ( colDlg.ShowDialog() == DialogResult.OK )
      {
        colorHolder.UseDefault = false;
        colorHolder.ColorValue = (uint)colDlg.Color.ToArgb();
      }*/

      guiElement.Invalidate();
      project.Modified = true;
      return colorHolder;
    }

  }

}
