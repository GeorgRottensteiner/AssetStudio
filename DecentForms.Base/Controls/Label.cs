namespace DecentForms
{
  [ControlClass( "Label" )]
  public class Label : Control
  {
    public Label( GUIManager manager ) : base( manager )
    {
    }

    protected override void OnPaint( ControlRenderer Renderer )
    {
      Renderer.DrawText( Text, 0, 0, ClientSize.Width, ClientSize.Height, TextAlignment, Color( ColorIndex.WINDOWTEXT ) );
    }



  }
}