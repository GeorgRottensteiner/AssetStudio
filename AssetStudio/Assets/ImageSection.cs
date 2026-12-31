using System;
using System.Collections.Generic;
using System.Text;
using Xtreme;

namespace AssetStudio.Assets
{
  public class ImageSection : Item
  {
    public Xtreme.XMTextureSection    Section = new Xtreme.XMTextureSection();

    public string             AssetImageName = "";
    public Image              AssetImage = null;

    public ImageSection()
    {
      CanZoom = true;
      m_Type = AssetType.IMAGE_SECTION;
      m_DisplayType = AssetDisplayType.ACCELLERATED;
    }



    public System.Drawing.Rectangle Bounds()
    {
      System.Drawing.Rectangle rect = new System.Drawing.Rectangle( 0, 0, Section.m_Width, Section.m_Height );

      if ( ( ( Section.m_Flags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) == (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 )
      ||   ( ( Section.m_Flags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) == (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_90 ) )
      {
        int Temp = rect.Width;
        rect.Width = rect.Height;
        rect.Height = Temp;
      }

      if ( ( Section.m_Flags & (uint)Xtreme.XMTextureSection.Flags.TSF_HCENTER ) > 0 )
      {
        rect.X -= rect.Width / 2;
      }
      if ( ( Section.m_Flags & (uint)Xtreme.XMTextureSection.Flags.TSF_VCENTER ) > 0 )
      {
        rect.Y -= rect.Height / 2;
      }
      if ( ( Section.m_Flags & (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM ) > 0 )
      {
        rect.Y -= rect.Height - 1;
      }
      if ( ( Section.m_Flags & (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT ) > 0 )
      {
        rect.X -= rect.Width - 1;
      }
      return rect;
    }



    public override void Display( RenderContext Context, int X, int Y, Xtreme.XMMatrix MatrixParent )
    {
      uint sectionFlags = Section.m_Flags;
      sectionFlags &= ~(uint)( Xtreme.XMTextureSection.Flags.TSF_HCENTER | Xtreme.XMTextureSection.Flags.TSF_VCENTER | Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM | Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT );
      Display( Context, X, Y, sectionFlags, MatrixParent, true );
    }



    public void Display( RenderContext Context, int X, int Y, uint AlternativeFlags, Xtreme.XMMatrix MatrixParent )
    {
      Display( Context, X, Y, AlternativeFlags, MatrixParent, true );
    }



    public void Display( RenderContext Context, int X, int Y, uint AlternativeFlags, Xtreme.XMMatrix MatrixParent, bool AutoOffset )
    {
      if ( AssetImage != null )
      {
        Context.Renderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );
        Context.Renderer.SetTexture( 0, AssetImage.Texture );

        uint    sectionFlags = AlternativeFlags;
        if ( sectionFlags == uint.MaxValue )
        {
          sectionFlags = Section.m_Flags;
        }

        // Flags
        int   DisplayWidth = Section.m_Width;
        int   DisplayHeight = Section.m_Height;
        int   DisplayX = X;
        int   DisplayY = Y;

        /*
        if ( ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) == (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 )
        ||   ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) == (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_90 ) )
        {
          int Temp = DisplayWidth;
          DisplayWidth = DisplayHeight;
          DisplayHeight = Temp;
        }*/

        if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_HCENTER ) > 0 )
        {
          DisplayX -= DisplayWidth / 2;
        }
        if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_VCENTER ) > 0 )
        {
          DisplayY -= DisplayHeight / 2;
        }
        if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM ) > 0 )
        {
          DisplayY -= DisplayHeight - 1;
        }
        if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT ) > 0 )
        {
          DisplayX -= DisplayWidth - 1;
        }

        uint  flags = Section.m_Flags;
        flags &= ~(uint)( Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM | Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT | Xtreme.XMTextureSection.Flags.TSF_CENTERED );

        if ( Section.m_pTexture != null )
        {
          Context.Renderer.RenderTextureSection2d( DisplayX * 1024 / Context.RenderZoomBy1024, DisplayY * 1024 / Context.RenderZoomBy1024, Section, 0xffffffff, DisplayWidth * 1024 / Context.RenderZoomBy1024, DisplayHeight * 1024 / Context.RenderZoomBy1024, flags );
        }
      }
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      // <ImageSection Image="GUI.Back" X="0" Y="0" W="256" H="256" Flags="0" Name="GUI.Back" />
      AssetImageName = elementAsset.Attribute( "Image" );
      Section.m_XOffset = GR.Convert.ToI32( elementAsset.Attribute( "X" ) );
      Section.m_YOffset = GR.Convert.ToI32( elementAsset.Attribute( "Y" ) );
      Section.m_Width = GR.Convert.ToI32( elementAsset.Attribute( "W" ) );
      Section.m_Height = GR.Convert.ToI32( elementAsset.Attribute( "H" ) );
      Section.m_Flags = GR.Convert.ToU32( elementAsset.Attribute( "Flags" ) );

      AssetImage = (Assets.Image)Project.FindAsset( AssetType.IMAGE, AssetImageName );
      if ( AssetImage != null )
      {
        Section.m_pTexture = AssetImage.Texture;
      }
      return true;
    }



    public override GR.Strings.XMLElement ToXML()
    {
      // <ImageSection Image="GUI.Back" X="0" Y="0" W="256" H="256" Flags="0" Name="GUI.Back" />
      GR.Strings.XMLElement   xmlImage = new GR.Strings.XMLElement( "ImageSection" );

      xmlImage.AddAttribute( "X", Section.m_XOffset.ToString() );
      xmlImage.AddAttribute( "Y", Section.m_YOffset.ToString() );
      xmlImage.AddAttribute( "W", Section.m_Width.ToString() );
      xmlImage.AddAttribute( "H", Section.m_Height.ToString() );
      xmlImage.AddAttribute( "Flags", Section.m_Flags.ToString() );
      xmlImage.AddAttribute( "Image", AssetImageName );
      xmlImage.AddAttribute( "Name", Name );

      return xmlImage;
    }



    public override GR.Image.MemoryImage GenerateDisplayImage()
    {
      AssetImage = (Assets.Image)Project.FindAsset( AssetType.IMAGE, AssetImageName );
      if ( ( AssetImage == null )
      ||   ( AssetImage.EditorImage == null ) )
      {
        return null;
      }
      return (GR.Image.MemoryImage)AssetImage.EditorImage.GetImage( Section.m_XOffset, Section.m_YOffset, Section.m_Width, Section.m_Height );
    }



    public override bool LoadResource( XMRenderer Renderer )
    {
      AssetImage = (Assets.Image)Project.FindAsset( AssetType.IMAGE, AssetImageName );
      if ( AssetImage != null )
      {
        Section.m_pTexture = AssetImage.Texture;
      }
      else
      {
        Section.m_pTexture = null;
      }
      return base.LoadResource( Renderer );
    }



  }
}
