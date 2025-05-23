using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIBrowseSoundFileEditor : UIBrowseFileEditor
  {
    public override string Filter
    {
      get
      {
        return "Sound Files|*.wav|All Files|*.*";
      }
    }
  }

}
