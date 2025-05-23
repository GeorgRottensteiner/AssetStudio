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
    public partial class ValueTableProps : AssetPropsBase
    {
      public Assets.ValueTable      m_ValueTable = null;

      public bool                   m_ModifyingNow = false;



      public ValueTableProps( Assets.ValueTable Object )
      {
        m_ValueTable = Object;
        m_Project = Object.Project;
        InitializeComponent();
      }



      public override void RefreshProperties( AssetStudio.Assets.Item Asset )
      {
        m_ValueTable = (Assets.ValueTable)Asset;

        listParameter.Items.Clear();

        foreach ( string value in m_ValueTable.Values )
        {
          ListViewItem    item = new ListViewItem();

          item.Text = value;
          listParameter.Items.Add( item );
        }
      }



      private void btnAddParam_Click( object sender, EventArgs e )
      {
        m_ValueTable.Values.Add( editParamValue.Text );

        ListViewItem item = new ListViewItem();

        item.Text = editParamValue.Text;
        listParameter.Items.Add( item );

        m_ValueTable.Modified = true;
        m_ValueTable.Invalidate();
      }



      private void btnRemoveParam_Click( object sender, EventArgs e )
      {
        if ( listParameter.SelectedItems.Count != 0 )
        {
          foreach ( ListViewItem item in listParameter.SelectedItems )
          {
            m_ValueTable.Values.Remove( item.Text );
            listParameter.Items.Remove( item );
            m_ValueTable.Modified = true;
          }
          m_ValueTable.Invalidate();
        }
      }



      private void listParameters_SelectedIndexChanged( object sender, EventArgs e )
      {
        btnRemoveParam.Enabled = ( listParameter.SelectedItems.Count != 0 );
        if ( listParameter.SelectedItems.Count != 0 )
        {
          editParamValue.Text = listParameter.SelectedItems[0].Text;
          btnUp.Enabled = ( listParameter.SelectedIndices[0] > 0 );
          btnDown.Enabled = ( listParameter.SelectedIndices[0] + 1 <= listParameter.Items.Count );
        }
        else
        {
          btnUp.Enabled = false;
          btnDown.Enabled = false;
        }
      }



      private void btnUp_Click( object sender, EventArgs e )
      {
        if ( listParameter.SelectedIndices.Count == 0 )
        {
          return;
        }
        int     index = listParameter.SelectedIndices[0];
        if ( index == 0 )
        {
          return;
        }
        string    temp = m_ValueTable.Values[index - 1];
        m_ValueTable.Values[index - 1] = m_ValueTable.Values[index];
        m_ValueTable.Values[index] = temp;

        listParameter.Items[index].Text = m_ValueTable.Values[index];
        listParameter.Items[index - 1].Text = m_ValueTable.Values[index - 1];
        listParameter.SelectedIndices.Clear();
        listParameter.SelectedIndices.Add( index - 1 );
        m_ValueTable.Modified = true;
      }



      private void btnDown_Click( object sender, EventArgs e )
      {
        if ( listParameter.SelectedIndices.Count == 0 )
        {
          return;
        }
        int index = listParameter.SelectedIndices[0];
        if ( index + 1 >= listParameter.Items.Count )
        {
          return;
        }
        string temp = m_ValueTable.Values[index + 1];
        m_ValueTable.Values[index + 1] = m_ValueTable.Values[index];
        m_ValueTable.Values[index] = temp;

        listParameter.Items[index].Text = m_ValueTable.Values[index];
        listParameter.Items[index + 1].Text = m_ValueTable.Values[index + 1];
        listParameter.SelectedIndices.Clear();
        listParameter.SelectedIndices.Add( index + 1 );
        m_ValueTable.Modified = true;
      }



      private void editParamValue_TextChanged( object sender, EventArgs e )
      {
        if ( listParameter.SelectedIndices.Count == 0 )
        {
          return;
        }
        m_ValueTable.Values[listParameter.SelectedIndices[0]] = editParamValue.Text;
        listParameter.Items[listParameter.SelectedIndices[0]].Text = m_ValueTable.Values[listParameter.SelectedIndices[0]];
        m_ValueTable.Modified = true;
      }

    }
  }
}
