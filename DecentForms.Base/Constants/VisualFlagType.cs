namespace DecentForms
{
  [Flags]
  public enum VisualFlagType : uint
  {
    DEFAULT               = 0,
    SUNKEN_BORDER         = 0x00000001,
    FLAT_BORDER           = 0x00000002,
    RAISED_BORDER         = 0x00000004,
    TRANSPARENT_BKGND     = 0x00000008,   // es wird kein Hintergrund dargestellt
    REPEAT_BKGND          = 0x00000010,   // Hintergrund wird gekachelt
    REPEAT_BORDER         = 0x00000020,   // repeat border to fill area instead of scaling
    HIDE_FOCUS_RECT       = 0x00000100    // Focusrect nicht anzeigen
  }


}
