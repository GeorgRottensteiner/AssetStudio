using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI.Docking;

namespace AssetStudio.Editor
{
  public class TileBrowser : DockContent
  {
    private GR.Forms.ImageListbox listTiles;
    private AssetStudio.AssetProps.TilesetProps tilesetProps;
    public AssetProject Project = null;
    private AssetStudio.Assets.Tileset      m_Tileset = null;
    private Assets.LayeredTileMap           m_Map = null;
    private Layers.TileLayer                m_TileLayer = null;
  


    public TileBrowser( AssetProject project )
    {
      Project = project;
      InitializeComponent();

      TopLevel = false;

      listTiles.PixelFormat = System.Drawing.Imaging.PixelFormat.Format24bppRgb;
      listTiles.ItemWidth = 32;
      listTiles.ItemHeight = 32;
      //listTiles.ClientSize = new System.Drawing.Size( 4 * 32 * 2 + System.Windows.Forms.SystemInformation.VerticalScrollBarWidth, 6 * 32 * 2 );
    }



    private void InitializeComponent()
    {
      tilesetProps = new AssetProps.TilesetProps();
      listTiles = new GR.Forms.ImageListbox();
      SuspendLayout();
      // 
      // tilesetProps
      // 
      tilesetProps.Anchor =   AnchorStyles.Top  |  AnchorStyles.Bottom   |  AnchorStyles.Left ;
      tilesetProps.ClientSize = new System.Drawing.Size( 312, 560 );
      tilesetProps.ControlBox = false;
      tilesetProps.FormBorderStyle = FormBorderStyle.None;
      tilesetProps.Location = new System.Drawing.Point( 3, 3 );
      tilesetProps.MaximizeBox = false;
      tilesetProps.MinimizeBox = false;
      tilesetProps.Name = "tilesetProps";
      tilesetProps.ShowIcon = false;
      tilesetProps.ShowInTaskbar = false;
      // 
      // listTiles
      // 
      listTiles.Anchor =    AnchorStyles.Top  |  AnchorStyles.Bottom   |  AnchorStyles.Left   |  AnchorStyles.Right ;
      listTiles.AutoScroll = true;
      listTiles.AutoScrollHorizontalMaximum = 100;
      listTiles.AutoScrollHorizontalMinimum = 0;
      listTiles.AutoScrollHPos = 0;
      listTiles.AutoScrollVerticalMaximum = 100;
      listTiles.AutoScrollVerticalMinimum = 0;
      listTiles.AutoScrollVPos = 0;
      listTiles.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      listTiles.EnableAutoScrollHorizontal = true;
      listTiles.EnableAutoScrollVertical = true;
      listTiles.HottrackColor = 2151694591U;
      listTiles.ItemHeight = 13;
      listTiles.ItemWidth = 199;
      listTiles.Location = new System.Drawing.Point( 321, 6 );
      listTiles.Name = "listTiles";
      listTiles.PixelFormat = System.Drawing.Imaging.PixelFormat.DontCare;
      listTiles.SelectedIndex = -1;
      listTiles.Size = new System.Drawing.Size( 159, 560 );
      listTiles.TabIndex = 0;
      listTiles.VisibleAutoScrollHorizontal = false;
      listTiles.VisibleAutoScrollVertical = false;
      listTiles.SelectedIndexChanged +=  listTiles_SelectedIndexChanged ;
      // 
      // TileBrowser
      // 
      AutoSizeMode = AutoSizeMode.GrowAndShrink;
      ClientSize = new System.Drawing.Size( 510, 584 );
      ControlBox = false;
      Controls.Add( tilesetProps );
      Controls.Add( listTiles );
      FormBorderStyle = FormBorderStyle.None;
      MaximizeBox = false;
      MinimizeBox = false;
      Name = "TileBrowser";
      ShowIcon = false;
      ShowInTaskbar = false;
      SizeGripStyle = SizeGripStyle.Show;
      Text = "Tile Browser";
      TopMost = true;
      FormClosing +=  TileBrowser_FormClosing ;
      ResumeLayout( false );
    }

    protected override void OnResize( EventArgs e )
    {
      base.OnResize( e );
    }



    public void RefreshFromTileSet( Assets.LayeredTileMap Map, Layers.TileLayer Layer, AssetStudio.Assets.Tileset TileSet )
    {
      if ( m_Map != Map )
      {
        m_Map = Map;
      }

      if ( m_TileLayer != Layer )
      {
        m_TileLayer = Layer;
      }
      if ( m_Tileset != TileSet )
      {
        m_Tileset = TileSet;

        tilesetProps.InitFromTileSet( m_Tileset );
        tilesetProps.RefreshProperties( m_Tileset );

        if ( m_Tileset != null )
        {
          listTiles.Items.Clear();

          listTiles.ItemWidth   = m_TileLayer.TileSpacingX;
          listTiles.ItemHeight  = m_TileLayer.TileSpacingY;

          foreach ( var tile in m_Tileset.Tiles )
          {
            var item = new GR.Forms.ImageListbox.ImageListItem( listTiles );

            GR.Image.MemoryImage    tileImage = null;

            if ( !string.IsNullOrEmpty( tile.Animation ) )
            {
              // fetch from animation
              var sectionItem = Project.FindAsset( AssetType.ANIMATION, tile.Animation );
              if ( sectionItem != null )
              {
                var anim = sectionItem as Assets.Animation;

                if ( ( anim.Frames.Count > 0 )
                &&   ( anim.currentFrame < anim.Frames.Count ) )
                {
                  Assets.ImageSection section = (Assets.ImageSection)Project.FindAsset( AssetType.IMAGE_SECTION, anim.Frames[anim.currentFrame].Image );
                  if ( section != null )
                  {
                    tileImage = section.GenerateDisplayImage();
                  }
                }
              }
            }
            else
            {
              Assets.ImageSection image = (Assets.ImageSection)Project.FindAsset( AssetType.IMAGE_SECTION, tile.Section );
              if ( image != null )
              {
                tileImage = image.GenerateDisplayImage();
              }
            }

            listTiles.Items.Add( "1", tileImage );
          }
        }
      }
    }



    private void listTiles_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( m_Tileset == null )
      {
        return;
      }
      if ( listTiles.SelectedIndices.Count > 0 )
      {
        m_Tileset.m_CurrentTile = listTiles.SelectedIndices[0];
        m_Map.m_CurrentTile     = listTiles.SelectedIndices[0];
      }
      else
      {
        m_Tileset.m_CurrentTile = Assets.LayeredTileMap.INVALID_TILE;
        m_Map.m_CurrentTile     = Assets.LayeredTileMap.INVALID_TILE;
      }
      tilesetProps.SelectTile( m_Tileset.m_CurrentTile );
      m_Tileset.Invalidate();
      m_Map.Invalidate();
    }



    public void SelectTile( int TileIndex )
    {
      if ( ( listTiles.SelectedIndices.Count == 0 )
      ||   ( listTiles.SelectedIndices[0] != TileIndex ) )
      {
        listTiles.SelectedIndex = TileIndex;
        listTiles.EnsureItemIsVisible( listTiles.SelectedIndex );
      }
    }



    private void TileBrowser_FormClosing( object sender, FormClosingEventArgs e )
    {
      e.Cancel = true;
      Hide();
    }


  }
}
