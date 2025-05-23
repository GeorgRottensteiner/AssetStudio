using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.Assets
{
  public class ValueTable : Item
  {
    public List<string>    Values = new List<string>();


    public ValueTable()
    {
      m_Type = AssetType.VALUE_TABLE;
      m_DisplayType = AssetDisplayType.ACCELLERATED;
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
      foreach ( GR.Strings.XMLElement valueElements in elementAsset )
      {
        if ( valueElements.Type == "Value" )
        {
          Values.Add( valueElements.Content );
        }
      }
      return true;
    }



    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement xmlTable = new GR.Strings.XMLElement( "ValueTable" );

      xmlTable.AddAttribute( "Name", Name );
      foreach ( string value in Values )
      {
        xmlTable.AddChild( new GR.Strings.XMLElement( "Value", value ) );
      }
      return xmlTable;
    }

  }
}
