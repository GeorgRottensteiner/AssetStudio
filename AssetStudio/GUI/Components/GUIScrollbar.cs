using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUIScrollbar : Component
  {
    public int Min
    {
      get;
      set;
    }



    public int Max
    {
      get;
      set;
    }



    public GUIScrollbar()
    {
      Style = GUIConstants.ComponentStyle.SCROLLBAR_DEFAULT;
      VisualFlags = 0;
      Min = 0;
      Max = 100;
    }



    public override void Draw()
    {
      if ( ( Style & AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLLBAR_HORIZONTAL ) == AssetStudio.GUI.GUIConstants.ComponentStyle.SCROLLBAR_HORIZONTAL )
      {
        DrawEdge( GUIConstants.VisualFlagType.RAISED_BORDER, new System.Drawing.Rectangle( 0, 0, 20, Height ) );
        DrawEdge( GUIConstants.VisualFlagType.RAISED_BORDER, new System.Drawing.Rectangle( Width - 20, 0, 20, Height ) );
      }
      else
      {
        DrawEdge( GUIConstants.VisualFlagType.RAISED_BORDER, new System.Drawing.Rectangle( 0, 0, Width, 20 ) );
        DrawEdge( GUIConstants.VisualFlagType.RAISED_BORDER, new System.Drawing.Rectangle( 0, Height - 20, Width, 20 ) );
      }
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      if ( !base.ParseFromXML( elementAsset ) )
      {
        return false;
      }
      if ( elementAsset.HasAttribute( "Min" ) )
      {
        Min = GR.Convert.ToI32( elementAsset.Attribute( "Min" ) );
      }
      if ( elementAsset.HasAttribute( "Max" ) )
      {
        Max = GR.Convert.ToI32( elementAsset.Attribute( "Max" ) );
      }
      return true;
    }
  }
}
