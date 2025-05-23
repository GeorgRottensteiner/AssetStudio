using System;
using System.Collections.Generic;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.AssetProps
{
  public partial class LayerProps : AssetPropsBase
  {
    protected Assets.LayeredTileMap       _Map = null;
    protected Layers.Layerbase            _Layer = null;
    protected LayeredTileMapProps         _MapProps = null;

    public bool                           m_ModifyingNow = false;



    public LayerProps()
    {
    }



    public LayerProps( Assets.LayeredTileMap Map, Layers.Layerbase Layer, LayeredTileMapProps MapProps )
    {
      _Map        = Map;
      _Layer      = Layer;
      _MapProps   = MapProps;

      m_Project = _Map.Project;
    }



    public Layers.Layerbase Layer
    {
      get
      {
        return _Layer;
      }
    }



    public virtual void RefreshFromLayer()
    {
    }



  }



}
