using System;
using System.Collections.Generic;
using System.Text;
using Xtreme;

namespace AssetStudio.Assets
{
  public class Animation : Item
  {
    public class Frame
    {
      public int             Length = -1;
      public string          Image = "";
    };

    public List<Frame>  Frames = new List<Frame>();

    public int                currentFrame = 0;
    float                     currentElapsedTime = 0.0f;



    public Animation()
    {
      CanZoom = true;
      m_Type = AssetType.ANIMATION;
      m_DisplayType = AssetDisplayType.ACCELLERATED;
    }



    public override void Display( RenderContext Context, int X, int Y, Xtreme.XMMatrix MatrixParent )
    {
      if ( ( Frames.Count > 0 )
      &&   ( currentFrame < Frames.Count ) )
      {
        Assets.ImageSection sectionItem = (Assets.ImageSection)Project.FindAsset( AssetType.IMAGE_SECTION, Frames[currentFrame].Image );

        if ( sectionItem != null )
        {
          uint    flags = sectionItem.Section.m_Flags;
          flags &= ~(uint)( Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM | Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT | Xtreme.XMTextureSection.Flags.TSF_CENTERED );

          DisplayFrame( sectionItem, Context, X, Y, flags, MatrixParent );
        }
      }
    }



    private void DisplayFrame( ImageSection Section, RenderContext Context, int X, int Y, uint Flags, XMMatrix MatrixParent )
    {
      Context.Renderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );
      Context.Renderer.SetTexture( 0, Section.AssetImage.Texture );

      uint    sectionFlags = Flags;

      // Flags
      int   DisplayWidth = Section.Section.m_Width;
      int   DisplayHeight = Section.Section.m_Height;
      int   DisplayX = X;
      int   DisplayY = Y;

      if ( ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) == (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 )
      ||   ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) == (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_90 ) )
      {
        int Temp = DisplayWidth;
        DisplayWidth = DisplayHeight;
        DisplayHeight = Temp;
      }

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

      uint  flags = sectionFlags;
      flags &= ~(uint)( Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM | Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT | Xtreme.XMTextureSection.Flags.TSF_CENTERED );

      Context.Renderer.RenderTextureSection2d( DisplayX * 1024 / Context.RenderZoomBy1024, DisplayY * 1024 / Context.RenderZoomBy1024, Section.Section, 0xffffffff, DisplayWidth * 1024 / Context.RenderZoomBy1024, DisplayHeight * 1024 / Context.RenderZoomBy1024, flags );
    }



    public void Display( RenderContext Context, int X, int Y, uint AlternativeFlags, Xtreme.XMMatrix MatrixParent )
    {
      if ( ( Frames.Count > 0 )
      &&   ( currentFrame < Frames.Count ) )
      {
        Assets.ImageSection sectionItem = (Assets.ImageSection)Project.FindAsset( AssetType.IMAGE_SECTION, Frames[currentFrame].Image );

        if ( sectionItem != null )
        {
          uint    flags = sectionItem.Section.m_Flags;
          flags &= (uint)( ~( (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM | (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT | (uint)Xtreme.XMTextureSection.Flags.TSF_CENTERED ) );
          if ( AlternativeFlags != uint.MaxValue )
          {
            flags = AlternativeFlags;
          }
          DisplayFrame( sectionItem, Context, X, Y, flags, MatrixParent );
        }
      }
    }



    public Xtreme.XMTextureSection DisplaySection()
    {
      if ( ( Frames.Count > 0 )
      && ( currentFrame < Frames.Count ) )
      {
        Assets.ImageSection sectionItem = (Assets.ImageSection)Project.FindAsset( AssetType.IMAGE_SECTION, Frames[currentFrame].Image );

        if ( sectionItem != null )
        {
          return sectionItem.Section;
        }
      }
      return null;
    }



    /*
    public void DisplayAt( Xtreme.XMRenderer Renderer, int X, int Y, float Angle )
    {
      if ( ( Frames.Count > 0 )
      && ( currentFrame < Frames.Count ) )
      {
        Assets.Item   sectionItem = Project.FindAsset( AssetType.IMAGE_SECTION, Frames[currentFrame].Image );

        if ( sectionItem != null )
        {
          Assets.ImageSection   image = sectionItem as Assets.ImageSection;
          image.Display( Renderer, X, Y, uint.MaxValue, Angle );
        }
      }
    }



    public void DisplayAt( Xtreme.XMRenderer Renderer, int X, int Y )
    {
      if ( ( Frames.Count > 0 )
      &&   ( currentFrame < Frames.Count ) )
      {
        Assets.Item   sectionItem = Project.FindAsset( AssetType.IMAGE_SECTION, Frames[currentFrame].Image );

        if ( sectionItem != null )
        {
          Assets.ImageSection   image = sectionItem as Assets.ImageSection;
          image.Display( Renderer, X, Y );
        }
      }
    }
    */



    public System.Drawing.Rectangle Bounds()
    {
      if ( ( Frames.Count > 0 )
      && ( currentFrame < Frames.Count ) )
      {
        Assets.ImageSection sectionItem = (Assets.ImageSection)Project.FindAsset( AssetType.IMAGE_SECTION, Frames[currentFrame].Image );

        if ( sectionItem != null )
        {
          return sectionItem.Bounds();
        }
      }
      return System.Drawing.Rectangle.Empty;
    }



    public override bool LoadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }



    public override bool UnloadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      foreach ( GR.Strings.XMLElement frame in elementAsset )
      {
        if ( frame.Type == "Frame" )
        {
          Frame   AFrame = new Frame();

          AFrame.Length = GR.Convert.ToI32( frame.Attribute( "Length" ) );
          AFrame.Image  = frame.Attribute( "Section" );

          Frames.Add( AFrame );
        }
      }
      return true;
    }



    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlAnimation = new GR.Strings.XMLElement( "Animation" );

      foreach ( Frame AFrame in Frames )
      {
        GR.Strings.XMLElement xmlFrame = new GR.Strings.XMLElement( "Frame" );
        xmlFrame.AddAttribute( "Section", AFrame.Image );
        xmlFrame.AddAttribute( "Length", AFrame.Length.ToString() );

        xmlAnimation.AddChild( xmlFrame );
      }

      xmlAnimation.AddAttribute( "Type", "Loop" );
      xmlAnimation.AddAttribute( "Name", Name );

      return xmlAnimation;
    }



    public override void Update( float ElapsedTime )
    {
      currentElapsedTime += ElapsedTime;
      if ( Frames.Count > 0 )
      {
        bool    frameChanged = false;

        if ( currentFrame >= Frames.Count )
        {
          currentFrame = 0;
          frameChanged = true;
        }
        if ( ( Frames[currentFrame].Length != -1 )
        &&   ( Frames[currentFrame].Length > 0 ) )
        {
          while ( currentElapsedTime * 1000.0f >= Frames[currentFrame].Length )
          {
            currentElapsedTime -= Frames[currentFrame].Length * 0.001f;
            ++currentFrame;
            if ( currentFrame >= Frames.Count )
            {
              currentFrame = 0;
              if ( ( Frames.Count == 1 )
              &&   ( Frames[0].Length == 0.0f ) )
              {
                break;
              }
            }
            frameChanged = true;
            if ( Frames[currentFrame].Length == -1 )
            {
              break;
            }
          }
        }
        if ( frameChanged )
        {
          Invalidate();
        }
      }
    }

  }
}
