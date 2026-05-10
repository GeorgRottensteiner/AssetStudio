using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.AssetProps
{
  public partial class FontProps : AssetPropsGrid
  {
    public Assets.Font      m_Font = null;

    public FontProps( Assets.Font Font )
    {
      m_Font = Font;
    }



    protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
    {
      m_Font = (Assets.Font)Asset;

      customPropertyGrid.AddProperty( "Filename",
                                      m_Font.Filename,
                                      "General",
                                      "Choose a font file",
                                      PropertyGrid.PropertyType.Custom, 
                                      new Editor.UIBrowseImageFileEditor(),
                                      m_Font );
      customPropertyGrid.AddProperty( "ColorKey",
                                      System.Drawing.Color.FromArgb( (int)m_Font.Colorkey ),
                                      "Colors",
                                      "Transparent color",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIColorEditor() );

      string alphaType = "No Alpha";
      if ( ( (uint)m_Font.LoadFlags & (uint)Xtreme.FontLoadFlags.FLF_ALPHA_FULL ) != 0 )
      {
        alphaType = "Alpha Byte";
      }
      else if ( ( (uint)m_Font.LoadFlags & (uint)Xtreme.FontLoadFlags.FLF_ALPHA_BIT ) != 0 )
      {
        alphaType = "Alpha Bit";
      }
      customPropertyGrid.AddProperty( "Alpha Type",
                                      alphaType, 
                                      "General",
                                      "Choose a alpha type",
                                      PropertyGrid.PropertyType.Custom, 
                                      new Editor.UIBrowseFontAlphaEditor(),
                                      m_Font );

      string fontType = "General Font Format";
      if ( ( (uint)m_Font.LoadFlags & (uint)Xtreme.FontLoadFlags.FLF_SQUARED_ONE_FONT ) != 0 )
      {
        fontType = "Squared Font (1 Font)";
      }
      else if ( ( (uint)m_Font.LoadFlags & (uint)Xtreme.FontLoadFlags.FLF_SQUARED ) != 0 )
      {
        fontType = "Squared Font (2 Fonts)";
      }
      customPropertyGrid.AddProperty( "Font Type",
                                      fontType,
                                      "General",
                                      "Choose a font type",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseFontTypeEditor(),
                                      m_Font );
    }



    public override void OnChangeValue( AssetPropsContext context, object newValue )
    {
      if ( context.Property.Name == "Filename" )
      {
        if ( newValue != null )
        {
          m_Font.Filename = (string)newValue;
          m_Font.ReloadResource( m_Renderer );
          m_Font.Invalidate();
        }
      }
      else if ( context.Property.Name == "ColorKey" )
      {
        if ( newValue != null )
        {
          var color = (System.Drawing.Color)newValue;
          m_Font.Colorkey = (uint)color.ToArgb();
          m_Font.ReloadResource( m_Renderer );
          m_Font.Invalidate();
        }
      }
      else if ( context.Property.Name == "Font Type" )
      {
        if ( newValue != null )
        {
          string    fontType = (string)newValue;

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
      else if ( context.Property.Name == "Alpha Type" )
      {
        if ( newValue != null )
        {
          string    alphaType = (string)newValue;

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
