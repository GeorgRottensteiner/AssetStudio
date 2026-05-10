namespace DecentForms
{
  [Flags]
  public enum AnchorStyles
  {
    /// <summary>
    ///  The control is anchored to the top edge of its container.
    /// </summary>
    TOP = 0x01,

    /// <summary>
    ///  The control is anchored to the bottom edge of its container.
    /// </summary>
    BOTTOM = 0x02,

    /// <summary>
    ///  The control is anchored to the left edge of its container.
    /// </summary>
    LEFT = 0x04,

    /// <summary>
    ///  The control is anchored to the right edge of its container.
    /// </summary>
    RIGHT = 0x08,

    /// <summary>
    ///  The control is not anchored to any edges of its container.
    /// </summary>
    NONE = 0,
  }



}