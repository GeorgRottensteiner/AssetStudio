using AssetStudio.PropertyGrid;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetStudio.AssetProps
{
  public class AssetPropsContext
  {
    public AssetProject               Project;
    public Assets.Item                Asset;
    public AssetPropsBase             PropsDialog;
    public CustomPropertyDescriptor   Property;
  }
}
