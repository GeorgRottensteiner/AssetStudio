using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using static AssetStudio.Assets.Tileset;

namespace AssetStudio.AssetProps
{
  public partial class TilesetProps : LayerProps
  {
    public Assets.Tileset       m_Tileset = null;



    public TilesetProps()
    {
      InitializeComponent();

      foreach ( var entry in System.Enum.GetValues( typeof( Assets.Tileset.SortCategory ) ) )
      {
        comboSortCategory.Items.Add( entry );
      }
      comboSortCategory.SelectedIndex = 0;
      InitFromTileSet( null );
    }



    public TilesetProps( Assets.Tileset tileSet )
    {
      InitializeComponent();
      foreach ( var entry in System.Enum.GetValues( typeof( Assets.Tileset.SortCategory ) ) )
      {
        comboSortCategory.Items.Add( entry );
      }
      comboSortCategory.SelectedIndex = 0;
      InitFromTileSet( tileSet );
    }


    public void InitFromTileSet( Assets.Tileset tileSet )
    {
      m_Tileset = tileSet;
      if ( tileSet != null )
      {
        m_Project = tileSet.Project;
      }

      //InitializeComponent();
      checkTileBlocking.Tag = AssetStudio.Assets.Tileset.TileType.BLOCKING;
      checkTileDeadly.Tag = AssetStudio.Assets.Tileset.TileType.DEADLY;
      checkTilePlatform.Tag = AssetStudio.Assets.Tileset.TileType.PLATFORM;
      checkTileWater.Tag = AssetStudio.Assets.Tileset.TileType.WATER;
      checkTileFloatD.Tag = AssetStudio.Assets.Tileset.TileType.FLOAT_DOWN;
      checkTileFloatU.Tag = AssetStudio.Assets.Tileset.TileType.FLOAT_UP;
      checkTileFloatL.Tag = AssetStudio.Assets.Tileset.TileType.FLOAT_LEFT;
      checkTileFloatR.Tag = AssetStudio.Assets.Tileset.TileType.FLOAT_RIGHT;
      checkTileConveyorLeft.Tag = AssetStudio.Assets.Tileset.TileType.CONVEYOR_LEFT;
      checkTileConveyorRight.Tag = AssetStudio.Assets.Tileset.TileType.CONVEYOR_RIGHT;
      checkTileClimbable.Tag = AssetStudio.Assets.Tileset.TileType.CLIMBABLE;
      checkTileCustomCollision.Tag = AssetStudio.Assets.Tileset.TileType.CUSTOM_COLLISION;
      checkTileFenceD.Tag = AssetStudio.Assets.Tileset.TileType.FENCE_DOWN;
      checkTileFenceU.Tag = AssetStudio.Assets.Tileset.TileType.FENCE_UP;
      checkTileFenceL.Tag = AssetStudio.Assets.Tileset.TileType.FENCE_LEFT;
      checkTileFenceR.Tag = AssetStudio.Assets.Tileset.TileType.FENCE_RIGHT;
    }



    public override void RefreshProperties( AssetStudio.Assets.Item Asset )
    {
      Debug.Log( "a" );
      m_Tileset = (Assets.Tileset)Asset;

      comboSections.BeginUpdate();
      listFrames.BeginUpdate();
      comboCustomCollision.BeginUpdate();

      comboCustomCollision.Items.Clear();
      comboCollisionTileSet.Items.Clear();
      comboSections.Items.Clear();
      listFrames.Items.Clear();

      comboCollisionTileSet.Items.Add( "" );
      comboCustomCollision.Items.Add( "" );

      if ( m_Project.Items.ContainsKey( AssetType.TILESET ) )
      {
        AssetStudio.AssetProject.AssetGroup   groupSections = m_Project.Items[AssetType.TILESET];
        foreach ( string itemName in groupSections.Assets.Keys )
        {
          comboCollisionTileSet.Items.Add( itemName );
        }

        if ( ( m_Tileset != null )
        &&   ( groupSections.ContainsName( m_Tileset.CollisionTileSet ) ) )
        {
          var collisionTileSet = (Assets.Tileset)m_Project.Items[AssetType.TILESET].Assets[m_Tileset.CollisionTileSet];

          foreach ( var tile in collisionTileSet.Tiles )
          {
            comboCustomCollision.Items.Add( tile.Section );
          }
        }
      }

      if ( m_Project.Items.ContainsKey( AssetType.IMAGE_SECTION ) )
      {
        AssetStudio.AssetProject.AssetGroup   groupSections = m_Project.Items[AssetType.IMAGE_SECTION];
        foreach ( string itemName in groupSections.Assets.Keys )
        {
          comboSections.Items.Add( itemName );
        }
      }
      if ( m_Project.Items.ContainsKey( AssetType.ANIMATION ) )
      {
        AssetStudio.AssetProject.AssetGroup   groupSections = m_Project.Items[AssetType.ANIMATION];
        foreach ( string itemName in groupSections.Assets.Keys )
        {
          comboSections.Items.Add( "AN " + itemName );
        }
      }

      int tileIndex = 0;
      if ( m_Tileset != null )
      {
        foreach ( Assets.Tileset.TileInfo tileInfo in m_Tileset.Tiles )
        {
          ListViewItem    item = new ListViewItem();

          item.Text = tileIndex.ToString();
          ++tileIndex;

          if ( tileInfo.Section != null )
          {
            item.SubItems.Add( tileInfo.Section );
          }
          else if ( tileInfo.Animation != null )
          {
            item.SubItems.Add( tileInfo.Animation );
          }
          item.Tag = tileInfo;
          listFrames.Items.Add( item );
        }
      }

      comboSections.EndUpdate();
      listFrames.EndUpdate();
      comboCustomCollision.EndUpdate();

      if ( m_Tileset != null )
      {
        SelectComboItemByText( comboCollisionTileSet, m_Tileset.CollisionTileSet );
      }
      Debug.Log( "c" );
    }



    private void btnAddFrame_Click( object sender, EventArgs e )
    {
      if ( comboSections.SelectedItem == null )
      {
        return;
      }

      ListViewItem            item = new ListViewItem();

      string                  section = "";

      section = comboSections.SelectedItem.ToString();

      Assets.Tileset.TileInfo   tileInfo = new AssetStudio.Assets.Tileset.TileInfo();
      if ( section.StartsWith( "AN" ) )
      {
        tileInfo.Animation = section.Substring( 3 );
      }
      else
      {
        tileInfo.Section = section;
      }
      m_Tileset.Tiles.Add( tileInfo );
      m_Tileset.RebuildTileCache();

      item.Text = ( m_Tileset.Tiles.Count - 1 ).ToString();
      item.SubItems.Add( section );
      item.Tag = tileInfo;
      listFrames.Items.Add( item );
    }



    private void btnCopyFrame_Click( object sender, EventArgs e )
    {
      if ( listFrames.SelectedIndices.Count != 0 )
      {
        List<int>     selectedIndices = new List<int>();

        foreach ( int index in listFrames.SelectedIndices )
        {
          selectedIndices.Add( index );
        }

        ListViewItem item = null;
        foreach ( int index in selectedIndices )
        {
          item = new ListViewItem();

          Assets.Tileset.TileInfo tileInfo = new AssetStudio.Assets.Tileset.TileInfo();

          if ( listFrames.Items[index].SubItems[0].Text.StartsWith( "AN" ) )
          {
            tileInfo.Animation = listFrames.Items[index].SubItems[1].Text.Substring( 3 );
          }
          else
          {
            tileInfo.Section = listFrames.Items[index].SubItems[1].Text;
          }
          tileInfo.Type = m_Tileset.Tiles[index].Type;
          m_Tileset.Tiles.Add( tileInfo );
          m_Tileset.RebuildTileCache();
          item.Text = ( m_Tileset.Tiles.Count - 1 ).ToString();
          item.SubItems.Add( listFrames.Items[index].SubItems[1].Text );
          item.Tag = tileInfo;

          listFrames.Items.Add( item );

          listFrames.Items[index].Selected = false;
        }
        item.Selected = true;
        listFrames.Select();
      }
    }



    private void btnRemoveFrame_Click( object sender, EventArgs e )
    {
      if ( listFrames.SelectedIndices.Count != 0 )
      {
        int     Index = listFrames.SelectedIndices[0];

        listFrames.Items.RemoveAt( Index );

        m_Tileset.Tiles.RemoveAt( Index );

        for ( int i = Index; i < listFrames.Items.Count; ++i )
        {
          listFrames.Items[i].Text = i.ToString();
        }
        comboSections.SelectedItem = null;
      }
    }



    private void btnMoveUp_Click( object sender, EventArgs e )
    {
      if ( ( listFrames.SelectedIndices.Count != 0 )
      && ( listFrames.SelectedIndices[0] > 0 ) )
      {
        int             index = listFrames.SelectedIndices[0];
        ListViewItem    curItem = listFrames.SelectedItems[0];

        listFrames.Items.Remove( curItem );
        listFrames.Items.Insert( index - 1, curItem );

        listFrames.Items[index].Text = index.ToString();
        listFrames.Items[index - 1].Text = ( index - 1 ).ToString();

        Assets.Tileset.TileInfo tileInfo = m_Tileset.Tiles[index];

        m_Tileset.Tiles.RemoveAt( index );
        m_Tileset.Tiles.Insert( index - 1, tileInfo );

        curItem.Selected = true;
        listFrames.Select();
      }
    }



    private void btnMoveDown_Click( object sender, EventArgs e )
    {
      if ( ( listFrames.SelectedIndices.Count != 0 )
      && ( listFrames.SelectedIndices[0] + 1 < listFrames.Items.Count ) )
      {
        int             index = listFrames.SelectedIndices[0];
        ListViewItem    curItem = listFrames.SelectedItems[0];

        listFrames.Items.Remove( curItem );
        listFrames.Items.Insert( index + 1, curItem );
        listFrames.Items[index].Text = index.ToString();
        listFrames.Items[index + 1].Text = ( index + 1 ).ToString();

        Assets.Tileset.TileInfo tileInfo = m_Tileset.Tiles[index];

        m_Tileset.Tiles.RemoveAt( index );
        m_Tileset.Tiles.Insert( index + 1, tileInfo );

        curItem.Selected = true;
        listFrames.Select();
      }
    }



    private void listFrames_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( !m_ModifyingNow )
      {
        if ( listFrames.SelectedIndices.Count > 0 )
        {
          m_Tileset.m_CurrentTile = listFrames.SelectedIndices[0];
        }
        else
        {
          m_Tileset.m_CurrentTile = Assets.LayeredTileMap.INVALID_TILE;
        }
        SelectedTileChanged( m_Tileset.m_CurrentTile );
        m_Tileset.Invalidate();
      }
    }



    public void SelectTile( int TileIndex )
    {
      listFrames.SelectedItems.Clear();
      if ( ( TileIndex != Assets.LayeredTileMap.INVALID_TILE )
      &&   ( TileIndex < listFrames.Items.Count ) )
      {
        listFrames.Items[TileIndex].Selected = true;
      }
    }



    private void SelectedTileChanged( int TileIndex )
    {
      m_ModifyingNow = true;
      if ( listFrames.SelectedIndices.Count == 0 )
      {
        comboSections.SelectedIndex = -1;

        btnMoveDown.Enabled = false;
        btnMoveUp.Enabled = false;

        pictureCustomCollision.Image = null;
      }
      else
      {
        btnMoveUp.Enabled = ( listFrames.SelectedIndices[0] > 0 );
        btnMoveDown.Enabled = ( listFrames.SelectedIndices[0] + 1 < listFrames.Items.Count );

        var tileInfo = (TileInfo)listFrames.SelectedItems[0].Tag;

        if ( tileInfo.Animation != null )
        {
          SelectComboItemByText( comboSections, "AN " + tileInfo.Animation );
        }
        else
        {
          SelectComboItemByText( comboSections, tileInfo.Section );
        }
        comboCustomCollision.SelectedIndex = tileInfo.CollisionTileIndex + 1;

        pictureCustomCollision.Image = GetCollisionImage( tileInfo.CollisionTileIndex );
      }
      btnCopyFrame.Enabled = ( listFrames.SelectedIndices.Count != 0 );
      btnRemoveFrame.Enabled = ( listFrames.SelectedIndices.Count != 0 );
      btnAddFrame.Enabled = ( comboSections.SelectedItem != null );

      if ( m_Tileset.m_CurrentTile != Assets.LayeredTileMap.INVALID_TILE )
      {
        checkTilePlatform.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.BLOCKING ) == AssetStudio.Assets.Tileset.TileType.PLATFORM;
        checkTileBlocking.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.BLOCKING ) == AssetStudio.Assets.Tileset.TileType.BLOCKING;
        checkTileDeadly.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.DEADLY ) == AssetStudio.Assets.Tileset.TileType.DEADLY;
        checkTileWater.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.WATER ) == AssetStudio.Assets.Tileset.TileType.WATER;
        checkTileFloatL.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.FLOAT_LEFT ) == AssetStudio.Assets.Tileset.TileType.FLOAT_LEFT;
        checkTileFloatR.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.FLOAT_RIGHT ) == AssetStudio.Assets.Tileset.TileType.FLOAT_RIGHT;
        checkTileFloatU.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.FLOAT_UP ) == AssetStudio.Assets.Tileset.TileType.FLOAT_UP;
        checkTileFloatD.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.FLOAT_DOWN ) == AssetStudio.Assets.Tileset.TileType.FLOAT_DOWN;
        checkTileConveyorLeft.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.CONVEYOR_LEFT ) == AssetStudio.Assets.Tileset.TileType.CONVEYOR_LEFT;
        checkTileConveyorRight.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.CONVEYOR_RIGHT ) == AssetStudio.Assets.Tileset.TileType.CONVEYOR_RIGHT;
        checkTileClimbable.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.CLIMBABLE ) == AssetStudio.Assets.Tileset.TileType.CLIMBABLE;
        checkTileCustomCollision.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.CUSTOM_COLLISION ) == AssetStudio.Assets.Tileset.TileType.CUSTOM_COLLISION;
        checkTileFenceL.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.FENCE_LEFT ) == AssetStudio.Assets.Tileset.TileType.FENCE_LEFT;
        checkTileFenceR.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.FENCE_RIGHT ) == AssetStudio.Assets.Tileset.TileType.FENCE_RIGHT;
        checkTileFenceU.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.FENCE_UP ) == AssetStudio.Assets.Tileset.TileType.FENCE_UP;
        checkTileFenceD.Checked = ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.FENCE_DOWN ) == AssetStudio.Assets.Tileset.TileType.FENCE_DOWN;
        comboCustomCollision.Enabled = ( ( m_Tileset.Tiles[m_Tileset.m_CurrentTile].Type & AssetStudio.Assets.Tileset.TileType.CUSTOM_COLLISION ) != 0 );

        comboSortCategory.SelectedItem = m_Tileset.Tiles[m_Tileset.m_CurrentTile].SortCategory;
        editSortGroup.Text = m_Tileset.Tiles[m_Tileset.m_CurrentTile].TileGroup.ToString();
      }

      m_ModifyingNow = false;
    }



    private void SelectComboItemByText( ComboBox Combo, string Text )
    {
      foreach ( Object Item in Combo.Items )
      {
        if ( Item.ToString() == Text )
        {
          Combo.SelectedItem = Item;
          break;
        }
      }
    }



    private void comboImages_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( m_ModifyingNow )
      {
        return;
      }
      btnAddFrame.Enabled = ( comboSections.SelectedItem != null );
      if ( listFrames.SelectedIndices.Count != 0 )
      {
        listFrames.SelectedItems[0].SubItems[1].Text = comboSections.SelectedItem.ToString();

        Assets.Tileset.TileInfo   curTile = m_Tileset.Tiles[listFrames.SelectedIndices[0]];
          
        curTile.Animation = null;
        curTile.Section = null;

        string newImage = comboSections.SelectedItem.ToString();
        if ( newImage.StartsWith( "AN" ) )
        {
          curTile.Animation = newImage.Substring( 3 );
        }
        else
        {
          curTile.Section = newImage;
        }
        curTile.CachedSection = null;
        m_Tileset.RebuildTileCache();
        m_Tileset.Invalidate();
        m_Project.Modified = true;
      }
    }



    private void checkTileFlag_CheckedChanged( object sender, EventArgs e )
    {
      if ( m_ModifyingNow )
      {
        return;
      }
      if ( listFrames.SelectedIndices.Count != 0 )
      {
        Assets.Tileset.TileInfo curTile = m_Tileset.Tiles[listFrames.SelectedIndices[0]];

        AssetStudio.Assets.Tileset.TileType flag = (AssetStudio.Assets.Tileset.TileType)( (CheckBox)sender ).Tag;

        if ( ( (CheckBox)sender ).Checked )
        {
          curTile.Type |= flag;
        }
        else
        {
          curTile.Type &= ~flag;
        }
        if ( flag == TileType.CUSTOM_COLLISION )
        {
          comboCustomCollision.Enabled = ( ( curTile.Type & flag ) != 0 );
        }

        m_Project.Modified = true;
      }
    }



    private void editSortGroup_TextChanged( object sender, EventArgs e )
    {
      if ( m_ModifyingNow )
      {
        return;
      }
      if ( listFrames.SelectedIndices.Count != 0 )
      {
        Assets.Tileset.TileInfo curTile = m_Tileset.Tiles[listFrames.SelectedIndices[0]];

        int     group = GR.Convert.ToI32( editSortGroup.Text );
        if ( group != curTile.TileGroup )
        {
          curTile.TileGroup = group;
          m_Project.Modified = true;
        }
      }
    }



    private void comboSortCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
      if ( m_ModifyingNow )
      {
        return;
      }
      if ( listFrames.SelectedIndices.Count != 0 )
      {
        Assets.Tileset.TileInfo curTile = m_Tileset.Tiles[listFrames.SelectedIndices[0]];

        var category = (SortCategory)comboSortCategory.SelectedItem;

        if ( category != curTile.SortCategory )
        {
          curTile.SortCategory = category;
          m_Project.Modified = true;
        }
      }
    }



    private void comboCustomCollision_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( m_ModifyingNow )
      {
        return;
      }
      if ( listFrames.SelectedIndices.Count != 0 )
      {
        Assets.Tileset.TileInfo tileInfo = m_Tileset.Tiles[listFrames.SelectedIndices[0]];

        if ( tileInfo.CollisionTileIndex != comboCustomCollision.SelectedIndex - 1 )
        {
          tileInfo.CollisionTileIndex = comboCustomCollision.SelectedIndex - 1;

          pictureCustomCollision.Image = GetCollisionImage( tileInfo.CollisionTileIndex );

          m_Project.Modified = true;
        }
      }
    }



    private Image GetCollisionImage( int CollisionTileIndex )
    {
      if ( ( m_Project.Items.ContainsKey( AssetType.TILESET ) )
      &&   ( m_Project.Items.ContainsKey( AssetType.IMAGE_SECTION ) )
      &&   ( CollisionTileIndex != -1 )
      &&   ( !string.IsNullOrEmpty( m_Tileset.CollisionTileSet ) )
      &&   ( m_Project.Items[AssetType.TILESET].Assets.ContainsKey( m_Tileset.CollisionTileSet ) ) )
      {
        var collisionTileSet = (Assets.Tileset)m_Project.Items[AssetType.TILESET].Assets[m_Tileset.CollisionTileSet];

        if ( ( CollisionTileIndex >= 0 )
        &&   ( CollisionTileIndex < collisionTileSet.Tiles.Count ) )
        {
          var image = (Assets.ImageSection)m_Project.Items[AssetType.IMAGE_SECTION].Assets[collisionTileSet.Tiles[CollisionTileIndex].Section];

          return image.GenerateDisplayImage().GetAsBitmap();
        }
      }
      return null;
    }



    private void comboCollisionTileSet_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( m_ModifyingNow )
      {
        return;
      }
      if ( m_Tileset.CollisionTileSet != comboCollisionTileSet.SelectedItem.ToString() )
      {
        m_Tileset.CollisionTileSet = comboCollisionTileSet.SelectedItem.ToString();
        m_Project.Modified = true;
      }
    }




  }



}
