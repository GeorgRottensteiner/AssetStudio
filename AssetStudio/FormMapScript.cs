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
  public partial class FormMapScript : Form
  {
    private GR.Collections.Map<string,string>   Scripts = null;
    private AssetProject Project = null;



    public FormMapScript( GR.Collections.Map<string,string> Scripts, AssetProject Project )
    {
      this.Scripts = Scripts;
      this.Project = Project;
      InitializeComponent();

      foreach( string scriptName in Scripts.Keys )
      {
        comboScripts.Items.Add( scriptName );
      }
    }



    private void comboScripts_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( comboScripts.SelectedIndex == -1 )
      {
        btnRemove.Enabled = false;
        return;
      }
      btnRemove.Enabled = true;
      editScript.Enabled = true;
      editScript.Text = Scripts[(string)comboScripts.SelectedItem];
    }



    private void editScript_TextChanged( object sender, EventArgs e )
    {
      if ( comboScripts.SelectedIndex == -1 )
      {
        return;
      }
      if ( Scripts[(string)comboScripts.SelectedItem] != editScript.Text )
      {
        Scripts[(string)comboScripts.SelectedItem] = editScript.Text;
        Project.Modified = true;
      }
    }



    private void btnAdd_Click( object sender, EventArgs e )
    {
      Scripts.Add( editScriptName.Text, "" );
      comboScripts.Items.Add( editScriptName.Text );
      Project.Modified = true;
    }



    private void btnRemove_Click( object sender, EventArgs e )
    {
      if ( comboScripts.SelectedIndex == -1 )
      {
        return;
      }
      string    scriptName = (string)comboScripts.SelectedItem;
      if ( MessageBox.Show( "Really delete script " + scriptName + "?", "Delete script?", MessageBoxButtons.YesNo ) != System.Windows.Forms.DialogResult.Yes )
      {
        return;
      }
      Scripts.Remove( scriptName );
      comboScripts.Items.Remove( scriptName );
      Project.Modified = true;
    }
  }
}
