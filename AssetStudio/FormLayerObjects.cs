using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Layers;

namespace AssetStudio
{
  public partial class FormLayerObjects : Form
  {
    private Assets.LayeredTileMap   Map = null;
    private Layers.ObjectLayer      ObjectLayer = null;
    private AssetProject            Project = null;
    private Form                    ChildForm = null;



    public FormLayerObjects( Assets.LayeredTileMap Map, Layers.ObjectLayer ObjLayer, AssetProject Project, ObjectLayer.ObjectInfo SingleObject )
    {
      this.Map = Map;
      ObjectLayer = ObjLayer;
      this.Project = Project;
      InitializeComponent();

      AddObjectInfo( SingleObject ).Selected = true;
    }



    public FormLayerObjects( Assets.LayeredTileMap Map, Layers.ObjectLayer ObjLayer, AssetProject Project )
    {
      this.Map = Map;
      ObjectLayer = ObjLayer;
      this.Project = Project;
      InitializeComponent();

      foreach ( KeyValuePair<GR.Math.Point, List<Layers.ObjectLayer.ObjectInfo>> pair in ObjectLayer.Objects )
      {
        foreach ( Layers.ObjectLayer.ObjectInfo obj in pair.Value )
        {
          AddObjectInfo( obj );
        }
      }
    }



    private ListViewItem AddObjectInfo( ObjectLayer.ObjectInfo Object )
    {
      ListViewItem item = new ListViewItem( ( listObjects.Items.Count + 1 ).ToString() );
      item.SubItems.Add( Object.Template );
      item.SubItems.Add( Object.Position.X.ToString() + "," + Object.Position.Y.ToString() );
      string subText = "";
      if ( ( Object.Flags & Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.SPAWNABLE ) != 0 )
      {
        subText += "S";
      }
      if ( ( Object.Flags & Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.RESPAWN_OFFSCREEN ) != 0 )
      {
        subText += "O";
      }
      item.SubItems.Add( subText );
      item.SubItems.Add( Object.ID.ToString() );
      if ( Object.ExtraDataID != 0 )
      {
        item.SubItems.Add( Object.ExtraDataID.ToString() );
      }
      else
      {
        item.SubItems.Add( "--" );
      }
      item.Tag = Object;

      listObjects.Items.Add( item );

      return item;
    }



    private void listObjects_KeyDown( object sender, KeyEventArgs e )
    {
      if ( e.KeyData == Keys.Delete )
      {
        foreach ( ListViewItem item in listObjects.SelectedItems )
        {
          Layers.ObjectLayer.ObjectInfo obj = item.Tag as Layers.ObjectLayer.ObjectInfo;

          if ( obj.ExtraDataID != 0 )
          {
            Map.RemoveExtraData( obj.ExtraDataID );
            obj.ExtraDataID = 0;
          }
          ObjectLayer.RemoveObject( obj );
          Project.Modified = true;
        }
        while ( listObjects.SelectedItems.Count > 0 )
        {
          listObjects.Items.Remove( listObjects.SelectedItems[0] );
        }
      }
    }



    private void DestroyChild()
    {
      if ( ChildForm != null )
      {
        panelChild.Controls.Remove( ChildForm );
        ChildForm.Close();
        ChildForm.Dispose();
        ChildForm = null;
      }
    }



    private void listObjects_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( listObjects.SelectedItems.Count == 0 )
      {
        DestroyChild();
        return;
      }
      Layers.ObjectLayer.ObjectInfo objInfo = (Layers.ObjectLayer.ObjectInfo)listObjects.SelectedItems[0].Tag;

      checkObjSpawnable.Checked = ( ( objInfo.Flags & Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.SPAWNABLE ) != 0 );
      checkObjRespawnOffscreen.Checked = ( ( objInfo.Flags & Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.RESPAWN_OFFSCREEN ) != 0 );

      checkHasExtraData.Checked = ( objInfo.ExtraDataID != 0 );
      if ( objInfo.ExtraDataID == 0 )
      {
        checkHasExtraData.Text = "Extra Data: not set";
      }
      else
      {
        checkHasExtraData.Text = "Extra Data: " + objInfo.ExtraDataID;
      }
      editObjectID.Text = objInfo.ID.ToString();
      CreateChild( objInfo );

      Map.m_CurrentObjectInfo = objInfo;
      Map.Invalidate();
    }



    private Form CreateChild( Layers.ObjectLayer.ObjectInfo ObjectInfo )
    {
      DestroyChild();
      if ( ObjectInfo.ExtraDataID == 0 )
      {
        return null;
      }

      if ( Map.m_ExtraData[ObjectInfo.ExtraDataID] == null )
      {
        Map.m_ExtraData[ObjectInfo.ExtraDataID] = new AssetStudio.Assets.MapContent.ExtraData();
        Map.m_ExtraData[ObjectInfo.ExtraDataID].ID = ObjectInfo.ExtraDataID;
      }
      ChildForm = new FormExtraData( Project, Map.m_ExtraData[ObjectInfo.ExtraDataID] );
      ChildForm.TopLevel = false;
      panelChild.Controls.Add( ChildForm );
      ChildForm.Anchor |= AnchorStyles.Right | AnchorStyles.Bottom;
      ChildForm.Show();

      return ChildForm;
    }



    private void checkObjSpawnable_CheckedChanged( object sender, EventArgs e )
    {
      if ( listObjects.SelectedItems.Count == 0 )
      {
        return;
      }
      Layers.ObjectLayer.ObjectInfo objInfo = (Layers.ObjectLayer.ObjectInfo)listObjects.SelectedItems[0].Tag;

      if ( ( ( objInfo.Flags & Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.SPAWNABLE ) != 0 ) != checkObjSpawnable.Checked )
      {
        objInfo.Flags &= ~Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.SPAWNABLE;
        if ( checkObjSpawnable.Checked )
        {
          objInfo.Flags |= Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.SPAWNABLE;
        }
        Project.Modified = true;

        string subText = "";
        if ( ( objInfo.Flags & Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.SPAWNABLE ) != 0 )
        {
          subText += "S";
        }
        if ( ( objInfo.Flags & Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.RESPAWN_OFFSCREEN ) != 0 )
        {
          subText += "O";
        }
        listObjects.SelectedItems[0].SubItems[3].Text = subText;
      }
    }



    private void checkObjRespawnOffscreen_CheckedChanged( object sender, EventArgs e )
    {
      if ( listObjects.SelectedItems.Count == 0 )
      {
        return;
      }
      Layers.ObjectLayer.ObjectInfo objInfo = (Layers.ObjectLayer.ObjectInfo)listObjects.SelectedItems[0].Tag;

      if ( ( ( objInfo.Flags & Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.RESPAWN_OFFSCREEN ) != 0 ) != checkObjRespawnOffscreen.Checked )
      {
        objInfo.Flags &= ~Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.RESPAWN_OFFSCREEN;
        if ( checkObjRespawnOffscreen.Checked )
        {
          objInfo.Flags |= Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.RESPAWN_OFFSCREEN;
        }
        Project.Modified = true;

        string subText = "";
        if ( ( objInfo.Flags & Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.SPAWNABLE ) != 0 )
        {
          subText += "S";
        }
        if ( ( objInfo.Flags & Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.RESPAWN_OFFSCREEN ) != 0 )
        {
          subText += "O";
        }
        listObjects.SelectedItems[0].SubItems[3].Text = subText;
      }

    }



    private void checkHasExtraData_CheckedChanged( object sender, EventArgs e )
    {
      if ( listObjects.SelectedItems.Count == 0 )
      {
        return;
      }
      Layers.ObjectLayer.ObjectInfo objInfo = (Layers.ObjectLayer.ObjectInfo)listObjects.SelectedItems[0].Tag;

      if ( checkHasExtraData.Checked )
      {
        if ( objInfo.ExtraDataID == 0 )
        {
          objInfo.ExtraDataID = Map.CreateExtraData();
          Map.Modified = true;

          listObjects.SelectedItems[0].SubItems[5].Text = objInfo.ExtraDataID.ToString();
        }
      }
      else
      {
        if ( objInfo.ExtraDataID != 0 )
        {
          // remove old extra data
          Map.RemoveExtraData( objInfo.ExtraDataID );
          objInfo.ExtraDataID = 0;
          Map.Modified = true;

          listObjects.SelectedItems[0].SubItems[5].Text = "--";
        }
      }
      CreateChild( objInfo );
      if ( objInfo.ExtraDataID == 0 )
      {
        checkHasExtraData.Text = "Extra Data: not set";
      }
      else
      {
        checkHasExtraData.Text = "Extra Data: " + objInfo.ExtraDataID;
      }
    }



    private void editObjectID_TextChanged( object sender, EventArgs e )
    {
      if ( listObjects.SelectedItems.Count == 0 )
      {
        return;
      }
      Layers.ObjectLayer.ObjectInfo objInfo = (Layers.ObjectLayer.ObjectInfo)listObjects.SelectedItems[0].Tag;

      int     id = GR.Convert.ToI32( editObjectID.Text );
      if ( id != objInfo.ID )
      {
        objInfo.ID = id;
        Project.Modified = true;

        listObjects.SelectedItems[0].SubItems[4].Text = id.ToString();
      }
    }



    private void listObjects_ItemActivate( object sender, EventArgs e )
    {
      if ( listObjects.SelectedItems.Count == 0 )
      {
        return;
      }
      Layers.ObjectLayer.ObjectInfo objInfo = (Layers.ObjectLayer.ObjectInfo)listObjects.SelectedItems[0].Tag;

      System.Drawing.Point scrollPos = new Point( objInfo.Position.X, objInfo.Position.Y );

      scrollPos.X -= Project.MainForm.PanelView.Width / 2;
      scrollPos.Y -= Project.MainForm.PanelView.Height / 2;

      if ( scrollPos.X < 0 )
      {
        scrollPos.X = 0;
      }
      if ( scrollPos.X > Project.MainForm.PanelView.HorizontalScroll.Maximum )
      {
        scrollPos.X = Project.MainForm.PanelView.HorizontalScroll.Maximum;
      }
      if ( scrollPos.Y < 0 )
      {
        scrollPos.Y = 0;
      }
      if ( scrollPos.Y > Project.MainForm.PanelView.VerticalScroll.Maximum )
      {
        scrollPos.Y = Project.MainForm.PanelView.VerticalScroll.Maximum;
      }
      Project.MainForm.PanelView.AutoScrollPosition = scrollPos;
    }

  }

}
