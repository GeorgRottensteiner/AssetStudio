using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  public partial class FormExtraData : Form
  {
    private AssetStudio.Assets.MapContent.ExtraData   ExtraData = null;
    private AssetStudio.AssetProject Project = null;

    public FormExtraData( AssetStudio.AssetProject Project, AssetStudio.Assets.MapContent.ExtraData ExtraData )
    {
      this.Project = Project;
      this.ExtraData = ExtraData;

      InitializeComponent();

      foreach ( Assets.MapContent.ExtraData.Type type in System.Enum.GetValues( typeof( Assets.MapContent.ExtraData.Type ) ) )
      {
        comboExtraDataType.Items.Add( type );
      }
      comboExtraDataType.SelectedItem = ExtraData.ExtraDataType;

      editParam1.Text = ExtraData.Param1.ToString();
      editParam2.Text = ExtraData.Param2.ToString();
      editParam3.Text = ExtraData.Param3.ToString();
      editParam4.Text = ExtraData.Param4.ToString();
      editStringParam.Text = ExtraData.Param;
    }



    private void editParam1_TextChanged( object sender, EventArgs e )
    {
      int     newVal = GR.Convert.ToI32( editParam1.Text );
      if ( newVal != ExtraData.Param1 )
      {
        ExtraData.Param1 = newVal;
        Project.Modified = true;
      }
    }



    private void editParam2_TextChanged( object sender, EventArgs e )
    {
      int     newVal = GR.Convert.ToI32( editParam2.Text );
      if ( newVal != ExtraData.Param2 )
      {
        ExtraData.Param2 = newVal;
        Project.Modified = true;
      }
    }



    private void editParam3_TextChanged( object sender, EventArgs e )
    {
      int     newVal = GR.Convert.ToI32( editParam3.Text );
      if ( newVal != ExtraData.Param3 )
      {
        ExtraData.Param3 = newVal;
        Project.Modified = true;
      }
    }



    private void editParam4_TextChanged( object sender, EventArgs e )
    {
      int     newVal = GR.Convert.ToI32( editParam4.Text );
      if ( newVal != ExtraData.Param4 )
      {
        ExtraData.Param4 = newVal;
        Project.Modified = true;
      }
    }



    private void editStringParam_TextChanged( object sender, EventArgs e )
    {
      if ( editStringParam.Text != ExtraData.Param )
      {
        ExtraData.Param = editStringParam.Text;
        Project.Modified = true;
      }
    }



    private void comboExtraDataType_SelectedIndexChanged( object sender, EventArgs e )
    {
      Assets.MapContent.ExtraData.Type type = (AssetStudio.Assets.MapContent.ExtraData.Type)comboExtraDataType.SelectedItem;

      if ( type != ExtraData.ExtraDataType )
      {
        ExtraData.ExtraDataType = type;
        Project.Modified = true;
      }
    }

  }
}
