using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  public partial class FormNewTable : Form
  {
    private AssetProject      m_Project = null;
    private string            m_NewName = "";

    public FormNewTable( AssetProject Project )
    {
      m_Project = Project;

      InitializeComponent();

      comboTableType.Items.Add( GR.Text.Textbase.TableType.SIMPLE_TABLE );
      comboTableType.Items.Add( GR.Text.Textbase.TableType.KEY_TABLE );
      editNewName.Text = "New Table";

      comboTableType.SelectedItem = GR.Text.Textbase.TableType.SIMPLE_TABLE;
    }

    private void btnOK_Click( object sender, EventArgs e )
    {
      m_NewName = editNewName.Text;
      DialogResult = DialogResult.OK;
      Close();
    }

    private void editNewName_TextChanged( object sender, EventArgs e )
    {
      if ( editNewName.Text.Length > 0 )
      {
        btnOK.Enabled = !m_Project.IsNameInUse( AssetStudio.AssetType.TEXT_BASE, editNewName.Text );
      }
      else
      {
        btnOK.Enabled = false;
      }
    }

    public string TableName
    {
      get
      {
        return editNewName.Text;
      }
    }

    public GR.Text.Textbase.TableType TableType
    {
      get
      {
        return (GR.Text.Textbase.TableType)comboTableType.SelectedItem;
      }
    }

    private void FormRename_Load( object sender, EventArgs e )
    {
      editNewName.SelectAll();
      ActiveControl = editNewName;
    }
  }
}
