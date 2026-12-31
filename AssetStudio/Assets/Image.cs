using GR.Memory;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Text;



namespace AssetStudio.Assets
{
  public class Image : Item
  {
    public string             Filename = "";
    public Xtreme.XMTexture   Texture = null;
    public UInt32             Colorkey = 0;
    public UInt32             ColorkeyReplacementColor = 0;
    public bool               AsNormalImage = false;
    public List<string>       MipMaps = new List<string>();



    public GR.Image.MemoryImage       EditorImage = null;

    public Image()
    {
      CanZoom = true;
      m_Type = AssetType.IMAGE;
      m_DisplayType = AssetDisplayType.ACCELLERATED;
    }



    public override void Display( RenderContext Context, Xtreme.XMMatrix MatParent )
    {
      if ( Texture != null )
      {
        Context.Renderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );
        Context.Renderer.SetTexture( 0, Texture );

        Context.Renderer.RenderQuad( new GR.Math.Vector( 0.0f, 0.0f, 0.0f ),
                             new GR.Math.Vector( Texture.ImageSourceWidth, 0.0f, 0.0f ),
                             new GR.Math.Vector( 0.0f, Texture.ImageSourceHeight, 0.0f ),
                             new GR.Math.Vector( Texture.ImageSourceWidth, Texture.ImageSourceHeight, 0.0f ),
                             0.0f, 0.0f,
                             1.0f * Texture.ImageSourceWidth / Texture.SurfaceWidth, 0.0f,
                             0.0f, 1.0f * Texture.ImageSourceHeight / Texture.SurfaceHeight,
                             1.0f * Texture.ImageSourceWidth / Texture.SurfaceWidth, 1.0f * Texture.ImageSourceHeight / Texture.SurfaceHeight, 0xffffffff );
        /*
        Renderer.RenderQuad2d( 0, 0, Texture.ImageSourceWidth, Texture.ImageSourceHeight, 
                               0.0f, 0.0f, 
                               1.0f * Texture.ImageSourceWidth / Texture.SurfaceWidth, 0.0f,
                               0.0f, 1.0f * Texture.ImageSourceHeight / Texture.SurfaceHeight,
                               1.0f * Texture.ImageSourceWidth / Texture.SurfaceWidth, 1.0f * Texture.ImageSourceHeight / Texture.SurfaceHeight, 0xffffffff );
         */
      }
    }



    public override bool LoadResource( Xtreme.XMRenderer Renderer )
    {
      Texture = Renderer.LoadTexture( System.IO.Path.Combine( Project.BasePath, Filename ), Colorkey );

      if ( EditorImage != null )
      {
        EditorImage.Clear();
        EditorImage = null;
      }

      try
      {
        if ( System.IO.Path.GetExtension( Filename ).ToUpper() == ".IGF" )
        {
          // my custom image format
          // TODO
          GR.Memory.ByteBuffer    igfFile = GR.IO.File.ReadAllBytes( System.IO.Path.Combine( Project.BasePath, Filename ) );
          if ( igfFile != null )
          {
            byte    igfType       = igfFile.ByteAt( 0 );
            byte    bitsPerPixel  = igfFile.ByteAt( 1 );
            uint    counter       = igfFile.UInt32At( 2 );

            ushort    width   = igfFile.UInt16At( 6 );
            ushort    height  = igfFile.UInt16At( 8 );
            uint      colorKey = igfFile.UInt32At( 10 );
            GR.Drawing.PixelFormat    pixel = GR.Drawing.PixelFormat.Undefined;

            switch ( bitsPerPixel )
            {
              case 1:
                pixel = GR.Drawing.PixelFormat.Format1bppIndexed;
                break;
              case 4:
                pixel = GR.Drawing.PixelFormat.Format4bppIndexed;
                break;
              case 8:
                pixel = GR.Drawing.PixelFormat.Format8bppIndexed;
                break;
              case 15:
                pixel = GR.Drawing.PixelFormat.Format16bppRgb555;
                break;
              case 16:
                pixel = GR.Drawing.PixelFormat.Format16bppRgb565;
                break;
              case 24:
                pixel = GR.Drawing.PixelFormat.Format24bppRgb;
                break;
              case 32:
                pixel = GR.Drawing.PixelFormat.Format32bppArgb;
                break;
              default:
                Debug.Log( "IGF unsupported bit depth " + bitsPerPixel );
                return false;
            }
            EditorImage = new GR.Image.MemoryImage( width, height, pixel );
            EditorImage.SetData( igfFile.SubBuffer( 14 ) );
          }
        }
        else if ( System.IO.Path.GetExtension( Filename ).ToUpper() == ".GRI" )
        {
          // my other custom image format
          GR.Memory.ByteBuffer    griFile = GR.IO.File.ReadAllBytes( System.IO.Path.Combine( Project.BasePath, Filename ) );
          if ( griFile != null )
          {
            GR.IO.FileChunk         chunk = new GR.IO.FileChunk();

            GR.IO.BinaryReader      binReader = new GR.IO.BinaryReader( griFile.MemoryStream() );

            while ( chunk.ReadFromStream( binReader ) )
            {
              var memIn = chunk.MemoryStream();
              var binIn = new GR.IO.BinaryReader( memIn );
              switch ( (AssetStudio.FileChunks)chunk.Type )
              {
                case FileChunks.IMAGE_CONTAINER:
                  {
                    var subChunk = new GR.IO.FileChunk();

                    while ( subChunk.ReadFromStream( binIn ) )
                    {
                      switch ( (AssetStudio.FileChunks)subChunk.Type )
                      {
                        case FileChunks.IMAGE_FRAME:
                          {
                            var memIn2 = subChunk.MemoryStream();
                            var binIn2 = new GR.IO.BinaryReader( memIn2 );

                            var frameChunk = new GR.IO.FileChunk();
                            while ( frameChunk.ReadFromStream( binIn2 ) )
                            {
                              var memIn3 = frameChunk.MemoryReader();

                              switch ( (AssetStudio.FileChunks)frameChunk.Type )
                              {
                                case FileChunks.IMAGE_DATA:
                                  {
                                    int width   = (int)memIn3.ReadUInt32();
                                    int height  = (int)memIn3.ReadUInt32();

                                    GR.Drawing.PixelFormat format = FormatFromGRI( memIn3.ReadUInt32() );

                                    EditorImage = new GR.Image.MemoryImage( width, height, format );

                                    uint   dataSize = (uint)( EditorImage.BytesPerLine * height );

                                    var imageData = new ByteBuffer();
                                    imageData.Reserve( (int)dataSize );

                                    memIn3.ReadBlock( imageData, dataSize );

                                    EditorImage.SetData( imageData );
                                  }
                                  break;
                                case FileChunks.IMAGE_MASK_DATA:
                                  break;
                              }

                            }
                          }
                          break;
                      }
                    }
                  }
                  break;
              }
            }
          }
        }
        else if ( System.IO.Path.GetExtension( Filename ).ToUpper() == ".TGA" )
        {
        }
        else
        {

          System.Drawing.Image     img = System.Drawing.Bitmap.FromFile( System.IO.Path.Combine( Project.BasePath, Filename ) );

          if ( img != null )
          {
            EditorImage = new GR.Image.MemoryImage( img.Width, img.Height, (GR.Drawing.PixelFormat)img.PixelFormat );

            GR.Image.FastImage        memImage = GR.Image.FastImage.FromImage( img );

            memImage.DrawTo( EditorImage, 0, 0 );

            img.Dispose();
            memImage.Dispose();
          }
        }
      }
      catch ( Exception ex )
      {
        Debug.Log( ex.Message );
      }
      return true;
    }



    private GR.Drawing.PixelFormat FormatFromGRI( uint GRIFormat )
    {
      switch ( GRIFormat )
      {
        case 1:
          return GR.Drawing.PixelFormat.Format8bppIndexed;
        case 2:
          return GR.Drawing.PixelFormat.Format16bppArgb1555;
        case 3:
          return GR.Drawing.PixelFormat.Format16bppRgb555;
        case 4:
          return GR.Drawing.PixelFormat.Format16bppRgb565;
        case 5:
          return GR.Drawing.PixelFormat.Format24bppRgb;
        case 6:
          return GR.Drawing.PixelFormat.Format32bppRgb;
        case 7:
          return GR.Drawing.PixelFormat.Format32bppArgb;
        case 8:
          // A8
          return GR.Drawing.PixelFormat.Format8bppIndexed;
        case 9:
          //IF_A4R4G4B4,
          break;
        case 10:
          //IF_COMPLEX,
          break;
        case 11:
          return GR.Drawing.PixelFormat.Format4bppIndexed;
        case 12:
          return GR.Drawing.PixelFormat.Format1bppIndexed;
        case 13:
          //IF_INDEX2,
          break;
        case 14:
          // IF_A2B10G10R10,
          break;
        case 15:
          // IF_A2R10G10B10,
          break;
        case 16:
          // IF_X8B8G8R8,      // that weird OpenGL format
          break;
        case 17:
          // IF_A8B8G8R8,      // that weird OpenGL format
          break;
        case 18:
          // IF_B8G8R8         // that other weird OpenGL format
          break;
      }
      throw new NotImplementedException();
    }



    public override bool UnloadResource( Xtreme.XMRenderer Renderer )
    {
      Renderer.DestroyTexture( Texture );
      Texture = null;
      return true;
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      Filename = elementAsset.Attribute( "File" );
      Colorkey = GR.Convert.ToU32( elementAsset.Attribute( "ColorKey" ), 16 );
      ColorkeyReplacementColor = GR.Convert.ToU32( elementAsset.Attribute( "ColorKeyReplacementColor" ), 16 );
      AsNormalImage = ( elementAsset.Attribute( "AsImage" ) == "1" );

      int     mipMapLevel = 1;
      while ( elementAsset.HasAttribute( "MipMap" + mipMapLevel.ToString() ) )
      {
        string    mipMapFile = elementAsset.Attribute( "MipMap" + mipMapLevel.ToString() );

        MipMaps.Add( mipMapFile );
        ++mipMapLevel;
      }
      return true;
    }



    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlImage = new GR.Strings.XMLElement( "Image" );

      xmlImage.AddAttribute( "ColorKey", Colorkey.ToString( "X8" ) );
      if ( ColorkeyReplacementColor != 0 )
      {
        xmlImage.AddAttribute( "ColorKeyReplacementColor", ColorkeyReplacementColor.ToString( "X8" ) );
      }
      xmlImage.AddAttribute( "File", Filename.Replace( '\\', '/' ) );
      xmlImage.AddAttribute( "Name", Name );
      if ( AsNormalImage )
      {
        xmlImage.AddAttribute( "AsImage", "1" );
      }

      int     mipMapLevel = 1;
      while ( mipMapLevel <= MipMaps.Count )
      {
        string    mipMapFile = "MipMap" + mipMapLevel.ToString();

        xmlImage.AddAttribute( mipMapFile, MipMaps[mipMapLevel - 1] );
        ++mipMapLevel;
      }

      return xmlImage;
    }



    public override GR.Image.MemoryImage GenerateDisplayImage()
    {
      return new GR.Image.MemoryImage( EditorImage );
    }

  }
}
