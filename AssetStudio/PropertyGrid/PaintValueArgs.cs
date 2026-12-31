using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace AssetStudio.PropertyGrid
{
  public class PaintValueArgs
  {
    public readonly Graphics Graphics;
    public readonly Rectangle Bounds;
    public readonly object Value;
    public readonly object Context = null;

    // override to provide custom text to display on the painted value
    public string   DisplayText = "";


    public PaintValueArgs( Graphics g, Rectangle bounds, object value, object context )
    {
      Graphics = g;
      Bounds = bounds;
      Value = value;
      Context = context;

      DisplayText = ( value != null ) ? value.ToString() : "";
    }

  }



}
