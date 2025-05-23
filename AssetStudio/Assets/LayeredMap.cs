using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.Assets
{
  public class LayeredMap : Item
  {
    public class Layer
    {
      private int       m_Width  = 0;
      private int       m_Height = 0;

      public int Width
      {
        get
        {
          return m_Width;
        }
      }

      public int Height
      {
        get
        {
          return m_Height;
        }
      }

      public int TileSpacingX
      {
        get;
        set;
      }

      public int TileSpacingY
      {
        get;
        set;
      }

      private UInt16[,] m_Tiles = null;

      public UInt16 this[int x,int y]
      {
        get
        {
          return m_Tiles[x,y];
        }
        set
        {
          m_Tiles[x, y] = value;
        }
      }

      public void Resize( int Width, int Height )
      {
        if ( m_Tiles == null )
        {
          m_Tiles = new UInt16[Width, Height];
        }
        else
        {
          UInt16[,]  tempTiles = new UInt16[Width, Height];

          // TODO - copy matching values over
        }
        m_Width = Width;
        m_Height = Height;
      }
    }

    public string         m_Tileset = "";
    public string         m_MapFilename = "";

    public int            m_CurrentTile = -1;

    public List<Layer>    m_Layers = new List<Layer>();

    public LayeredMap()
    {
      m_Type = AssetType.TILESET;
      m_DisplayType = AssetDisplayType.ACCELLERATED;
    }

    public override void Display( Xtreme.XMRenderer Renderer )
    {
      /*
      if ( ( Tiles.Count > 0 )
      &&   ( m_CurrentTile != -1 )
      &&   ( m_CurrentTile < Tiles.Count ) )
      {
        Assets.Item   sectionItem = null;
        if ( Tiles[m_CurrentTile].Animation != null )
        {
          sectionItem = m_Project.FindAsset( AssetType.ANIMATION, Tiles[m_CurrentTile].Animation );
        }
        else
        {
          sectionItem = m_Project.FindAsset( AssetType.IMAGE_SECTION, Tiles[m_CurrentTile].Section );
        }
        if ( sectionItem != null )
        {
          sectionItem.Display( Renderer );
        }
      }*/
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
      /*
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
          Tiles.Add( tileInfo );
        }
      }*/
      return true;
    }

    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlSet = new GR.Strings.XMLElement( "LayeredMap" );

      /*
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
        xmlSet.AddChild( xmlTile );
      }
      xmlSet.AddAttribute( "Name", Name );
       */
      return xmlSet;
    }

    public override void Update( float ElapsedTime )
    {
      /*
      if ( m_CurrentTile != -1 )
      {
        if ( Tiles[m_CurrentTile].Animation != null )
        {
          Assets.Item anim = m_Project.FindAsset( AssetType.ANIMATION, Tiles[m_CurrentTile].Animation );

          anim.Update( ElapsedTime );
        }
      }
       */
    }

  }
}
