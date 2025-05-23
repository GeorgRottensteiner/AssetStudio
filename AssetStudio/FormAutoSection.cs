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
  public partial class FormAutoSection : Form
  {
    public int OffsetX;
    public int OffsetY;
    public int SourceWidth;
    public int SourceHeight;
    public int SectionWidth;
    public int SectionHeight;
    public Assets.Image Image;
    public string AssetPrefix;

    private AssetProject m_Project = null;


    public FormAutoSection( AssetProject Project, Assets.Image Image )
    {
      m_Project = Project;
      this.Image = Image;

      InitializeComponent();

      AssetPrefix = "NewSection.";
      OffsetX = 0;
      OffsetY = 0;
      SourceWidth = 256;
      SourceHeight = 256;
      SectionWidth = 32;
      SectionHeight = 32;

      editOffsetX.Text = OffsetX.ToString();
      editOffsetY.Text = OffsetY.ToString();
      editWidth.Text = SourceWidth.ToString();
      editHeight.Text = SourceHeight.ToString();
      editSectionWidth.Text = SectionWidth.ToString();
      editSectionHeight.Text = SectionHeight.ToString();
      editAssetPrefix.Text = AssetPrefix;

      CheckValues();
    }



    private void CheckValues()
    {
      bool    enableOK = true;

      if ( ( SectionWidth <= 0 )
      ||   ( SectionHeight <= 0 )
      ||   ( m_Project.IsNameInUse( Image.Type, AssetPrefix ) ) )
      {
        enableOK = false;
      }
      btnOK.Enabled = enableOK;
    }



    private void editOffsetX_TextChanged( object sender, EventArgs e )
    {
      OffsetX = GR.Convert.ToI32( editOffsetX.Text );
      CheckValues();
    }



    private void editOffsetY_TextChanged( object sender, EventArgs e )
    {
      OffsetY = GR.Convert.ToI32( editOffsetX.Text );
      CheckValues();
    }



    private void editWidth_TextChanged( object sender, EventArgs e )
    {
      SourceWidth = GR.Convert.ToI32( editWidth.Text );
      CheckValues();
    }



    private void editHeight_TextChanged( object sender, EventArgs e )
    {
      SourceHeight = GR.Convert.ToI32( editHeight.Text );
      CheckValues();
    }



    private void editSectionWidth_TextChanged( object sender, EventArgs e )
    {
      SectionWidth = GR.Convert.ToI32( editSectionWidth.Text );
      CheckValues();
    }



    private void editSectionHeight_TextChanged( object sender, EventArgs e )
    {
      SectionHeight = GR.Convert.ToI32( editSectionHeight.Text );
      CheckValues();
    }



    private void editAssetPrefix_TextChanged( object sender, EventArgs e )
    {
      AssetPrefix = editAssetPrefix.Text;
      CheckValues();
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
  }
}
