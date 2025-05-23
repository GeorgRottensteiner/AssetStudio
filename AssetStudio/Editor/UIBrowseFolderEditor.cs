using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIBrowseFolderEditor : System.Drawing.Design.UITypeEditor
  {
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

      System.Windows.Forms.FolderBrowserDialog browse = new System.Windows.Forms.FolderBrowserDialog();

      browse.ShowNewFolderButton = false;
      browse.Description = "Please select a folder";
      browse.RootFolder = System.Environment.SpecialFolder.Desktop;
      browse.SelectedPath = project.BasePath;
      if ( browse.ShowDialog() == DialogResult.OK )
      {
        return browse.SelectedPath;
      }
      return value;
    }
  }

}
