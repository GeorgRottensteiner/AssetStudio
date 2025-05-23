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
    public partial class SoundProps : AssetPropsBase
    {
      public Assets.Sound           m_Sound = null;

      public bool                   m_ModifyingNow = false;

      public SoundProps( Assets.Sound Sound )
      {
        m_Sound   = Sound;
        m_Project = Sound.Project;
        InitializeComponent();
      }

      public override void RefreshProperties( AssetStudio.Assets.Item Asset )
      {
        m_Sound = (Assets.Sound)Asset;

        labelSoundFile.Text = m_Sound.Filename;
      }

      private void btnPlay_Click( object sender, EventArgs e )
      {
        string    soundFile = m_Sound.Filename;
        if ( ( soundFile == null )
        ||   ( soundFile.Length == 0 ) )
        {
          return;
        }
        System.Media.SoundPlayer player = new System.Media.SoundPlayer( System.IO.Path.GetFullPath( System.IO.Path.Combine( m_Project.BasePath, soundFile ) ) );

        try
        {
          player.Play();
        }
        catch ( Exception )
        {
        }
        player.Dispose();
      }

      private void btnBrowse_Click( object sender, EventArgs e )
      {
        OpenFileDialog      openFile = new OpenFileDialog();

        string              oldFile = m_Sound.Filename;

        openFile.Filter = "Sound Files|*.wav|All Files|*.*";
        openFile.FileName = System.IO.Path.GetFileName( oldFile );
        if ( ( oldFile == null )
        || ( oldFile.Length == 0 ) )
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
          m_Sound.Filename = NewFilename;
          labelSoundFile.Text = NewFilename;
        }
      }
    }
  }
}
