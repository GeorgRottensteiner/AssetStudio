using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace AssetStudio
{
  namespace AssetProps
  {
    public partial class OldSoundProps : AssetPropsGrid
    {
      public Assets.Sound     m_Sound = null;

      public OldSoundProps( Assets.Sound Sound )
      {
        m_Sound = Sound;
        m_Bag.UserData = Sound.m_Project;
      }

      protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
      {
        m_Sound = (Assets.Sound)Asset;

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Filename",
                                                                        typeof( Editor.UIBrowseSoundFileEditor ),
                                                                        "General",
                                                                        "Choose a sound file",
                                                                        m_Sound.Filename,
                                                                        typeof( Editor.UIBrowseSoundFileEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        m_Sound ) );

        m_Bag["Filename"] = m_Sound.Filename;
      }


      [DllImport( "WinMM.dll" )]
      public static extern bool PlaySound( string fname, int Mod, int flag );

      protected override void OnSetValue( object sender, Flobbster.Windows.Forms.PropertySpecEventArgs e )
      {
        if ( e.Property.Name == "Filename" )
        {
          if ( e.Value != null )
          {
            m_Sound.Filename = (string)e.Value;
          }
        }
      }

      private void btnPlay_Click( object sender, EventArgs e )
      {
        PlaySound( System.IO.Path.Combine( m_Project.BasePath, m_Sound.Filename ), 0, 0x00020001 );
      }
    }
  }
}
