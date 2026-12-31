using AssetStudio.AssetProps;
using AssetStudio.Assets.Models;
using AssetStudio.PropertyGrid;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIColorEditorWithDefault : UIBrowseGenericListEditor
  {
    public override bool CustomPaintAvailable
    {
      get
      {
        return true;
      }
    }



    protected override void AddItemsToList( AssetProject project, AssetStudio.Assets.Item currentItem, ListBox list )
    {
      list.Items.Add( Constants.ASSET_DEFAULT );
      list.Items.Add( "Change color" );
    }



    public override void PaintValue( PaintValueArgs e )
    {
      _context = (AssetPropsContext)e.Context;

      var colorHolder = (ColorHolder)e.Value;

      if ( colorHolder.UseDefault )
      {
        e.DisplayText = "Default";

        var color = System.Drawing.Color.FromArgb( (int)_context.Project.GUIManager.Color[(int)colorHolder.ColorIndex] );
        e.Graphics.FillRectangle( new System.Drawing.SolidBrush( color ), e.Bounds );
      }
      else
      {
        var color = System.Drawing.Color.FromArgb( (int)colorHolder.ColorValue );

        e.Graphics.FillRectangle( new System.Drawing.SolidBrush( color ), e.Bounds );
        e.DisplayText = $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";
      }
    }



    protected override void PreselectItem( System.Windows.Forms.ListBox ItemList, object value )
    {
      var colorHolder = (ColorHolder)value;

      if ( colorHolder.UseDefault )
      {
        ItemList.SelectedItem = Constants.ASSET_DEFAULT;
      }
      else
      {
        ItemList.SelectedIndex = 1;
      }
    }



    protected override void OnItemSelected( AssetProject project, Assets.Item editedObject, ListBox itemList )
    {
      if ( Cancelled )
      {
        OnEditorClosed( null );
        return;
      }

      Assets.GUIElement guiElement = (Assets.GUIElement)editedObject;
      var               colorHolder = (ColorHolder)_context.Property.Value;
      if ( itemList.SelectedIndex == 0 )
      {
        colorHolder.UseDefault = true;
        colorHolder.ColorValue = 0;
        guiElement.Invalidate();
        project.Modified = true;

        OnEditorClosed( colorHolder );
        return;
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
      if ( colDlg.ShowDialog( _context.PropsDialog ) == DialogResult.OK )
      {
        colorHolder.UseDefault = false;
        colorHolder.ColorValue = (uint)colDlg.SelectedColor;
        Cancelled = false;
        OnEditorClosed( colorHolder );
      }
      else
      {
        Cancelled = true;
        OnEditorClosed( null );
      }

      guiElement.Invalidate();
      project.Modified = true;
    }

  }

}
