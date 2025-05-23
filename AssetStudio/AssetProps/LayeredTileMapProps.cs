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
    public partial class LayeredTileMapProps : AssetPropsBase
    {
      public Assets.LayeredTileMap      m_Map = null;

      public bool                       m_ModifyingNow = false;

      private LayerProps                m_LayerProps = null;



      public enum ColumnIndex
      {
        VISIBLE = 0,
        TYPE = 1,
        VISIBILITY = 2,
        NAME = 3,
        TILESET = 4
      };



      public LayeredTileMapProps( Assets.LayeredTileMap Anim )
      {
        m_Map = Anim;
        m_Project = Anim.Project;
        InitializeComponent();
      }



      private void RemoveLayerProps()
      {
        if ( m_LayerProps != null )
        {
          groupLayer.Controls.Remove( m_LayerProps );
          m_LayerProps.Dispose();
          m_LayerProps = null;
        }
      }



      private void UpdateLayerProps()
      {
        if ( ( m_LayerProps != null )
        &&   ( m_LayerProps.Layer != m_Map.m_Layers[m_Map.CurrentLayer] ) )
        {
          RemoveLayerProps();
        }

        if ( ( m_Map.CurrentLayer < 0 )
        ||   ( m_Map.CurrentLayer >= m_Map.m_Layers.Count ) )
        {
          return;
        }

        var layer = m_Map.m_Layers[m_Map.CurrentLayer];

        switch ( layer.Type )
        {
          case Layers.LayerType.TILES:
          case Layers.LayerType.COLLISION:
            m_LayerProps = new TileLayerProps( m_Map, (Layers.TileLayer)layer, this );
            break;
          case Layers.LayerType.FLAGS:
            m_LayerProps = new FlagLayerProps( m_Map, (Layers.FlagLayer)layer, this );
            break;
          case Layers.LayerType.FREE_SECTION:
            m_LayerProps = null;
            break;
          default:
            throw new NotImplementedException( "Unsupported layer type " + layer.Type );
        }
        if ( m_LayerProps != null )
        {
          m_LayerProps.Parent = groupLayer;
          m_LayerProps.Location = new Point( 20, 20 );
          m_LayerProps.Dock = DockStyle.Fill;

          m_LayerProps.RefreshFromLayer();
        }
      }



      public override void RefreshProperties( AssetStudio.Assets.Item Asset )
      {
        m_Map = (Assets.LayeredTileMap)Asset;

        RemoveLayerProps();

        editFilename.Text = m_Map.Filename;

        
        listLayers.Items.Clear();

        int     mainLayer = -1;
        foreach ( Layers.Layerbase layer in m_Map.m_Layers )
        {
          ListViewItem    AItem = new ListViewItem();

          AItem.Text = layer.Visible ? "X" : "";
          AItem.SubItems.Add( AssetProject.EnumDesc( layer.Type ) );
          AItem.SubItems.Add( AssetProject.EnumDesc( layer.Visibility ) );
          AItem.SubItems.Add( layer.Name );
          AItem.Tag = layer;
          if ( layer is Layers.TileLayer )
          {
            Layers.TileLayer  tileLayer = (Layers.TileLayer)layer;
            AItem.SubItems.Add( tileLayer.Tileset );
          }
          else
          {
            AItem.SubItems.Add( "" );
          }

          listLayers.Items.Add( AItem );
          if ( layer.Name.ToUpper() == "MAIN" )
          {
            mainLayer = listLayers.Items.Count - 1;
          }
        }
        if ( mainLayer != -1 )
        {
          listLayers.Items[mainLayer].Selected = true;
        }
        else if ( listLayers.Items.Count != 0 )
        {
          listLayers.Items[0].Selected = true;
        }
      }



      private void btnAddFrame_Click( object sender, EventArgs e )
      {
        FormLayerProperties layerProps = new FormLayerProperties( m_Map );

        if ( layerProps.ShowDialog() == DialogResult.OK )
        {
          Layers.Layerbase   layer = null;

          if ( layerProps.LayerDesc.Type == Layers.LayerType.FREE_SECTION )
          {
            layer = new Layers.SectionedLayer();
          }
          else if ( layerProps.LayerDesc.Type == Layers.LayerType.FLAGS )
          {
            Layers.FlagLayer   tLayer = new Layers.FlagLayer();
            layer = tLayer;

            tLayer.TileSpacingX = layerProps.TileWidth;
            tLayer.TileSpacingY = layerProps.TileHeight;
          }
          else
          {
            Layers.TileLayer   tLayer = new Layers.TileLayer();
            layer = tLayer;

            tLayer.TileSpacingX = layerProps.TileWidth;
            tLayer.TileSpacingY = layerProps.TileHeight;
          }

          ListViewItem            AItem = new ListViewItem();

          layer.Name = layerProps.LayerName;
          
          layer.Resize( layerProps.LayerWidth, layerProps.LayerHeight );
          layer.Type = layerProps.Type;
          layer.Visibility = layerProps.Visibility;

          AItem.Text = layer.Visible ? "X" : "";
          AItem.SubItems.Add( AssetProject.EnumDesc( layer.Type ) );
          AItem.SubItems.Add( AssetProject.EnumDesc( layer.Visibility ) );
          AItem.SubItems.Add( layer.Name );
          AItem.SubItems.Add( "" );
          AItem.Tag = layer;

          listLayers.Items.Add( AItem );

          m_Map.AddLayer( layer );
          m_Project.Modified = true;
        }
      }



      private void btnCopyFrame_Click( object sender, EventArgs e )
      {
        if ( listLayers.SelectedIndices.Count != 0 )
        {
          Layers.Layerbase  copySource = (Layers.Layerbase)listLayers.SelectedItems[0].Tag;
          Layers.Layerbase  newLayer = null;

          ListViewItem            AItem = new ListViewItem();

          if ( copySource != null )
          {
            switch ( copySource.Type )
            {
              case Layers.LayerType.TILES:
              case Layers.LayerType.COLLISION:
                newLayer = new Layers.TileLayer();
                ( (Layers.TileLayer)newLayer ).Tileset = ( (Layers.TileLayer)copySource ).Tileset;
                ( (Layers.TileLayer)newLayer ).Resize( ( (Layers.TileLayer)copySource ).Width, ( (Layers.TileLayer)copySource ).Height );
                ( (Layers.TileLayer)newLayer ).TileSpacingX = ( (Layers.TileLayer)copySource ).TileSpacingX;
                ( (Layers.TileLayer)newLayer ).TileSpacingY = ( (Layers.TileLayer)copySource ).TileSpacingY;
                break;
              case Layers.LayerType.FLAGS:
                newLayer = new Layers.FlagLayer();
                break;
              case Layers.LayerType.FREE_SECTION:
                newLayer = new Layers.SectionedLayer();
                break;
              default:
                throw new NotImplementedException( "Unsupported layer type " + copySource.Type );
            }
          }

          m_Map.m_Layers.Add( newLayer );

          AItem.Text = newLayer.Visible ? "X" : "";
          AItem.SubItems.Add( AssetProject.EnumDesc( newLayer.Type ) );
          AItem.SubItems.Add( AssetProject.EnumDesc( newLayer.Visibility ) );
          AItem.SubItems.Add( newLayer.Name );
          AItem.Tag = newLayer;
          if ( newLayer is Layers.TileLayer )
          {
            Layers.TileLayer  tileLayer = (Layers.TileLayer)newLayer;
            AItem.SubItems.Add( tileLayer.Tileset );
          }
          else
          {
            AItem.SubItems.Add( "" );
          }
          listLayers.Items.Add( AItem );

          listLayers.SelectedItems[0].Selected = false;
          AItem.Selected = true;
          listLayers.Select();
        }
      }



      private void btnRemoveFrame_Click( object sender, EventArgs e )
      {
        if ( listLayers.SelectedIndices.Count != 0 )
        {
          if ( MessageBox.Show( "Are you sure you want to remove the active layer?", "Remove the active layer?", MessageBoxButtons.YesNo ) == DialogResult.Yes )
          {
            int Index = listLayers.SelectedIndices[0];
            listLayers.Items.RemoveAt( Index );
            m_Map.m_Layers.RemoveAt( Index );

            RemoveLayerProps();
          }
        }
      }



      private void btnMoveUp_Click( object sender, EventArgs e )
      {
        if ( ( listLayers.SelectedIndices.Count != 0 )
        && ( listLayers.SelectedIndices[0] > 0 ) )
        {
          int             index = listLayers.SelectedIndices[0];
          ListViewItem    curItem = listLayers.SelectedItems[0];

          listLayers.Items.Remove( curItem );
          listLayers.Items.Insert( index - 1, curItem );

          Layers.Layerbase layer = m_Map.m_Layers[index];

          m_Map.m_Layers.RemoveAt( index );
          m_Map.m_Layers.Insert( index - 1, layer );

          curItem.Selected = true;
          listLayers.Select();
        }
      }



      private void btnMoveDown_Click( object sender, EventArgs e )
      {
        if ( ( listLayers.SelectedIndices.Count != 0 )
        && ( listLayers.SelectedIndices[0] + 1 < listLayers.Items.Count ) )
        {
          int             index = listLayers.SelectedIndices[0];
          ListViewItem    curItem = listLayers.SelectedItems[0];

          listLayers.Items.Remove( curItem );
          listLayers.Items.Insert( index + 1, curItem );

          Layers.Layerbase layer = m_Map.m_Layers[index];

          m_Map.m_Layers.RemoveAt( index );
          m_Map.m_Layers.Insert( index + 1, layer );

          curItem.Selected = true;
          listLayers.Select();
        }
      }



      private void listFrames_SelectedIndexChanged( object sender, EventArgs e )
      {
        if ( !m_ModifyingNow )
        {
          m_ModifyingNow = true;

          int     oldLayer = -1;
          if ( m_Project.m_CurrentItem == m_Map )
          {
            oldLayer = m_Map.CurrentLayer = -1;
          }

          if ( listLayers.SelectedIndices.Count == 0 )
          {
            m_Map.CurrentLayer = -1;

            btnMoveDown.Enabled = false;
            btnMoveUp.Enabled = false;
          }
          else
          {
            btnMoveUp.Enabled = ( listLayers.SelectedIndices[0] > 0 );
            btnMoveDown.Enabled = ( listLayers.SelectedIndices[0] + 1 < listLayers.Items.Count );

            m_Map.CurrentLayer = listLayers.SelectedIndices[0];
            UpdateLayerProps();
          }
          btnCopyFrame.Enabled = ( listLayers.SelectedIndices.Count != 0 );
          btnRemoveFrame.Enabled = ( listLayers.SelectedIndices.Count != 0 );

          if ( ( m_Map.CurrentLayer != oldLayer )
          &&   ( m_Project.m_CurrentItem == m_Map )
          &&   ( ( m_Map.m_Layers[m_Map.CurrentLayer].Type == Layers.LayerType.TILES )
          ||     ( m_Map.m_Layers[m_Map.CurrentLayer].Type == Layers.LayerType.COLLISION ) ) )
          {
            var  tileLayer = (Layers.TileLayer)m_Map.m_Layers[m_Map.CurrentLayer];
            m_Project.MainForm.TileSetBrowser.RefreshFromTileSet( m_Map, tileLayer, (Assets.Tileset)m_Project.FindAsset( AssetType.TILESET, tileLayer.Tileset ) );
          }

          m_ModifyingNow = false;
        }
      }



      private void btnBrowseFile_Click( object sender, EventArgs e )
      {
        OpenFileDialog      openFile = new OpenFileDialog();

        string              oldFile = (string)m_Map.Filename;

        openFile.Filter = "Map File|*.dat|All Files|*.*";
        openFile.FileName = System.IO.Path.GetFileName( oldFile );
        openFile.CheckFileExists = false;
        if ( ( oldFile == null )
        || ( oldFile.Length == 0 ) )
        {
          openFile.InitialDirectory = m_Project.BasePath;
        }
        else
        {
          openFile.InitialDirectory = System.IO.Path.GetFullPath( System.IO.Path.Combine( m_Project.BasePath, oldFile ) );
        }

        if ( openFile.ShowDialog() == DialogResult.OK )
        {
          string    NewFilename = openFile.FileName;

          NewFilename = GR.Path.RelativePathTo( m_Project.BasePath, true, NewFilename, false );
          NewFilename = NewFilename.Replace( '\\', '/' );

          m_Map.Filename = NewFilename;
          editFilename.Text = NewFilename;

          if ( m_Map.LoadFromExternalFile() )
          {
            m_Map.Invalidate();
          }
        }
      }



      private void listLayers_ItemActivate( object sender, EventArgs e )
      {
        if ( m_Map.CurrentLayer == -1 )
        {
          return;
        }

        Layers.Layerbase layer = m_Map.m_Layers[m_Map.CurrentLayer];

        FormLayerProperties layerProps = new FormLayerProperties( m_Map, layer );

        if ( layerProps.ShowDialog() == DialogResult.OK )
        {
          if ( ( layer.Type == Layers.LayerType.TILES )
          ||   ( layer.Type == Layers.LayerType.COLLISION ) )
          {
            Layers.TileLayer tileLayer = (Layers.TileLayer)layer;

            tileLayer.TileSpacingX = layerProps.TileWidth;
            tileLayer.TileSpacingY = layerProps.TileHeight;
          }
          else if ( layer.Type == Layers.LayerType.FLAGS )
          {
            Layers.FlagLayer flagLayer = (Layers.FlagLayer)layer;

            flagLayer.TileSpacingX = layerProps.TileWidth;
            flagLayer.TileSpacingY = layerProps.TileHeight;
          }
          if ( ( layer.Width != layerProps.LayerWidth )
          ||   ( layer.Height != layerProps.LayerHeight ) )
          {
            layer.Resize( layerProps.LayerWidth, layerProps.LayerHeight );
            m_Project.Modified = true;
          }
          if ( layer.Type != layerProps.Type )
          {
            layer.Type = layerProps.Type;
            m_Project.Modified = true;
          }
          if ( layer.Visibility != layerProps.Visibility )
          {
            layer.Visibility = layerProps.Visibility;
            m_Project.Modified = true;
          }
          if ( layer.Name != layerProps.LayerName )
          {
            layer.Name = layerProps.LayerName;
            m_Project.Modified = true;
          }
          if ( layer.RelativeSpeed != layerProps.RelativeSpeed )
          {
            layer.RelativeSpeed = layerProps.RelativeSpeed;
            m_Project.Modified = true;
          }

          listLayers.Items[listLayers.SelectedIndices[0]].SubItems[(int)ColumnIndex.TYPE].Text = AssetProject.EnumDesc( layer.Type );
          listLayers.Items[listLayers.SelectedIndices[0]].SubItems[(int)ColumnIndex.VISIBILITY].Text = AssetProject.EnumDesc( layer.Visibility );
          listLayers.Items[listLayers.SelectedIndices[0]].SubItems[(int)ColumnIndex.NAME].Text = layer.Name;
        }
      }



      private void listLayers_MouseClick( object sender, MouseEventArgs e )
      {
        if ( e.Button != MouseButtons.Right )
        {
          return;
        }
        if ( listLayers.SelectedItems.Count == 0 )
        {
          return;
        }
        Layers.Layerbase layer = m_Map.m_Layers[listLayers.SelectedIndices[0]];

        ContextMenuStrip    menuPopup = new ContextMenuStrip();

        ToolStripMenuItem itemVisible = new ToolStripMenuItem( "Visible" );
        itemVisible.Checked = layer.Visible;
        menuPopup.Items.Add( itemVisible );

        menuPopup.ItemClicked += ( senderC, eC ) =>
        {
          if ( eC.ClickedItem == itemVisible )
          {
            layer.Visible = !layer.Visible;
            listLayers.Items[m_Map.CurrentLayer].SubItems[(int)ColumnIndex.VISIBLE].Text = layer.Visible ? "X" : "";
            m_Map.Invalidate();
          }
        }; 

        menuPopup.Show( listLayers, e.Location );
      }



      public void LayerModified( Layers.Layerbase Layer )
      {
        foreach ( ListViewItem item in listLayers.Items )
        {
          if ( (Layers.Layerbase)item.Tag == Layer )
          {
            switch ( Layer.Type )
            {
              case Layers.LayerType.TILES:
              case Layers.LayerType.COLLISION:
                {
                  var  tileLayer = (Layers.TileLayer)Layer;

                  item.SubItems[(int)ColumnIndex.TILESET].Text = tileLayer.Tileset;
                }
                break;
            }
            return;
          }
        }
      }



    }
  }
}
