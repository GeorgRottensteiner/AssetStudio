using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIGUIClassEditor : System.Drawing.Design.UITypeEditor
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



    [RefreshProperties( RefreshProperties.All )]
    public override object EditValue( ITypeDescriptorContext context, IServiceProvider provider, object value )
    {
      ListBox     ItemList = new ListBox();

      if ( context == null || provider == null || context.Instance == null )
      {
        return base.EditValue( provider, value );
      }

      AssetProject  project = (AssetProject)( ( (Flobbster.Windows.Forms.PropertyTable)context.Instance ).UserData );

      System.Reflection.Assembly myAssembly = System.Reflection.Assembly.GetEntryAssembly();

      //Get the types..
      Type[] myTypes = myAssembly.GetTypes();

      //Loop through each type...
      foreach ( Type currentType in myTypes )
      {
        if ( currentType.BaseType == null )
        {
          continue;
        }
        if ( currentType.BaseType.FullName == "AssetStudio.GUI.Component" )
        {
          string  guiClassname = currentType.FullName.Substring( "AssetStudio.GUI.Components".Length + 1 );
          if ( guiClassname.StartsWith( "GUI" ) )
          {
            guiClassname = guiClassname.Substring( 3 );
          }
          ItemList.Items.Add( guiClassname );
        }
      }
      foreach ( var customClass in project.GUIManager.CustomClasses )
      {
        ItemList.Items.Add( customClass.Key );
      }

      edSvc = (System.Windows.Forms.Design.IWindowsFormsEditorService)provider.GetService( typeof( System.Windows.Forms.Design.IWindowsFormsEditorService ) );
      if ( edSvc != null )
      {
        ItemList.SelectedIndexChanged += new EventHandler( ItemList_SelectedIndexChanged );
        edSvc.DropDownControl( ItemList );
      }
      return ItemList.SelectedItem;
    }

    void ItemList_SelectedIndexChanged( object sender, EventArgs e )
    {
      edSvc.CloseDropDown();
    }
  }

}
