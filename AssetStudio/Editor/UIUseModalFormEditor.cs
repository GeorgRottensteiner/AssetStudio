using AssetStudio.AssetProps;
using AssetStudio.PropertyGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class ModalForm : Form
  {
#if NET10_0_OR_GREATER
    [DesignerSerializationVisibility( DesignerSerializationVisibility.Hidden )]
#endif
    public virtual object SelectedValue
    {
      get;
      set;
    }


    public ModalForm()
    {
      //SetTopLevel( false );
    }
  }



  public class UIUseModalFormEditor : PropertyEditorBase
  {
    protected AssetPropsContext           _context = null;



    protected virtual ModalForm CreateModalForm( AssetProject project, object value, object tag )
    {
      return null;
    }



    public override object EditValue( PropertyGrid.CustomPropertyGrid.CustomPropertyGridStartEditorEventArgs args )
    {
      _context = (AssetPropsContext)args.Tag;
      _context.Property = args.Property;

      AssetProject  project = _context.Project;

      ModalForm     form = CreateModalForm( project, args.Value, args.EditedObject );

      form.Tag = args.EditedObject;
      form.TopLevel = true;
      if ( form.ShowDialog() == DialogResult.OK )
      {
        return form.SelectedValue;
      }
      return args.Value;
    }
  }
}
