using AssetStudio.Assets;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  public partial class FormLayerProperties : Form
  {
    private Assets.LayeredTileMap   m_Map = null;

    private string            m_Name = "";

    private int               m_Width = 20;
    private int               m_Height = 20;
    private int               m_TileWidth = 32;
    private int               m_TileHeight = 32;
    private Layers.LayerType  m_Type = Layers.LayerType.TILES;
    private bool              m_RelativeSpeed = false;
    private Layers.LayerVisibility    m_Visibility = Layers.LayerVisibility.OPAQUE;
    


    public LayerTypeDesc LayerDesc 
    {
      get
      {
        LayerTypeDesc  desc = new LayerTypeDesc( m_Type, m_Name );
        return desc;
      }
    }

    public class LayerTypeDesc
    {
      public Layers.LayerType    Type = Layers.LayerType.TILES;
      public string       Desc = "";

      public LayerTypeDesc( Layers.LayerType Type, string Desc )
      {
        this.Type = Type;
        this.Desc = Desc;
      }

      public override string ToString()
      {
        return Desc;
      }
    };

    public class LayerVisibilityDesc
    {
      public Layers.LayerVisibility    Visibility = Layers.LayerVisibility.OPAQUE;
      public string       Desc = "";

      public LayerVisibilityDesc( Layers.LayerVisibility Visibility, string Desc )
      {
        this.Visibility = Visibility;
        this.Desc = Desc;
      }

      public override string ToString()
      {
        return Desc;
      }
    };

    public string LayerName
    {
      get
      {
        return m_Name;
      }
    }

    public int LayerWidth
    {
      get
      {
        return m_Width;
      }
    }

    public int LayerHeight
    {
      get
      {
        return m_Height;
      }
    }

    public int TileWidth
    {
      get
      {
        return m_TileWidth;
      }
    }

    public int TileHeight
    {
      get
      {
        return m_TileHeight;
      }
    }

    public Layers.LayerType Type
    {
      get
      {
        return m_Type;
      }
    }

    public Layers.LayerVisibility Visibility
    {
      get
      {
        return m_Visibility;
      }
    }

    public bool RelativeSpeed
    {
      get
      {
        return m_RelativeSpeed;
      }
    }



    public FormLayerProperties( Assets.LayeredTileMap map )
    {
      m_Map = map;

      InitializeComponent();

      foreach ( Layers.LayerType type in Enum.GetValues( typeof( Layers.LayerType ) ) )
      {
        comboLayerType.Items.Add( new LayerTypeDesc( type, FormAssetStudio.GetEnumDescription( type ) ) );
      }
      comboLayerType.SelectedIndex = 0;

      foreach ( Layers.LayerVisibility visibility in Enum.GetValues( typeof( Layers.LayerVisibility ) ) )
      {
        comboLayerVisibility.Items.Add( new LayerVisibilityDesc( visibility, FormAssetStudio.GetEnumDescription( visibility ) ) );
      }
      comboLayerVisibility.SelectedIndex = 0;

      if ( m_Map.m_Layers.Count > 0 )
      {
        if ( m_Map.m_Layers[0] is Layers.TileLayer )
        {
          m_Width   = ( (Layers.TileLayer)m_Map.m_Layers[0] ).LogicalWidth;
          m_Height  = ( (Layers.TileLayer)m_Map.m_Layers[0] ).LogicalHeight;

          m_TileWidth = ( (Layers.TileLayer)m_Map.m_Layers[0] ).TileSpacingX;
          m_TileHeight = ( (Layers.TileLayer)m_Map.m_Layers[0] ).TileSpacingY;
        }
      }

      editName.Text       = "New Layer";
      editWidth.Text      = m_Width.ToString();
      editHeight.Text     = m_Height.ToString();
      editTileWidth.Text  = m_TileWidth.ToString();
      editTileHeight.Text = m_TileHeight.ToString();
      checkRelativeSpeed.Checked = false;
      editName.SelectAll();
      ActiveControl = editName;
    }



    public FormLayerProperties( Assets.LayeredTileMap map, Layers.Layerbase layer )
    {
      m_Map = map;

      InitializeComponent();

      foreach ( Layers.LayerType type in Enum.GetValues( typeof( Layers.LayerType ) ) )
      {
        int item = comboLayerType.Items.Add( new LayerTypeDesc( type, FormAssetStudio.GetEnumDescription( type ) ) );
        if ( type == layer.Type )
        {
          comboLayerType.SelectedIndex = item;
        }
      }
      if ( comboLayerType.SelectedIndex == -1 )
      {
        comboLayerType.SelectedIndex = 0;
      }

      foreach ( Layers.LayerVisibility visibility in Enum.GetValues( typeof( Layers.LayerVisibility ) ) )
      {
        int item = comboLayerVisibility.Items.Add( new LayerVisibilityDesc( visibility, FormAssetStudio.GetEnumDescription( visibility ) ) );
        if ( visibility == layer.Visibility )
        {
          comboLayerVisibility.SelectedIndex = item;
        }
      }
      if ( comboLayerVisibility.SelectedIndex == -1 )
      {
        comboLayerVisibility.SelectedIndex = 0;
      }

      editName.Text = layer.Name;

      if ( LayeredTileMap.IsTileBased( layer ) )
      {
        Layers.TileLayer tileLayer = (Layers.TileLayer)layer;

        editWidth.Text = ( tileLayer.Width / tileLayer.TileSpacingX ).ToString();
        editHeight.Text = ( tileLayer.Height / tileLayer.TileSpacingY ).ToString();

        editTileWidth.Text = tileLayer.TileSpacingX.ToString();
        editTileHeight.Text = tileLayer.TileSpacingY.ToString();
      }
      else if ( layer.Type == Layers.LayerType.FLAGS )
      {
        Layers.FlagLayer flagLayer = (Layers.FlagLayer)layer;

        editWidth.Text = ( flagLayer.Width / flagLayer.TileSpacingX ).ToString();
        editHeight.Text = ( flagLayer.Height / flagLayer.TileSpacingY ).ToString();

        editTileWidth.Text = flagLayer.TileSpacingX.ToString();
        editTileHeight.Text = flagLayer.TileSpacingY.ToString();
      }
      else
      {
        editWidth.Text = layer.Width.ToString();
        editHeight.Text = layer.Height.ToString();
      }
      checkRelativeSpeed.Checked = layer.RelativeSpeed;
      
      editName.SelectAll();
      editName.Focus();
    }



    private void btnOK_Click( object sender, EventArgs e )
    {
      m_Name = editName.Text;
      m_Width = System.Convert.ToInt32( editWidth.Text );
      m_Height = System.Convert.ToInt32( editHeight.Text );
      m_TileWidth = GR.Convert.ToI32( editTileWidth.Text );
      m_TileHeight = GR.Convert.ToI32( editTileHeight.Text );
      m_Type = ( (LayerTypeDesc)comboLayerType.SelectedItem ).Type;
      m_Visibility = ( (LayerVisibilityDesc)comboLayerVisibility.SelectedItem ).Visibility;
      DialogResult = DialogResult.OK;
      Close();
    }



    private void comboLayerType_SelectedIndexChanged( object sender, EventArgs e )
    {
      Layers.LayerType   Type = ( (LayerTypeDesc)comboLayerType.SelectedItem ).Type;

      editTileWidth.Enabled = ( Type != Layers.LayerType.FREE_SECTION );
      editTileHeight.Enabled = ( Type != Layers.LayerType.FREE_SECTION );
    }



    private void checkRelativeSpeed_CheckedChanged( object sender, EventArgs e )
    {
      Layers.LayerType   Type = ( (LayerTypeDesc)comboLayerType.SelectedItem ).Type;

      m_RelativeSpeed = checkRelativeSpeed.Checked;
    }



    private void comboLayerVisibility_SelectedIndexChanged( object sender, EventArgs e )
    {

    }

  }
}
