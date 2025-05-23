using System.Runtime.InteropServices;



namespace DecentForms
{
  public class FontWF : IFont
  {
    public Font         NativeHandle { get; private set; }



    public FontWF( Font font )
    {
      NativeHandle = font;
    }



    public GR.Math.Rectangle MeasureText( string text )
    {
      var size = System.Windows.Forms.TextRenderer.MeasureText( text, NativeHandle );
      return new GR.Math.Rectangle( 0, 0, size.Width, size.Height );
    }
  }
}
