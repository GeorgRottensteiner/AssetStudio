using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    public partial class ParameterTableProps : AssetPropsBase
    {
      public Assets.ParameterTable  m_Template = null;

      public bool                   m_ModifyingNow = false;



      public ParameterTableProps( Assets.ParameterTable Object )
      {
        m_Template = Object;
        m_Project = Object.Project;
        InitializeComponent();
      }



      public override void RefreshProperties( AssetStudio.Assets.Item Asset )
      {
        m_Template = (Assets.ParameterTable)Asset;

        listParameter.Items.Clear();

        foreach ( System.Collections.Generic.KeyValuePair<string,string> parameter in m_Template.Values )
        {
          ListViewItem    item = new ListViewItem();

          item.Text = parameter.Key;
          item.SubItems.Add( parameter.Value );

          listParameter.Items.Add( item );
        }
      }



      private void btnAddParam_Click( object sender, EventArgs e )
      {
        if ( m_Template.Values.ContainsKey( editParamName.Text ) )
        {
          m_Template.Values[editParamName.Text] = editParamValue.Text;

          foreach ( ListViewItem item in listParameter.Items )
          {
            if ( item.Text == editParamName.Text )
            {
              item.SubItems[1].Text = editParamValue.Text;
            }
          }
        }
        else
        {
          m_Template.Values.Add( editParamName.Text, editParamValue.Text );

          ListViewItem item = new ListViewItem();

          item.Text = editParamName.Text;
          item.SubItems.Add( editParamValue.Text );

          listParameter.Items.Add( item );
        }
        m_Template.Modified = true;
        m_Template.Invalidate();
      }



      private void btnRemoveParam_Click( object sender, EventArgs e )
      {
        if ( listParameter.SelectedItems.Count != 0 )
        {
          foreach ( ListViewItem item in listParameter.SelectedItems )
          {
            m_Template.Values.Remove( item.Text );
            listParameter.Items.Remove( item );
            m_Template.Modified = true;
          }
          m_Template.Invalidate();
        }
      }



      private void listParameters_SelectedIndexChanged( object sender, EventArgs e )
      {
        btnRemoveParam.Enabled = ( listParameter.SelectedItems.Count != 0 );
        if ( listParameter.SelectedItems.Count != 0 )
        {
          editParamName.Text = listParameter.SelectedItems[0].Text;
          editParamValue.Text = listParameter.SelectedItems[0].SubItems[1].Text;
        }
      }

    }
  }
}
