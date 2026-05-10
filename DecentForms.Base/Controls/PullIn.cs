using GR.Strings;

namespace DecentForms
{
  [ControlClass( "PullIn" )]
  public class PullIn : Screen
  {
    public PullIn( GUIManager manager ) : base( manager )
    {
    }



    public int CaptionSize { get; set; } = 20;



    public GR.Math.Rectangle CaptionRect
    {
      get
      {
        if ( ( Style & DecentForms.ComponentStyle.PULLIN_SIDE_MASK ) == DecentForms.ComponentStyle.PULLIN_BOTTOM )
        {
          return new GR.Math.Rectangle( ClientRectangle.Left, EdgeHeight( DecentForms.VisualFlagType.RAISED_BORDER ), ClientRectangle.Width, CaptionSize );
        }
        else if ( ( Style & DecentForms.ComponentStyle.PULLIN_SIDE_MASK ) == DecentForms.ComponentStyle.PULLIN_TOP )
        {
          return new GR.Math.Rectangle( ClientRectangle.Left, ClientRectangle.Bottom, ClientRectangle.Width, CaptionSize );
        }
        else if ( ( Style & DecentForms.ComponentStyle.PULLIN_SIDE_MASK ) == DecentForms.ComponentStyle.PULLIN_RIGHT )
        {
          return new GR.Math.Rectangle( EdgeWidth( DecentForms.VisualFlagType.RAISED_BORDER ), ClientRectangle.Top, CaptionSize, ClientRectangle.Height );
        }
        else if ( ( Style & DecentForms.ComponentStyle.PULLIN_SIDE_MASK ) == DecentForms.ComponentStyle.PULLIN_LEFT )
        {
          return new GR.Math.Rectangle( ClientRectangle.Right, ClientRectangle.Top, CaptionSize, ClientRectangle.Height );
        }
        return new GR.Math.Rectangle( ClientRectangle.Left, ClientRectangle.Top, 0, 0 );
      }
    }



    protected override void OnControlEvent( ControlEvent Event )
    {
      base.OnControlEvent( Event );

      switch ( Event.Type )
      {
        case ControlEvent.EventType.RECALC_CLIENT_RECT:
          if ( ( Style & DecentForms.ComponentStyle.PULLIN_SIDE_MASK ) == DecentForms.ComponentStyle.PULLIN_BOTTOM )
          {
            _ClientRect.Offset( 0, CaptionSize );
            _ClientRect.Size = new GR.Math.Size( ClientRectangle.Width, ClientRectangle.Height - CaptionSize );
          }
          else if ( ( Style & DecentForms.ComponentStyle.PULLIN_SIDE_MASK ) == DecentForms.ComponentStyle.PULLIN_TOP )
          {
            _ClientRect.Offset( 0, 0 );
            _ClientRect.Size = new GR.Math.Size( ClientRectangle.Width, ClientRectangle.Height - CaptionSize );
          }
          else if ( ( Style & DecentForms.ComponentStyle.PULLIN_SIDE_MASK ) == DecentForms.ComponentStyle.PULLIN_RIGHT )
          {
            _ClientRect.Offset( CaptionSize, 0 );
            _ClientRect.Size = new GR.Math.Size( ClientRectangle.Width - CaptionSize, ClientRectangle.Height );
          }
          else if ( ( Style & DecentForms.ComponentStyle.PULLIN_SIDE_MASK ) == DecentForms.ComponentStyle.PULLIN_LEFT )
          {
            _ClientRect.Offset( 0, 0 );
            _ClientRect.Size = new GR.Math.Size( ClientRectangle.Width - CaptionSize, ClientRectangle.Height );
          }
          break;
      }
    }



    public override void PropertiesToXML( XMLElement xmlComponent )
    {
      xmlComponent.AddAttribute( "CaptionSize", CaptionSize.ToString() );
      base.PropertiesToXML( xmlComponent );
    }



    public override bool ParseFromXML( XMLElement elementAsset )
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