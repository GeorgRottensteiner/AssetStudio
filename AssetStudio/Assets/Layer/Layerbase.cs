using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace AssetStudio.Assets.Layer
{
  public abstract class Layerbase
  {
    public enum LayerType
    {
      [DescriptionAttribute( "Tiles" )]
      TILES,
      [DescriptionAttribute( "Collision" )]
      COLLISION,
      [DescriptionAttribute( "FreeSection" )]
      FREE_SECTION,
    };


    public abstract GR.Memory.ByteBuffer Data();
    public abstract void Resize( int Width, int Height );

    public abstract GR.Strings.XMLElement ToXML();
    public abstract bool ParseFromXML( GR.Strings.XMLElement elementAsset );

    public abstract int Width
    {
      get;
    }

    public abstract int Height
    {
      get;
    }

    public bool Visible
    {
      get;
      set;
    }

    public string Name
    {
      get;
      set;
    }

    public Assets.Layer.Layerbase.LayerType Type
    {
      get;
      set;
    }
  }
}
