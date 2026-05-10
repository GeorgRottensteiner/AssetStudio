using AssetStudio.AssetProps;
using AssetStudio.PropertyGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIBrowseFolderEditor : PropertyEditorBase
  {
    protected AssetPropsContext           _context = null;



    public override object EditValue( CustomPropertyGrid.CustomPropertyGridStartEditorEventArgs args )
    {
      _context = (AssetPropsContext)args.Tag;

      AssetProject  project = _context.Project;

      System.Windows.Forms.FolderBrowserDialog browse = new System.Windows.Forms.FolderBrowserDialog();

      browse.ShowNewFolderButton = false;
      browse.Description = "Please select a folder";
      browse.RootFolder = System.Environment.SpecialFolder.Desktop;
      browse.SelectedPath = project.BasePath;
      if ( browse.ShowDialog() == DialogResult.OK )
      {
        return browse.SelectedPath;
      }
      return args.Property.Value;
    }
  }

}
