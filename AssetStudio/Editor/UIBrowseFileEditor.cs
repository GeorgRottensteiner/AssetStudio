using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;
using System.ComponentModel;
using AssetStudio.PropertyGrid;
using AssetStudio.AssetProps;

namespace AssetStudio.Editor
{
  public class UIBrowseFileEditor : PropertyEditorBase
  {
    protected AssetPropsContext           _context = null;



    public virtual string Filter
    {
      get
      {
        return "All Files|*.*||";
      }
    }



    public override object EditValue( CustomPropertyGrid.CustomPropertyGridStartEditorEventArgs args )
    {
      _context = (AssetPropsContext)args.Tag;

      OpenFileDialog      openFile = new OpenFileDialog();

      string              oldFile = (string)args.Value;

      openFile.Filter = Filter;
      openFile.FileName = System.IO.Path.GetFileName( oldFile );
      if ( ( oldFile == null )
      ||   ( oldFile.Length == 0 ) )
      {
        openFile.InitialDirectory = _context.Project.BasePath;
      }
      else
      {
        openFile.InitialDirectory = System.IO.Path.GetDirectoryName( System.IO.Path.Combine( _context.Project.BasePath, (string)args.Value ) );
      }
      openFile.CheckFileExists = false;

      if ( openFile.ShowDialog() == DialogResult.OK )
      {
        string    NewFilename = openFile.FileName;

        NewFilename = GR.Path.RelativePathTo( _context.Project.BasePath, true, NewFilename, false );
        NewFilename = NewFilename.Replace( '\\', '/' );
        return NewFilename;
      }
      return args.Value;
    }



  }

}
