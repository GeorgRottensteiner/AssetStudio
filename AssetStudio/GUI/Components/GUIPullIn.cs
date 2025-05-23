using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUIPullIn : Component
  {
    public int              CaptionSize = 20;



    public GUIPullIn()
    {
    }



    public System.Drawing.Rectangle CaptionRect
    {
      get
      {
        if ( ( Style & GUIConstants.ComponentStyle.PULLIN_SIDE_MASK ) == GUIConstants.ComponentStyle.PULLIN_BOTTOM )
        {
          return new System.Drawing.Rectangle( ClientRect.Left, EdgeHeight( GUIConstants.VisualFlagType.RAISED_BORDER ), ClientRect.Width, CaptionSize );
        }
        else if ( ( Style & GUIConstants.ComponentStyle.PULLIN_SIDE_MASK ) == GUIConstants.ComponentStyle.PULLIN_TOP )
        {
          return new System.Drawing.Rectangle( ClientRect.Left, ClientRect.Bottom, ClientRect.Width, CaptionSize );
        }
        else if ( ( Style & GUIConstants.ComponentStyle.PULLIN_SIDE_MASK ) == GUIConstants.ComponentStyle.PULLIN_RIGHT )
        {
          return new System.Drawing.Rectangle( EdgeWidth( GUIConstants.VisualFlagType.RAISED_BORDER ), ClientRect.Top, CaptionSize, ClientRect.Height );
        }
        else if ( ( Style & GUIConstants.ComponentStyle.PULLIN_SIDE_MASK ) == GUIConstants.ComponentStyle.PULLIN_LEFT )
        {
          return new System.Drawing.Rectangle( ClientRect.Right, ClientRect.Top, CaptionSize, ClientRect.Height );
        }
        return new System.Drawing.Rectangle( ClientRect.Left, ClientRect.Top, 0, 0 );
      }
    }



    public override void RecalcClientRect()
    {
      base.RecalcClientRect();

      if ( ( Style & GUIConstants.ComponentStyle.PULLIN_SIDE_MASK ) == GUIConstants.ComponentStyle.PULLIN_BOTTOM )
      {
        ClientRect.Offset( 0, CaptionSize );
        ClientRect.Size = new System.Drawing.Size( ClientRect.Width, ClientRect.Height - CaptionSize );
      }
      else if ( ( Style & GUIConstants.ComponentStyle.PULLIN_SIDE_MASK ) == GUIConstants.ComponentStyle.PULLIN_TOP )
      {
        ClientRect.Offset( 0, 0 );
        ClientRect.Size = new System.Drawing.Size( ClientRect.Width, ClientRect.Height - CaptionSize );
      }
      else if ( ( Style & GUIConstants.ComponentStyle.PULLIN_SIDE_MASK ) == GUIConstants.ComponentStyle.PULLIN_RIGHT )
      {
        ClientRect.Offset( CaptionSize, 0 );
        ClientRect.Size = new System.Drawing.Size( ClientRect.Width - CaptionSize, ClientRect.Height );
      }
      else if ( ( Style & GUIConstants.ComponentStyle.PULLIN_SIDE_MASK ) == GUIConstants.ComponentStyle.PULLIN_LEFT )
      {
        ClientRect.Offset( 0, 0 );
        ClientRect.Size = new System.Drawing.Size( ClientRect.Width - CaptionSize, ClientRect.Height );
      }
    }


    
    public override void DrawNonClient()
    {
      System.Drawing.Rectangle    captionRect = CaptionRect;

      _currentComponentRenderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
      _currentComponentRenderer.RenderQuad2d( _currentComponentRenderOffset.X + captionRect.Left, _currentComponentRenderOffset.Y + captionRect.Top, captionRect.Width, captionRect.Height, Color( GUIConstants.ColorIndex.ACTIVECAPTION ) );

      DisplayText( Caption, TextAlignment, Color( GUIConstants.ColorIndex.WINDOWTEXT ), captionRect );

      base.DrawNonClient();
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      if ( !base.ParseFromXML( elementAsset ) )
      {
        return false;
      }

      CaptionSize = GR.Convert.ToI32( elementAsset.Attribute( "CaptionSize" ) );
      return true;
    }

  }
}
