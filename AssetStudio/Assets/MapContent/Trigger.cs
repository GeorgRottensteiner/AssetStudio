using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.Assets.MapContent
{
  public class Trigger
  {
    public enum Type
    {
      UNKNOWN = 0,
      EXTRA_DATA
    }

    [Flags]
    public enum Flags
    {
      NONE                    = 0,
      TRIGGER_ON_ENTER        = 0x00000001,
      TRIGGER_ON_INSIDE       = 0x00000002,
      TRIGGER_ON_LEAVE        = 0x00000004,
      TRIGGER_ONCE            = 0x00000008,
      TRIGGER_ON_ACTION       = 0x00000010,
      TRIGGER_ON_FULL_INSIDE  = 0x00000020,
      TRIGGERED               = 0x00010000
    }


    public int ID = -1;
    public int ExtraDataID = -1;
    public System.Drawing.Rectangle Rect = new System.Drawing.Rectangle();
    public Flags  TriggerFlags = Flags.TRIGGER_ON_ENTER;
    public Type TriggerType = Type.UNKNOWN;

    // TODO - Extra Data
    /*
    public int ID = -1;
    public int Param1 = 0;
    public int Param2 = 0;
    public int Param3 = 0;
    public int Param4 = 0;
    public string Param = "";*/
  }
}
