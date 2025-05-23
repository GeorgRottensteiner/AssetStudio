using System;
using System.Collections.Generic;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    public partial class FlagLayerProps : LayerProps
    {
      private Layers.FlagLayer            _FlagLayer = null;



      public FlagLayerProps( Assets.LayeredTileMap Map, Layers.FlagLayer FlagLayer, LayeredTileMapProps MapProps ) :
        base( Map, FlagLayer, MapProps )
      {
        _FlagLayer = FlagLayer;

        InitializeComponent();
      }



      public override void RefreshFromLayer()
      {
        editFlagValue.Text = _Map.CurrentFlagValue.ToString( "X8" );
      }



      private void editFlagValue_TextChanged( object sender, EventArgs e )
      {
        _Map.CurrentFlagValue = GR.Convert.ToU32( editFlagValue.Text, 16 );
      }



    }
  }
}
