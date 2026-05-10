namespace DecentForms
{
  public interface IFont
  {
    GR.Math.Rectangle MeasureText( string text = "äöüÄÖÜygz,;" );
    //System.Windows.Forms.TextRenderer.MeasureText(_Text, _NodeFont ?? _Owner.Font ).Width;
  }
}
