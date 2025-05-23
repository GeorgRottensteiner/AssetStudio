using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    public partial class AnimationProps : AssetPropsBase
    {
      public Assets.Animation       m_Animation = null;

      public bool                   m_ModifyingNow = false;



      public AnimationProps( Assets.Animation Anim )
      {
        m_Animation = Anim;
        m_Project = Anim.Project;
        InitializeComponent();
        //m_Bag.UserData = Anim.m_Project;
      }



      public override void RefreshProperties( AssetStudio.Assets.Item Asset )
      {
        m_Animation = (Assets.Animation)Asset;

        bool needToFillImages = ( comboImages.Items.Count == 0 );

        if ( needToFillImages )
        {
          comboImages.Items.Clear();
        }

        listFrames.Items.Clear();

        if ( ( m_Project.Items.ContainsKey( AssetType.IMAGE_SECTION ) )
        &&   ( needToFillImages ) )
        {
          AssetStudio.AssetProject.AssetGroup   groupSections = m_Project.Items[AssetType.IMAGE_SECTION];
          foreach ( string itemName in groupSections.Assets.Keys )
          {
            comboImages.Items.Add( itemName );
          }
        }

        foreach ( Assets.Animation.Frame AFrame in m_Animation.Frames )
        {
          ListViewItem    AItem = new ListViewItem();

          AItem.Text = AFrame.Length.ToString();
          AItem.SubItems.Add( AFrame.Image );

          listFrames.Items.Add( AItem );
        }
      }



      private void btnAddFrame_Click( object sender, EventArgs e )
      {
        Assets.Animation.Frame  frame = new AssetStudio.Assets.Animation.Frame();
        ListViewItem            AItem = new ListViewItem();

        frame.Length = GR.Convert.ToI32( editFrameLength.Text );
        AItem.Text = frame.Length.ToString();
        if ( comboImages.SelectedItem == null )
        {
          AItem.SubItems.Add( "" );
        }
        else
        {
          AItem.SubItems.Add( comboImages.SelectedItem.ToString() );
          frame.Image = comboImages.SelectedItem.ToString();
        }
        m_Animation.Frames.Add( frame );
        listFrames.Items.Add( AItem );
      }



      private void btnCopyFrame_Click( object sender, EventArgs e )
      {
        if ( listFrames.SelectedIndices.Count != 0 )
        {
          Assets.Animation.Frame  frame = new AssetStudio.Assets.Animation.Frame();
          ListViewItem            AItem = new ListViewItem();

          frame.Length = GR.Convert.ToI32( listFrames.SelectedItems[0].SubItems[0].Text );
          frame.Image = listFrames.SelectedItems[0].SubItems[1].Text;
          m_Animation.Frames.Add( frame );

          AItem.Text = frame.Length.ToString();
          AItem.SubItems.Add( listFrames.SelectedItems[0].SubItems[1].Text );
          listFrames.Items.Add( AItem );

          listFrames.SelectedItems[0].Selected = false;
          AItem.Selected = true;
          listFrames.Select();
        }
      }

      private void btnRemoveFrame_Click( object sender, EventArgs e )
      {
        if ( listFrames.SelectedIndices.Count != 0 )
        {
          int     Index = listFrames.SelectedIndices[0];

          listFrames.Items.RemoveAt( Index );

          m_Animation.Frames.RemoveAt( Index );

          editFrameLength.Text = "";
          comboImages.SelectedItem = null;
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

          Assets.Animation.Frame  frame = m_Animation.Frames[index];

          m_Animation.Frames.RemoveAt( index );
          m_Animation.Frames.Insert( index - 1, frame );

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

          Assets.Animation.Frame  frame = m_Animation.Frames[index];

          m_Animation.Frames.RemoveAt( index );
          m_Animation.Frames.Insert( index + 1, frame );

          curItem.Selected = true;
          listFrames.Select();
        }
      }

      private void listFrames_SelectedIndexChanged( object sender, EventArgs e )
      {
        if ( !m_ModifyingNow )
        {
          m_ModifyingNow = true;
          if ( listFrames.SelectedIndices.Count == 0 )
          {
            editFrameLength.Text = "";
            comboImages.SelectedIndex = -1;

            btnMoveDown.Enabled = false;
            btnMoveUp.Enabled = false;
          }
          else
          {
            btnMoveUp.Enabled = ( listFrames.SelectedIndices[0] > 0 );
            btnMoveDown.Enabled = ( listFrames.SelectedIndices[0] + 1 < listFrames.Items.Count );

            foreach ( Object Item in comboImages.Items )
            {
              if ( Item.ToString() == listFrames.SelectedItems[0].SubItems[1].Text )
              {
                comboImages.SelectedItem = Item;
                break;
              }
            }
            editFrameLength.Text = listFrames.SelectedItems[0].Text;
          }
          btnCopyFrame.Enabled = ( listFrames.SelectedIndices.Count != 0 );
          btnRemoveFrame.Enabled = ( listFrames.SelectedIndices.Count != 0 );

          m_ModifyingNow = false;
        }
      }

      private void comboImages_SelectedIndexChanged( object sender, EventArgs e )
      {
        if ( m_ModifyingNow )
        {
          return;
        }
        if ( listFrames.SelectedIndices.Count != 0 )
        {
          listFrames.SelectedItems[0].SubItems[1].Text = comboImages.SelectedItem.ToString();

          Assets.Animation.Frame  frame = m_Animation.Frames[listFrames.SelectedIndices[0]];

          frame.Image = comboImages.SelectedItem.ToString();
          m_Animation.Invalidate();
        }
      }

      private void editFrameLength_TextChanged( object sender, EventArgs e )
      {
        if ( m_ModifyingNow )
        {
          return;
        }
        if ( listFrames.SelectedIndices.Count != 0 )
        {
          listFrames.SelectedItems[0].SubItems[0].Text = editFrameLength.Text;

          Assets.Animation.Frame  frame = m_Animation.Frames[listFrames.SelectedIndices[0]];

          frame.Length = GR.Convert.ToI32( editFrameLength.Text );
          m_Animation.Invalidate();
        }
      }
    }
  }
}
