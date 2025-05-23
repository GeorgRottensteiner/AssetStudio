using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Layers
{
  public enum LayerType
  {
    [DescriptionAttribute( "Tiles" )]
    TILES,
    [DescriptionAttribute( "Collision" )]
    COLLISION,
    [DescriptionAttribute( "FreeSection" )]
    FREE_SECTION,
    [DescriptionAttribute( "Flags" )]
    FLAGS
  };

  public enum LayerVisibility
  {
    [DescriptionAttribute( "O" )]
    OPAQUE,
    [DescriptionAttribute( "T" )]
    TRANSPARENT_ALPHA_TEST,
    [DescriptionAttribute( "A" )]
    TRANSPARENT_ALPHA
  };

  public abstract class Layerbase
  {
    public abstract GR.Memory.ByteBuffer Data();
    public abstract bool FromData( GR.Memory.ByteBuffer Data );
    public abstract void Resize( int Width, int Height );

    public abstract GR.Strings.XMLElement ToXML();
    public abstract bool ParseFromXML( GR.Strings.XMLElement elementAsset );

    public GR.Math.Point      Offset = new GR.Math.Point();
    public float              Rotation = 0.0f;
    public GR.Math.Point      RotationOffset = new GR.Math.Point();
    public bool               Colorkeyed = false;
    public uint               ColorKey = 0xffff00ff;
    public bool               Tinted = false;
    public uint               TintColor = 0xffffffff;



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

    public Layers.LayerType Type
    {
      get;
      set;
    }

    public bool RelativeSpeed
    {
      get;
      set;
    }

    public Layers.LayerVisibility Visibility
    {
      get;
      set;
    }
  }
}
