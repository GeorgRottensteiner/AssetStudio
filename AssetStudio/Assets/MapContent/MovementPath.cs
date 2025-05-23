using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.Assets.MapContent
{
  public class MovementPath
  {
    public enum Type
    {
      ABSOLUTE = 0,
      RELATIVE
    }

    public class Step
    {
      public float              FrameLength = 1.0f;
      public Type               Type = Type.ABSOLUTE;
      public GR.Math.Vector     StartPos = new GR.Math.Vector();
      public GR.Math.Vector     EndPos = new GR.Math.Vector();
    }

    public string       Name = "";
    public List<Step>   Steps = new List<Step>();
  }
}
