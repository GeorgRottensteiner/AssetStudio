using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  public partial class FormChooseAsset : Form
  {
    public AssetType    m_AssetType = AssetType.UNKNOWN;

    private class AssetDesc
    {
      public AssetType    Type = AssetType.UNKNOWN;
      public string       Desc = "";

      public AssetDesc( AssetType Type, string Desc )
      {
        this.Type = Type;
        this.Desc = Desc;
      }

      public override string ToString()
      {
        return Desc;
      }
    };

    public AssetType Asset
    {
      get
      {
        return m_AssetType;
      }
    }



    public FormChooseAsset()
    {
      InitializeComponent();

      foreach ( AssetType type in Enum.GetValues( typeof( AssetType ) ) )
      {
        if ( type != AssetType.UNKNOWN )
        {
          comboAssetTypes.Items.Add( new AssetDesc( type, FormAssetStudio.GetEnumDescription( type ) ) );
        }
      }
      comboAssetTypes.SelectedIndex = 0;
    }



    private void btnOK_Click( object sender, EventArgs e )
    {
      DialogResult = DialogResult.OK;
      m_AssetType = ( (AssetDesc)comboAssetTypes.SelectedItem ).Type;
      Close();
    }



  }
}
