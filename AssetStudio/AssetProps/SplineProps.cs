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
    public partial class SplineProps : AssetPropsBase
    {
      public Assets.Spline           m_Spline = null;

      public bool                   m_ModifyingNow = false;

      public SplineProps( Assets.Spline Sound )
      {
        m_Spline = Sound;
        m_Project = Sound.Project;
        InitializeComponent();
      }



      public override void RefreshProperties( AssetStudio.Assets.Item Asset )
      {
        m_Spline = (Assets.Spline)Asset;

        listPoints.Items.Clear();
        for ( int i = 0; i < m_Spline.Points.Count; ++i )
        {
          listPoints.Items.Add( m_Spline.Points[i].Pos.X.ToString() + ", " + m_Spline.Points[i].Pos.Y.ToString() );
        }
      }



      private void btnAddPoint_Click( object sender, EventArgs e )
      {
        m_Spline.AddPoint( new Assets.Spline.SplinePoint() { Control1 = new GR.Math.PointF( -20.0f, 0.0f ), Control2 = new GR.Math.PointF( 20.0f, 0.0f ) }  );

        listPoints.Items.Add( "0, 0" );
        m_Project.Modified = true;
        m_Spline.CalculateSpline( 32 );
        m_Spline.Invalidate();
      }



      private void btnDeletePoint_Click( object sender, EventArgs e )
      {

      }

    }

  }
}
