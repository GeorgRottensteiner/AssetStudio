using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.Assets
{
  public class GUIComponent : Item
  {
    public GUI.Component        Component = null;
    public string               ComponentClass = "Component";

    public GUIComponent()
    {
      m_Type = AssetType.GUI_COMPONENT;
      m_DisplayType = AssetDisplayType.ACCELLERATED;
    }

    public override void Display( Xtreme.XMRenderer Renderer )
    {
      if ( Component != null )
      {
        Component.Display( Renderer, new System.Drawing.Point() );
      }
    }

    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      // TODO - create component aus Klasse hier?
      ComponentClass = elementAsset.Attribute( "Class" );
      if ( Component != null )
      {
        Component.Caption = elementAsset.Attribute( "Name" );
        return Component.ParseFromXML( elementAsset );
      }
      return false;
    }

    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlComponent = new GR.Strings.XMLElement( ComponentClass );

      xmlComponent.AddAttribute( "Class", ComponentClass );

      if ( Component != null )
      {
        xmlComponent.AddAttribute( "X", Component.X.ToString() );
        xmlComponent.AddAttribute( "Y", Component.Y.ToString() );
        xmlComponent.AddAttribute( "W", Component.Width.ToString() );
        xmlComponent.AddAttribute( "H", Component.Height.ToString() );
        xmlComponent.AddAttribute( "Name", Name );
      }

      return xmlComponent;
    }
  }
}
