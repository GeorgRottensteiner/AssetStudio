using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  public partial class FormTilesetImportImageSets : Form
  {
    public string AssetPrefix;

    private AssetProject m_Project = null;


    public FormTilesetImportImageSets( AssetProject Project )
    {
      m_Project = Project;

      InitializeComponent();

      var prefixes = new GR.Collections.Set<string>();
      foreach ( var entry in Project.Items[AssetType.IMAGE_SECTION].Assets.Keys )
      {
        int   dotPos = entry.LastIndexOf( '.' );
        if ( dotPos == -1 )
        {
          continue;
        }
        if ( int.TryParse( entry.Substring( dotPos + 1 ), out int dummy ) )
        {
          prefixes.Add( entry.Substring( 0, dotPos ) );
        }
      }

      comboPrefixes.Items.AddRange( prefixes.ToArray() );

      if ( comboPrefixes.Items.Count > 0 )
      {
        comboPrefixes.SelectedIndex = 0;
      }
      CheckValues();
    }



    private void CheckValues()
    {
      bool    enableOK = ( comboPrefixes.SelectedIndex != -1 );

      btnOK.Enabled = enableOK;
    }



    private void btnOK_Click( object sender, EventArgs e )
    {
      DialogResult = DialogResult.OK;
      Close();
    }



    private void btnCancel_Click( object sender, EventArgs e )
    {
      DialogResult = DialogResult.Cancel;
      Close();
    }



    private void comboPrefixes_SelectedIndexChanged( object sender, EventArgs e )
    {
      CheckValues();
      AssetPrefix = comboPrefixes.SelectedItem.ToString();
    }



  }
}
