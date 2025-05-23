using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;
using System.ComponentModel;

namespace AssetStudio.Editor
{
  public class UIBrowseFileEditor : System.Drawing.Design.UITypeEditor
  {
    public virtual string Filter
    {
      get
      {
        return "All Files|*.*||";
      }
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

      OpenFileDialog      openFile = new OpenFileDialog();

      string              oldFile = (string)value;

      openFile.Filter = Filter;
      openFile.FileName = System.IO.Path.GetFileName( oldFile );
      if ( ( oldFile == null )
      ||   ( oldFile.Length == 0 ) )
      {
        openFile.InitialDirectory = project.BasePath;
      }
      else
      {
        openFile.InitialDirectory = System.IO.Path.GetDirectoryName( System.IO.Path.Combine( project.BasePath, (string)value ) );
      }
      openFile.CheckFileExists = false;

      if ( openFile.ShowDialog() == DialogResult.OK )
      {
        string    NewFilename = openFile.FileName;

        NewFilename = GR.Path.RelativePathTo( project.BasePath, true, NewFilename, false );
        NewFilename = NewFilename.Replace( '\\', '/' );
        return NewFilename;
      }
      return value;
    }
  }

}
