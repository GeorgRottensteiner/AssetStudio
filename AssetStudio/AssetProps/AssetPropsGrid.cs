using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.AssetProps
{
  
  public partial class AssetPropsGrid : AssetPropsBase
  {
    public Flobbster.Windows.Forms.PropertyTable    m_Bag = new Flobbster.Windows.Forms.PropertyTable();

    public AssetPropsGrid()
    {
      InitializeComponent();

      propertyGrid.SelectedObject = m_Bag;
    }



    public override void RefreshProperties( Assets.Item Asset )
    {
      m_Bag.Properties.Clear();
      m_Bag.EditingObject = Asset;

      RefreshPropertiesFromAsset( Asset );

      propertyGrid.SelectedObject = m_Bag;

      m_Bag.SetValue += new Flobbster.Windows.Forms.PropertySpecEventHandler( OnSetValue );
    }



    protected virtual void RefreshPropertiesFromAsset( Assets.Item Asset )
    {
    }



  }

}
