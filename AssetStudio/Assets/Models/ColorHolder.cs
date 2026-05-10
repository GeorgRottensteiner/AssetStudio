using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetStudio.Assets.Models
{
  internal class ColorHolder
  {
    public bool UseDefault { get; set; }
    public int ColorIndex { get; set; }
    public uint ColorValue { get; set; }



    public ColorHolder()
    {
      UseDefault = true;
      ColorIndex = 0;
      ColorValue = 0;
    }



    public ColorHolder( bool useDefault, int colorIndex, uint colorValue )
    {
      UseDefault = useDefault;
      ColorIndex = colorIndex;
      ColorValue = colorValue;
    }



    public override string ToString()
    {
      if ( UseDefault )
      {
        return "[Default]";
      }
      return $"#{ColorValue:X8}";
    }


  }
}
