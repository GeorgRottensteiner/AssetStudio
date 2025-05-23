using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  public partial class FormLayerRegions : Form
  {
    private Assets.LayeredTileMap   Map = null;
    private AssetProject            Project = null;

    public FormLayerRegions( Assets.LayeredTileMap Map, AssetProject Project )
    {
      this.Map = Map;
      this.Project = Project;
      InitializeComponent();

      foreach ( List<Assets.MapContent.Region> regions in Map.m_Regions.Values )
      {
        foreach ( Assets.MapContent.Region region in regions )
        {
          ListViewItem item = new ListViewItem( ( listRegions.Items.Count + 1 ).ToString() );
          item.SubItems.Add( region.Rect.Left.ToString() + "," 
                           + region.Rect.Top.ToString() + ","
                           + region.Rect.Width.ToString() + ","
                           + region.Rect.Height.ToString() );
          item.Tag = region;
          listRegions.Items.Add( item );
        }
      }
    }



    private void listObjects_KeyDown( object sender, KeyEventArgs e )
    {
      if ( e.KeyData == Keys.Delete )
      {
        /*
        foreach ( ListViewItem item in listObjects.SelectedItems )
        {
          Layers.ObjectLayer.ObjectInfo obj = item.Tag as Layers.ObjectLayer.ObjectInfo;
          ObjectLayer.RemoveObject( obj );
          Project.Modified = true;
        }
        while ( listObjects.SelectedItems.Count > 0 )
        {
          listObjects.Items.Remove( listObjects.SelectedItems[0] );
        }*/
      }
    }



    private void btnAddRegion_Click( object sender, EventArgs e )
    {
      Assets.MapContent.Region region = new AssetStudio.Assets.MapContent.Region();

      region.Rect.X = GR.Convert.ToI32( editRegionX.Text );
      region.Rect.Y = GR.Convert.ToI32( editRegionY.Text );
      region.Rect.Width = GR.Convert.ToI32( editRegionWidth.Text );
      region.Rect.Height = GR.Convert.ToI32( editRegionHeight.Text );

      ListViewItem item = new ListViewItem( ( listRegions.Items.Count + 1 ).ToString() );
      item.SubItems.Add( region.Rect.Left.ToString() + ","
                       + region.Rect.Top.ToString() + ","
                       + region.Rect.Width.ToString() + ","
                       + region.Rect.Height.ToString() );
      item.Tag = region;
      listRegions.Items.Add( item );

      Map.AddRegion( region );
      Project.Invalidate();
    }



    private void editRegionX_TextChanged( object sender, EventArgs e )
    {
      if ( listRegions.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Region region = listRegions.SelectedItems[0].Tag as Assets.MapContent.Region;

      region.Rect.X = GR.Convert.ToI32( editRegionX.Text );
      listRegions.SelectedItems[0].SubItems[1].Text = region.Rect.Left.ToString() + ","
                       + region.Rect.Top.ToString() + ","
                       + region.Rect.Width.ToString() + ","
                       + region.Rect.Height.ToString();
      Project.Invalidate();
    }



    private void editRegionY_TextChanged( object sender, EventArgs e )
    {
      if ( listRegions.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Region region = listRegions.SelectedItems[0].Tag as Assets.MapContent.Region;

      region.Rect.Y = GR.Convert.ToI32( editRegionY.Text );
      listRegions.SelectedItems[0].SubItems[1].Text = region.Rect.Left.ToString() + ","
                       + region.Rect.Top.ToString() + ","
                       + region.Rect.Width.ToString() + ","
                       + region.Rect.Height.ToString();
      Project.Invalidate();
    }



    private void editRegionWidth_TextChanged( object sender, EventArgs e )
    {
      if ( listRegions.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Region region = listRegions.SelectedItems[0].Tag as Assets.MapContent.Region;

      region.Rect.Width = GR.Convert.ToI32( editRegionWidth.Text );
      listRegions.SelectedItems[0].SubItems[1].Text = region.Rect.Left.ToString() + ","
                       + region.Rect.Top.ToString() + ","
                       + region.Rect.Width.ToString() + ","
                       + region.Rect.Height.ToString();
      Project.Invalidate();
    }



    private void editRegionHeight_TextChanged( object sender, EventArgs e )
    {
      if ( listRegions.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Region region = listRegions.SelectedItems[0].Tag as Assets.MapContent.Region;

      region.Rect.Height = GR.Convert.ToI32( editRegionHeight.Text );
      listRegions.SelectedItems[0].SubItems[1].Text = region.Rect.Left.ToString() + ","
                       + region.Rect.Top.ToString() + ","
                       + region.Rect.Width.ToString() + ","
                       + region.Rect.Height.ToString();
      Project.Invalidate();
    }



    private void btnRemoveRegion_Click( object sender, EventArgs e )
    {
      if ( listRegions.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Region region = listRegions.SelectedItems[0].Tag as Assets.MapContent.Region;

      listRegions.Items.Remove( listRegions.SelectedItems[0] );
      Map.RemoveRegion( region );
      Project.Invalidate();
    }



    private void btnRegionFromSelection_Click( object sender, EventArgs e )
    {
      System.Drawing.Rectangle    sel = Map.SelectionRect;

      Assets.MapContent.Region  region = new AssetStudio.Assets.MapContent.Region();

      region.Rect = sel;

      if ( Map.CurrentLayer != -1 )
      {
        Layers.Layerbase layer = Map.m_Layers[Map.CurrentLayer];
        if ( ( layer.Type == Layers.LayerType.TILES )
        ||   ( layer.Type == Layers.LayerType.COLLISION ) )
        {
          Layers.TileLayer tileLayer = layer as Layers.TileLayer;
          region.Rect.X *= tileLayer.TileSpacingX;
          region.Rect.Y *= tileLayer.TileSpacingY;
          region.Rect.Width *= tileLayer.TileSpacingX;
          region.Rect.Height *= tileLayer.TileSpacingY;
        }
      }

      ListViewItem item = new ListViewItem( ( listRegions.Items.Count + 1 ).ToString() );
      item.SubItems.Add( region.Rect.Left.ToString() + ","
                       + region.Rect.Top.ToString() + ","
                       + region.Rect.Width.ToString() + ","
                       + region.Rect.Height.ToString() );
      item.Tag = region;
      listRegions.Items.Add( item );

      Map.AddRegion( region );
      Project.Invalidate();
    }



    private void listRegions_ItemActivate( object sender, EventArgs e )
    {
      if ( listRegions.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Region region = listRegions.SelectedItems[0].Tag as Assets.MapContent.Region;

      System.Drawing.Point scrollPos = region.Rect.Location;
      //scrollPos.X = -scrollPos.X;
      //scrollPos.Y = -scrollPos.Y;
      Project.MainForm.PanelView.AutoScrollPosition = scrollPos;
      Project.Invalidate();
    }



    private void listRegions_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( listRegions.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Region region = listRegions.SelectedItems[0].Tag as Assets.MapContent.Region;

      editRegionX.Text = region.Rect.X.ToString();
      editRegionY.Text = region.Rect.Y.ToString();
      editRegionWidth.Text = region.Rect.Width.ToString();
      editRegionHeight.Text = region.Rect.Height.ToString();
    }

  }

}
