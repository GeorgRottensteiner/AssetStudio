using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.Assets
{
  public class Tileset : Item
  {
    [Flags]
    public enum TileType
    {
      FREE              = 0,
      BLOCKING          = 0x0000000F,
      BLOCKING_LEFT     = 0x00000001,
      BLOCKING_RIGHT    = 0x00000002,
      BLOCKING_TOP      = 0x00000004,
      BLOCKING_BOTTOM   = 0x00000008,
      PLATFORM          = BLOCKING_TOP,
      DEADLY            = 0x000000F0,
      DEADLY_LEFT       = 0x00000010,
      DEADLY_RIGHT      = 0x00000020,
      DEADLY_TOP        = 0x00000040,
      DEADLY_BOTTOM     = 0x00000080,
      FLOAT             = 0x00000F00,
      FLOAT_DOWN        = 0x00000100,
      FLOAT_UP          = 0x00000200,
      FLOAT_LEFT        = 0x00000400,
      FLOAT_RIGHT       = 0x00000800,
      CONVEYOR_LEFT     = 0x00001000,
      CONVEYOR_RIGHT    = 0x00002000,
      WATER             = 0x00010000,
      CLIMBABLE         = 0x00020000,
      CUSTOM_COLLISION  = 0x00040000,
      FENCE_DOWN        = 0x00100000,
      FENCE_UP          = 0x00200000,
      FENCE_LEFT        = 0x00400000,
      FENCE_RIGHT       = 0x00800000
    }

    [Flags]
    public enum SortCategory
    {
      NONE = 0,
      THIN_WALL_N = 0x00000001,
      THIN_WALL_S = 0x00000002,
      THIN_WALL_W = 0x00000004,
      THIN_WALL_E = 0x00000008,
      THIN_WALL_NE = THIN_WALL_N | THIN_WALL_E,
      THIN_WALL_NW = THIN_WALL_N | THIN_WALL_W,
      THIN_WALL_SE = THIN_WALL_S | THIN_WALL_E,
      THIN_WALL_SW = THIN_WALL_S | THIN_WALL_W,
      THIN_WALL_NS = THIN_WALL_N | THIN_WALL_S,
      THIN_WALL_WE = THIN_WALL_W | THIN_WALL_E,
      THIN_WALL_NSE = THIN_WALL_N | THIN_WALL_S | THIN_WALL_E,
      THIN_WALL_NSW = THIN_WALL_N | THIN_WALL_S | THIN_WALL_W,
      THIN_WALL_NWE = THIN_WALL_N | THIN_WALL_W | THIN_WALL_E,
      THIN_WALL_SWE = THIN_WALL_S | THIN_WALL_W | THIN_WALL_E,
      THIN_WALL_NESW = THIN_WALL_N | THIN_WALL_S | THIN_WALL_W | THIN_WALL_E,

      THIN_WALL_FIRST_ENTRY = THIN_WALL_N,
      THIN_WALL_LAST_ENTRY = THIN_WALL_NESW,
    }

    public class TileInfo
    {
      public string       Section;
      public string       Animation;
      public TileType     Type = TileType.FREE;
      public int          TileGroup = 0;
      public int          CollisionTileIndex = -1;
      public SortCategory SortCategory = SortCategory.NONE;
      public Xtreme.XMTextureSection       CachedSection = null;
    }

    public List<TileInfo>  Tiles = new List<TileInfo>();

    public const int        INVALID_TILE = -1;

    public int              m_CurrentTile = INVALID_TILE;

    public string           CollisionTileSet = "";



    public Tileset()
    {
      m_Type = AssetType.TILESET;
      m_DisplayType = AssetDisplayType.ACCELLERATED;
    }



    public override void Display( RenderContext Context, int X, int Y, Xtreme.XMMatrix MatrixParent )
    {
      if ( ( Tiles.Count > 0 )
      &&   ( m_CurrentTile != INVALID_TILE )
      &&   ( m_CurrentTile < Tiles.Count ) )
      {
        Context.Renderer.SetShader( Xtreme.ShaderType.ST_FLAT );
        DisplayTile( Context, (ushort)m_CurrentTile, X, Y, MatrixParent );
      }
    }



    public void RebuildTileCache()
    {
      foreach ( var tile in Tiles )
      {
        tile.CachedSection = null;

        if ( tile.Animation != null )
        {
          var sectionItem = Project.FindAsset( AssetType.ANIMATION, tile.Animation );
          if ( sectionItem != null )
          {
            var anim = sectionItem as Animation;

            if ( ( anim.Frames.Count > 0 )
            &&   ( anim.currentFrame < anim.Frames.Count ) )
            {
              Assets.ImageSection section = (Assets.ImageSection)Project.FindAsset( AssetType.IMAGE_SECTION, anim.Frames[anim.currentFrame].Image );
              if ( section != null )
              {
                tile.CachedSection = section.Section;
              }
            }
          }
        }
        else
        {
          var sectionItem = Project.FindAsset( AssetType.IMAGE_SECTION, tile.Section );
          if ( sectionItem != null )
          {
            tile.CachedSection = ( (Assets.ImageSection)sectionItem ).Section;
          }
        }
      }
    }



    public void DisplayTile( RenderContext Context, UInt16 tileIndex, int X, int Y, Xtreme.XMMatrix MatrixParent )
    {
      if ( tileIndex >= Tiles.Count )
      {
        return;
      }
      if ( Tiles[tileIndex].CachedSection != null )
      {
        var ts = Tiles[tileIndex].CachedSection;

        if ( Tiles[tileIndex].Animation != null )
        {
          var anim = (Assets.Animation)Project.FindAsset( AssetType.ANIMATION, Tiles[tileIndex].Animation );
          if ( anim != null )
          {
            var animSection = (Assets.ImageSection)Project.FindAsset( AssetType.IMAGE_SECTION, anim.Frames[anim.currentFrame].Image );
            ts = animSection.Section;
          }
        }
        Context.Renderer.SetTexture( 0, ts.m_pTexture );

        uint    sectionFlags = ts.m_Flags;

        // Flags
        int   DisplayWidth = ts.m_Width;
        int   DisplayHeight = ts.m_Height;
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

        float[]   TU = new float[4];
        float[]   TV = new float[4];

        float  tuvOffset = 0.0f;

        TU[0] = TU[2] = (float)( ts.m_XOffset + tuvOffset ) / ts.m_pTexture.SurfaceWidth;
        TU[1] = TU[3] = (float)( ts.m_XOffset + ts.m_Width + tuvOffset ) / ts.m_pTexture.SurfaceWidth;
        TV[0] = TV[1] = (float)( ts.m_YOffset + tuvOffset ) / ts.m_pTexture.SurfaceHeight;
        TV[2] = TV[3] = (float)( ts.m_YOffset + ts.m_Height + tuvOffset ) / ts.m_pTexture.SurfaceHeight;

        if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_H_MIRROR ) > 0 )
        {
          float     Temp = TU[0];
          TU[0] = TU[1];
          TU[1] = Temp;

          Temp = TU[2];
          TU[2] = TU[3];
          TU[3] = Temp;
        }
        if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_V_MIRROR ) > 0 )
        {
          float     Temp = TV[0];
          TV[0] = TV[2];
          TV[2] = Temp;

          Temp = TV[1];
          TV[1] = TV[3];
          TV[3] = Temp;
        }

        if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) == (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 )
        {
          float   fTempTU = TU[0];
          float   fTempTV = TV[0];

          TU[0] = TU[2];
          TV[0] = TV[2];
          TU[2] = TU[3];
          TV[2] = TV[3];
          TU[3] = TU[1];
          TV[3] = TV[1];
          TU[1] = fTempTU;
          TV[1] = fTempTV;
        }
        else if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_90 ) > 0 )
        {
          float   fTempTU = TU[0];
          float   fTempTV = TV[0];

          TU[0] = TU[1];
          TV[0] = TV[1];
          TU[1] = TU[3];
          TV[1] = TV[3];
          TU[3] = TU[2];
          TV[3] = TV[2];
          TU[2] = fTempTU;
          TV[2] = fTempTV;
        }
        else if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_180 ) > 0 )
        {
          float     Temp = TU[0];
          TU[0] = TU[3];
          TU[3] = Temp;

          Temp = TV[0];
          TV[0] = TV[3];
          TV[3] = Temp;

          Temp = TU[2];
          TU[2] = TU[1];
          TU[1] = Temp;
          Temp = TV[2];
          TV[2] = TV[1];
          TV[1] = Temp;
        }

        Xtreme.XMMatrix matLocal = new Xtreme.XMMatrix().Translation( DisplayX, DisplayY, 0.0f ) * MatrixParent;

        Context.Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, matLocal );

        GR.Math.Vector    v1 = new GR.Math.Vector( 0.0f, 0.0f, 0.0f );
        GR.Math.Vector    v2 = new GR.Math.Vector( (float)DisplayWidth, 0.0f, 0.0f );
        GR.Math.Vector    v3 = new GR.Math.Vector( 0.0f, (float)DisplayHeight, 0.0f );
        GR.Math.Vector    v4 = new GR.Math.Vector( (float)DisplayWidth, (float)DisplayHeight, 0.0f );

        Context.Renderer.RenderQuad( v1, v2, v3, v4,
                             TU[0], TV[0],
                             TU[1], TV[1],
                             TU[2], TV[2],
                             TU[3], TV[3],
                             0xffffffff );
        return;
      }

      Assets.Item   sectionItem = null;
      if ( Tiles[tileIndex].Animation != null )
      {
        sectionItem = Project.FindAsset( AssetType.ANIMATION, Tiles[tileIndex].Animation );
        if ( sectionItem != null )
        {
          sectionItem.Display( Context, X, Y, MatrixParent );
        }
      }
      else
      {
        sectionItem = Project.FindAsset( AssetType.IMAGE_SECTION, Tiles[tileIndex].Section );
        if ( sectionItem != null )
        {
          ( (ImageSection)sectionItem ).Display( Context, X, Y, uint.MaxValue, MatrixParent, false );
        }
      }
    }



    public override bool LoadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }



    public override bool UnloadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }



    public override void OnProjectLoadComplete()
    {
      RebuildTileCache();
    }


    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      if ( elementAsset.HasAttribute( "CollisionTileSet" ) )
      {
        CollisionTileSet = elementAsset.Attribute( "CollisionTileSet" );
      }

      foreach ( GR.Strings.XMLElement tile in elementAsset )
      {
        if ( tile.Type == "Tile" )
        {
          TileInfo tileInfo = new TileInfo();

          if ( tile.HasAttribute( "Section" ) )
          {
            tileInfo.Section = tile.Attribute( "Section" );
          }
          if ( tile.HasAttribute( "Animation" ) )
          {
            tileInfo.Animation = tile.Attribute( "Animation" );
          }
          if ( tile.HasAttribute( "Type" ) )
          {
            tileInfo.Type = (TileType)GR.Convert.ToU32( tile.Attribute( "Type" ) );
          }
          if ( tile.HasAttribute( "SortCategory" ) )
          {
            tileInfo.SortCategory = (SortCategory)Enum.Parse( typeof( SortCategory ), tile.Attribute( "SortCategory" ) );
          }
          if ( tile.HasAttribute( "TileGroup" ) )
          {
            tileInfo.TileGroup = GR.Convert.ToI32( tile.Attribute( "TileGroup" ) );
          }
          if ( tile.HasAttribute( "CollisionTileIndex" ) )
          {
            tileInfo.CollisionTileIndex = GR.Convert.ToI32( tile.Attribute( "CollisionTileIndex" ) );
          }
          Tiles.Add( tileInfo );
        }
      }
      return true;
    }



    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlSet = new GR.Strings.XMLElement( "Tileset" );

      if ( !string.IsNullOrEmpty( CollisionTileSet ) )
      {
        xmlSet.AddAttribute( "CollisionTileSet", CollisionTileSet );
      }

      foreach ( TileInfo tileInfo in Tiles )
      {
        GR.Strings.XMLElement xmlTile = new GR.Strings.XMLElement( "Tile" );
        if ( tileInfo.Animation != null )
        {
          xmlTile.AddAttribute( "Animation", tileInfo.Animation );
        }
        if ( tileInfo.Section != null )
        {
          xmlTile.AddAttribute( "Section", tileInfo.Section );
        }
        if ( (uint)tileInfo.Type != 0 )
        {
          xmlTile.AddAttribute( "Type", ( (uint)tileInfo.Type ).ToString() );
        }
        if ( tileInfo.TileGroup != 0 )
        {
          xmlTile.AddAttribute( "TileGroup", tileInfo.TileGroup.ToString() );
        }
        if ( tileInfo.SortCategory != SortCategory.NONE )
        {
          xmlTile.AddAttribute( "SortCategory", tileInfo.SortCategory.ToString() );
        }
        if ( ( ( tileInfo.Type & TileType.CUSTOM_COLLISION ) != 0 )
        &&   ( tileInfo.CollisionTileIndex != -1 ) )
        {
          xmlTile.AddAttribute( "CollisionTileIndex", tileInfo.CollisionTileIndex.ToString() );
        }
        xmlSet.AddChild( xmlTile );
      }
      xmlSet.AddAttribute( "Name", Name );
      return xmlSet;
    }



    public override void Update( float ElapsedTime )
    {
      if ( m_CurrentTile != INVALID_TILE )
      {
        if ( ( m_CurrentTile >= 0 )
        &&   ( m_CurrentTile < Tiles.Count ) )
        {
          if ( Tiles[m_CurrentTile].Animation != null )
          {
            Assets.Item anim = Project.FindAsset( AssetType.ANIMATION, Tiles[m_CurrentTile].Animation );

            anim.Update( ElapsedTime );
          }
        }
      }
      else
      {
        foreach ( TileInfo tile in Tiles )
        {
          if ( tile.Animation != null )
          {
            Assets.Item anim = Project.FindAsset( AssetType.ANIMATION, tile.Animation );

            anim.Update( ElapsedTime );
          }
        }
      }
    }

  }
}
