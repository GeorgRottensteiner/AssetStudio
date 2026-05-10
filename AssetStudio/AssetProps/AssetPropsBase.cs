using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI.Docking;



namespace AssetStudio.AssetProps
{
  public partial class AssetPropsBase : Form
  {
    public Xtreme.XMRenderer      m_Renderer = null;
    public AssetProject           m_Project = null;



    public AssetPropsBase()
    {
      InitializeComponent();
      Visible = true;
    }



    public virtual void RefreshProperties( Assets.Item Asset )
    {
    }



    public virtual void OnChangeValue( AssetPropsContext context, object newValue )
    {
      throw new NotImplementedException( $"Setting asset property {context.Property} not yet implemented in {this.GetType()}!" );
    }





  }
}
