using GR.Math;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DecentForms
{
  public static class GUIManager
  {
    public static string                ComponentAssembly = "";
    public static string                ComponentClassPrefix = "";
    public static IControlRenderer?     Renderer;

    public static uint[]                DefaultColor  = new uint[(int)ColorIndex.LAST_ENTRY];
    public static uint[]                Color         = new uint[(int)ColorIndex.LAST_ENTRY];

    public static IFont?                DefaultFont   = null;

    public static Dictionary<string,string>    CustomClasses = new Dictionary<string, string>();



    static GUIManager()
    {
      for ( int i = 0; i < Color.Length; ++i )
      {
        Color[i] = 0xffffffff;
      }
      Color[(int)ColorIndex.SCROLLBAR] = 0xff000000 | (uint)System.Drawing.SystemColors.ScrollBar.ToArgb();
      Color[(int)ColorIndex.BACKGROUND] = 0xff000000 | (uint)System.Drawing.SystemColors.Control.ToArgb();
      Color[(int)ColorIndex.ACTIVECAPTION] = 0xff000000 | (uint)System.Drawing.SystemColors.ActiveCaption.ToArgb();
      Color[(int)ColorIndex.INACTIVECAPTION] = 0xff000000 | (uint)System.Drawing.SystemColors.InactiveCaption.ToArgb();
      Color[(int)ColorIndex.MENU] = 0xff000000 | (uint)System.Drawing.SystemColors.Menu.ToArgb();
      Color[(int)ColorIndex.WINDOW] = 0xff000000 | (uint)System.Drawing.SystemColors.Window.ToArgb();
      Color[(int)ColorIndex.WINDOWFRAME] = 0xff000000 | (uint)System.Drawing.SystemColors.WindowFrame.ToArgb();
      Color[(int)ColorIndex.MENUTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.MenuText.ToArgb();
      Color[(int)ColorIndex.WINDOWTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.WindowText.ToArgb();
      Color[(int)ColorIndex.CAPTIONTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.ActiveCaptionText.ToArgb();
      Color[(int)ColorIndex.ACTIVEBORDER] = 0xff000000 | (uint)System.Drawing.SystemColors.ActiveBorder.ToArgb();
      Color[(int)ColorIndex.INACTIVEBORDER] = 0xff000000 | (uint)System.Drawing.SystemColors.InactiveBorder.ToArgb();
      Color[(int)ColorIndex.APPWORKSPACE] = 0xff000000 | (uint)System.Drawing.SystemColors.AppWorkspace.ToArgb();
      Color[(int)ColorIndex.HIGHLIGHT] = 0xff000000 | (uint)System.Drawing.SystemColors.Highlight.ToArgb();
      Color[(int)ColorIndex.HIGHLIGHTTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.HighlightText.ToArgb();
      Color[(int)ColorIndex.BTNFACE] = 0xff000000 | (uint)System.Drawing.SystemColors.ButtonFace.ToArgb();
      Color[(int)ColorIndex.BTNSHADOW] = 0xff000000 | (uint)System.Drawing.SystemColors.ButtonShadow.ToArgb();
      Color[(int)ColorIndex.GRAYTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.GrayText.ToArgb();
      Color[(int)ColorIndex.BTNTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.ControlText.ToArgb();
      Color[(int)ColorIndex.INACTIVECAPTIONTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.InactiveCaptionText.ToArgb();
      Color[(int)ColorIndex.BTNHIGHLIGHT] = 0xff000000 | (uint)System.Drawing.SystemColors.ButtonHighlight.ToArgb();
      Color[(int)ColorIndex.THREEDDKSHADOW] = 0xff000000 | (uint)System.Drawing.SystemColors.ControlDark.ToArgb();
      Color[(int)ColorIndex.THREEDDLIGHT] = 0xff000000 | (uint)System.Drawing.SystemColors.ControlLight.ToArgb();
      Color[(int)ColorIndex.INFOTEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.InfoText.ToArgb();
      Color[(int)ColorIndex.INFOBK] = 0xff000000 | (uint)System.Drawing.SystemColors.Info.ToArgb();
      Color[(int)ColorIndex.HOTLIGHT] = 0xff000000 | (uint)System.Drawing.SystemColors.HotTrack.ToArgb();
      Color[(int)ColorIndex.GRADIENTACTIVECAPTION] = 0xff000000 | (uint)System.Drawing.SystemColors.GradientActiveCaption.ToArgb();
      Color[(int)ColorIndex.GRADIENTINACTIVECAPTION] = 0xff000000 | (uint)System.Drawing.SystemColors.GradientInactiveCaption.ToArgb();
      Color[(int)ColorIndex.MENUHILIGHT] = 0xff000000 | (uint)System.Drawing.SystemColors.MenuHighlight.ToArgb();
      Color[(int)ColorIndex.MENUBAR] = 0xff000000 | (uint)System.Drawing.SystemColors.MenuBar.ToArgb();
      Color[(int)ColorIndex.NC_AREA] = 0xffffffff;
      Color[(int)ColorIndex.THIN_BORDER] = 0xff000000;
      Color[(int)ColorIndex.CURSOR] = 0xff000000 | (uint)System.Drawing.SystemColors.WindowText.ToArgb();
      Color[(int)ColorIndex.HOTTIP_BACKGROUND] = 0xc0000000 | (uint)System.Drawing.SystemColors.WindowText.ToArgb();
      Color[(int)ColorIndex.HOTTIP_TEXT] = 0xff000000 | (uint)System.Drawing.SystemColors.WindowText.ToArgb();

      for ( int i = 0; i < Color.Length; ++i )
      {
        DefaultColor[i] = Color[i];
      }
    }



    private static void AssignDefaultValues( Component component )
    {
      /*
      for ( int i = 0; i < (int)GUIConstants.eColorIndex.LAST_ENTRY; ++i )
      {
        component.Color[i] = Color[i];
      }*/
    }



    public static Component? CreateComponent( string Class )
    {
      try
      {
        // inherited custom class?
        if ( CustomClasses.ContainsKey( Class ) )
        {
          Class = CustomClasses[Class];
        }

        // ist es ein erstellbares Objekt?
        //var objHandle = Activator.CreateInstance( "AssetStudio", "AssetStudio.GUI.Components.GUI" + Class );
        var objHandle = Activator.CreateInstance( ComponentAssembly, ComponentClassPrefix + Class );
        if ( objHandle == null )
        {
          return null;
        }

        var  objUnwrapped = objHandle.Unwrap();
        if ( objUnwrapped == null )
        {
          return null;
        }

        var newComponent = (Component)objUnwrapped;

        AssignDefaultValues( newComponent );

        return newComponent;
      }
      catch ( Exception )
      {
      }

      return null;
    }



  }
}
