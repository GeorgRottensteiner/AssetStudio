namespace DecentForms
{
  public interface IControlRenderer
  {
    void DrawLine( int X1, int Y1, int X2, int Y2, uint Color );
    void DrawRaisedRectangle( int X, int Y, int Width, int Height, uint BaseColor );

    void FillCircle( int X, int Y, int Width, int Height, uint BaseColor );

    // the actual text drawing implementation
    void InternalDrawText( IFont font, int x, int y, string text, uint color );
    void DrawDisabledText( string Text, int BoundsX, int BoundsY, int Width, int Height, TextAlignment Alignment, int DX = 0, int DY = 0 );

    void DrawFocusRect( int X, int Y, int Width, int Height, uint Color );

    void RenderButton( bool MouseOver, bool Pushed, bool IsDefaultButton, Button.ButtonStyle Style );
    void RenderCheckBox( string Text, ContentAlignment Alignment, bool MouseOver, bool Pushed, bool Checked );
    void RenderRadioButton( string Text, ContentAlignment Alignment, bool MouseOver, bool Pushed, bool Checked );

    void RenderScrollbarSlider( int X, int Y, int Width, int Height, bool MouseOver, bool Pushed );

    void RenderFullControl( Control control );

    /*
    void RenderGroupBox( string Text );
    void RenderListBox();

    void RenderTabControlTab( System.Drawing.Rectangle Rect, string Text, bool MouseOver, bool Selected );
    void RenderTabControl();

    void RenderTreeView();*/


    static float DPIX { get; }
    static float DPIY { get; }

    IImage? GetStateBitmap( IImage? Bitmap, bool Enabled );
    IImage? GetGrayScaleBitmap( IImage Image );
    IImage? GetImageStretchedDPI( IImage? image );
    IImage? CreateImage( string imageDataHex, int width, int height, GR.Image.ImageFormat format );


  }
}
