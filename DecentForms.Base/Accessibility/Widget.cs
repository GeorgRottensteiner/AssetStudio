using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecentForms
{
  public class Widget
  {
    public GR.Math.Rectangle Bounds { get; set; }

    public WidgetRole AccessibilityRole { get; internal set; } = WidgetRole.PANEL;
  }
}
