using AssetStudio.AssetProps;
using AssetStudio.PropertyGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class UIImageFilesEditor : UIUseModalFormEditor
  {
    protected override ModalForm CreateModalForm( AssetProject project, object value, object tag )
    {
      return new MipMapListEditor( project, value, tag );
    }



  }

}
