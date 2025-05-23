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
    public partial class ScriptProps : AssetPropsBase
    {
      public Assets.Script          m_Script = null;

      public bool                   m_ModifyingNow = false;

      public ScriptProps( Assets.Script Script )
      {
        m_Script = Script;
        m_Project = Script.Project;
        InitializeComponent();
      }



      public override void RefreshProperties( AssetStudio.Assets.Item Asset )
      {
        m_Script = (Assets.Script)Asset;

        labelSoundFile.Text = m_Script.Filename;
      }



      private void btnBrowse_Click( object sender, EventArgs e )
      {
        OpenFileDialog      openFile = new OpenFileDialog();

        string              oldFile = m_Script.Filename;

        openFile.Filter = "Script Files|*.lua|All Files|*.*";
        openFile.FileName = System.IO.Path.GetFileName( oldFile );
        if ( ( oldFile == null )
        ||   ( oldFile.Length == 0 ) )
        {
          openFile.InitialDirectory = m_Project.BasePath;
        }
        else
        {
          openFile.InitialDirectory = System.IO.Path.GetFullPath( System.IO.Path.Combine( m_Project.BasePath, (string)oldFile ) );
        }
        openFile.CheckFileExists = false;

        if ( openFile.ShowDialog() == DialogResult.OK )
        {
          string    NewFilename = openFile.FileName;

          NewFilename = GR.Path.RelativePathTo( m_Project.BasePath, true, NewFilename, false );
          NewFilename = NewFilename.Replace( '\\', '/' );
          m_Script.Filename = NewFilename;
          labelSoundFile.Text = NewFilename;

          m_Script.LoadFromExternalFile();
        }
      }
    }
  }
}
