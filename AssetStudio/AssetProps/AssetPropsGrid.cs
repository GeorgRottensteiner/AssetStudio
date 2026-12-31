using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using AssetStudio.PropertyGrid;

namespace AssetStudio.AssetProps
{

  public partial class AssetPropsGrid : AssetPropsBase
  {
    public AssetPropsGrid()
    {
      InitializeComponent();
      if ( DesignMode )
      {
        return;
      }
    }



    public override void RefreshProperties( Assets.Item asset )
    {
      customPropertyGrid.SelectedObject = asset;
      customPropertyGrid.Tag = new AssetPropsContext()
      {
        Project = m_Project,
        Asset = asset,
        PropsDialog = this
      };

      customPropertyGrid.BeginUpdate();
      RefreshPropertiesFromAsset( asset );
      customPropertyGrid.EndUpdate();
    }



    protected void CollapseCategory( string category )
    {
      customPropertyGrid.CollapseCategory( category );
    }



    protected virtual void RefreshPropertiesFromAsset( Assets.Item Asset )
    {
    }



    private void customPropertyGrid_EditItem( object sender, AssetStudio.PropertyGrid.CustomPropertyGrid.CustomPropertyGridStartEditorEventArgs e )
    {
      if ( e.Property.Editor != null )
      {
      }
    }



    private void customPropertyGrid_PropertyValueChanged( object sender, AssetStudio.PropertyGrid.CustomPropertyGrid.PropertyValueChangedEventArgs e )
    {
      var context = new AssetPropsContext()
      {
        Project     = m_Project,
        Property    = e.Property,
        Asset       = (Assets.Item)customPropertyGrid.SelectedObject,
        PropsDialog = this
      };

      OnChangeValue( context, e.Value );
    }



    private void customPropertyGrid_CategoryToggled( object sender, AssetStudio.PropertyGrid.CustomPropertyGrid.CategoryToggledEventArgs e )
    {
      OnCategoryToggled( e );
    }



    protected virtual void OnCategoryToggled( CustomPropertyGrid.CategoryToggledEventArgs e )
    {
    }



  }

}
