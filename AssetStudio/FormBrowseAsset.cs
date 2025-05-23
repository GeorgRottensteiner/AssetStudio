using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio
{
  public partial class FormBrowseAsset : Form
  {
    private AssetType         m_Type = AssetType.UNKNOWN;

    private AssetProject      m_Project = null;

    public Assets.Item        m_Asset = null;




    public FormBrowseAsset( AssetType Type, AssetProject Project )
    {
      m_Project = Project;
      m_Type    = Type;
      InitializeComponent();

      if ( Project.Items.ContainsKey( Type ) )
      {
        foreach ( KeyValuePair<string,Assets.Item> Pair in Project.Items[m_Type].Assets )
        {
          comboAssets.Items.Add( Pair.Key );
        }
      }
    }



    public FormBrowseAsset( AssetType Type, AssetProject Project, Assets.Item PrevItem )
    {
      m_Project = Project;
      m_Type = Type;
      InitializeComponent();

      comboAssets.Items.Add( Constants.ASSET_NONE );
      if ( Project.Items.ContainsKey( Type ) )
      {
        foreach ( KeyValuePair<string,Assets.Item> Pair in Project.Items[m_Type].Assets )
        {
          comboAssets.Items.Add( Pair.Key );
        }
      }
      if ( PrevItem != null )
      {
        comboAssets.SelectedItem = PrevItem.Name;
      }
    }



    private void btnOK_Click( object sender, EventArgs e )
    {
      DialogResult = DialogResult.OK;
      if ( comboAssets.SelectedIndex != -1 )
      {
        if ( comboAssets.SelectedItem.ToString() == Constants.ASSET_NONE )
        {
          m_Asset = null;
        }
        else
        {
          m_Asset = m_Project.Items[m_Type].Assets[comboAssets.SelectedItem.ToString()];
        }
      }
      Close();
    }



    private void comboAssets_SelectedIndexChanged( object sender, EventArgs e )
    {
      AssetStudio.Assets.Item asset = null;

      if ( comboAssets.SelectedItem.ToString() != Constants.ASSET_NONE )
      {
        asset = m_Project.Items[m_Type].Assets[comboAssets.SelectedItem.ToString()];
      }

      string    text = (string)comboAssets.SelectedItem;
      if ( asset == null )
      {
        panelPreview.DisplayPage.Box( 0, 0, panelPreview.DisplayPage.Width, panelPreview.DisplayPage.Height, 0 );
      }
      else if ( asset is Assets.Image )
      {
        Assets.Image image = asset as Assets.Image;

        if ( image.EditorImage != null )
        {
          image.EditorImage.DrawTo( panelPreview.DisplayPage, 0, 0 );
        }
      }
      panelPreview.Invalidate();
    }
  }
}
