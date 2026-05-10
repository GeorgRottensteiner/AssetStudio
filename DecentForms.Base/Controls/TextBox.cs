using GR.Strings;
using System.ComponentModel;

namespace DecentForms
{
  [ControlClass( "Edit" )]
  public class TextBox : Control
  {
    public TextBox( GUIManager manager ) : base( manager )
    {
      //AccessibleRole = AccessibleRole.PushButton;
      Flags = ComponentFlagType.TAB_STOP;
    }



    private int         _SelectionAnchor  = -1;
    private int         _CaretPos         = -1;

    private int         _MaxCharacters    = 0;
    private string      _AllowedCharacters = "";



    public int MaxCharacters
    {
      get
      {
        return _MaxCharacters;
      }
      set
      {
        if ( value >= 0 )
        {
          _MaxCharacters = value;
          if ( Text.Length > _MaxCharacters )
          {
            Text = Text.Substring( 0, _MaxCharacters );
          }
          Invalidate();
        }
      }
    }



    public string AllowedCharacters
    {
      get
      {
        return _AllowedCharacters;
      }
      set
      {
        _AllowedCharacters = value;
        Invalidate();
      }
    }



    protected override void OnControlEvent( ControlEvent Event )
    {
      switch ( Event.Type )
      {
        case ControlEvent.EventType.FOCUS_LOST:
          Invalidate();
          break;
        case ControlEvent.EventType.FOCUSED:
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_ENTER:
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_LEAVE:
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_DOWN:
          if ( CanBeFocused )
          {
            Focus();
          }
          Capture = true;
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_UP:
          Capture = false;
          Invalidate();
          break;
        case ControlEvent.EventType.KEY_DOWN:
          break;
        case ControlEvent.EventType.KEY_UP:
          break;
      }
      base.OnControlEvent( Event );
    }



    protected override void OnPaint( ControlRenderer Renderer )
    {
      Renderer.DrawText( Text, ClientRectangle.X, ClientRectangle.Y, ClientSize.Width, ClientSize.Height, TextAlignment.LEFT | TextAlignment.CENTERED_V, 0xff000000 );
    }



    public void SelectAll()
    {
      if ( ( _SelectionAnchor != 0 )
      ||   ( _CaretPos != Text.Length ) )
      {
        _SelectionAnchor  = 0;
        _CaretPos         = Text.Length;
        Invalidate();
      }
    }



    public override void PropertiesToXML( XMLElement xmlComponent )
    {
      if ( MaxCharacters != 0 )
      {
        xmlComponent.AddAttribute( "MaxCharacters", MaxCharacters.ToString() );
      }
      if ( !string.IsNullOrEmpty( AllowedCharacters ) )
      {
        xmlComponent.AddAttribute( "AllowedCharacters", AllowedCharacters );
      }

      base.PropertiesToXML( xmlComponent );
    }



    public override bool ParseFromXML( XMLElement elementAsset )
    {
      if ( !base.ParseFromXML( elementAsset ) )
      {
        return false;
      }

      if ( elementAsset.HasAttribute( "MaxCharacters" ) )
      {
        MaxCharacters = GR.Convert.ToI32( elementAsset.Attribute( "MaxCharacters" ) );
      }
      if ( elementAsset.HasAttribute( "AllowedCharacters" ) )
      {
        AllowedCharacters = elementAsset.Attribute( "AllowedCharacters" );
      }
      return true;
    }



  }
}