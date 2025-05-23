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
    public partial class FontProps : AssetPropsGrid
    {
      public Assets.Font      m_Font = null;

      public FontProps( Assets.Font Font )
      {
        m_Font = Font;
        m_Bag.UserData = Font.Project;
      }

      protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
      {
        m_Font = (Assets.Font)Asset;

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Filename",
                                                                        typeof( Editor.UIBrowseImageFileEditor ),
                                                                        "General",
                                                                        "Choose a font file",
                                                                        m_Font.Filename,
                                                                        typeof( Editor.UIBrowseImageFileEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        m_Font ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "ColorKey", typeof( String ), "General" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Alpha Type",
                                                                        typeof( Editor.UIBrowseFontAlphaEditor ),
                                                                        "General",
                                                                        "Choose a alpha type",
                                                                        "Alpha Byte",
                                                                        typeof( Editor.UIBrowseFontAlphaEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        m_Font ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Font Type",
                                                                        typeof( Editor.UIBrowseFontTypeEditor ),
                                                                        "General",
                                                                        "Choose a font type",
                                                                        "General Font Format",
                                                                        typeof( Editor.UIBrowseFontTypeEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        m_Font ) );

        m_Bag["Filename"] = m_Font.Filename;
        m_Bag["ColorKey"] = m_Font.Colorkey.ToString( "X8" );
        if ( ( (uint)m_Font.LoadFlags & (uint)Xtreme.FontLoadFlags.FLF_ALPHA_FULL ) != 0 )
        {
          m_Bag["Alpha Type"] = "Alpha Byte";
        }
        else if ( ( (uint)m_Font.LoadFlags & (uint)Xtreme.FontLoadFlags.FLF_ALPHA_BIT ) != 0 )
        {
          m_Bag["Alpha Type"] = "Alpha Bit";
        }
        else
        {
          m_Bag["Alpha Type"] = "No Alpha";
        }
        if ( ( (uint)m_Font.LoadFlags & (uint)Xtreme.FontLoadFlags.FLF_SQUARED_ONE_FONT ) != 0 )
        {
          m_Bag["Font Type"] = "Squared Font (1 Font)";
        }
        else if ( ( (uint)m_Font.LoadFlags & (uint)Xtreme.FontLoadFlags.FLF_SQUARED ) != 0 )
        {
          m_Bag["Font Type"] = "Squared Font (2 Fonts)";
        }
        else
        {
          m_Bag["Font Type"] = "General Font Format";
        }
      }

      protected override void OnSetValue( object sender, Flobbster.Windows.Forms.PropertySpecEventArgs e )
      {
        if ( e.Property.Name == "Filename" )
        {
          if ( e.Value != null )
          {
            m_Font.Filename = (string)e.Value;
            m_Font.ReloadResource( m_Renderer );
            m_Font.Invalidate();
          }
        }
        else if ( e.Property.Name == "ColorKey" )
        {
          if ( e.Value != null )
          {
            m_Font.Colorkey = GR.Convert.ToU32( (string)e.Value, 16 );
            m_Font.ReloadResource( m_Renderer );
            m_Font.Invalidate();
          }
        }
        else if ( e.Property.Name == "Font Type" )
        {
          if ( e.Value != null )
          {
            string    fontType = (string)e.Value;

            m_Font.LoadFlags &= ~( (uint)Xtreme.FontLoadFlags.FLF_SQUARED | (uint)Xtreme.FontLoadFlags.FLF_SQUARED_ONE_FONT );
            if ( fontType == "General Font Format" )
            {
            }
            else if ( fontType == "Squared Font (1 Font)" )
            {
              m_Font.LoadFlags |= (uint)Xtreme.FontLoadFlags.FLF_SQUARED_ONE_FONT;
            }
            else if ( fontType == "Squared Font (2 Fonts)" )
            {
              m_Font.LoadFlags |= (uint)Xtreme.FontLoadFlags.FLF_SQUARED;
            }
            m_Font.ReloadResource( m_Renderer );
            m_Font.Invalidate();
          }
        }
        else if ( e.Property.Name == "Alpha Type" )
        {
          if ( e.Value != null )
          {
            string    alphaType = (string)e.Value;

            m_Font.LoadFlags &= ~( (uint)Xtreme.FontLoadFlags.FLF_ALPHA_BIT | (uint)Xtreme.FontLoadFlags.FLF_ALPHA_FULL );
            if ( alphaType == "No Alpha" )
            {
            }
            else if ( alphaType == "Alpha Bit" )
            {
              m_Font.LoadFlags |= (uint)Xtreme.FontLoadFlags.FLF_ALPHA_BIT;
            }
            else if ( alphaType == "Alpha Byte" )
            {
              m_Font.LoadFlags |= (uint)Xtreme.FontLoadFlags.FLF_ALPHA_FULL;
            }
            m_Font.ReloadResource( m_Renderer );
            m_Font.Invalidate();
          }
        }
      }
    }

  }
}
