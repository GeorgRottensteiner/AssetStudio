using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIBrowseMeshFileEditor : UIBrowseFileEditor
  {
    public override string Filter
    {
      get
      {
        return "Mesh Files|*.t3d|All Files|*.*";
      }
    }
  }

}
