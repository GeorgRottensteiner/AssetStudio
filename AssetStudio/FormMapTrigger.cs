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
  public partial class FormMapTrigger : Form
  {
    private Assets.LayeredTileMap   Map = null;
    private AssetProject            Project = null;
    private Form                    ChildForm = null;



    public FormMapTrigger( Assets.LayeredTileMap Map, AssetProject Project )
    {
      this.Map = Map;
      this.Project = Project;
      InitializeComponent();

      foreach ( KeyValuePair<int,Assets.MapContent.Trigger> triggerPair in Map.m_Triggers )
      {
        ListViewItem item = new ListViewItem( triggerPair.Key.ToString() );

        Assets.MapContent.Trigger trigger = triggerPair.Value;
        item.SubItems.Add( trigger.Rect.Left.ToString() + ","
                         + trigger.Rect.Top.ToString() + ","
                         + trigger.Rect.Width.ToString() + ","
                         + trigger.Rect.Height.ToString() );
        item.SubItems.Add( trigger.TriggerType.ToString() );
        item.Tag = trigger;
        listTrigger.Items.Add( item );
      }
      foreach ( Assets.MapContent.Trigger.Type type in System.Enum.GetValues( typeof( Assets.MapContent.Trigger.Type ) ) )
      {
        comboTriggerType.Items.Add( type );
      }
      comboTriggerType.SelectedIndex = 0;

      checkTriggerOnEnter.Tag       = AssetStudio.Assets.MapContent.Trigger.Flags.TRIGGER_ON_ENTER;
      checkTriggerOnInside.Tag      = AssetStudio.Assets.MapContent.Trigger.Flags.TRIGGER_ON_INSIDE;
      checkTriggerOnLeave.Tag       = AssetStudio.Assets.MapContent.Trigger.Flags.TRIGGER_ON_LEAVE;
      checkTriggerOnAction.Tag      = AssetStudio.Assets.MapContent.Trigger.Flags.TRIGGER_ON_ACTION;
      checkTriggerOnce.Tag          = AssetStudio.Assets.MapContent.Trigger.Flags.TRIGGER_ONCE;
      checkTriggerOnFullInside.Tag  = AssetStudio.Assets.MapContent.Trigger.Flags.TRIGGER_ON_FULL_INSIDE;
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



    private void btnAddTrigger_Click( object sender, EventArgs e )
    {
      Assets.MapContent.Trigger trigger = new AssetStudio.Assets.MapContent.Trigger();

      trigger.Rect.X = GR.Convert.ToI32( editTriggerX.Text );
      trigger.Rect.Y = GR.Convert.ToI32( editTriggerY.Text );
      trigger.Rect.Width = GR.Convert.ToI32( editTriggerWidth.Text );
      trigger.Rect.Height = GR.Convert.ToI32( editTriggerHeight.Text );

      trigger.ID = Map.AddTrigger( trigger );

      ListViewItem item = new ListViewItem( trigger.ID.ToString() );
      item.SubItems.Add( trigger.Rect.Left.ToString() + ","
                       + trigger.Rect.Top.ToString() + ","
                       + trigger.Rect.Width.ToString() + ","
                       + trigger.Rect.Height.ToString() );
      item.SubItems.Add( trigger.TriggerType.ToString() );
      item.Tag = trigger;
      listTrigger.Items.Add( item );
      Project.Invalidate();
    }



    private void editRegionX_TextChanged( object sender, EventArgs e )
    {
      if ( listTrigger.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Trigger trigger = listTrigger.SelectedItems[0].Tag as Assets.MapContent.Trigger;

      if ( trigger.Rect.X != GR.Convert.ToI32( editTriggerX.Text ) )
      {
        trigger.Rect.X = GR.Convert.ToI32( editTriggerX.Text );
        Project.Modified = true;
      }
      listTrigger.SelectedItems[0].SubItems[1].Text = trigger.Rect.Left.ToString() + ","
                       + trigger.Rect.Top.ToString() + ","
                       + trigger.Rect.Width.ToString() + ","
                       + trigger.Rect.Height.ToString();
      Project.Invalidate();
    }



    private void editRegionY_TextChanged( object sender, EventArgs e )
    {
      if ( listTrigger.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Trigger trigger = listTrigger.SelectedItems[0].Tag as Assets.MapContent.Trigger;

      if ( trigger.Rect.Y != GR.Convert.ToI32( editTriggerY.Text ) )
      {
        trigger.Rect.Y = GR.Convert.ToI32( editTriggerY.Text );
        Project.Modified = true;
      }
      listTrigger.SelectedItems[0].SubItems[1].Text = trigger.Rect.Left.ToString() + ","
                       + trigger.Rect.Top.ToString() + ","
                       + trigger.Rect.Width.ToString() + ","
                       + trigger.Rect.Height.ToString();
      Project.Invalidate();
    }



    private void editRegionWidth_TextChanged( object sender, EventArgs e )
    {
      if ( listTrigger.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Trigger trigger = listTrigger.SelectedItems[0].Tag as Assets.MapContent.Trigger;

      if ( trigger.Rect.Width != GR.Convert.ToI32( editTriggerWidth.Text ) )
      {
        trigger.Rect.Width = GR.Convert.ToI32( editTriggerWidth.Text );
        Project.Modified = true;
      }
      listTrigger.SelectedItems[0].SubItems[1].Text = trigger.Rect.Left.ToString() + ","
                       + trigger.Rect.Top.ToString() + ","
                       + trigger.Rect.Width.ToString() + ","
                       + trigger.Rect.Height.ToString();
      Project.Invalidate();
    }



    private void editRegionHeight_TextChanged( object sender, EventArgs e )
    {
      if ( listTrigger.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Trigger trigger = listTrigger.SelectedItems[0].Tag as Assets.MapContent.Trigger;

      if ( trigger.Rect.Height != GR.Convert.ToI32( editTriggerHeight.Text ) )
      {
        trigger.Rect.Height = GR.Convert.ToI32( editTriggerHeight.Text );
        Project.Modified = true;
      }
      listTrigger.SelectedItems[0].SubItems[1].Text = trigger.Rect.Left.ToString() + ","
                       + trigger.Rect.Top.ToString() + ","
                       + trigger.Rect.Width.ToString() + ","
                       + trigger.Rect.Height.ToString();
      Project.Invalidate();
    }



    private void btnRemoveRegion_Click( object sender, EventArgs e )
    {
      if ( listTrigger.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Trigger trigger = listTrigger.SelectedItems[0].Tag as Assets.MapContent.Trigger;
      Map.RemoveTrigger( trigger );
      listTrigger.Items.Remove( listTrigger.SelectedItems[0] );

      if ( trigger.TriggerType == AssetStudio.Assets.MapContent.Trigger.Type.EXTRA_DATA )
      {
        // also remove extra data
        Map.RemoveExtraData( trigger.ExtraDataID );
      }
      
      Project.Invalidate();
      Project.Modified = true;
    }



    private void btnTriggerFromSelection_Click( object sender, EventArgs e )
    {
      System.Drawing.Rectangle    sel = Map.SelectionRect;

      Assets.MapContent.Trigger trigger = new AssetStudio.Assets.MapContent.Trigger();

      trigger.Rect = sel;
      if ( Map.CurrentLayer != -1 )
      {
        Layers.Layerbase layer = Map.m_Layers[Map.CurrentLayer];
        if ( ( layer.Type == Layers.LayerType.TILES )
        ||   ( layer.Type == Layers.LayerType.COLLISION ) )
        {
          Layers.TileLayer tileLayer = layer as Layers.TileLayer;
          trigger.Rect.X *= tileLayer.TileSpacingX;
          trigger.Rect.Y *= tileLayer.TileSpacingY;
          trigger.Rect.Width *= tileLayer.TileSpacingX;
          trigger.Rect.Height *= tileLayer.TileSpacingY;
        }
      }
      trigger.ID = Map.AddTrigger( trigger );

      ListViewItem item = new ListViewItem( trigger.ID.ToString() );
      item.SubItems.Add( trigger.Rect.Left.ToString() + ","
                       + trigger.Rect.Top.ToString() + ","
                       + trigger.Rect.Width.ToString() + ","
                       + trigger.Rect.Height.ToString() );
      item.SubItems.Add( trigger.TriggerType.ToString() );
      item.Tag = trigger;
      listTrigger.Items.Add( item );
      Project.Invalidate();
      Project.Modified = true;
    }



    private void listRegions_ItemActivate( object sender, EventArgs e )
    {
      if ( listTrigger.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Trigger trigger = listTrigger.SelectedItems[0].Tag as Assets.MapContent.Trigger;

      System.Drawing.Point scrollPos = trigger.Rect.Location;
      scrollPos.X -= Project.MainForm.PanelView.ClientSize.Width / 2;
      scrollPos.Y -= Project.MainForm.PanelView.ClientSize.Height / 2;
      Project.MainForm.PanelView.AutoScrollPosition = scrollPos;
      Project.MainForm.PanelView.Invalidate();
    }



    private void listTrigger_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( listTrigger.SelectedIndices.Count == 0 )
      {
        checkTriggerOnAction.Enabled = false;
        checkTriggerOnce.Enabled = false;
        checkTriggerOnEnter.Enabled = false;
        checkTriggerOnInside.Enabled = false;
        checkTriggerOnLeave.Enabled = false;
        checkTriggerOnFullInside.Enabled = false;

        Map.m_CurrentTrigger = null;

        DestroyChild();
        return;
      }
      Assets.MapContent.Trigger trigger = listTrigger.SelectedItems[0].Tag as Assets.MapContent.Trigger;

      checkTriggerOnAction.Enabled = true;
      checkTriggerOnce.Enabled = true;
      checkTriggerOnEnter.Enabled = true;
      checkTriggerOnInside.Enabled = true;
      checkTriggerOnLeave.Enabled = true;
      checkTriggerOnFullInside.Enabled = true;
      Map.m_CurrentTrigger = trigger;

      editTriggerX.Text                 = trigger.Rect.X.ToString();
      editTriggerY.Text                 = trigger.Rect.Y.ToString();
      editTriggerWidth.Text             = trigger.Rect.Width.ToString();
      editTriggerHeight.Text            = trigger.Rect.Height.ToString();
      comboTriggerType.SelectedItem     = trigger.TriggerType;
      checkTriggerOnAction.Checked      = ( ( trigger.TriggerFlags & AssetStudio.Assets.MapContent.Trigger.Flags.TRIGGER_ON_ACTION ) != 0 );
      checkTriggerOnce.Checked          = ( ( trigger.TriggerFlags & AssetStudio.Assets.MapContent.Trigger.Flags.TRIGGER_ONCE ) != 0 );
      checkTriggerOnEnter.Checked       = ( ( trigger.TriggerFlags & AssetStudio.Assets.MapContent.Trigger.Flags.TRIGGER_ON_ENTER) != 0 );
      checkTriggerOnInside.Checked      = ( ( trigger.TriggerFlags & AssetStudio.Assets.MapContent.Trigger.Flags.TRIGGER_ON_INSIDE ) != 0 );
      checkTriggerOnLeave.Checked       = ( ( trigger.TriggerFlags & AssetStudio.Assets.MapContent.Trigger.Flags.TRIGGER_ON_LEAVE ) != 0 );
      checkTriggerOnFullInside.Checked  = ( ( trigger.TriggerFlags & AssetStudio.Assets.MapContent.Trigger.Flags.TRIGGER_ON_FULL_INSIDE ) != 0 );
      if ( trigger.TriggerType == AssetStudio.Assets.MapContent.Trigger.Type.EXTRA_DATA )
      {
        labelExtraDataID.Text = trigger.ExtraDataID.ToString();
      }
      else
      {
        labelExtraDataID.Text = "not set";
      }

      CreateChild( trigger );

      Map.Invalidate();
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



    private Form CreateChild( Assets.MapContent.Trigger Trigger )
    {
      DestroyChild();
      switch ( Trigger.TriggerType )
      {
        case AssetStudio.Assets.MapContent.Trigger.Type.EXTRA_DATA:
          if ( Map.m_ExtraData[Trigger.ExtraDataID] == null )
          {
            Map.m_ExtraData[Trigger.ExtraDataID] = new AssetStudio.Assets.MapContent.ExtraData();
            Map.m_ExtraData[Trigger.ExtraDataID].ID = Trigger.ExtraDataID;
          }
          ChildForm = new FormExtraData( Project, Map.m_ExtraData[Trigger.ExtraDataID] );
          break;
        default:
          return null;
      }
      ChildForm.TopLevel = false;
      panelChild.Controls.Add( ChildForm );
      ChildForm.Show();

      return ChildForm;
    }



    private void comboTriggerType_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( listTrigger.SelectedIndices.Count == 0 )
      {
        labelExtraDataID.Text = "not set";
        return;
      }
      Assets.MapContent.Trigger trigger = listTrigger.SelectedItems[0].Tag as Assets.MapContent.Trigger;

      Assets.MapContent.Trigger.Type  triggerType = (Assets.MapContent.Trigger.Type)comboTriggerType.SelectedItem;

      DestroyChild();

      //groupScript.Enabled = ( triggerType == AssetStudio.Assets.MapContent.Trigger.Type.SCRIPT );
      if ( trigger.TriggerType != triggerType )
      {
        if ( trigger.TriggerType == AssetStudio.Assets.MapContent.Trigger.Type.EXTRA_DATA )
        {
          // remove old extra data
          Map.RemoveExtraData( trigger.ExtraDataID );
          trigger.ExtraDataID = 0;
        }

        trigger.TriggerType = triggerType;

        if ( trigger.TriggerType == AssetStudio.Assets.MapContent.Trigger.Type.EXTRA_DATA )
        {
          // remove old extra data
          trigger.ExtraDataID = Map.CreateExtraData();
        }
        Project.Modified = true;
      }

      if ( trigger.TriggerType == AssetStudio.Assets.MapContent.Trigger.Type.EXTRA_DATA )
      {
        labelExtraDataID.Text = trigger.ExtraDataID.ToString();
      }
      else
      {
        labelExtraDataID.Text = "not set";
      }
      CreateChild( trigger );
      listTrigger.SelectedItems[0].SubItems[2].Text = triggerType.ToString();
    }



    private void checkTrigger_CheckedChanged( object sender, EventArgs e )
    {
      if ( listTrigger.SelectedIndices.Count == 0 )
      {
        return;
      }
      Assets.MapContent.Trigger trigger = listTrigger.SelectedItems[0].Tag as Assets.MapContent.Trigger;

      uint     flags = (uint)trigger.TriggerFlags;

      flags &= ~(uint)(AssetStudio.Assets.MapContent.Trigger.Flags)( ( (CheckBox)sender ).Tag );
      if ( ( (CheckBox)sender ).Checked )
      {
        flags |= (uint)(AssetStudio.Assets.MapContent.Trigger.Flags)( (CheckBox)sender ).Tag;
      }
      if ( flags != (uint)trigger.TriggerFlags )
      {
        trigger.TriggerFlags = (AssetStudio.Assets.MapContent.Trigger.Flags)flags;
        Project.Modified = true;
      }
    }

  }

}
