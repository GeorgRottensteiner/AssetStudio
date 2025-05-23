using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIBrowseImageFileEditor : UIBrowseFileEditor
  {
    public override string Filter
    {
      get
      {
        return "Image Files|*.png;*.igf;*.tga;*.bmp;*.gri|All Files|*.*";
      }
    }
  }

}
