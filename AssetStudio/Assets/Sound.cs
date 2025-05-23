using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.Assets
{
  public class Sound : Item
  {
    public string             Filename = "";

    public Sound()
    {
      m_Type = AssetType.SOUND;
      m_DisplayType = AssetDisplayType.NONE;
    }

    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      Filename = elementAsset.Attribute( "File" );
      return true;
    }

    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlImage = new GR.Strings.XMLElement( "Sound" );

      xmlImage.AddAttribute( "File", Filename );
      xmlImage.AddAttribute( "Name", Name );

      return xmlImage;
    }
  }
}
