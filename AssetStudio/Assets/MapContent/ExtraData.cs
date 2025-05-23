using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.Assets.MapContent
{
  public class ExtraData
  {
    public enum Type
    {
      UNKNOWN = 0,
      SCRIPT,
      WARP,
      PATH
    }

    public Type ExtraDataType = Type.UNKNOWN;
    public int ID = -1;
    public int Param1 = 0;
    public int Param2 = 0;
    public int Param3 = 0;
    public int Param4 = 0;
    public string Param = "";
  }
}
