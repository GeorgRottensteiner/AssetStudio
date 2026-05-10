using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.GUI
{
  public class GUIManager
  {
    public string[]            TextureSectionNames = new string[(int)GUIConstants.SectionType.EDGE_LAST_ENTRY];
    public Xtreme.XMTextureSection[]  TextureSection = new Xtreme.XMTextureSection[(int)GUIConstants.SectionType.EDGE_LAST_ENTRY];
    public GR.Collections.Map<GUIConstants.CustomTextureSections, string> CustomTextureSectionNames = new GR.Collections.Map<GUIConstants.CustomTextureSections, string>();
    public GR.Collections.Map<GUIConstants.CustomTextureSections, Xtreme.XMTextureSection> CustomTextureSections = new GR.Collections.Map<GUIConstants.CustomTextureSections, Xtreme.XMTextureSection>();
    public System.UInt32[]     DefaultColor = new System.UInt32[(int)GUIConstants.ColorIndex.LAST_ENTRY];
    public System.UInt32[]     Color = new System.UInt32[(int)GUIConstants.ColorIndex.LAST_ENTRY];
    public Xtreme.XMFont       DefaultFont = null;
    public Xtreme.XMFont       NoFontDefinedFallbackFont = null;
    public string              DefaultFontName = "";
    public string              DatabaseAsset = "";
    public string              DatabaseTable = "";

    public Dictionary<string,string>    CustomClasses = new Dictionary<string, string>();



    public GUIManager()
    {
      for ( int i = 0; i < TextureSection.Length; ++i )
      {
        //TextureSection[i] = new Xtreme.XMTextureSection();
      }
      for ( int i = 0; i < Color.Length; ++i )
      {
        Color[i] = 0xffffffff;
      }
      Color[(int)GUI.GUIConstants.ColorIndex.SCROLLBAR] = 0xff000000 | (uint)System.Drawing.SystemColors.ScrollBar.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.BACKGROUND] = 0xff000000 | (uint)System.Drawing.SystemColors.Control.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.ACTIVECAPTION] = 0xff000000 | (uint)System.Drawing.SystemColors.ActiveCaption.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.INACTIVECAPTION] = 0xff000000 | (uint)System.Drawing.SystemColors.InactiveCaption.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.MENU] = 0xff000000 | (uint)System.Drawing.SystemColors.Menu.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.WINDOW] = 0xff000000 | (uint)System.Drawing.SystemColors.Window.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.WINDOWFRAME] = 0xff000000 | (uint)System.Drawing.SystemColors.WindowFrame.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.MENUTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.MenuText.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.WINDOWTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.WindowText.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.CAPTIONTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.ActiveCaptionText.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.ACTIVEBORDER] = 0xff000000 | (uint)System.Drawing.SystemColors.ActiveBorder.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.INACTIVEBORDER] = 0xff000000 | (uint)System.Drawing.SystemColors.InactiveBorder.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.APPWORKSPACE] = 0xff000000 | (uint)System.Drawing.SystemColors.AppWorkspace.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.HIGHLIGHT] = 0xff000000 | (uint)System.Drawing.SystemColors.Highlight.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.HIGHLIGHTTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.HighlightText.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.BTNFACE] = 0xff000000 | (uint)System.Drawing.SystemColors.ButtonFace.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.BTNSHADOW] = 0xff000000 | (uint)System.Drawing.SystemColors.ButtonShadow.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.GRAYTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.GrayText.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.BTNTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.ControlText.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.INACTIVECAPTIONTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.InactiveCaptionText.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.BTNHIGHLIGHT] = 0xff000000 | (uint)System.Drawing.SystemColors.ButtonHighlight.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.THREEDDKSHADOW] = 0xff000000 | (uint)System.Drawing.SystemColors.ControlDark.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.THREEDDLIGHT] = 0xff000000 | (uint)System.Drawing.SystemColors.ControlLight.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.INFOTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.InfoText.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.INFOBK] = 0xff000000 | (uint)System.Drawing.SystemColors.Info.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.HOTLIGHT] = 0xff000000 | (uint)System.Drawing.SystemColors.HotTrack.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.GRADIENTACTIVECAPTION] = 0xff000000 | (uint)System.Drawing.SystemColors.GradientActiveCaption.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.GRADIENTINACTIVECAPTION] = 0xff000000 | (uint)System.Drawing.SystemColors.GradientInactiveCaption.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.MENUHILIGHT] = 0xff000000 | (uint)System.Drawing.SystemColors.MenuHighlight.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.MENUBAR] = 0xff000000 | (uint)System.Drawing.SystemColors.MenuBar.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.NC_AREA] = 0xffffffff;
      Color[(int)GUI.GUIConstants.ColorIndex.THIN_BORDER] = 0xff000000;
      Color[(int)GUI.GUIConstants.ColorIndex.CURSOR] = 0xff000000 | (uint)System.Drawing.SystemColors.WindowText.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.HOTTIP_BACKGROUND] = 0xc0000000 | (uint)System.Drawing.SystemColors.WindowText.ToArgb();
      Color[(int)GUI.GUIConstants.ColorIndex.HOTTIP_TEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.WindowText.ToArgb();

      for ( int i = 0; i < Color.Length; ++i )
      {
        DefaultColor[i] = Color[i];
      }
    }



    public Component CreateComponent( string Class )
    {
      try
      {
        // inherited custom class?
        if ( CustomClasses.ContainsKey( Class ) )
        {
          Class = CustomClasses[Class];
        }

        // ist es ein erstellbares Objekt?
        System.Runtime.Remoting.ObjectHandle    objHandle = null;

        objHandle = Activator.CreateInstance( "AssetStudio", "AssetStudio.GUI.Components.GUI" + Class );
        object  ObjUnwrapped = objHandle.Unwrap();

        Component   newComponent = (Component)ObjUnwrapped;

        //AssignDefaultValues( newComponent );
        newComponent.Manager = this;

        return newComponent;
      }
      catch ( Exception )
      {
      }

      return null;
    }



    protected void AssignDefaultValues( Component component )
    {
      for ( int i = 0; i < (int)DecentForms.ColorIndex.LAST_ENTRY; ++i )
      {
        component.SetColor( (GUIConstants.ColorIndex)i, Color[i] );
      }
    }



    public string CustomClassesToString()
    {
      StringBuilder   sb = new StringBuilder();

      foreach ( var entry in CustomClasses )
      {
        sb.Append( entry.Key );
        sb.Append( '=' );
        sb.Append( entry.Value );
        sb.Append( ';' );
      }
      if ( sb.Length > 0 )
      {
        sb.Remove( sb.Length - 1, 1 );
      }

      return sb.ToString();
    }



    public void CustomClassesFromString( string Text )
    {
      string[]    classes = Text.Split( ';' );

      Dictionary<string,string>     classMapping = new Dictionary<string, string>();

      foreach ( var classMap in classes )
      {
        int     equPos = classMap.IndexOf( '=' );
        if ( equPos != -1 )
        {
          classMapping.Add( classMap.Substring( 0, equPos ), classMap.Substring( equPos + 1 ) );
        }
      }
      CustomClasses = classMapping;
    }




  }
}
