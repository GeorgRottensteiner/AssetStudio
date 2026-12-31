using GR.Math;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace DecentForms
{
  public class GUIManager
  {
    public string                 ComponentAssembly = "";
    public string                 ComponentClassPrefix = "";
    public IControlRenderer?      Renderer;

    public uint[]                 DefaultColor  = new uint[(int)ColorIndex.LAST_ENTRY];
    public uint[]                 Color         = new uint[(int)ColorIndex.LAST_ENTRY];

    public string[]               TextureSectionNames = new string[(int)DecentForms.SectionType.EDGE_LAST_ENTRY];
    public IImage[]               TextureSection = new IImage[(int)SectionType.EDGE_LAST_ENTRY];

    private Dictionary<DecentForms.CustomTextureSections, string> _CustomTextureSectionNames = new Dictionary<DecentForms.CustomTextureSections, string>();
    private Dictionary<CustomTextureSections, IImage>             _CustomTextureSections = new Dictionary<CustomTextureSections, IImage>();

    private Dictionary<SystemImage, IImage>                       _SystemImageCache = new Dictionary<SystemImage, IImage>();

    public string                 DefaultFontName = ""; 
    public IFont?                 DefaultFont   = null;
    public IFont?                 NoFontDefinedFallbackFont = null;

    public Dictionary<string,string>    CustomClasses = new Dictionary<string, string>();

    public string                 DatabaseAsset = "";
    public string                 DatabaseTable = "";



    public GUIManager()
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



    private void AssignDefaultValues( Control control )
    {
      for ( int i = 0; i < (int)DecentForms.ColorIndex.LAST_ENTRY; ++i )
      {
        control.SetColor( (ColorIndex)i, Color[i] );
      }
    }



    public List<string> EnumerateAllClasses()
    {
      var result =new List<string>();
      foreach ( var assembly in AppDomain.CurrentDomain.GetAssemblies() )
      {
        foreach ( Type type in assembly.GetTypes() )
        {
          if ( type.GetCustomAttributes( typeof( ControlClassAttribute ), true ).Length > 0 )
          {
            var attribute = (ControlClassAttribute)type.GetCustomAttributes( typeof( ControlClassAttribute ), true )[0];
            result.Add( attribute.ClassName );
          }
        }
      }
      return result;
    }



    private Type? FindTypeForClass( string controlClass )
    {
      foreach ( var assembly in AppDomain.CurrentDomain.GetAssemblies() )
      {
        foreach ( Type type in assembly.GetTypes() )
        {
          if ( type.GetCustomAttributes( typeof( ControlClassAttribute ), false ).Length > 0 )
          {
            var attribute = (ControlClassAttribute)type.GetCustomAttributes( typeof( ControlClassAttribute ), true )[0];
            if ( attribute.ClassName == controlClass )
            {
              return type;
            }
          }
        }
      }
      return null;
    }



    public Control? CreateComponent( string Class )
    {
      try
      {
        // inherited custom class?
        if ( CustomClasses.ContainsKey( Class ) )
        {
          Class = CustomClasses[Class];
        }

        Type?  controlType = FindTypeForClass( Class );
        if ( controlType == null )
        {
          Debug.Log( $"No type found for class '{Class}'" );
          return null;
        }

        // ist es ein erstellbares Objekt?
        //var objHandle = Activator.CreateInstance( "AssetStudio", "AssetStudio.GUI.Components.GUI" + Class );
        //var objHandle = Activator.CreateInstance( ComponentAssembly, ComponentClassPrefix + Class );
        var objHandle = Activator.CreateInstance( controlType, new object[] { this } );
        if ( objHandle == null )
        {
          Debug.Log( $"Failed to create instance of type '{controlType}'" );
          return null;
        }

        /*
        var  objUnwrapped = objHandle.Unwrap();
        if ( objUnwrapped == null )
        {
          return null;
        }*/

        var newComponent = (Control)objHandle;
        newComponent.GUIManager = this;

        AssignDefaultValues( newComponent );

        newComponent.RaiseControlEvent( ControlEvent.EventType.CREATED );

        return newComponent;
      }
      catch ( Exception ex )
      {
        Debug.Log( $"Failed to create GUI component for class '{Class}': {ex.ToString()}" );
        return null;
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



    public string CustomTextureSectionName( CustomTextureSections customSection )
    {
      if ( _CustomTextureSectionNames.TryGetValue( customSection, out string? value ) )
      {
        return value;
      }
      return "";
    }



    public IImage? CustomTextureSection( CustomTextureSections section )
    {
      if ( _CustomTextureSections.TryGetValue( section, out IImage? value ) )
      {
        return value;
      }
      return null;
    }



    public void SetCustomTextureSectionName( CustomTextureSections section, string name )
    {
      _CustomTextureSectionNames[section] = name;
    }



    public void SetCustomTextureSection( CustomTextureSections section, IImage image )
    {
      _CustomTextureSections[section] = image;
    }



    public int GetSystemValue( SystemValue value )
    {
      switch ( value )
      {
        case SystemValue.DOUBLE_CLICK_MAX_DELAY_MS:
          return 500;
        case SystemValue.DOUBLE_CLICK_MAX_MOVE_DISTANCE_PIXELS_X:
          return 36;
        case SystemValue.DOUBLE_CLICK_MAX_MOVE_DISTANCE_PIXELS_Y:
          return 36;
        case SystemValue.SCROLLBAR_WIDTH:
          return 16;
        case SystemValue.SCROLLBAR_HEIGHT:
          return 16;
      }
      return 0;
    }



    public bool GetSystemImageSource( SystemImage image, out string imageData32bit, out int width, out int height, out GR.Image.ImageFormat format )
    {
      imageData32bit = string.Empty;
      width = 0;
      height = 0;
      format = GR.Image.ImageFormat.UNKNOWN;
      switch ( image )
      {
        case SystemImage.ARROW_LEFT:
          width = 12;
          height = 12;
          imageData32bit = "DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00";
          format = GR.Image.ImageFormat.A8R8G8B8;
          return true;
        case SystemImage.ARROW_RIGHT:
          width = 12;
          height = 12;
          imageData32bit = "DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00";
          format = GR.Image.ImageFormat.A8R8G8B8;
          return true;
        case SystemImage.ARROW_UP:
          width = 12;
          height = 12;
          imageData32bit = "DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FF000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00";
          format = GR.Image.ImageFormat.A8R8G8B8;
          return true;
        case SystemImage.ARROW_DOWN:
          width = 12;
          height = 12;
          imageData32bit = "DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FF000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00";
          format = GR.Image.ImageFormat.A8R8G8B8;
          return true;
        case SystemImage.COMBO_ARROW_DOWN:
          width = 12;
          height = 12;
          imageData32bit = "DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000000000000000000000000000000000000000000000000000FFDADADA00DADADA00DADADA00DADADA00000000FF000000FF00000000000000000000000000000000000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00000000FF00000000000000000000000000000000000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF0000000000000000000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF0000000000000000000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FF000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00000000FF000000FFDADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00DADADA00";
          format = GR.Image.ImageFormat.A8R8G8B8;
          return true;
      }
      return false;
    }



    public IImage? GetSystemImage( SystemImage image )
    {
      if ( _SystemImageCache.TryGetValue( image, out IImage? cachedImage ) )
      {
        return cachedImage;
      }

      if ( Renderer == null )
      {
        return null;
      }

      if ( !GetSystemImageSource( image, out string imageData, out int width, out int height, out var format ) )
      {
        return null;
      }

      var img = Renderer.CreateImage( imageData, width, height, format );
      if ( img == null )
      {
        return null;
      }
      _SystemImageCache.Add( image, img );

      return img;
    }




  }
}
