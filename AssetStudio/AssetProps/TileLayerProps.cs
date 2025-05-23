using System;
using System.Collections.Generic;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using AssetStudio.Assets;

namespace AssetStudio
{
  namespace AssetProps
  {
    public partial class TileLayerProps : LayerProps
    {
      private Layers.TileLayer            _TileLayer = null;



      public TileLayerProps( Assets.LayeredTileMap Map, Layers.TileLayer TileLayer, LayeredTileMapProps MapProps ) :
        base( Map, TileLayer, MapProps )
      {
        _TileLayer = TileLayer;

        InitializeComponent();


        comboTilesets.Items.Clear();
        if ( m_Project.Items.ContainsKey( AssetType.TILESET ) )
        {
          AssetStudio.AssetProject.AssetGroup   groupTilesets = m_Project.Items[AssetType.TILESET];
          foreach ( string itemName in groupTilesets.Assets.Keys )
          {
            comboTilesets.Items.Add( itemName );
          }
        }
      }



      public override void RefreshFromLayer()
      {
        foreach ( Object Item in comboTilesets.Items )
        {
          if ( Item.ToString() == _TileLayer.Tileset )
          {
            comboTilesets.SelectedItem = Item;
            break;
          }
        }

        editLayerOffsetX.Text = _TileLayer.Offset.X.ToString();
        editLayerOffsetY.Text = _TileLayer.Offset.Y.ToString();
        editLayerRotation.Text = _TileLayer.Rotation.ToString();

        editRotationOffsetX.Text = _TileLayer.RotationOffset.X.ToString();
        editRotationOffsetY.Text = _TileLayer.RotationOffset.Y.ToString();

        checkLayerColorkeyed.Checked = _TileLayer.Colorkeyed;
        editLayerColorKey.Text = _TileLayer.ColorKey.ToString( "X8" );

        checkLayerTinted.Checked = _TileLayer.Tinted;
        editLayerTint.Text = _TileLayer.TintColor.ToString( "X8" );

      }



      private void comboTilesets_SelectedIndexChanged( object sender, EventArgs e )
      {
        if ( m_ModifyingNow )
        {
          return;
        }
        string newTileset = comboTilesets.SelectedItem.ToString();

        m_ModifyingNow = true;

        _TileLayer.Tileset = newTileset;

        m_Project.MainForm.TileSetBrowser.RefreshFromTileSet( _Map, _TileLayer, (AssetStudio.Assets.Tileset)m_Project.FindAsset( AssetType.TILESET, newTileset ) );

        _MapProps.LayerModified( _TileLayer );

        _Map.Invalidate();
        m_ModifyingNow = false;
      }



      private void editLayerOffsetX_TextChanged( object sender, EventArgs e )
      {
        if ( m_ModifyingNow )
        {
          return;
        }
        int x = GR.Convert.ToI32( editLayerOffsetX.Text );

        m_ModifyingNow = true;

        if ( _TileLayer.Offset.X != x )
        {
          _TileLayer.Offset.X = x;
          m_Project.Modified = true;
          _Map.Invalidate();
        }
        m_ModifyingNow = false;
      }



      private void editLayerOffsetY_TextChanged( object sender, EventArgs e )
      {
        if ( m_ModifyingNow )
        {
          return;
        }
        int y = GR.Convert.ToI32( editLayerOffsetY.Text );

        m_ModifyingNow = true;

        if ( _TileLayer.Offset.Y != y )
        {
          _TileLayer.Offset.Y = y;
          m_Project.Modified = true;
          _Map.Invalidate();
        }
        m_ModifyingNow = false;
      }



      private void editLayerRotation_TextChanged( object sender, EventArgs e )
      {
        if ( m_ModifyingNow )
        {
          return;
        }
        float   angle = 0.0f;

        float.TryParse( editLayerRotation.Text, out angle );

        m_ModifyingNow = true;

        if ( _TileLayer.Rotation != angle )
        {
          _TileLayer.Rotation = angle;
          m_Project.Modified = true;
          _Map.Invalidate();
        }
        m_ModifyingNow = false;
      }



      private void editLayerRotationOffsetX_TextChanged( object sender, EventArgs e )
      {
        if ( m_ModifyingNow )
        {
          return;
        }
        int x = GR.Convert.ToI32( editRotationOffsetX.Text );

        m_ModifyingNow = true;

        if ( _TileLayer.RotationOffset.X != x )
        {
          _TileLayer.RotationOffset.X = x;
          m_Project.Modified = true;
          _Map.Invalidate();
        }
        m_ModifyingNow = false;
      }



      private void editLayerRotationOffsetY_TextChanged( object sender, EventArgs e )
      {
        if ( m_ModifyingNow )
        {
          return;
        }
        int y = GR.Convert.ToI32( editRotationOffsetY.Text );

        m_ModifyingNow = true;

        if ( _TileLayer.RotationOffset.Y != y )
        {
          _TileLayer.RotationOffset.Y = y;
          m_Project.Modified = true;
          _Map.Invalidate();
        }
        m_ModifyingNow = false;
      }



      private void btnRotationCenter_Click( object sender, EventArgs e )
      {
        m_ModifyingNow = true;

        _TileLayer.RotationOffset.X = -_TileLayer.Width / 2;
        _TileLayer.RotationOffset.Y = -_TileLayer.Height / 2;

        editRotationOffsetX.Text = _TileLayer.RotationOffset.X.ToString();
        editRotationOffsetY.Text = _TileLayer.RotationOffset.Y.ToString();
        _Map.Invalidate();

        m_Project.Modified = true;

        m_ModifyingNow = false;
      }



      private void checkLayerColorkeyed_CheckedChanged(object sender, EventArgs e)
      {
        if ( m_ModifyingNow )
        {
          return;
        }
        editLayerColorKey.Enabled = checkLayerColorkeyed.Checked;

        m_ModifyingNow = true;

        _TileLayer.Colorkeyed = checkLayerColorkeyed.Checked;
        m_Project.Modified = true;
        _Map.Invalidate();
        m_ModifyingNow = false;
      }



      private void editLayerColorKey_TextChanged(object sender, EventArgs e)
      {
        if ( m_ModifyingNow )
        {
          return;
        }

        uint colorKey = GR.Convert.ToU32( editLayerColorKey.Text, 16 );

        m_ModifyingNow = true;

        if ( _TileLayer.ColorKey != colorKey )
        {
          _TileLayer.ColorKey = colorKey;
          m_Project.Modified = true;
          _Map.Invalidate();
        }
        m_ModifyingNow = false;
      }



      private void checkLayerTinted_CheckedChanged(object sender, EventArgs e)
      {
        if ( m_ModifyingNow )
        {
          return;
        }
        editLayerTint.Enabled = checkLayerTinted.Checked;

        m_ModifyingNow = true;

        if ( _TileLayer.Tinted != checkLayerTinted.Checked )
        {
          _TileLayer.Tinted = checkLayerTinted.Checked;
          m_Project.Modified = true;
          _Map.Invalidate();
        }
        m_ModifyingNow = false;
      }



      private void editLayerTint_TextChanged(object sender, EventArgs e)
      {
        if ( m_ModifyingNow )
        {
          return;
        }

        uint tint = GR.Convert.ToU32( editLayerTint.Text, 16 );

        m_ModifyingNow = true;

        if ( _TileLayer.TintColor != tint )
        {
          _TileLayer.TintColor = tint;
          m_Project.Modified = true;
          _Map.Invalidate();
        }
        m_ModifyingNow = false;
      }



      private void btnArrangeTiles_Click( object sender, EventArgs e )
      {
        var tileSet = (AssetStudio.Assets.Tileset)m_Project.FindAsset( AssetType.TILESET, _TileLayer.Tileset );
        if ( tileSet == null )
        {
          return;
        }
        for ( int i = 0; i < _TileLayer.LogicalWidth; ++i )
        {
          for ( int j = 0; j < _TileLayer.LogicalHeight; ++j )
          {
            ushort    tileIndex = _TileLayer[i, j];
            if ( tileIndex >= tileSet.Tiles.Count )
            {
              continue;
            }
            var tileInfo = tileSet.Tiles[tileIndex];
            if ( tileInfo.TileGroup == 0 )
            {
              continue;
            }
            if ( ( tileInfo.SortCategory >= Assets.Tileset.SortCategory.THIN_WALL_FIRST_ENTRY )
            &&   ( tileInfo.SortCategory <= Assets.Tileset.SortCategory.THIN_WALL_LAST_ENTRY ) )
            {
              // thin wall
              bool    wallN = IsTileInCategory( i, j - 1, tileInfo.TileGroup, tileSet, Assets.Tileset.SortCategory.THIN_WALL_FIRST_ENTRY, Assets.Tileset.SortCategory.THIN_WALL_LAST_ENTRY );
              bool    wallS = IsTileInCategory( i, j + 1, tileInfo.TileGroup, tileSet, Assets.Tileset.SortCategory.THIN_WALL_FIRST_ENTRY, Assets.Tileset.SortCategory.THIN_WALL_LAST_ENTRY );
              bool    wallW = IsTileInCategory( i - 1, j, tileInfo.TileGroup, tileSet, Assets.Tileset.SortCategory.THIN_WALL_FIRST_ENTRY, Assets.Tileset.SortCategory.THIN_WALL_LAST_ENTRY );
              bool    wallE = IsTileInCategory( i + 1, j, tileInfo.TileGroup, tileSet, Assets.Tileset.SortCategory.THIN_WALL_FIRST_ENTRY, Assets.Tileset.SortCategory.THIN_WALL_LAST_ENTRY );

              Tileset.SortCategory  targetCategory = Tileset.SortCategory.NONE;

              if ( wallN )
              {
                targetCategory |= Tileset.SortCategory.THIN_WALL_N;
              }
              if ( wallS )
              {
                targetCategory |= Tileset.SortCategory.THIN_WALL_S;
              }
              if ( wallW )
              {
                targetCategory |= Tileset.SortCategory.THIN_WALL_W;
              }
              if ( wallE )
              {
                targetCategory |= Tileset.SortCategory.THIN_WALL_E;
              }

              ushort    replacementTile = FindTile( tileInfo.TileGroup, tileSet, targetCategory );
              if ( replacementTile != ushort.MaxValue )
              {
                _TileLayer[i, j] = replacementTile;
              }
            }
          }
        }
        m_Project.Modified = true;
        _Map.Invalidate();
      }



      private ushort FindTile( int TileGroup, Tileset TileSet, Tileset.SortCategory targetCategory )
      {
        ushort    tileIndex = 0;
        foreach ( var tile in TileSet.Tiles )
        {
          if ( ( tile.TileGroup == TileGroup )
          &&   ( tile.SortCategory == targetCategory ) )
          {
            return tileIndex;
          }
          ++tileIndex;
        }
        return ushort.MaxValue;
      }



      private bool IsTileInCategory( int X, int Y, int TileGroup, Tileset TileSet, Tileset.SortCategory Start, Tileset.SortCategory End )
      {
        if ( ( X < 0 )
        ||   ( X >= _TileLayer.LogicalWidth )
        ||   ( Y < 0 )
        ||   ( Y >= _TileLayer.LogicalHeight ) )
        {
          return false;
        }
        ushort    tileIndex = _TileLayer[X, Y];
        if ( tileIndex >= TileSet.Tiles.Count )
        {
          return false;
        }
        var tileInfo = TileSet.Tiles[tileIndex];
        if ( tileInfo.TileGroup != TileGroup )
        {
          return false;
        }
        if ( ( tileInfo.SortCategory >= Start )
        &&   ( tileInfo.SortCategory <= End ) )
        {
          return true;
        }
        return false;
      }



    }
  }
}
