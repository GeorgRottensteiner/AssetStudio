using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  public partial class FormMapPaths : Form
  {
    private Assets.LayeredTileMap   Map = null;
    private AssetProject            Project = null;



    public FormMapPaths( Assets.LayeredTileMap Map, AssetProject Project )
    {
      this.Map = Map;
      this.Project = Project;
      InitializeComponent();

      foreach ( var path in Map.m_MovementPaths )
      {
        ListViewItem item = new ListViewItem( path.Value.Name );

        item.Tag = path.Value;
        listPaths.Items.Add( item );
      }

      foreach ( Assets.MapContent.MovementPath.Type type in System.Enum.GetValues( typeof( Assets.MapContent.MovementPath.Type ) ) )
      {
        comboPathType.Items.Add( type );
      }
      comboPathType.SelectedIndex = 0;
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



    private void btnAddStep_Click( object sender, EventArgs e )
    {
      if ( listPaths.SelectedItems.Count == 0 )
      {
        return;
      }

      var path = (Assets.MapContent.MovementPath)listPaths.SelectedItems[0].Tag;

      var   step = new AssetStudio.Assets.MapContent.MovementPath.Step();

      step.Type     = (Assets.MapContent.MovementPath.Type)comboPathType.SelectedItem;
      step.StartPos = new GR.Math.Vector( GR.Convert.ToF32( editX.Text ), GR.Convert.ToF32( editY.Text ), 0.0f );
      step.FrameLength = GR.Convert.ToF32( editDuration.Text );

      var item = new ListViewItem( step.Type.ToString() );

      item.SubItems.Add( step.StartPos.X.ToString( CultureInfo.InvariantCulture ) + ", " + step.StartPos.Y.ToString( CultureInfo.InvariantCulture ) + ", " + step.StartPos.Z.ToString( CultureInfo.InvariantCulture ) );
      item.SubItems.Add( step.FrameLength.ToString( CultureInfo.InvariantCulture ) );

      item.Tag = step;

      listPathSteps.Items.Add( item );

      path.Steps.Add( step );
      Project.Modified = true;
    }



    private void listPathSteps_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( ( listPaths.SelectedItems.Count == 0 )
      ||   ( listPathSteps.SelectedItems.Count == 0 ) )
      {
        btnMoveDown.Enabled = false;
        btnMoveUp.Enabled = false;
        btnCloneStep.Enabled = false;
        btnDeleteStep.Enabled = false;
        return;
      }

      int   selIndex = listPathSteps.SelectedIndices[0];

      btnMoveDown.Enabled = ( selIndex + 1 < listPathSteps.Items.Count );
      btnMoveUp.Enabled = ( selIndex > 0 );
      btnCloneStep.Enabled = true;
      btnDeleteStep.Enabled = true;

      var   path = (Assets.MapContent.MovementPath)listPaths.SelectedItems[0].Tag;
      var   step = (Assets.MapContent.MovementPath.Step)listPathSteps.SelectedItems[0].Tag;

      editDuration.Text = step.FrameLength.ToString( CultureInfo.InvariantCulture );
      editX.Text = step.StartPos.X.ToString( CultureInfo.InvariantCulture );
      editY.Text = step.StartPos.Y.ToString( CultureInfo.InvariantCulture );
      comboPathType.SelectedItem = step.Type;
    }



    private void btnDeleteStep_Click( object sender, EventArgs e )
    {
      if ( ( listPaths.SelectedItems.Count == 0 )
      ||   ( listPathSteps.SelectedItems.Count == 0 ) )
      {
        return;
      }
      var   path = (Assets.MapContent.MovementPath)listPaths.SelectedItems[0].Tag;
      var   step = (Assets.MapContent.MovementPath.Step)listPathSteps.SelectedItems[0].Tag;

      path.Steps.Remove( step );
      listPathSteps.Items.RemoveAt( listPathSteps.SelectedIndices[0] );

      Project.Modified = true;
    }



    private void btnMoveUp_Click( object sender, EventArgs e )
    {
      if ( ( listPaths.SelectedItems.Count == 0 )
      ||   ( listPathSteps.SelectedItems.Count == 0 ) )
      {
        return;
      }
      var   path = (Assets.MapContent.MovementPath)listPaths.SelectedItems[0].Tag;
      var   step = (Assets.MapContent.MovementPath.Step)listPathSteps.SelectedItems[0].Tag;

      int   index1 = listPathSteps.SelectedIndices[0] - 1;
      int   index2 = index1 + 1;

      var origStep = path.Steps[index2];
      path.Steps.RemoveAt( index2 );
      path.Steps.Insert( index1, origStep );

      var origItem = listPathSteps.Items[index2];
      listPathSteps.Items.RemoveAt( index2 );
      listPathSteps.Items.Insert( index1, origItem );

      listPathSteps.SelectedIndices.Clear();
      listPathSteps.SelectedIndices.Add( index1 );
    }



    private void btnMoveDown_Click( object sender, EventArgs e )
    {
      if ( ( listPaths.SelectedItems.Count == 0 )
      ||   ( listPathSteps.SelectedItems.Count == 0 ) )
      {
        return;
      }
      var   path = (Assets.MapContent.MovementPath)listPaths.SelectedItems[0].Tag;
      var   step = (Assets.MapContent.MovementPath.Step)listPathSteps.SelectedItems[0].Tag;

      int   index1 = listPathSteps.SelectedIndices[0];
      int   index2 = index1 + 1;

      var origStep = path.Steps[index2];
      path.Steps.RemoveAt( index2 );
      path.Steps.Insert( index1, origStep );

      var origItem = listPathSteps.Items[index2];
      listPathSteps.Items.RemoveAt( index2 );
      listPathSteps.Items.Insert( index1, origItem );

      listPathSteps.SelectedIndices.Clear();
      listPathSteps.SelectedIndices.Add( index2 );
    }



    private void listPaths_SelectedIndexChanged( object sender, EventArgs e )
    {
      listPathSteps.Items.Clear();
      if ( listPaths.SelectedIndices.Count == 0 )
      {
        groupStepValues.Enabled = false;
        btnClonePath.Enabled = false;
        btnDeletePath.Enabled = false;
        return;
      }
      groupStepValues.Enabled = true;
      btnClonePath.Enabled    = true;
      btnDeletePath.Enabled   = true;

      var path = (Assets.MapContent.MovementPath)listPaths.SelectedItems[0].Tag;

      foreach ( var step in path.Steps )
      {
        var item = new ListViewItem( step.Type.ToString() );

        item.SubItems.Add( step.StartPos.X.ToString( CultureInfo.InvariantCulture ) + ", " + step.StartPos.Y.ToString( CultureInfo.InvariantCulture ) + ", " + step.StartPos.Z.ToString( CultureInfo.InvariantCulture ) );
        item.SubItems.Add( step.FrameLength.ToString( CultureInfo.InvariantCulture ) );

        item.Tag = step;

        listPathSteps.Items.Add( item );
      }
    }



    private void listPaths_KeyDown( object sender, KeyEventArgs e )
    {

    }



    private void editPathName_TextChanged( object sender, EventArgs e )
    {
      string    newName = editPathName.Text;

      if ( ( string.IsNullOrEmpty( newName ) )
      ||   ( Map.m_MovementPaths.ContainsKey( newName ) ) )
      {
        btnAddPath.Enabled = false;
        return;
      }
      btnAddPath.Enabled = true;
    }



    private void btnAddPath_Click( object sender, EventArgs e )
    {
      var   path = new AssetStudio.Assets.MapContent.MovementPath();

      path.Name = editPathName.Text;

      ListViewItem item = new ListViewItem( path.Name );
      item.Tag = path;
      listPaths.Items.Add( item );

      Map.m_MovementPaths.Add( path.Name, path );

      btnAddPath.Enabled = false;
      Project.Modified = true;
    }



    private void btnClonePath_Click( object sender, EventArgs e )
    {
      if ( listPaths.SelectedIndices.Count == 0 )
      {
        return;
      }
      var path = (Assets.MapContent.MovementPath)listPaths.SelectedItems[0].Tag;

      var newPath = new Assets.MapContent.MovementPath();
      newPath.Name = path.Name + " Copy";
      Map.m_MovementPaths.Add( newPath.Name, newPath );

      foreach ( var step in path.Steps )
      {
        var newStep = new Assets.MapContent.MovementPath.Step();

        newStep.StartPos    = new GR.Math.Vector( step.StartPos );
        newStep.EndPos      = new GR.Math.Vector( step.EndPos );
        newStep.Type        = step.Type;
        newStep.FrameLength = step.FrameLength;
        newPath.Steps.Add( newStep );
      }

      ListViewItem item = new ListViewItem( newPath.Name );
      item.Tag = newPath;
      listPaths.Items.Add( item );
      listPaths.SelectedItems.Clear();
      listPaths.SelectedIndices.Add( listPaths.Items.Count - 1 );
      Project.Modified = true;
    }



    private void btnDeletePath_Click( object sender, EventArgs e )
    {
      if ( listPaths.SelectedIndices.Count == 0 )
      {
        return;
      }
      var path = (Assets.MapContent.MovementPath)listPaths.SelectedItems[0].Tag;

      Map.m_MovementPaths.Remove( path.Name );
      listPaths.Items.RemoveAt( listPaths.SelectedIndices[0] );
      Project.Modified = true;
    }



    private void editX_TextChanged( object sender, EventArgs e )
    {
      if ( listPathSteps.SelectedItems.Count == 0 )
      {
        return;
      }
      var   step = (Assets.MapContent.MovementPath.Step)listPathSteps.SelectedItems[0].Tag;

      float     x = GR.Convert.ToF32( editX.Text );
      if ( x != step.StartPos.X )
      {
        step.StartPos.X = x;

        listPathSteps.SelectedItems[0].SubItems[1].Text = step.StartPos.X.ToString( CultureInfo.InvariantCulture ) + ", " + step.StartPos.Y.ToString( CultureInfo.InvariantCulture ) + ", " + step.StartPos.Z.ToString( CultureInfo.InvariantCulture );

        Project.Modified = true;
      }
    }



    private void editY_TextChanged( object sender, EventArgs e )
    {
      if ( listPathSteps.SelectedItems.Count == 0 )
      {
        return;
      }
      var   step = (Assets.MapContent.MovementPath.Step)listPathSteps.SelectedItems[0].Tag;

      float     y = GR.Convert.ToF32( editY.Text );
      if ( y != step.StartPos.Y )
      {
        step.StartPos.Y = y;

        listPathSteps.SelectedItems[0].SubItems[1].Text = step.StartPos.X.ToString( CultureInfo.InvariantCulture ) + ", " + step.StartPos.Y.ToString( CultureInfo.InvariantCulture ) + ", " + step.StartPos.Z.ToString( CultureInfo.InvariantCulture );

        Project.Modified = true;
      }
    }



    private void editDuration_TextChanged( object sender, EventArgs e )
    {
      if ( listPathSteps.SelectedItems.Count == 0 )
      {
        return;
      }
      var   step = (Assets.MapContent.MovementPath.Step)listPathSteps.SelectedItems[0].Tag;

      float     duration = GR.Convert.ToF32( editDuration.Text );
      if ( duration != step.FrameLength )
      {
        step.FrameLength = duration;

        listPathSteps.SelectedItems[0].SubItems[2].Text = step.FrameLength.ToString( CultureInfo.InvariantCulture );

        Project.Modified = true;
      }
    }



    private void comboPathType_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( listPathSteps.SelectedItems.Count == 0 )
      {
        return;
      }
      var   step = (Assets.MapContent.MovementPath.Step)listPathSteps.SelectedItems[0].Tag;

      var type = (Assets.MapContent.MovementPath.Type)comboPathType.SelectedItem;
      if ( type != step.Type )
      {
        step.Type = type;

        listPathSteps.SelectedItems[0].SubItems[0].Text = type.ToString();

        Project.Modified = true;
      }
    }



    private void btnCloneStep_Click( object sender, EventArgs e )
    {
      if ( ( listPaths.SelectedItems.Count == 0 )
      ||   ( listPathSteps.SelectedItems.Count == 0 ) )
      {
        return;
      }
      var   path = (Assets.MapContent.MovementPath)listPaths.SelectedItems[0].Tag;
      var   step = (Assets.MapContent.MovementPath.Step)listPathSteps.SelectedItems[0].Tag;

      var newStep = new Assets.MapContent.MovementPath.Step();
      newStep.FrameLength = step.FrameLength;
      newStep.Type        = step.Type;
      newStep.StartPos    = new GR.Math.Vector( step.StartPos );
      newStep.EndPos      = new GR.Math.Vector( step.EndPos );

      path.Steps.Add( newStep );

      var item = new ListViewItem( step.Type.ToString() );

      item.SubItems.Add( step.StartPos.X.ToString( CultureInfo.InvariantCulture ) + ", " + step.StartPos.Y.ToString( CultureInfo.InvariantCulture ) + ", " + step.StartPos.Z.ToString( CultureInfo.InvariantCulture ) );
      item.SubItems.Add( step.FrameLength.ToString( CultureInfo.InvariantCulture ) );

      item.Tag = newStep;

      listPathSteps.Items.Add( item );
      listPathSteps.SelectedItems.Clear();
      listPathSteps.SelectedIndices.Add( listPaths.Items.Count - 1 );
      Project.Modified = true;
    }


  }

}
