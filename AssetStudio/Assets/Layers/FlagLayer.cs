using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Layers
{
  public class FlagLayer : ObjectLayer
  {
    private GR.Game.Layer<uint>     m_TileLayer = new GR.Game.Layer<uint>();



    public FlagLayer()
    {
      Type = LayerType.FLAGS;
      TileSpacingX = 32;
      TileSpacingY = 32;
      Visible = true;
      m_TileLayer.InvalidTile = 0;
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

    public override int Width
    {
      get
      {
        return m_TileLayer.Width * TileSpacingX;
      }
    }

    public override int Height
    {
      get
      {
        return m_TileLayer.Height * TileSpacingY;
      }
    }

    public int LogicalWidth
    {
      get
      {
        return m_TileLayer.Width;
      }
    }

    public int LogicalHeight
    {
      get
      {
        return m_TileLayer.Height;
      }
    }

    public string Tileset
    {
      get;
      set;
    }



    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement xmlLayer = new GR.Strings.XMLElement( "Layer" );

      xmlLayer.AddAttribute( "Type", "Flags" );
      xmlLayer.AddAttribute( "TileWidth", TileSpacingX.ToString() );
      xmlLayer.AddAttribute( "TileHeight", TileSpacingY.ToString() );
      if ( !Visible )
      {
        xmlLayer.AddAttribute( "Visible", false.ToString() );
      }
      if ( Offset.X != 0 )
      {
        xmlLayer.AddAttribute( "OffsetX", Offset.X.ToString() );
      }
      if ( Offset.Y != 0 )
      {
        xmlLayer.AddAttribute( "OffsetY", Offset.Y.ToString() );
      }
      if ( Rotation != 0.0f )
      {
        xmlLayer.AddAttribute( "Angle", Rotation.ToString() );
      }
      return xmlLayer;
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      if ( elementAsset.Attribute( "Type" ) != "Flags" )
      {
        return false;
      }
      TileSpacingX = GR.Convert.ToI32( elementAsset.Attribute( "TileWidth" ) );
      TileSpacingY = GR.Convert.ToI32( elementAsset.Attribute( "TileHeight" ) );
      Visible = GR.Convert.ToBoolean( elementAsset.Attribute( "Visible" ) );

      Offset.X = GR.Convert.ToI32( elementAsset.Attribute( "OffsetX" ) );
      Offset.Y = GR.Convert.ToI32( elementAsset.Attribute( "OffsetY" ) );
      float.TryParse( elementAsset.Attribute( "Angle" ), out Rotation );
      return true;
    }



    public override void Resize( int NewWidth, int NewHeight )
    {
      m_TileLayer.Resize( NewWidth, NewHeight );
    }



    public override GR.Memory.ByteBuffer Data()
    {
      GR.Memory.ByteBuffer      data = new GR.Memory.ByteBuffer();

      data.Reserve( (int)( m_TileLayer.Width * m_TileLayer.Height * sizeof( UInt32 ) ) );

      for ( int j = 0; j < m_TileLayer.Height; ++j )
      {
        for ( int i = 0; i < m_TileLayer.Width; ++i )
        {
          data.AppendU32( m_TileLayer[i, j] );
        }
      }
      return data;
    }



    public override bool FromData( GR.Memory.ByteBuffer Data )
    {
      if ( ( Data == null )
      ||   ( Data.Length != LogicalWidth * LogicalHeight * 4 ) )
      {
        return false;
      }
      for ( int j = 0; j < LogicalHeight; ++j )
      {
        for ( int i = 0; i < LogicalWidth; ++i )
        {
          this[i, j] = Data.UInt32At( ( i + j * LogicalWidth ) * sizeof( UInt32 ) );
        }
      }
      return true;
    }



    public UInt32 this[int x, int y]
    {
      get
      {
        return m_TileLayer[x, y];
      }
      set
      {
        m_TileLayer[x, y] = value;
      }
    }
  }
}
