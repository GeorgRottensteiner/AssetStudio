using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIBrowseGenericListEditor : System.Drawing.Design.UITypeEditor
  {
    private System.Windows.Forms.Design.IWindowsFormsEditorService  edSvc = null;



    public override System.Drawing.Design.UITypeEditorEditStyle GetEditStyle( ITypeDescriptorContext context )
    {
      if ( context != null )
      {
        return System.Drawing.Design.UITypeEditorEditStyle.DropDown;
      }
      return System.Drawing.Design.UITypeEditorEditStyle.None;
    }



    protected virtual void AddItemsToList( AssetProject project, Assets.Item currentItem, ref ListBox list )
    {

    }



    protected virtual void PreselectItem( System.Windows.Forms.ListBox ItemList, object value )
    {
      ItemList.SelectedItem = value;
    }



    protected virtual object OnItemSelected( System.Windows.Forms.ListBox ItemList, ITypeDescriptorContext context, IServiceProvider provider, object value )
    {
      if ( ItemList.SelectedItem != null )
      {
        return ItemList.SelectedItem;
      }
      return value;
    }



    [RefreshProperties( RefreshProperties.All )]
    public override object EditValue( ITypeDescriptorContext context, IServiceProvider provider, object value )
    {
      if ( context == null || provider == null || context.Instance == null )
      {
        return base.EditValue( provider, value );
      }

      ListBox     ItemList = new ListBox();

      AssetProject  project = (AssetProject)( ( (Flobbster.Windows.Forms.PropertyTable)context.Instance ).UserData );

      AddItemsToList( project, (Assets.Item)( (Flobbster.Windows.Forms.PropertyTable)context.Instance ).EditingObject, ref ItemList );

      edSvc = (System.Windows.Forms.Design.IWindowsFormsEditorService)provider.GetService( typeof( System.Windows.Forms.Design.IWindowsFormsEditorService ) );
      if ( edSvc != null )
      {
        PreselectItem( ItemList, value );
        ItemList.SelectedIndexChanged += new EventHandler( ItemList_SelectedIndexChanged );
        ItemList.MouseClick += new MouseEventHandler( ItemList_MouseClick );
        ItemList.Tag = edSvc;
        edSvc.DropDownControl( ItemList );
      }
      return OnItemSelected( ItemList, context, provider, value );
    }



    protected virtual void ItemList_MouseClick( object sender, MouseEventArgs e )
    {
      
    }



    protected virtual void ItemList_SelectedIndexChanged( object sender, EventArgs e )
    {
      edSvc.CloseDropDown();
    }
  }

}
