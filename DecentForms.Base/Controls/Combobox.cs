using DecentForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DecentForms
{
  [ControlClass( "Combobox" )]
  public partial class Combobox : Control
  {
    private Button    _popupButton;



    public Combobox( GUIManager manager ) : base( manager )
    {
      VisualFlags = VisualFlagType.SUNKEN_BORDER;
      Flags = ComponentFlagType.TAB_STOP;
      RecalcClientRect();

      _popupButton = (Button)manager.CreateComponent( "Button" )!;
      _popupButton.IsHiddenInDesigner = true;
      _popupButton.SuspendLayout();

      _popupButton.SetCustomTextureSection( CustomTextureSections.BUTTON, manager.GetSystemImage( SystemImage.COMBO_ARROW_DOWN ) );

      Controls.Add( _popupButton );
    }



    protected override void OnPaint( ControlRenderer Renderer )
    {
      Renderer.DrawText( Text, ClientRectangle.X, ClientRectangle.Y, ClientSize.Width, ClientSize.Height, TextAlignment.LEFT | TextAlignment.CENTERED_V, 0xff000000 );
    }



    protected override void OnControlEvent( ControlEvent Event )
    {
      switch ( Event.Type )
      {
        case ControlEvent.EventType.SIZE_CHANGED:
          base.OnControlEvent( Event );
          _popupButton.Bounds = new GR.Math.Rectangle( ClientRectangle.Right - 20, 0, 20, ClientSize.Height );
          return;
      }
      base.OnControlEvent( Event );
    }



  }
}
