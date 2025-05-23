using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.Assets
{
  public class Spline : Item
  {
    public class SplinePoint
    {
      public GR.Math.PointF       Pos;
      public GR.Math.PointF       Control1;
      public GR.Math.PointF       Control2;
      public bool                 Smooth = true;
      public bool                 Symmetric = true;


      public void SetPos( GR.Math.PointF Pos )
      {
        var delta = Pos - this.Pos;

        this.Pos = Pos;
        Control1 += delta;
        Control2 += delta;
      }

      public void SetControl1( GR.Math.PointF Control1Pos )
      {
        Control1 = Control1Pos;
        if ( Smooth )
        {
          Control2 = Pos + ( Control2 - Pos ).Length * ( Pos - Control1 ).Unit;
        }
        if ( Symmetric )
        {
          Control2 = Pos + ( Control2 - Pos ).Unit   * ( Pos - Control1 ).Length;
        }
      }

      public void SetControl2( GR.Math.PointF Control2Pos )
      {
        Control2 = Control2Pos;
        if ( Smooth )
        {
          Control1 = Pos + ( Control1 - Pos ).Length * ( Pos - Control2 ).Unit;
        }
        if ( Symmetric )
        {
          Control1 = Pos + ( Control1 - Pos ).Unit * ( Pos - Control2 ).Length;
        }
      }

    };

    public List<SplinePoint>  Points = new List<SplinePoint>();
    public List<GR.Math.PointF>   InterpolatedPoints = new List<GR.Math.PointF>();

    public bool           ClosedSpline = false;

    private bool          m_MouseButtonReleased = false;

    public int            m_MouseX = 0;
    public int            m_MouseY = 0;

    public SplinePoint    m_DraggingPoint = null;
    public bool           m_DraggingPos = false;
    public bool           m_DraggingControl1 = false;
    public bool           m_DraggingControl2 = false;



    public Spline()
    {
      CanZoom = true;
      m_Type = AssetType.SPLINE;
      m_DisplayType = AssetDisplayType.ACCELLERATED;
    }



    public void AddPoint( SplinePoint Point )
    {
      AddPoint( Point, -1 );
    }



    public void AddPoint( SplinePoint Point, int InsertIndex )
    {
      if ( Point.Smooth )
      {
        Point.Control2 = Point.Pos + ( Point.Pos - Point.Control1 ).Unit * ( Point.Control2 - Point.Pos ).Length;
      }
      if ( Point.Symmetric )
      {
        Point.Control2 = Point.Pos + ( Point.Control2 - Point.Pos ).Unit * ( Point.Pos - Point.Control1 ).Length;
      }

      if ( ( InsertIndex >= 0 )
      &&   ( InsertIndex < Points.Count ) )
      {
        Points.Insert( InsertIndex, Point );
      }
      else
      {
        Points.Add( Point );
      }
    }



    public override void Display( RenderContext Context, Xtreme.XMMatrix MatParent )
    {
      int     iX = Context.Renderer.Width / 2;
      int     iY = Context.Renderer.Height / 2;

      int   iGX = ( iX + 4800 ) % 48;

      for ( int i = 0; i < Context.Renderer.Width / 48 + 2; ++i )
      {
        Context.Renderer.RenderLine2d( iGX, 0,
                                       iGX, Context.Renderer.Height - 1,
                                       0xff808080 );

        iGX += 48;
      }

      int   iGY = ( iY + 4800 ) % 48;

      for ( int i = 0; i < Context.Renderer.Height / 48 + 2; ++i )
      {
        Context.Renderer.RenderLine2d( 0, iGY,
                                       Context.Renderer.Width - 1, iGY,
                                       0xff808080 );

        iGY += 48;
      }

      Context.Renderer.RenderLine2d( iX, 0, iX, Context.Renderer.Height - 1, 0xffffffff );
      Context.Renderer.RenderLine2d( 0, iY, Context.Renderer.Width - 1, iY, 0xffffffff );

      for ( int i = 0; i < Points.Count; ++i )
      {
        Context.Renderer.RenderLine2d( (int)Points[i].Control1.X + iX,
                                       (int)Points[i].Control1.Y + iY,
                                       (int)Points[i].Control2.X + iX,
                                       (int)Points[i].Control2.Y + iY,
                                       0xff00ff00 );
      }

      if ( Points.Count >= 2 )
      {
        for ( int i = 0; i < Points.Count - 1; ++i )
        {
          for ( int j = 0; j < 10; ++j )
          {
            var v1 = InterpolatePoint( Points[i], Points[i + 1], j * 0.1f );
            var v2 = InterpolatePoint( Points[i], Points[i + 1], ( j + 1 ) * 0.1f );

            Context.Renderer.RenderLine2d( (int)v1.X + iX, 
                                           (int)v1.Y + iY,
                                           (int)v2.X + iX,
                                           (int)v2.Y + iY, 
                                           0xffffffff );
          }
        }
      }

      for ( int i = 0; i < Points.Count; ++i )
      {
        var splinePoint = Points[i];

        Context.Renderer.RenderRect2d( (int)splinePoint.Pos.X - 3 + iX, (int)splinePoint.Pos.Y - 3 + iY, 7, 7, 0xffffffff );
        Context.Renderer.RenderRect2d( (int)splinePoint.Control1.X - 3 + iX, (int)splinePoint.Control1.Y - 3 + iY, 7, 7, 0xffff0000 );
        Context.Renderer.RenderRect2d( (int)splinePoint.Control2.X - 3 + iX, (int)splinePoint.Control2.Y - 3 + iY, 7, 7, 0xff0000ff );
      }
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      foreach ( var child in elementAsset.ChildElements )
      {
        if ( child.Type == "Point" )
        {
          var pt = new SplinePoint();

          pt.Pos.X = GR.Convert.ToI32( child.Attribute( "X" ) );
          pt.Pos.Y = GR.Convert.ToI32( child.Attribute( "Y" ) );
          pt.Control1.X = GR.Convert.ToI32( child.Attribute( "ControlX1" ) );
          pt.Control1.Y = GR.Convert.ToI32( child.Attribute( "ControlY1" ) );
          pt.Control2.X = GR.Convert.ToI32( child.Attribute( "ControlX2" ) );
          pt.Control2.Y = GR.Convert.ToI32( child.Attribute( "ControlY2" ) );

          Points.Add( pt );
        }
      }
      return true;
    }



    public override GR.Strings.XMLElement ToXML()
    {
      var xmlSpline = new GR.Strings.XMLElement( "Spline" );
      xmlSpline.AddAttribute( "Name", Name );

      foreach ( var pt in Points )
      {
        var xmlPoint = new GR.Strings.XMLElement( "Point" );

        xmlPoint.AddAttribute( "X", pt.Pos.X.ToString() );
        xmlPoint.AddAttribute( "Y", pt.Pos.Y.ToString() );
        xmlPoint.AddAttribute( "ControlX1", pt.Control1.X.ToString() );
        xmlPoint.AddAttribute( "ControlY1", pt.Control1.Y.ToString() );
        xmlPoint.AddAttribute( "ControlX2", pt.Control2.X.ToString() );
        xmlPoint.AddAttribute( "ControlY2", pt.Control2.Y.ToString() );

        xmlSpline.AddChild( xmlPoint );
      }
      return xmlSpline;
    }



    public override void OnMouse( int X, int Y, int Buttons, int Delta )
    {
      base.OnMouse( X, Y, Buttons, Delta );

      GR.Math.Point localPos = ScreenToLocal( X, Y );

      m_MouseX = localPos.X - Project.MainForm.PanelView.ClientSize.Width / 2;
      m_MouseY = localPos.Y - Project.MainForm.PanelView.ClientSize.Height / 2;

      if ( ( Buttons & 1 ) == 0 )
      {
        m_MouseButtonReleased = true;
        // stop dragging
        m_DraggingPoint     = null;
        m_DraggingControl1  = false;
        m_DraggingControl2  = false;
        m_DraggingPos       = false;
      }
      else
      {
        if ( m_MouseButtonReleased )
        {
          m_MouseButtonReleased = false;

          // dragging something?
          for ( int i = 0; i < Points.Count; ++i )
          {
            var splinePoint = Points[i];
            if ( ( m_MouseX >= splinePoint.Pos.X - 7 )
            &&   ( m_MouseX <= splinePoint.Pos.X + 7 )
            &&   ( m_MouseY >= splinePoint.Pos.Y - 7 )
            &&   ( m_MouseY <= splinePoint.Pos.Y + 7 ) )
            {
              m_DraggingPoint = splinePoint;
              m_DraggingPos   = true;
              break;
            }
            if ( ( m_MouseX >= splinePoint.Control1.X - 7 )
            &&   ( m_MouseX <= splinePoint.Control1.X + 7 )
            &&   ( m_MouseY >= splinePoint.Control1.Y - 7 )
            &&   ( m_MouseY <= splinePoint.Control1.Y + 7 ) )
            {
              m_DraggingPoint     = splinePoint;
              m_DraggingControl1  = true;
              break;
            }
            if ( ( m_MouseX >= splinePoint.Control2.X - 7 )
            &&   ( m_MouseX <= splinePoint.Control2.X + 7 )
            &&   ( m_MouseY >= splinePoint.Control2.Y - 7 )
            &&   ( m_MouseY <= splinePoint.Control2.Y + 7 ) )
            {
              m_DraggingPoint     = splinePoint;
              m_DraggingControl2  = true;
              break;
            }
          }
        }

        if ( m_DraggingPos )
        {
          m_DraggingPoint.SetPos( new GR.Math.PointF( (float)m_MouseX, (float)m_MouseY ) );
        }
        if ( m_DraggingControl1 )
        {
          m_DraggingPoint.SetControl1( new GR.Math.PointF( (float)m_MouseX, (float)m_MouseY ) );
        }
        if ( m_DraggingControl2 )
        {
          m_DraggingPoint.SetControl2( new GR.Math.PointF( (float)m_MouseX, (float)m_MouseY ) );
        }
        CalculateSpline( 32 );
        Invalidate();
      }
    }



    public void CalculateSpline( int NumSteps )
    {
      InterpolatedPoints.Clear();
      if ( ( NumSteps == 0 )
      ||   ( Points.Count == 0 ) )
      {
        return;
      }

      InterpolatedPoints.Add( Points[0].Pos );

      int s = Points.Count - 1;
      if ( ClosedSpline )
      {
        ++s;
      }
      for ( int i = 0; i < s; ++i )
      {
        InterpolateSegment( Points[( i + Points.Count ) % Points.Count],
                            Points[( i + 1 + Points.Count ) % Points.Count],
                            NumSteps );
      }

    }



    void InterpolateSegment( SplinePoint sp1, SplinePoint sp2, int NumSteps ) 
    {
      for ( int j = 1; j <= NumSteps; ++j )
      {
        InterpolatedPoints.Add( InterpolatePoint( sp1, sp2, j / (float)NumSteps ) );
      }
    }



    GR.Math.PointF InterpolatePoint( SplinePoint sp1, SplinePoint sp2, float t ) 
    {
      return  ( 1 - t ) * ( 1 - t ) * ( 1 - t )  * sp1.Pos
              + 3 * t* ( 1 - t ) * ( 1 - t )      * sp1.Control1
              + 3 * t * t * ( 1 - t )              * sp2.Control2
              + t * t * t* sp2.Pos;
    }

  }
}
