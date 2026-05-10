using System.Runtime.InteropServices;
using Xtreme;



namespace DecentForms
{
  public class FontX : IFont
  {
    public XMFont         NativeHandle { get; private set; }



    public FontX( XMFont font )
    {
      NativeHandle = font;
    }



    public GR.Math.Rectangle MeasureText( string text )
    {
      return new GR.Math.Rectangle( 0, 0, NativeHandle.TextLength( text ), NativeHandle.TextHeight( text ) );
    }
  }
}
