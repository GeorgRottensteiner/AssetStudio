using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.Editor
{
  public class UIBrowseAssetImageEditor : UIBrowseAssetEditor
  {
    protected override AssetType Type
    {
      get
      {
        return AssetType.IMAGE;
      }
    }
  }

}
