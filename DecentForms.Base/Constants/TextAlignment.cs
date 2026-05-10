namespace DecentForms
{
  [Flags]
  public enum TextAlignment
  {
    LEFT                    = 0x00000001,
    RIGHT                   = 0x00000002,
    CENTERED_H              = 0x00000003,
    TOP                     = 0x00000004,
    BOTTOM                  = 0x00000008,
    CENTERED_V              = 0x0000000c,
    MULTILINE               = 0x00000010,
    AUTOWRAP                = 0x00000020,
    SHADOW_OFFSET           = 0x00000040,
    DEFAULT                 = CENTERED_H | CENTERED_V,
    CENTERED                = CENTERED_H | CENTERED_V
  }
}
