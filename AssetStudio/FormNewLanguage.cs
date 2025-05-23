using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  public partial class FormNewLanguage : Form
  {
    private AssetProject      m_Project = null;
    private uint              m_LangID = 0;

    public FormNewLanguage( AssetProject Project )
    {
      m_Project = Project;

      InitializeComponent();


      GR.Generic.Tupel<uint, string>    tupelNeutral = new GR.Generic.Tupel<uint, string>( 0, "Neutral" );
      comboLanguage.Items.Add( tupelNeutral );

      System.Globalization.CultureInfo[] cultures = System.Globalization.CultureInfo.GetCultures( System.Globalization.CultureTypes.NeutralCultures );
      foreach ( System.Globalization.CultureInfo culture in cultures )
      {
        comboLanguage.Items.Add( new GR.Generic.Tupel<uint, string>( (uint)culture.LCID, culture.DisplayName ) );
      }
      comboLanguage.SelectedItem = tupelNeutral;
    }

    private void btnOK_Click( object sender, EventArgs e )
    {
      m_LangID = ( (GR.Generic.Tupel<uint, string>)comboLanguage.SelectedItem ).first;
      DialogResult = DialogResult.OK;
      Close();
    }

    public uint TableLanguage
    {
      get
      {
        return m_LangID;
      }
    }

    public GR.Text.Textbase.TableType TableType
    {
      get
      {
        return (GR.Text.Textbase.TableType)comboLanguage.SelectedItem;
      }
    }
  }
}
