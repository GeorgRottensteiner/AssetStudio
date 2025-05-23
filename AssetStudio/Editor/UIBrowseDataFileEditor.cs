using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIBrowseDataFileEditor : UIBrowseFileEditor
  {
    public override string Filter
    {
      get
      {
        return "Data Files|*.dat|All Files|*.*";
      }
    }
  }

}
