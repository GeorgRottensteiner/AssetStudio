using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUICheckbox : Component
  {
    public bool Checked
    {
      get
      {
        return ( ( Style & GUIConstants.ComponentStyle.CHECKBOX_CHECKED ) != 0 );
      }
      set
      {
        if ( value )
        {
          Style |= GUI.GUIConstants.ComponentStyle.CHECKBOX_RIGHT;
        }
        else
        {
          Style &= ~GUI.GUIConstants.ComponentStyle.CHECKBOX_RIGHT;
        }
      }
    }



    public bool Pushed
    {
      get
      {
        return ( ( Style & GUIConstants.ComponentStyle.CHECKBOX_PUSHED ) != 0 );
      }
    }



    public GUICheckbox()
    {
      VisualFlags = GUIConstants.VisualFlagType.TRANSPARENT_BKGND;
    }



    public override void Draw()
    {
      _currentComponentRenderer.SetShader(Xtreme.ShaderType.ST_ALPHA_TEST );

      int     boxSize = 20;

      if ( Height - 4 < boxSize )
      {
        boxSize = Height - 4;
      }

      Xtreme.XMTextureSection   tsChecked = CustomSection(GUIConstants.CustomTextureSections.CHECKBOX_CHECKED );
      Xtreme.XMTextureSection   tsUnchecked = CustomSection(GUIConstants.CustomTextureSections.CHECKBOX_UNCHECKED );

      if ( ( tsChecked != null )
      &&   ( tsUnchecked != null ) )
      {
        boxSize = tsChecked.m_Height;
      }
      
      if ( Font != null )
      {
        if ( ( Style & GUI.GUIConstants.ComponentStyle.CHECKBOX_RIGHT ) != 0 )
        {
          System.Drawing.Rectangle  rcText = new System.Drawing.Rectangle( 0, 0, 
                                            ClientRect.Width - ( Height - boxSize ) / 2 - boxSize - 2, ClientRect.Height );

          DisplayText( Caption, TextAlignment, Color( GUI.GUIConstants.ColorIndex.WINDOWTEXT ), rcText );
        }
        else
        {
          System.Drawing.Rectangle  rcText = new System.Drawing.Rectangle( ( Height - boxSize ) / 2 + boxSize + 4, 0, 
                                            ClientRect.Width - ( Height - boxSize ) / 2 - boxSize - 2, ClientRect.Height );
          DisplayText( Caption, TextAlignment, Color( GUI.GUIConstants.ColorIndex.WINDOWTEXT ), rcText );
        }
      }

      if ( ( tsChecked != null )
      &&   ( tsUnchecked != null ) )
      {
        int   CheckPosX = 0;

        if ( ( Style & GUI.GUIConstants.ComponentStyle.CHECKBOX_RIGHT ) != 0 )
        {
          CheckPosX = Width - tsChecked.m_Width;
        }


        _currentComponentRenderer.SetShader(Xtreme.ShaderType.ST_ALPHA_TEST );
        if ( Checked )
        {
          _currentComponentRenderer.RenderTextureSection2d( _currentComponentRenderOffset.X + ( Height - boxSize ) / 2 + CheckPosX, _currentComponentRenderOffset.Y + ( Height - boxSize ) / 2, tsChecked, 0xffffffff );
        }
        else
        {
          _currentComponentRenderer.RenderTextureSection2d( _currentComponentRenderOffset.X + ( Height - boxSize ) / 2 + CheckPosX, _currentComponentRenderOffset.Y + ( Height - boxSize ) / 2, tsUnchecked, 0xffffffff );
        }
      }
      else
      {
        int   CheckPosX = 0;

        if ( ( Style & GUI.GUIConstants.ComponentStyle.CHECKBOX_RIGHT ) != 0 )
        {
          CheckPosX = Width - boxSize;
        }

        _currentComponentRenderer.SetTexture( 0, null );
        _currentComponentRenderer.SetShader(Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
        if ( Pushed )
        {
          _currentComponentRenderer.RenderQuad2d( _currentComponentRenderOffset.X + ( Height - boxSize ) / 2 + CheckPosX, _currentComponentRenderOffset.Y + ( Height - boxSize ) / 2,
                                  boxSize, boxSize, Color( GUI.GUIConstants.ColorIndex.BTNFACE ) );
        }
        else
        {
          _currentComponentRenderer.RenderQuad2d( _currentComponentRenderOffset.X + ( Height - boxSize ) / 2 + CheckPosX, _currentComponentRenderOffset.Y + ( Height - boxSize ) / 2,
                                  boxSize, boxSize, Color( GUI.GUIConstants.ColorIndex.WINDOW ) );
        }
        DrawEdge( GUI.GUIConstants.VisualFlagType.SUNKEN_BORDER, 
                  new System.Drawing.Rectangle( _currentComponentRenderOffset.X + ( Height - boxSize ) / 2 + CheckPosX, _currentComponentRenderOffset.Y + ( Height - boxSize ) / 2,
                            boxSize, boxSize ) );
        if ( Checked )
        {
          Xtreme.XMTextureSection   tsCheck = CustomSection(GUIConstants.CustomTextureSections.CHECKBOX_CHECK );
          if ( tsCheck != null )
          {
            _currentComponentRenderer.RenderTextureSection2d( _currentComponentRenderOffset.X + ( Height - tsCheck.m_Height ) / 2 + CheckPosX,
                                             _currentComponentRenderOffset.Y + ( Height - tsCheck.m_Height ) / 2 + CheckPosX,
                                             tsCheck,
                                             0xffffffff );
          }
          else
          {
            _currentComponentRenderer.SetTexture( 0, null );
            _currentComponentRenderer.RenderLine2d( _currentComponentRenderOffset.X + ( Height - boxSize ) / 2 + CheckPosX, _currentComponentRenderOffset.Y + ( Height - boxSize ) / 2,
                                   _currentComponentRenderOffset.X + ( Height - boxSize ) / 2 + CheckPosX + boxSize - 1, _currentComponentRenderOffset.Y + ( Height - boxSize ) / 2 + boxSize - 1,
                                   Color( GUI.GUIConstants.ColorIndex.WINDOWTEXT ) );
            _currentComponentRenderer.RenderLine2d( _currentComponentRenderOffset.X + ( Height - boxSize ) / 2 + CheckPosX + boxSize - 1, _currentComponentRenderOffset.Y + ( Height - boxSize ) / 2,
                                   _currentComponentRenderOffset.X + ( Height - boxSize ) / 2 + CheckPosX, _currentComponentRenderOffset.Y + ( Height - boxSize ) / 2 + boxSize - 1,
                                   Color( GUI.GUIConstants.ColorIndex.WINDOWTEXT ) );
          }
        }
      }
    }
  }
}
