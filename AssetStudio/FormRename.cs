using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  public partial class FormRename : Form
  {
    private Assets.Item  m_Asset = null;
    private AssetProject      m_Project = null;
    private string            m_NewName = "";

    public FormRename( AssetProject Project, Assets.Item AItem )
    {
      m_Asset   = AItem;
      m_Project = Project;

      InitializeComponent();

      if ( AItem == null )
      {
        editCurrentName.Text = Project.Name;
      }
      else
      {
        editCurrentName.Text = AItem.Name;
      }

      editNewName.Text = editCurrentName.Text;
      
    }

    private void btnOK_Click( object sender, EventArgs e )
    {
      m_NewName = editNewName.Text;
      DialogResult = DialogResult.OK;
      Close();
    }

    private void editNewName_TextChanged( object sender, EventArgs e )
    {
      if ( ( m_Asset != null )
      && ( editNewName.Text != m_Asset.Name ) )
      {
        btnOK.Enabled = !m_Project.IsNameInUse( m_Asset.Type, editNewName.Text );
      }
      else
      {
        btnOK.Enabled = true;
      }
    }

    public string RenamedName
    {
      get
      {
        return m_NewName;
      }
    }

    private void FormRename_Load( object sender, EventArgs e )
    {
      editNewName.SelectAll();
      ActiveControl = editNewName;
    }
  }
}
