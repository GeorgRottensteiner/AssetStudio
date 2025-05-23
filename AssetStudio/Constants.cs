using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text;

namespace AssetStudio
{
  // The DescriptionAttribute is also used for the XML tags, do NOT modify!
  public enum AssetType
  {
    UNKNOWN = 0,
    [DescriptionAttribute( "Image" )]
    IMAGE,
    [DescriptionAttribute( "ImageSection" )]
    IMAGE_SECTION,
    [DescriptionAttribute( "Animation" )]
    ANIMATION,
    [DescriptionAttribute( "Sound" )]
    SOUND,
    [DescriptionAttribute( "Textbase" )]
    TEXT_BASE,
    [DescriptionAttribute( "Font" )]
    FONT,
    [DescriptionAttribute( "GUIComponent" )]
    GUI_COMPONENT,
    [DescriptionAttribute( "Mesh" )]
    MESH,
    [DescriptionAttribute( "Tileset" )]
    TILESET,
    [DescriptionAttribute( "Layered Map" )]
    LAYEREDTILEMAP,
    [DescriptionAttribute( "ParameterTable" )]
    PARAMETER_TABLE,
    [DescriptionAttribute( "ValueTable" )]
    VALUE_TABLE,
    [DescriptionAttribute( "Script" )]
    SCRIPT,
    [DescriptionAttribute( "Spline" )]
    SPLINE
  };

  public enum AssetDisplayType
  {
    UNKNOWN = 0,
    NONE,
    ACCELLERATED,
    CONTROL,
  };

  public enum FileChunks
  {
    IMAGE_CONTAINER       = 0x6000,     // container of 1 or more IMAGE_FRAME
    IMAGE_FRAME           = 0x6010,     // container of IMAGE_DATA [IMAGE_MASK_DATA] [PALETTE] [ANIMATION_INFO]
    IMAGE_DATA            = 0x6011,     // u32 w, u32 h, u32 format, data
    IMAGE_MASK_DATA       = 0x6012,     // u32 w, u32 h, u32 format, data
    ANIMATION_INFO        = 0x6013,     // f32 - delay in ms

    PALETTE               = 0x6020,     // u32 num entries, n * u8 triplets of RGB

    LAYERED_MAP           = 0x7000,     // map base info
    LAYER_TILES           = 0x7010,
    LAYER_FREE_SECTION    = 0x7011,
    LAYER_FLAGS           = 0x7012,
    LAYER_OBJECTS         = 0x7020,
    LAYER_OBJECT          = 0x7021,
    LAYER_INFO            = 0x7022,
    LAYER_DATA            = 0x7023,
    MAP_REGION            = 0x7030,
    MAP_TRIGGER           = 0x7031,
    MAP_EXTRADATA         = 0x7032,
    MAP_MOVEMENT_PATH     = 0x7033,
    MAP_SECTION_INFOS     = 0x7040,
    MAP_SECTION_INFO      = 0x7041,
    SCRIPT                = 0x8000
  }

  public static class Constants
  {
    public const string ASSET_NONE = "[None]";
    public const string ASSET_DEFAULT = "[Default]";
  }

}
