using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class ModalForm : Form
  {
    public virtual object SelectedValue
    {
      get;
      set;
    }
  }

  public class UIUseModalFormEditor : System.Drawing.Design.UITypeEditor
  {
    public override System.Drawing.Design.UITypeEditorEditStyle GetEditStyle( ITypeDescriptorContext context )
    {
      if ( context != null )
      {
        return System.Drawing.Design.UITypeEditorEditStyle.DropDown;
      }
      return System.Drawing.Design.UITypeEditorEditStyle.None;
    }

    protected virtual ModalForm CreateModalForm( AssetProject project, object value, object tag )
    {
      return null;
    }

    [RefreshProperties( RefreshProperties.All )]
    public override object EditValue( ITypeDescriptorContext context, IServiceProvider provider, object value )
    {
      if ( context == null || provider == null || context.Instance == null )
      {
        return base.EditValue( provider, value );
      }

      AssetProject  project = (AssetProject)( ( (Flobbster.Windows.Forms.PropertyTable)context.Instance ).UserData );

      ModalForm     form = CreateModalForm( project, value, ( (Flobbster.Windows.Forms.PropertyTable)context.Instance ).EditingObject );

      form.Tag = ( (Flobbster.Windows.Forms.PropertyTable)context.Instance ).EditingObject;
      if ( form.ShowDialog() == DialogResult.OK )
      {
        return form.SelectedValue;
      }
      return value;
    }
  }
}
