using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using AssetStudio.Assets.MapContent;



namespace AssetStudio.Assets
{
  public class LayeredTileMap : Item
  {
    public const UInt16 INVALID_TILE = 0xffff;

    public enum ToolStripEffect
    {
      MODE_SET = 0,
      MODE_BRUSH,
      MODE_OBJECTS,
      LAYER_OBJECT,
      LAYER_OBJECTS,
      MAP_SCRIPTS,
      TOGGLE_2X_VIEW,
      MAP_REGIONS,
      MAP_TRIGGER,
      MAP_SNAP_OBJECTS,
      MAP_PATHS
    };

    
    class MarchingAntDot
    {
      public int      X = 0;
      public int      Y = 0;
      public byte     DotType = 0;

      public MarchingAntDot()
      {
      }

      public MarchingAntDot( int X, int Y, byte Dot )
      {
        this.X = X;
        this.Y = Y;
        this.DotType = Dot;
      }
    };

    class DragPoint
    {
      public enum DragPointType
      {
        NONE,
        TOP_LEFT,
        TOP,
        TOP_RIGHT,
        LEFT,
        RIGHT,
        BOTTOM_LEFT,
        BOTTOM,
        BOTTOM_RIGHT,
        MOVE,
        SCALE_W,
        SCALE_H,
        SCALE_BOTH,
        ROTATE
      };

      public DragPointType    Type = DragPointType.NONE;
      public GR.Math.Point    Position = new GR.Math.Point();



      public DragPoint( GR.Math.Vector Pos, DragPointType Type )
      {
        Position.X = (int)Pos.X;
        Position.Y = (int)Pos.Y;
        this.Type = Type;
      }
    };

    public string         Filename = "";

    public int            m_CurrentTile = INVALID_TILE;
    public uint           CurrentFlagValue = 0;
    private int           m_CurrentLayer = -1;
    public string         m_CurrentObject = "";
    public ParameterTable m_CurrentObjectTemplate = null;
    public Layers.ObjectLayer.ObjectInfo m_CurrentObjectInfo = null;

    public string         m_CurrentSection = "";
    public ParameterTable m_CurrentSectionTemplate = null;
    public Layers.ObjectLayer.ObjectInfo m_CurrentSectionInfo = null;
    public MapContent.Trigger m_CurrentTrigger = null;

    private bool          m_MouseButtonReleased = false;

    public int            m_MouseX = 0;
    public int            m_MouseY = 0;

    public int            m_TileX = 0;
    public int            m_TileY = 0;

    public int            m_ObjX = 0;
    public int            m_ObjY = 0;

    public int            m_CachedDisplayOffsetX = 0;
    public int            m_CachedDisplayOffsetY = 0;

    private bool          m_HasSelection = false;
    private bool          m_FloatingSelection = false;
    private bool          m_SnapObjects = false;

    private bool              m_DragLayer = false;

    private GR.Collections.Map<DragPoint.DragPointType,DragPoint>   m_DragPoints = new GR.Collections.Map<DragPoint.DragPointType,DragPoint>();
    private DragPoint         m_DraggingPoint = null;
    private GR.Math.Point     m_DragStartPos = new GR.Math.Point();
    private GR.Math.Point     m_DragOrigPos = new GR.Math.Point();
    private float             m_DragOrigScaleX = 1.0f;
    private float             m_DragOrigScaleY = 1.0f;
    private float             m_DragOrigAngle = 0.0f;
    private System.Drawing.RectangleF    m_DragOrigBounds = System.Drawing.RectangleF.Empty;
    private GR.Math.PointF    m_DragRefPoint = new GR.Math.PointF();

    private List<MarchingAntDot> m_MarchingAnts = new List<MarchingAntDot>();
    private System.Drawing.Rectangle m_SelectionRect = new System.Drawing.Rectangle();
    private GR.Collections.Map<string,GR.Game.Layer<ushort>>    m_LayerClipboard = new GR.Collections.Map<string,GR.Game.Layer<ushort>>();
    public GR.Collections.Map<string,string>      m_Scripts = new GR.Collections.Map<string, string>();

    private GR.Game.Layer<byte>           m_Selection = new GR.Game.Layer<byte>();

    private ToolStripEffect   m_Mode = ToolStripEffect.MODE_SET;

    public List<Layers.Layerbase>    m_Layers = new List<Layers.Layerbase>();
    public GR.Collections.Map<GR.Math.Point, List<MapContent.Region>> m_Regions = new GR.Collections.Map<GR.Math.Point,List<AssetStudio.Assets.MapContent.Region>>();
    public GR.Collections.Map<int,MapContent.Trigger> m_Triggers = new GR.Collections.Map<int,AssetStudio.Assets.MapContent.Trigger>();
    public GR.Collections.Map<int,MapContent.ExtraData>   m_ExtraData = new GR.Collections.Map<int, AssetStudio.Assets.MapContent.ExtraData>();
    public GR.Collections.Map<string,MovementPath>    m_MovementPaths = new GR.Collections.Map<string, MovementPath>();

    public int                m_MainLayerIndex;



    [Flags]
    private enum KeyStates
    {
      None = 0,
      Down = 1,
      Toggled = 2
    }

    [DllImport( "user32.dll", CharSet = CharSet.Auto, ExactSpelling = true )]
    private static extern short GetKeyState( int keyCode );

    private static KeyStates GetKeyState( Keys key )
    {
      KeyStates state = KeyStates.None;

      short retVal = GetKeyState( (int)key );

      //If the high-order bit is 1, the key is down
      //otherwise, it is up.
      if ( ( retVal & 0x8000 ) == 0x8000 )
      {
        state |= KeyStates.Down;
      }

      /*
      //If the low-order bit is 1, the key is toggled.
      if ( ( retVal & 1 ) == 1 )
        state |= KeyStates.Toggled;
      */

      return state;
    }



    public static bool IsKeyDown( Keys key )
    {
      return KeyStates.Down == ( GetKeyState( key ) & KeyStates.Down );
    }



    public LayeredTileMap()
    {
      _UsesClipboard = true;

      CanZoom = true;
      m_Type = AssetType.LAYEREDTILEMAP;
      m_DisplayType = AssetDisplayType.ACCELLERATED;

      m_Selection.Resize( 20, 20 );

      m_MainLayerIndex = -1;
    }



    public System.Drawing.Rectangle SelectionRect
    {
      get
      {
        if ( m_HasSelection )
        {
          return m_SelectionRect;
        }
        return new System.Drawing.Rectangle();
      }
    }



    public int CurrentLayer
    {
      get
      {
        return m_CurrentLayer;
      }
      set
      {
        m_CurrentLayer = value;
        if ( ( m_CurrentLayer >= 0 )
        &&   ( m_CurrentLayer < m_Layers.Count ) )
        {
          Layers.Layerbase layer = m_Layers[m_CurrentLayer];
          if ( IsTileBased( layer ) )
          {
            m_DragPoints.Clear();
            m_DraggingPoint = null;

            Layers.TileLayer tileLayer = layer as Layers.TileLayer;
            m_Selection.Resize( tileLayer.LogicalWidth, tileLayer.LogicalHeight );
          }
          else if ( layer.Type == Layers.LayerType.FLAGS )
          {
            m_DragPoints.Clear();
            m_DraggingPoint = null;

            Layers.FlagLayer flagLayer = layer as Layers.FlagLayer;
            m_Selection.Resize( flagLayer.LogicalWidth, flagLayer.LogicalHeight );
          }
          else if ( layer.Type == Layers.LayerType.FREE_SECTION )
          {
            m_DragPoints.Clear();
            m_DraggingPoint = null;
          }
        }
      }
    }



    void DrawRegions( Xtreme.XMRenderer Renderer, int DisplayX, int DisplayY, int DisplayW, int DisplayH )
    {
      GR.Math.Point grid1 = new GR.Math.Point( DisplayX * RenderZoomBy1024 / 1024 / 512 - 4, DisplayY * RenderZoomBy1024 / 1024 / 512 - 4 );
      GR.Math.Point grid2 = new GR.Math.Point( grid1.X + 4, grid1.Y + 4 );

      GR.Math.Point gridPos = new GR.Math.Point();

      Renderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
      for ( int x = grid1.X; x <= grid2.X; ++x )
      {
        for ( int y = grid1.Y; y <= grid2.Y; ++y )
        {
          gridPos.X = x;
          gridPos.Y = y;

          if ( !m_Regions.ContainsKey( gridPos ) )
          {
            continue;
          }
          List<MapContent.Region> regions = m_Regions[gridPos];

          foreach ( MapContent.Region region in regions )
          {
            Renderer.RenderRect( region.Rect.Left - DisplayX * RenderZoomBy1024 / 1024, region.Rect.Top - DisplayY * RenderZoomBy1024 / 1024, region.Rect.Width, region.Rect.Height, 0xff00ff00 );
          }
        }
      }
    }



    void DrawExtraData( RenderContext Context, int DisplayX, int DisplayY, int DisplayW, int DisplayH, System.Drawing.Rectangle SourceRect, int ExtraDataID )
    {
      if ( m_ExtraData.ContainsKey( ExtraDataID ) )
      {
        var extraData = m_ExtraData[ExtraDataID];

        switch ( extraData.ExtraDataType )
        {
          case AssetStudio.Assets.MapContent.ExtraData.Type.WARP:
            if ( string.IsNullOrEmpty( extraData.Param ) )
            {
              // in level warp
              Context.Renderer.SetTexture( 0, null );
              /*
              Context.Renderer.RenderLine2d( SourceRect.Left + SourceRect.Width / 2 - DisplayX,
                                     SourceRect.Top + SourceRect.Height / 2 - DisplayY,
                                     extraData.Param1 - DisplayX,
                                     extraData.Param2 - DisplayY,
                                     0xff00ff00, 0xffffffff );*/
              Context.Renderer.RenderLine( new GR.Math.Vector( SourceRect.Left + SourceRect.Width / 2 - DisplayX, SourceRect.Top + SourceRect.Height / 2 - DisplayY, 0.0f ),
                                           new GR.Math.Vector( extraData.Param1 - DisplayX, extraData.Param2 - DisplayY, 0.0f ),
                                           0xff00ff00, 0xffffffff );
            }
            else
            {
              // inter-level warp
              Context.Renderer.SetShader( Xtreme.ShaderType.ST_ALPHA_TEST );

              // is the font broken?
              //Context.Renderer.RenderText2d( Context.Font, 2, 2, "Hallo Welt", 0xff00ff00 );
              Context.Renderer.RenderText( Context.Font, new GR.Math.Vector( SourceRect.Left + 1 - DisplayX, SourceRect.Top + 1 - DisplayY, 0.0f ), extraData.Param, new GR.Math.Vector( 1.0f, 1.0f, 1.0f ), 0xff000000 );
              Context.Renderer.RenderText( Context.Font, new GR.Math.Vector( SourceRect.Left - DisplayX, SourceRect.Top - DisplayY, 0.0f ), extraData.Param, new GR.Math.Vector( 1.0f, 1.0f, 1.0f ) );
            }
            break;
        }
      }
    }



    void DrawTrigger( RenderContext Context, int DisplayX, int DisplayY, int DisplayW, int DisplayH )
    {
      Context.Renderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
      foreach ( MapContent.Trigger trigger in m_Triggers.Values )
      {
        uint  color = 0xffffff00;
        if ( trigger == m_CurrentTrigger )
        {
          color = 0xffff00ff;
        }
        Context.Renderer.RenderRect( trigger.Rect.Left - DisplayX * RenderZoomBy1024 / 1024, trigger.Rect.Top - DisplayY * RenderZoomBy1024 / 1024, trigger.Rect.Width, trigger.Rect.Height, color );

        if ( trigger.ExtraDataID != -1 )
        {
          DrawExtraData( Context, DisplayX, DisplayY, DisplayW, DisplayH, trigger.Rect, trigger.ExtraDataID );
        }
      }
    }



    void AddRectSelection( int X, int Y, int Width, int Height )
    {
      m_HasSelection = true;

      for ( int i = X; i < X + Width; i++ )
      {
        for ( int j = Y; j < Y + Height; j++ )
        {
          m_Selection[i,j] = 1;
        }
      }
      UpdateMarchingAnts();
    }



    void ClearSelection()
    {
      m_HasSelection = false;
      for ( int i = 0; i < m_Selection.Width; ++i )
      {
        for ( int j = 0; j < m_Selection.Height; ++j )
        {
          m_Selection[i,j] = 0;
        }
      }
      UpdateMarchingAnts();
    }



    void RemoveRectSelection( int X, int Y, int Width, int Height )
    {
      for ( int i = X; i < X + Width; i++ )
      {
        for ( int j = Y; j < Y + Height; j++ )
        {
          m_Selection[i,j] = 0;
        }
      }
      UpdateMarchingAnts();
    }



    void UpdateMarchingAnts()
    {
      m_MarchingAnts.Clear();

      if ( !m_HasSelection )
      {
        return;
      }

      int     iX1 = m_Selection.Width,
              iY1 = m_Selection.Height,
              iX2 = 0,
              iY2 = 0;

      UInt32  dwSideFlags = 0;

      // Ants erzeugen
      for ( int j = 0; j < m_Selection.Height; j++ )
      {
        for ( int i = 0; i < m_Selection.Width; i++ )
        {
          if ( m_Selection[i,j] == 1 )
          {
            dwSideFlags = 0;

            if ( m_Selection[i, j-1] == 0 )
            {
              dwSideFlags |= 0x10;
            }
            if ( m_Selection[i, j+1] == 0 )
            {
              dwSideFlags |= 0x20;
            }
            if ( m_Selection[i-1, j] == 0 )
            {
              dwSideFlags |= 0x40;
            }
            if ( m_Selection[i+1, j] == 0 )
            {
              dwSideFlags |= 0x80;
            }

            if ( dwSideFlags != 0 )
            {
              // hier muß eine Ameise hin
              m_MarchingAnts.Add( new MarchingAntDot( i, j, (byte)( (byte)dwSideFlags | ( ( i + j ) % 4 ) ) ) );

              iX1 = Math.Min( i, iX1 );
              iY1 = Math.Min( j, iY1 );
              iX2 = Math.Max( i, iX2 );
              iY2 = Math.Max( j, iY2 );
            }
          }
        }
      }
      m_SelectionRect.X = iX1;
      m_SelectionRect.Y = iY1;
      m_SelectionRect.Width = iX2 - iX1 + 1;
      m_SelectionRect.Height = iY2 - iY1 + 1;
    }





    void DrawSelection( Xtreme.XMRenderer Renderer, int DisplayX, int DisplayY, int DisplayW, int DisplayH )
    { 
      if ( !m_HasSelection )
      {
        return;
      }
      if ( !IsTileBased( m_Layers[m_CurrentLayer] ) )
      {
        return;
      }
      Renderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
      Layers.TileLayer layer = (Layers.TileLayer)m_Layers[m_CurrentLayer];

      int iTileWidth = layer.TileSpacingX;
      int iTileHeight = layer.TileSpacingY;

      float     zoomFactor = 1024.0f / RenderZoomBy1024; // / 1024;

      foreach ( MarchingAntDot dot in m_MarchingAnts )
      {
        /*
        Renderer.RenderRect( iTileWidth * dot.X - DisplayX * RenderZoomBy1024 / 1024, iTileHeight * dot.Y - DisplayY * RenderZoomBy1024 / 1024,
          iTileWidth, iTileHeight, 0xffffffff );*/


        if ( ( dot.DotType & 0x10 ) > 0 )
        {
          // Linie oben
          Renderer.RenderLine( new GR.Math.Vector( iTileWidth * dot.X - DisplayX * RenderZoomBy1024 / 1024, iTileHeight * dot.Y - DisplayY * RenderZoomBy1024 / 1024, 0.0f ),
                               new GR.Math.Vector( iTileWidth * dot.X - DisplayX * RenderZoomBy1024 / 1024 + iTileWidth - 1, iTileHeight * dot.Y - DisplayY * RenderZoomBy1024 / 1024, 0.0f ),
                               0xffffffff );
        }
        if ( ( dot.DotType & 0x20 ) > 0 )
        {
          // Linie unten
          Renderer.RenderLine( new GR.Math.Vector( iTileWidth * dot.X - DisplayX * RenderZoomBy1024 / 1024, iTileHeight * dot.Y - DisplayY * RenderZoomBy1024 / 1024 + iTileHeight - 1, 0.0f ),
                               new GR.Math.Vector( iTileWidth * dot.X - DisplayX * RenderZoomBy1024 / 1024 + iTileWidth - 1, iTileHeight * dot.Y - DisplayY * RenderZoomBy1024 / 1024 + iTileHeight - 1, 0.0f ),
                               0xffffffff );
        }
        if ( ( dot.DotType & 0x40 ) > 0 )
        {
          // Linie links
          Renderer.RenderLine( new GR.Math.Vector( iTileWidth * dot.X - DisplayX * RenderZoomBy1024 / 1024, iTileHeight * dot.Y - DisplayY * RenderZoomBy1024 / 1024, 0.0f ),
                               new GR.Math.Vector( iTileWidth * dot.X - DisplayX * RenderZoomBy1024 / 1024, iTileHeight * dot.Y - DisplayY * RenderZoomBy1024 / 1024 + iTileHeight - 1, 0.0f ),
                               0xffffffff );
        }
        if ( ( dot.DotType & 0x80 ) > 0 )
        {
          // Linie rechts
          Renderer.RenderLine( new GR.Math.Vector( iTileWidth * dot.X - DisplayX * RenderZoomBy1024 / 1024 + iTileWidth - 1, iTileHeight * dot.Y - DisplayY * RenderZoomBy1024 / 1024, 0.0f ),
                               new GR.Math.Vector( iTileWidth * dot.X - DisplayX * RenderZoomBy1024 / 1024 + iTileWidth - 1, iTileHeight * dot.Y - DisplayY * RenderZoomBy1024 / 1024 + iTileHeight - 1, 0.0f ),
                               0xffffffff );
        }
      }
    }



    static public bool IsTileBased( Layers.Layerbase LayerBase )
    {
      if ( ( LayerBase.Type == Layers.LayerType.COLLISION )
      ||   ( LayerBase.Type == Layers.LayerType.TILES ) )
      {
        return true;
      }
      return false;
    }



    void DisplayDragPoints( Xtreme.XMRenderer Renderer, int DisplayOffsetX, int DisplayOffsetY )
    {
      Renderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
      Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, new Xtreme.XMMatrix().Identity() );

      GR.Math.Vector sizeHalf = new GR.Math.Vector( 3.5f, 3.5f, 0.0f );

      Xtreme.XMMatrix   matScale = new Xtreme.XMMatrix().Scaling( 1024.0f / m_RenderZoomBy1024, 1024.0f / m_RenderZoomBy1024, 0.0f );
      sizeHalf = matScale.TransformNormal( sizeHalf );

      foreach ( DragPoint dragPoint in m_DragPoints.Values )
      {
        Renderer.RenderRect( new GR.Math.Vector( dragPoint.Position.X - DisplayOffsetX - sizeHalf.X, dragPoint.Position.Y - DisplayOffsetY - sizeHalf.Y, 0.0f ),
                             new GR.Math.Vector( dragPoint.Position.X - DisplayOffsetX + sizeHalf.X, dragPoint.Position.Y - DisplayOffsetY - sizeHalf.Y, 0.0f ),
                             new GR.Math.Vector( dragPoint.Position.X - DisplayOffsetX + sizeHalf.X, dragPoint.Position.Y - DisplayOffsetY + sizeHalf.Y, 0.0f ),
                             new GR.Math.Vector( dragPoint.Position.X - DisplayOffsetX - sizeHalf.X, dragPoint.Position.Y - DisplayOffsetY + sizeHalf.Y, 0.0f ),
                             0xffffffff );
      }
    }



    public override void Display( RenderContext Context, int X, int Y, Xtreme.XMMatrix MatrixParent )
    {
      base.Display( Context, X, Y, MatrixParent );
    }



    public override void Display( RenderContext Context, Xtreme.XMMatrix MatParent )
    {
      int   displayWidth  = Context.Renderer.Width;
      int   displayHeight = Context.Renderer.Height;
      int   layerIndex = 0;

      int   referenceLayerWidth = Context.Renderer.Width;
      int   referenceLayerHeight = Context.Renderer.Height;

      Context.Renderer.RenderQuad2d( 0, 0, Context.Renderer.Width, Context.Renderer.Height, 0xff303030 );
      Context.Renderer.Clear( false, true );

      MatParent = new Xtreme.XMMatrix().Identity();
      //Xtreme.XMMatrix matProjection = new Xtreme.XMMatrix().OrthoLH( (float)Renderer.Width * RenderZoomBy1024 / 1024.0f, (float)Renderer.Height * RenderZoomBy1024 / 1024.0f, 0.01f, 100.0f );
      Xtreme.XMMatrix matProjection = new Xtreme.XMMatrix().OrthoOffCenterLH( 0.0f, (float)Context.Renderer.Width * RenderZoomBy1024 / 1024.0f, 0.0f, (float)Context.Renderer.Height * RenderZoomBy1024 / 1024.0f, 0.01f, 100.0f );

      Xtreme.XMMatrix matView = new Xtreme.XMMatrix().LookAtLH( new GR.Math.Vector( 0.0f, (float)Context.Renderer.Height * RenderZoomBy1024 / 1024.0f, 10.0f ),
                                                new GR.Math.Vector( 0.0f, (float)Context.Renderer.Height * RenderZoomBy1024 / 1024.0f, 0.0f ),
                                                new GR.Math.Vector( 0, -1, 0 ) );



      Context.Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, MatParent );
      Context.Renderer.SetTransform( Xtreme.TransformType.TT_PROJECTION, matProjection );
      Context.Renderer.SetTransform( Xtreme.TransformType.TT_VIEW, matView );


      if ( m_CurrentLayer != -1 )
      {
        Layers.Layerbase    layer = m_Layers[m_CurrentLayer];
        referenceLayerWidth = layer.Width - Context.Renderer.Width;
        referenceLayerHeight = layer.Height - Context.Renderer.Height;
      }

      m_CachedDisplayOffsetX = -Project.MainForm.PanelView.DisplayRectangle.Left;
      m_CachedDisplayOffsetY = -Project.MainForm.PanelView.DisplayRectangle.Top;

      int displayOffsetX = -Project.MainForm.PanelView.DisplayRectangle.Left * RenderZoomBy1024 / 1024;
      int displayOffsetY = -Project.MainForm.PanelView.DisplayRectangle.Top * RenderZoomBy1024 / 1024;


      GR.Math.Point upperLeft = ScreenToLocal( 0, 0 );
      GR.Math.Point lowerRight = ScreenToLocal( Project.MainForm.PanelView.ClientSize.Width, Project.MainForm.PanelView.ClientSize.Height );

      displayWidth = lowerRight.X - upperLeft.X;
      displayHeight = lowerRight.Y - upperLeft.Y;

      upperLeft.Offset( displayOffsetX, displayOffsetY );
      lowerRight.Offset( displayOffsetX, displayOffsetY );

      foreach ( Layers.Layerbase layer in m_Layers )
      {
        if ( !layer.Visible )
        {
          continue;
        }
        if ( IsTileBased( layer ) )
        {
          MatParent = new Xtreme.XMMatrix().RotationZ( layer.Rotation ) * new Xtreme.XMMatrix().Translation( (float)layer.Offset.X, (float)layer.Offset.Y, 0.0f );

          MatParent = new Xtreme.XMMatrix().Translation( layer.RotationOffset.X, layer.RotationOffset.Y, 0.0f ) * MatParent;
          Context.Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, MatParent );

          Layers.TileLayer tileLayer = (Layers.TileLayer)layer;

          int X1 = upperLeft.X / tileLayer.TileSpacingX;
          int Y1 = upperLeft.Y / tileLayer.TileSpacingY;
          int X2 = ( upperLeft.X + displayWidth ) / tileLayer.TileSpacingX + 2;
          int Y2 = ( upperLeft.Y + displayHeight ) / tileLayer.TileSpacingY + 2;

          Assets.Tileset    tileSet = (Assets.Tileset)Project.FindAsset( AssetType.TILESET, tileLayer.Tileset );

          Context.Renderer.SetShader( Xtreme.ShaderType.ST_ALPHA_TEST );

          if ( tileSet != null )
          {
            for ( int X = X1; X <= X2; ++X )
            {
              for ( int Y = Y1; Y <= Y2; ++Y )
              {
                if ( ( X >= 0 )
                &&   ( X < layer.Width )
                &&   ( Y >= 0 )
                &&   ( Y < layer.Height ) )
                {
                  ushort tileIndex = tileLayer[X, Y];

                  if ( tileIndex != INVALID_TILE )
                  {
                    tileSet.DisplayTile( Context,
                                         tileIndex,
                                         ( X - X1 ) * tileLayer.TileSpacingX - ( displayOffsetX % tileLayer.TileSpacingX ),
                                         ( Y - Y1 ) * tileLayer.TileSpacingY - ( displayOffsetY % tileLayer.TileSpacingY ),
                                         MatParent );
                  }
                }
              }
            }
            if ( m_FloatingSelection )
            {
              if ( m_LayerClipboard.ContainsKey( tileLayer.Name ) )
              {
                GR.Game.Layer<ushort> copyLayer = m_LayerClipboard[layer.Name];

                for ( int i = 0; i < copyLayer.Width; ++i )
                {
                  for ( int j = 0; j < copyLayer.Height; ++j )
                  {
                    tileSet.DisplayTile( Context,
                                         copyLayer[i, j],
                                         ( i + m_TileX - X1 ) * tileLayer.TileSpacingX - ( displayOffsetX % tileLayer.TileSpacingX ),
                                         ( j + m_TileY - Y1 ) * tileLayer.TileSpacingY - ( displayOffsetY % tileLayer.TileSpacingY ),
                                         MatParent );
                  }
                }
              }
            }

            if ( m_Mode == ToolStripEffect.MODE_SET )
            {
              if ( ( m_CurrentLayer == layerIndex )
              &&   ( m_CurrentTile != INVALID_TILE ) )
              {
                tileSet.DisplayTile( Context,
                                     (ushort)m_CurrentTile,
                                     m_MouseX - tileLayer.TileSpacingX / 2,
                                     m_MouseY - tileLayer.TileSpacingY / 2,
                                     MatParent );
              }
            }
          }
          if ( m_Mode == ToolStripEffect.MODE_OBJECTS )
          {
            if ( ( m_CurrentLayer == layerIndex )
            &&   ( m_CurrentObjectTemplate != null ) )
            {
              int   objX = m_MouseX;
              int   objY = m_MouseY;
              if ( m_SnapObjects )
              {
                objX -= ( objX - Project.MainForm.PanelView.DisplayRectangle.Left ) % tileLayer.TileSpacingX;
                objY -= ( objY - Project.MainForm.PanelView.DisplayRectangle.Top ) % tileLayer.TileSpacingY;
              }
              m_CurrentObjectTemplate.DisplayFlagged( Context, objX, objY );
            }
          }
        }
        else if ( layer.Type == Layers.LayerType.FLAGS )
        {
          MatParent = new Xtreme.XMMatrix().RotationZ( layer.Rotation ) * new Xtreme.XMMatrix().Translation( (float)layer.Offset.X, (float)layer.Offset.Y, 0.0f );

          MatParent = new Xtreme.XMMatrix().Translation( layer.RotationOffset.X, layer.RotationOffset.Y, 0.0f ) * MatParent;
          Context.Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, MatParent );

          Context.Renderer.SetShader( Xtreme.ShaderType.ST_ALPHA_TEST );

          Layers.FlagLayer flagLayer = (Layers.FlagLayer)layer;

          int X1 = upperLeft.X / flagLayer.TileSpacingX;
          int Y1 = upperLeft.Y / flagLayer.TileSpacingY;
          int X2 = ( upperLeft.X + displayWidth ) / flagLayer.TileSpacingX + 2;
          int Y2 = ( upperLeft.Y + displayHeight ) / flagLayer.TileSpacingY + 2;

          for ( int X = X1; X <= X2; ++X )
          {
            for ( int Y = Y1; Y <= Y2; ++Y )
            {
              if ( ( X >= 0 )
              && ( X < layer.Width )
              && ( Y >= 0 )
              && ( Y < layer.Height ) )
              {
                uint flags = flagLayer[X, Y];

                if ( flags != 0 )
                {
                  string text = flags.ToString( "X" );

                  Context.Renderer.RenderText( Context.Font,
                                               new GR.Math.Vector( 1 + ( X - X1 ) * flagLayer.TileSpacingX - ( displayOffsetX % flagLayer.TileSpacingX ),
                                                                   1 + ( Y - Y1 ) * flagLayer.TileSpacingY - ( displayOffsetY % flagLayer.TileSpacingY ),
                                                                   0.0f ),
                                               text,
                                               new GR.Math.Vector( 1.0f, 1.0f, 1.0f ),
                                               0xff000000 );
                  Context.Renderer.RenderText( Context.Font,  
                                               new GR.Math.Vector( ( X - X1 ) * flagLayer.TileSpacingX - ( displayOffsetX % flagLayer.TileSpacingX ),
                                                                   ( Y - Y1 ) * flagLayer.TileSpacingY - ( displayOffsetY % flagLayer.TileSpacingY ),
                                                                   0.0f ),
                                               text,
                                               new GR.Math.Vector( 1.0f, 1.0f, 1.0f ),
                                               0xffffffff );
                }
              }
            }
          }
        }
        else if ( layer.Type == Layers.LayerType.FREE_SECTION )
        {
          ( (Layers.SectionedLayer)layer ).Display( Context, MatParent, displayOffsetX, displayOffsetY, displayWidth, displayHeight, Project );

          if ( m_CurrentSectionInfo != null )
          {
            AssetStudio.Assets.ParameterTable objTemplate = (AssetStudio.Assets.ParameterTable)Project.FindAsset( AssetType.PARAMETER_TABLE, m_CurrentSectionInfo.Template );
            if ( objTemplate != null )
            {
              AssetStudio.Assets.ImageSection image = objTemplate.DisplayImage();
              if ( image != null )
              {
                Xtreme.XMMatrix matRot = new Xtreme.XMMatrix();
                matRot.RotationZ( m_CurrentSectionInfo.Angle );

                matRot *= new Xtreme.XMMatrix().Translation( m_CurrentSectionInfo.Position.X - displayOffsetX, m_CurrentSectionInfo.Position.Y - displayOffsetY, 0.0f );

                Context.Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, matRot );

                System.Drawing.RectangleF    bounds = GetTemplateTrueBounds( m_CurrentSectionInfo.Template );
                Context.Renderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
                Context.Renderer.RenderRect( (int)bounds.X, (int)bounds.Y, (int)bounds.Width, (int)bounds.Height, 0xff00ff00 );
              }
            }
            // display drag points
            DisplayDragPoints( Context.Renderer, displayOffsetX, displayOffsetY );
          }
        }
        if ( layer is Layers.ObjectLayer )
        {
          DisplayObjects( (Layers.ObjectLayer)layer, Context, displayOffsetX, displayOffsetY, displayWidth, displayHeight );
        }
        ++layerIndex;
      }
      displayOffsetX = -Project.MainForm.PanelView.DisplayRectangle.Left;
      displayOffsetY = -Project.MainForm.PanelView.DisplayRectangle.Top;


      MatParent = new Xtreme.XMMatrix().Identity();
      Context.Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, MatParent );
      DrawRegions( Context.Renderer, displayOffsetX, displayOffsetY, displayWidth, displayHeight );
      DrawTrigger( Context, displayOffsetX, displayOffsetY, displayWidth, displayHeight );
      DrawSelection( Context.Renderer, displayOffsetX, displayOffsetY, displayWidth, displayHeight );
    }



    private System.Drawing.RectangleF GetTemplateTrueBounds( string TemplateName )
    {
      System.Drawing.RectangleF bounds = GetTemplateBounds( TemplateName );
      bounds.Width *= m_CurrentSectionInfo.ScaleX;
      bounds.Height *= m_CurrentSectionInfo.ScaleY;

      return bounds;
    }



    private System.Drawing.Rectangle GetTemplateBounds( string TemplateName )
    {
      AssetStudio.Assets.ParameterTable objTemplate = (AssetStudio.Assets.ParameterTable)Project.FindAsset( AssetType.PARAMETER_TABLE, m_CurrentSectionInfo.Template );
      if ( objTemplate != null )
      {
        if ( objTemplate.Values.ContainsKey( "Animation" ) )
        {
          Assets.Item sectionItem = Project.FindAsset( AssetType.ANIMATION, objTemplate.Values["Animation"] );
          if ( sectionItem != null )
          {
            Assets.Animation section = (Assets.Animation)sectionItem;
            return section.Bounds();
          }
        }
        else if ( objTemplate.Values.ContainsKey( "Image" ) )
        {
          Assets.Item sectionItem = Project.FindAsset( AssetType.IMAGE_SECTION, objTemplate.Values["Image"] );
          if ( sectionItem != null )
          {
            Assets.ImageSection section = (Assets.ImageSection)sectionItem;
            return section.Bounds();
          }
        }
      }
      return new System.Drawing.Rectangle();
    }



    private void DisplayObjects( Layers.ObjectLayer Layer, RenderContext Context, int DisplayX, int DisplayY, int Width, int Height )
    {
      Xtreme.XMMatrix MatParent = new Xtreme.XMMatrix().Identity();
      

      // TODO - only close objects
      foreach ( KeyValuePair<GR.Math.Point, List<Layers.ObjectLayer.ObjectInfo>> pair in Layer.Objects )
      {
        foreach ( Layers.ObjectLayer.ObjectInfo obj in pair.Value )
        {
          ParameterTable objTemplate = (ParameterTable)Project.FindAsset( AssetType.PARAMETER_TABLE, obj.Template );
          if ( objTemplate != null )
          {
            objTemplate.DisplayFlagged( Context, obj.Position.X - DisplayX, obj.Position.Y - DisplayY );
            if ( obj == m_CurrentObjectInfo )
            {
              Context.Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, MatParent );

              System.Drawing.Rectangle collisionBounds = objTemplate.Bounds();
              collisionBounds.Offset( obj.Position.X, obj.Position.Y );
              Context.Renderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
              Context.Renderer.RenderRect( collisionBounds.X - DisplayX,
                                   collisionBounds.Y - DisplayY,
                                   (int)( collisionBounds.Width * obj.ScaleX ),
                                   (int)( collisionBounds.Height * obj.ScaleY ),
                                   0xffff0000 );

              System.Drawing.Rectangle bounds = objTemplate.DisplayImageBounds();
              bounds.Offset( obj.Position.X, obj.Position.Y );
              if ( objTemplate.Values.ContainsKey( "Animation" ) )
              {
                Assets.Item sectionItem = Project.FindAsset( AssetType.ANIMATION, objTemplate.Values["Animation"] );

                if ( sectionItem != null )
                {
                  Context.Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, MatParent );

                  Context.Renderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
                  Context.Renderer.RenderRect( bounds.X - DisplayX, 
                                       bounds.Y - DisplayY,
                                       (int)( bounds.Width * obj.ScaleX ),
                                       (int)( bounds.Height * obj.ScaleY ), 
                                       0xff00ff00 );
                }
              }
              else if ( objTemplate.Values.ContainsKey( "Image" ) )
              {
                Assets.Item sectionItem = Project.FindAsset( AssetType.IMAGE_SECTION, objTemplate.Values["Image"] );

                if ( sectionItem != null )
                {
                  Context.Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, MatParent );

                  Assets.ImageSection section = (Assets.ImageSection)sectionItem;
                  Context.Renderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
                  Context.Renderer.RenderRect( bounds.X - DisplayX, 
                                       bounds.Y - DisplayY,
                                       (int)( bounds.Width * obj.ScaleX ),
                                       (int)( bounds.Height * obj.ScaleY ), 
                                       0xff00ff00 );
                }
              }
            }
            if ( obj.ExtraDataID != 0 )
            {
              Context.Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, MatParent );

              System.Drawing.Rectangle bounds = objTemplate.DisplayImageBounds();
              bounds.Offset( obj.Position.X, obj.Position.Y );

              DrawExtraData( Context, DisplayX, DisplayY, Width, Height, bounds, obj.ExtraDataID );
            }
          }
        }
      }
    }



    public override bool LoadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }



    public override bool UnloadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }



    public override void GetPreferredSize( out int Width, out int Height )
    {
      base.GetPreferredSize( out Width, out Height );

      if ( m_Layers.Count > 0 )
      {
        int     MaxWidth = 0;
        int     MaxHeight = 0;

        foreach ( Layers.Layerbase layer in m_Layers )
        {
          MaxWidth = Math.Max( layer.Width, MaxWidth );
          MaxHeight = Math.Max( layer.Height, MaxHeight );
        }
        Width = MaxWidth * 1024 / RenderZoomBy1024;
        Height = MaxHeight * 1024 / RenderZoomBy1024;
      }
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      Filename = elementAsset.Attribute( "DataFile" );
      foreach ( GR.Strings.XMLElement xmlLayer in elementAsset )
      {
        if ( xmlLayer.Type == "Layer" )
        {
          /*
          if ( xmlLayer.Attribute( "Type" ) == "Tile" )
          {
            Layers.TileLayer layer = new Layers.TileLayer();

            if ( !layer.ParseFromXML( xmlLayer ) )
            {
              return false;
            }
            m_Layers.Add( layer );
          }
          else if ( xmlLayer.Attribute( "Type" ) == "FreeSection" )
          {
            Layers.SectionedLayer layer = new Layers.SectionedLayer();

            if ( !layer.ParseFromXML( xmlLayer ) )
            {
              return false;
            }
            m_Layers.Add( layer );
          }*/
        }
      }
      return true;
    }



    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlSet = new GR.Strings.XMLElement( "LayeredMap" );

      // not needed to save extra data in XML, is kept in binary file
      /*
      foreach ( Layers.Layerbase layer in m_Layers )
      {
        GR.Strings.XMLElement   xmlLayer = layer.ToXML();

        xmlSet.AddChild( xmlLayer );
      }
       */

      /*
      foreach ( TileInfo tileInfo in Tiles )
      {
        GR.Strings.XMLElement xmlTile = new GR.Strings.XMLElement( "Tile" );
        if ( tileInfo.Animation != null )
        {
          xmlTile.AddAttribute( "Animation", tileInfo.Animation );
        }
        if ( tileInfo.Section != null )
        {
          xmlTile.AddAttribute( "Section", tileInfo.Section );
        }
        xmlSet.AddChild( xmlTile );
      }
      */
      xmlSet.AddAttribute( "Name", Name );
      xmlSet.AddAttribute( "DataFile", Filename );
      return xmlSet;
    }



    public override void Update( float ElapsedTime )
    {
      if ( m_CurrentLayer != -1 )
      {
        Layers.Layerbase    layer = m_Layers[m_CurrentLayer];
        if ( IsTileBased( layer ) )
        {
          Layers.TileLayer tileLayer = (Layers.TileLayer)layer;
          if ( m_CurrentTile != INVALID_TILE )
          {
            Assets.Tileset    tileSet = (Assets.Tileset)Project.FindAsset( AssetType.TILESET, tileLayer.Tileset );

            if ( tileSet != null )
            {
              tileSet.m_CurrentTile = -1;
              tileSet.Update( ElapsedTime );
            }
          }
        }
      }
    }



    public void AddLayer( Layers.Layerbase layer )
    {
      m_Layers.Add( layer );
      if ( m_Layers.Count == 1 )
      {
        m_CurrentLayer = 0;
        m_MainLayerIndex = 0;
      }
      Project.ProjectForm.ReadjustPanelScrollbars();
      Invalidate();
    }



    public void RemoveLayer( Layers.Layerbase layer )
    {
      m_Layers.Remove( layer );
      if ( m_CurrentLayer >= m_Layers.Count )
      {
        m_CurrentLayer = -1;
      }
      Project.ProjectForm.ReadjustPanelScrollbars();
      Invalidate();
    }



    public override GR.Math.Point ScreenToLocal( int X, int Y )
    {
      Xtreme.XMMatrix matWorld = new Xtreme.XMMatrix().Identity();
      Xtreme.XMMatrix matProjection = new Xtreme.XMMatrix().OrthoOffCenterLH( 0.0f, (float)Project.MainForm.Renderer.Width * RenderZoomBy1024 / 1024.0f, 0.0f, (float)Project.MainForm.Renderer.Height * RenderZoomBy1024 / 1024.0f, 0.01f, 100.0f );
      Xtreme.XMMatrix matView = new Xtreme.XMMatrix().LookAtLH( new GR.Math.Vector( (float)Project.MainForm.Renderer.Width * 0.5f * RenderZoomBy1024 / 1024.0f, (float)Project.MainForm.Renderer.Height * 0.5f * RenderZoomBy1024 / 1024.0f, 10.0f ),
                                                                    new GR.Math.Vector( (float)Project.MainForm.Renderer.Width * 0.5f * RenderZoomBy1024 / 1024.0f, (float)Project.MainForm.Renderer.Height * 0.5f * RenderZoomBy1024 / 1024.0f, 0 ),
                                                                    new GR.Math.Vector( 0, -1, 0 ) );

      matView = new Xtreme.XMMatrix().LookAtLH( new GR.Math.Vector( 0.0f, (float)Project.MainForm.Renderer.Height * RenderZoomBy1024 / 1024.0f, 10.0f ),
                                                new GR.Math.Vector( 0.0f, (float)Project.MainForm.Renderer.Height * RenderZoomBy1024 / 1024.0f, 0.0f ),
                                                new GR.Math.Vector( 0, -1, 0 ) );

      GR.Math.Vector v1 = new GR.Math.Vector( X, Y, 0.0f );
      GR.Math.Vector v2 = new GR.Math.Vector( X, Y, 100.0f );

      GR.Math.Vector mouse1 = Project.MainForm.Renderer.Unproject( ref v1, Project.MainForm.Renderer.Viewport(), matProjection, matView, matWorld );
      GR.Math.Vector mouse2 = Project.MainForm.Renderer.Unproject( ref v2, Project.MainForm.Renderer.Viewport(), matProjection, matView, matWorld );

      // intersect from vectors to plane
      GR.Math.Plane plane = new GR.Math.Plane( new GR.Math.Vector( 0.0f, 0.0f, 0.0f ), new GR.Math.Vector( 1.0f, 0.0f, 0.0f ), new GR.Math.Vector( 0.0f, -1.0f, 0.0f ) );

      GR.Math.Vector hit;
      plane.Intersect( mouse1, mouse2, out hit );

      return new GR.Math.Point( (int)hit.X, (int)hit.Y );
    }



    void RebuildDragPoints()
    {
      // calc drag points
      Xtreme.XMMatrix matRot = new Xtreme.XMMatrix();
      matRot.RotationZ( m_CurrentSectionInfo.Angle );

      matRot *= new Xtreme.XMMatrix().Translation( m_CurrentSectionInfo.Position.X, m_CurrentSectionInfo.Position.Y, 0.0f );

      //matRot = matRot.Inverse();
      GR.Math.Vector transformedPos = matRot.TransformCoord( new GR.Math.Vector( 0.0f, 0.0f, 0.0f ) );
      m_DragPoints[DragPoint.DragPointType.TOP_LEFT] = new DragPoint( transformedPos, DragPoint.DragPointType.TOP_LEFT );

      System.Drawing.Rectangle bounds = GetTemplateBounds( m_CurrentSectionInfo.Template );

      transformedPos = matRot.TransformCoord( new GR.Math.Vector( bounds.Width * m_CurrentSectionInfo.ScaleX, 0.0f, 0.0f ) );
      m_DragPoints[DragPoint.DragPointType.TOP_RIGHT] = new DragPoint( transformedPos, DragPoint.DragPointType.TOP_RIGHT );

      transformedPos = matRot.TransformCoord( new GR.Math.Vector( 0.0f, bounds.Height * m_CurrentSectionInfo.ScaleY, 0.0f ) );
      m_DragPoints[DragPoint.DragPointType.BOTTOM_LEFT] = new DragPoint( transformedPos, DragPoint.DragPointType.BOTTOM_LEFT );
      transformedPos = matRot.TransformCoord( new GR.Math.Vector( bounds.Width * m_CurrentSectionInfo.ScaleX, bounds.Height * m_CurrentSectionInfo.ScaleY, 0.0f ) );
      m_DragPoints[DragPoint.DragPointType.BOTTOM_RIGHT] = new DragPoint( transformedPos, DragPoint.DragPointType.BOTTOM_RIGHT );

      transformedPos = matRot.TransformCoord( new GR.Math.Vector( bounds.Width * m_CurrentSectionInfo.ScaleX * 0.5f, bounds.Height * m_CurrentSectionInfo.ScaleY * 0.5f, 0.0f ) );
      m_DragPoints[DragPoint.DragPointType.MOVE] = new DragPoint( transformedPos, DragPoint.DragPointType.MOVE );

      transformedPos = matRot.TransformCoord( new GR.Math.Vector( 0.0f - 20.0f, bounds.Height * m_CurrentSectionInfo.ScaleY * 0.5f, 0.0f ) );
      m_DragPoints[DragPoint.DragPointType.ROTATE] = new DragPoint( transformedPos, DragPoint.DragPointType.ROTATE );
    }



    void OnSectionInfoSelected()
    {
      m_DragPoints.Clear();
      m_DraggingPoint = null;
      if ( m_CurrentSectionInfo == null )
      {
        return;
      }
      RebuildDragPoints();
    }



    bool CheckDragPoint( int X, int Y )
    {
      foreach ( DragPoint dragPoint in m_DragPoints.Values )
      {
        if ( ( X >= dragPoint.Position.X - 3 )
        &&   ( X < dragPoint.Position.X + 3 )
        &&   ( Y >= dragPoint.Position.Y - 3 )
        &&   ( Y < dragPoint.Position.Y + 3 ) )
        {
          m_DraggingPoint = dragPoint;
          m_DragStartPos.X = X;
          m_DragStartPos.Y = Y;

          m_DragOrigBounds = GetTemplateTrueBounds( m_CurrentSectionInfo.Template );

          m_DragOrigPos = new GR.Math.Point( m_CurrentSectionInfo.Position.X, m_CurrentSectionInfo.Position.Y );
          m_DragOrigScaleX = m_CurrentSectionInfo.ScaleX;
          m_DragOrigScaleY = m_CurrentSectionInfo.ScaleY;
          m_DragOrigAngle  = m_CurrentSectionInfo.Angle;

          switch ( m_DraggingPoint.Type )
          {
            case DragPoint.DragPointType.TOP_LEFT:
              m_DragRefPoint = m_DragPoints[DragPoint.DragPointType.BOTTOM_RIGHT].Position;
              break;
            case DragPoint.DragPointType.TOP_RIGHT:
              m_DragRefPoint = m_DragPoints[DragPoint.DragPointType.BOTTOM_LEFT].Position;
              break;
            case DragPoint.DragPointType.BOTTOM_LEFT:
              m_DragRefPoint = m_DragPoints[DragPoint.DragPointType.TOP_RIGHT].Position;
              break;
            case DragPoint.DragPointType.BOTTOM_RIGHT:
              m_DragRefPoint = m_DragPoints[DragPoint.DragPointType.TOP_LEFT].Position;
              break;
            case DragPoint.DragPointType.MOVE:
              m_DragRefPoint = m_DragPoints[DragPoint.DragPointType.MOVE].Position;
              break;
            case DragPoint.DragPointType.ROTATE:
              m_DragRefPoint = m_DragPoints[DragPoint.DragPointType.TOP_LEFT].Position;
              break;
          }
          return true;
        }
      }
      return false;
    }



    void HandleDragging( int X, int Y )
    {
      if ( m_CurrentSectionInfo == null )
      {
        return;
      }

      if ( ( System.Windows.Forms.Control.ModifierKeys & System.Windows.Forms.Keys.Control ) != 0 )
      {
        // autosnap to other sections
        
      }

      Xtreme.XMMatrix   matRot = new Xtreme.XMMatrix();
      matRot.RotationZ( m_CurrentSectionInfo.Angle );
      matRot *= new Xtreme.XMMatrix().Translation( m_CurrentSectionInfo.Position.X, m_CurrentSectionInfo.Position.Y, 0.0f );
      matRot.Inverse();

      Xtreme.XMMatrix matLocalToScreen = new Xtreme.XMMatrix();
      matLocalToScreen.RotationZ( m_CurrentSectionInfo.Angle );
      matLocalToScreen *= new Xtreme.XMMatrix().Translation( m_CurrentSectionInfo.Position.X, m_CurrentSectionInfo.Position.Y, 0.0f );


      GR.Math.Vector localMousePos = matRot.TransformCoord( new GR.Math.Vector( X, Y, 0.0f ) );


      GR.Math.Point pt = new GR.Math.Point( X, Y );

      switch ( m_DraggingPoint.Type )
      {
        case DragPoint.DragPointType.TOP_LEFT:
          {
            System.Drawing.RectangleF bounds = GetTemplateBounds( m_CurrentSectionInfo.Template );
            System.Drawing.RectangleF boundsF = GetTemplateTrueBounds( m_CurrentSectionInfo.Template );

            int newLocalX = (int)localMousePos.X;
            int newLocalY = (int)localMousePos.Y;

            GR.Math.Vector bottomRight = matRot.TransformCoord( new GR.Math.Vector( m_DragRefPoint.X, m_DragRefPoint.Y, 0.0f ) );
            GR.Math.Vector newGlobalPosUL = matLocalToScreen.TransformCoord( new GR.Math.Vector( newLocalX, newLocalY, 0.0f ) );

            m_CurrentSectionInfo.Position.X = (int)newGlobalPosUL.X;
            m_CurrentSectionInfo.Position.Y = (int)newGlobalPosUL.Y;
            m_CurrentSectionInfo.ScaleX = (float)( bottomRight.X - (int)localMousePos.X ) / bounds.Width;
            m_CurrentSectionInfo.ScaleY = (float)( bottomRight.Y - (int)localMousePos.Y ) / bounds.Height;

            RebuildDragPoints();
            Invalidate();
          }
          break;
        case DragPoint.DragPointType.ROTATE:
          {
            GR.Math.Point refPos = m_DragPoints[DragPoint.DragPointType.TOP_LEFT].Position;

            float angle = pt.AngleTowards( refPos ) + 90.0f;

            m_CurrentSectionInfo.Angle = angle;
            RebuildDragPoints();
            Invalidate();
          }
          break;
        case DragPoint.DragPointType.BOTTOM_LEFT:
          {
            System.Drawing.RectangleF bounds = GetTemplateBounds( m_CurrentSectionInfo.Template );
            System.Drawing.RectangleF boundsF = GetTemplateTrueBounds( m_CurrentSectionInfo.Template );

            int newLocalX = (int)localMousePos.X;

            GR.Math.Vector topRight = matRot.TransformCoord( new GR.Math.Vector( m_DragRefPoint.X, m_DragRefPoint.Y, 0.0f ) );
            GR.Math.Vector newGlobalPosUL = matLocalToScreen.TransformCoord( new GR.Math.Vector( newLocalX, topRight.Y, 0.0f ) );

            m_CurrentSectionInfo.Position.X = (int)newGlobalPosUL.X;
            m_CurrentSectionInfo.Position.Y = (int)newGlobalPosUL.Y;
            m_CurrentSectionInfo.ScaleX = (float)( topRight.X - (int)localMousePos.X ) / bounds.Width;
            m_CurrentSectionInfo.ScaleY = (float)( localMousePos.Y - topRight.Y ) / bounds.Height;

            RebuildDragPoints();
            Invalidate();
          }
          break;
        case DragPoint.DragPointType.BOTTOM_RIGHT:
          {
            System.Drawing.Rectangle    bounds = GetTemplateBounds( m_CurrentSectionInfo.Template );

            m_CurrentSectionInfo.ScaleX = (float)localMousePos.X / bounds.Width;
            m_CurrentSectionInfo.ScaleY = (float)localMousePos.Y / bounds.Height;

            RebuildDragPoints();
            Invalidate();
          }
          break;
        case DragPoint.DragPointType.TOP_RIGHT:
          {
            System.Drawing.RectangleF bounds = GetTemplateBounds( m_CurrentSectionInfo.Template );
            System.Drawing.RectangleF boundsF = GetTemplateTrueBounds( m_CurrentSectionInfo.Template );

            int newLocalY = (int)localMousePos.Y;

            GR.Math.Vector bottomLeft = matRot.TransformCoord( new GR.Math.Vector( m_DragRefPoint.X, m_DragRefPoint.Y, 0.0f ) );
            GR.Math.Vector newGlobalPosLR = matLocalToScreen.TransformCoord( new GR.Math.Vector( bottomLeft.X, newLocalY, 0.0f ) );

            m_CurrentSectionInfo.Position.X = (int)newGlobalPosLR.X;
            m_CurrentSectionInfo.Position.Y = (int)newGlobalPosLR.Y;
            m_CurrentSectionInfo.ScaleX = (float)( localMousePos.X - bottomLeft.X ) / bounds.Width;
            m_CurrentSectionInfo.ScaleY = (float)( bottomLeft.Y - (int)localMousePos.Y ) / bounds.Height;

            RebuildDragPoints();
            Invalidate();
          }
          break;
        case DragPoint.DragPointType.MOVE:
          {
            m_CurrentSectionInfo.Position = new GR.Math.Point( X, Y ) - ( new GR.Math.Point( m_DragRefPoint ) - m_DragOrigPos );

            RebuildDragPoints();
            Invalidate();
          }
          break;
      }
    }



    public override void OnMouse( int X, int Y, int Buttons, int Delta )
    {
      base.OnMouse( X, Y, Buttons, Delta );

      GR.Math.Point localPos = ScreenToLocal( X, Y );

      m_MouseX = localPos.X;
      m_MouseY = localPos.Y;

      if ( ( Buttons & 1 ) == 0 )
      {
        m_MouseButtonReleased = true;
        if ( m_DragLayer )
        {
          m_DragLayer = false;
          Project.MainForm.PanelView.Cursor = System.Windows.Forms.Cursors.Default;
        }
      }

      if ( ( m_CurrentLayer != -1 )
      &&   ( m_CurrentLayer < m_Layers.Count ) )
      {
        Layers.Layerbase layer = m_Layers[m_CurrentLayer];

        // apply current layer rot/offset
        Xtreme.XMMatrix MatParent = new Xtreme.XMMatrix().RotationZ( layer.Rotation ) * new Xtreme.XMMatrix().Translation( (float)layer.Offset.X, (float)layer.Offset.Y, 0.0f );

        MatParent = new Xtreme.XMMatrix().Translation( layer.RotationOffset.X, layer.RotationOffset.Y, 0.0f ) * MatParent;

        MatParent = MatParent.Inverse();

        GR.Math.Vector layerPos = MatParent.TransformCoord( new GR.Math.Vector( localPos.X, localPos.Y, 0.0f ) );

        m_MouseX = (int)layerPos.X;
        m_MouseY = (int)layerPos.Y;

        if ( IsKeyDown( Keys.Space ) )
        {
          if ( m_DragLayer )
          {
            int     dragDeltaX = m_MouseX - m_DragOrigPos.X;
            int     dragDeltaY = m_MouseY - m_DragOrigPos.Y;

            System.Drawing.Point scrollPos = Project.MainForm.PanelView.AutoScrollPosition;

            dragDeltaX = dragDeltaX * 1024 / RenderZoomBy1024;
            dragDeltaY = dragDeltaY * 1024 / RenderZoomBy1024;

            scrollPos.X = -scrollPos.X;
            scrollPos.Y = -scrollPos.Y;
            scrollPos.X -= dragDeltaX;
            scrollPos.Y -= dragDeltaY;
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
            m_DragOrigPos = new GR.Math.Point( m_MouseX, m_MouseY );
            Invalidate();
          }
          else
          {
            // layer drag mode
            Project.MainForm.PanelView.Cursor = System.Windows.Forms.Cursors.Hand;
            m_DragLayer = true;
            m_DragOrigPos = new GR.Math.Point( m_MouseX, m_MouseY );
          }
          return;
        }

        if ( m_Mode == ToolStripEffect.MODE_SET )
        {
          if ( IsTileBased( layer ) )
          {
            Layers.TileLayer tileLayer = (Layers.TileLayer)layer;

            m_TileX = ( m_MouseX - Project.MainForm.PanelView.DisplayRectangle.Left * RenderZoomBy1024 / 1024 ) / tileLayer.TileSpacingX;
            m_TileY = ( m_MouseY - Project.MainForm.PanelView.DisplayRectangle.Top * RenderZoomBy1024 / 1024 ) / tileLayer.TileSpacingY;

            //Debug.Log( "mouse " + m_TileX + ", " + m_TileY );

            if ( ( ( Buttons & 1 ) != 0 )
            &&   ( m_MouseButtonReleased ) )
            {
              if ( System.Windows.Forms.Control.ModifierKeys == System.Windows.Forms.Keys.Control )
              {
                AddRectSelection( m_TileX, m_TileY, 1, 1 );
              }
              else if ( System.Windows.Forms.Control.ModifierKeys == System.Windows.Forms.Keys.Shift )
              {
                RemoveRectSelection( m_TileX, m_TileY, 1, 1 );
              }
              else
              {
                if ( m_FloatingSelection )
                {
                  m_FloatingSelection = false;
                  foreach ( Layers.Layerbase layerSub in m_Layers )
                  {
                    if ( IsTileBased( layerSub ) )
                    {
                      if ( !m_LayerClipboard.ContainsKey( layerSub.Name ) )
                      {
                        continue;
                      }
                      Layers.TileLayer tileLayerSub = (Layers.TileLayer)layerSub;
                      GR.Game.Layer<ushort> copyLayer = m_LayerClipboard[layerSub.Name];

                      for ( int i = 0; i < copyLayer.Width; ++i )
                      {
                        for ( int j = 0; j < copyLayer.Height; ++j )
                        {
                          if ( copyLayer[i, j] != 65535 )
                          {
                            tileLayerSub[i + m_TileX, j + m_TileY] = copyLayer[i, j];
                          }
                        }
                      }
                    }
                  }
                  m_MouseButtonReleased = false;
                }
                else
                {
                  tileLayer[m_TileX, m_TileY] = (ushort)m_CurrentTile;
                }
                Modified = true;
              }
            }
            else if ( ( Buttons & 2 ) != 0 )
            {
              m_CurrentTile = tileLayer[m_TileX, m_TileY];
              CurrentTileChanged();
            }
          }
          else if ( layer.Type == Layers.LayerType.FLAGS )
          {
            Layers.FlagLayer flagLayer = (Layers.FlagLayer)layer;

            m_TileX = ( m_MouseX - Project.MainForm.PanelView.DisplayRectangle.Left * RenderZoomBy1024 / 1024 ) / flagLayer.TileSpacingX;
            m_TileY = ( m_MouseY - Project.MainForm.PanelView.DisplayRectangle.Top * RenderZoomBy1024 / 1024 ) / flagLayer.TileSpacingY;

            //Debug.Log( "mouse " + m_TileX + ", " + m_TileY );

            if ( ( ( Buttons & 1 ) != 0 )
            &&   ( m_MouseButtonReleased ) )
            {
              if ( System.Windows.Forms.Control.ModifierKeys == System.Windows.Forms.Keys.Control )
              {
                AddRectSelection( m_TileX, m_TileY, 1, 1 );
              }
              else if ( System.Windows.Forms.Control.ModifierKeys == System.Windows.Forms.Keys.Shift )
              {
                RemoveRectSelection( m_TileX, m_TileY, 1, 1 );
              }
              else
              {
                if ( m_FloatingSelection )
                {
                  m_FloatingSelection = false;
                  foreach ( Layers.Layerbase layerSub in m_Layers )
                  {
                    if ( ( layerSub.Type == Layers.LayerType.TILES )
                    ||   ( layerSub.Type == Layers.LayerType.FLAGS )
                    ||   ( layerSub.Type == Layers.LayerType.COLLISION ) )
                    {
                      if ( !m_LayerClipboard.ContainsKey( layerSub.Name ) )
                      {
                        continue;
                      }
                      Layers.TileLayer tileLayerSub = (Layers.TileLayer)layerSub;
                      GR.Game.Layer<ushort> copyLayer = m_LayerClipboard[layer.Name];

                      for ( int i = 0; i < copyLayer.Width; ++i )
                      {
                        for ( int j = 0; j < copyLayer.Height; ++j )
                        {
                          if ( copyLayer[i, j] != 65535 )
                          {
                            tileLayerSub[i + m_TileX, j + m_TileY] = copyLayer[i, j];
                          }
                        }
                      }
                    }
                  }
                  m_MouseButtonReleased = false;
                }
                else
                {
                  flagLayer[m_TileX, m_TileY] = CurrentFlagValue;
                }
                Modified = true;
              }
            }
            else if ( ( Buttons & 2 ) != 0 )
            {
              CurrentFlagValue = flagLayer[m_TileX, m_TileY];
            }
          }
          else if ( layer.Type == Layers.LayerType.FREE_SECTION )
          {
            Layers.SectionedLayer sectionLayer = (Layers.SectionedLayer)layer;

            m_ObjX = m_MouseX - Project.MainForm.PanelView.DisplayRectangle.Left * RenderZoomBy1024 / 1024;
            m_ObjY = m_MouseY - Project.MainForm.PanelView.DisplayRectangle.Top * RenderZoomBy1024 / 1024;

            /*
            if ( m_SnapObjects )
            {
              if ( layer is Layers.TileLayer )
              {
                Layers.TileLayer  tileLayer = layer as Layers.TileLayer;
                m_ObjX -= ( m_ObjX - Project.PanelView.DisplayRectangle.Left ) % tileLayer.TileSpacingX;
                m_ObjY -= ( m_ObjY - Project.PanelView.DisplayRectangle.Top ) % tileLayer.TileSpacingY;
              }
            }*/

            if ( ( Buttons & 1 ) != 0 )
            {
              if ( m_DraggingPoint != null )
              {
                HandleDragging( m_ObjX, m_ObjY );
              }
              if ( m_MouseButtonReleased )
              {
                m_MouseButtonReleased = false;

                if ( !CheckDragPoint( m_ObjX, m_ObjY ) )
                {
                  m_DraggingPoint = null;
                  Layers.ObjectLayer.ObjectInfo objBelowMouse = sectionLayer.SectionAt( m_ObjX, m_ObjY, Project );
                  if ( objBelowMouse != null )
                  {
                    m_CurrentSectionInfo = objBelowMouse;
                    OnSectionInfoSelected();
                  }
                  else
                  {
                    if ( m_CurrentSectionTemplate != null )
                    {
                      m_CurrentSectionInfo = sectionLayer.AddSection( m_CurrentSection, m_ObjX, m_ObjY );

                      /*
                      if ( ( m_CurrentObjectTemplate.Values.ContainsKey( "Spawn" ) )
                      && ( m_CurrentObjectTemplate.Values["Spawn"] == "Yes" ) )
                      {
                        m_CurrentObjectInfo.Flags |= Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.SPAWNABLE;
                      }
                      if ( ( m_CurrentObjectTemplate.Values.ContainsKey( "RespawnOffscreen" ) )
                      && ( m_CurrentObjectTemplate.Values["RespawnOffscreen"] == "Yes" ) )
                      {
                        m_CurrentObjectInfo.Flags |= Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.RESPAWN_OFFSCREEN;
                      }*/
                      OnSectionInfoSelected();
                      Modified = true;
                    }
                  }
                }
                else
                {
                  if ( ( Control.ModifierKeys & Keys.Control ) != 0 )
                  {
                    // create copy
                    if ( m_CurrentSectionInfo != null )
                    {
                      var newInfo = sectionLayer.AddSection( m_CurrentSection, m_CurrentSectionInfo.Position.X, m_CurrentSectionInfo.Position.Y );

                      newInfo.Angle = m_CurrentSectionInfo.Angle;
                      newInfo.Flags = m_CurrentSectionInfo.Flags;
                      newInfo.ScaleX = m_CurrentSectionInfo.ScaleX;
                      newInfo.ScaleY = m_CurrentSectionInfo.ScaleY;
                      newInfo.Template = m_CurrentSectionInfo.Template;
                      m_CurrentSectionInfo = newInfo;
                      Modified = true;
                    }
                  }
                }
              }
            }
            else
            {
              m_DraggingPoint = null;
              Invalidate();
            }
          }
        }
        else if ( m_Mode == ToolStripEffect.MODE_OBJECTS )
        {
          m_ObjX = m_MouseX;
          //-Project.PanelView.DisplayRectangle.Left;
          m_ObjY = m_MouseY;
          //-Project.PanelView.DisplayRectangle.Top;

          if ( m_SnapObjects )
          {
            if ( layer is Layers.TileLayer )
            {
              Layers.TileLayer  tileLayer = layer as Layers.TileLayer;
              m_ObjX -= ( m_ObjX - Project.MainForm.PanelView.DisplayRectangle.Left * RenderZoomBy1024 / 1024 ) % tileLayer.TileSpacingX;
              m_ObjY -= ( m_ObjY - Project.MainForm.PanelView.DisplayRectangle.Top * RenderZoomBy1024 / 1024 ) % tileLayer.TileSpacingY;
            }
          }

          if ( ( Buttons & 1 ) != 0 )
          {
            if ( m_MouseButtonReleased )
            {
              m_MouseButtonReleased = false;

              Layers.ObjectLayer objLayer = (Layers.ObjectLayer)layer;

              Layers.ObjectLayer.ObjectInfo objBelowMouse = objLayer.ObjectAt( Project, m_MouseX - Project.MainForm.PanelView.DisplayRectangle.Left * RenderZoomBy1024 / 1024, m_MouseY - Project.MainForm.PanelView.DisplayRectangle.Top * RenderZoomBy1024 / 1024 );
              if ( objBelowMouse != null )
              {
                m_CurrentObjectInfo = objBelowMouse;
              }
              else
              {
                if ( m_CurrentObjectTemplate != null )
                {
                  m_CurrentObjectInfo = objLayer.AddObject( m_CurrentObject, m_ObjX - Project.MainForm.PanelView.DisplayRectangle.Left * RenderZoomBy1024 / 1024, m_ObjY - Project.MainForm.PanelView.DisplayRectangle.Top * RenderZoomBy1024 / 1024 );

                  if ( ( m_CurrentObjectTemplate.Values.ContainsKey( "Spawn" ) )
                  &&   ( m_CurrentObjectTemplate.Values["Spawn"] == "Yes" ) )
                  {
                    m_CurrentObjectInfo.Flags |= Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.SPAWNABLE;
                  }
                  if ( ( m_CurrentObjectTemplate.Values.ContainsKey( "RespawnOffscreen" ) )
                  &&   ( m_CurrentObjectTemplate.Values["RespawnOffscreen"] == "Yes" ) )
                  {
                    m_CurrentObjectInfo.Flags |= Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags.RESPAWN_OFFSCREEN;
                  }
                  Modified = true;
                }
              }
            }
          }
          else if ( ( Buttons & 2 ) != 0 )
          {
            Layers.ObjectLayer objLayer = (Layers.ObjectLayer)layer;

            Layers.ObjectLayer.ObjectInfo objBelowMouse = objLayer.ObjectAt( Project, m_MouseX - Project.MainForm.PanelView.DisplayRectangle.Left * RenderZoomBy1024 / 1024, m_MouseY - Project.MainForm.PanelView.DisplayRectangle.Top * RenderZoomBy1024 / 1024 );
            if ( objBelowMouse != null )
            {
              m_CurrentObjectInfo = objBelowMouse;

              ToolStripButtonPushed( Assets.LayeredTileMap.ToolStripEffect.LAYER_OBJECT );
            }
          }
        }
        UpdateStatus();
      }
      Invalidate();
    }



    private void UpdateStatus()
    {
      if ( m_Mode == ToolStripEffect.MODE_SET )
      {
        if ( m_CurrentLayer != -1 )
        {
          Layers.Layerbase layer = m_Layers[m_CurrentLayer];
          if ( ( layer.Type == Layers.LayerType.TILES )
          ||   ( layer.Type == Layers.LayerType.COLLISION ) )
          {
            Project.MainForm.StatusDetails( "Pos:" + m_TileX.ToString() + "," + m_TileY.ToString() + "        Tile:" + m_CurrentTile.ToString() );
          }
          else if ( layer.Type == Layers.LayerType.FLAGS )
          {
            Project.MainForm.StatusDetails( "Pos:" + m_TileX.ToString() + "," + m_TileY.ToString() + "        Flags: 0x" + CurrentFlagValue.ToString() );
          }
          else if ( layer.Type == Layers.LayerType.FREE_SECTION )
          {
            string status = "Pos:" + ( m_ObjX - Project.MainForm.PanelView.DisplayRectangle.Left ).ToString() + "," + ( m_ObjY - Project.MainForm.PanelView.DisplayRectangle.Top ).ToString() + " Section:" + m_CurrentSection;
            if ( m_CurrentSectionInfo != null )
            {
              status += " Sel. Pos:" + m_CurrentSectionInfo.Position.X.ToString() + "," + m_CurrentSectionInfo.Position.Y.ToString() + "  Sect.:" + m_CurrentSectionInfo.Template;
            }
            Project.MainForm.StatusDetails( status );
          }
        }
      }
      else if ( m_Mode == ToolStripEffect.MODE_OBJECTS )
      {
        string status = "Pos:" + ( m_ObjX - Project.MainForm.PanelView.DisplayRectangle.Left * RenderZoomBy1024 / 1024 ).ToString() + "," + ( m_ObjY - Project.MainForm.PanelView.DisplayRectangle.Top * RenderZoomBy1024 / 1024 ).ToString() + " Object:" + m_CurrentObject;
        if ( m_CurrentObjectInfo != null )
        {
          status += " Sel. Pos:" + m_CurrentObjectInfo.Position.X.ToString() + "," + m_CurrentObjectInfo.Position.Y.ToString() + "  Obj.:" + m_CurrentObjectInfo.Template;
        }
        Project.MainForm.StatusDetails( status );
      }
    }



    private void FillLayer()
    {
      if ( ( m_Mode == ToolStripEffect.MODE_SET )
      &&   ( m_CurrentLayer != -1 )
      &&   ( m_CurrentLayer < m_Layers.Count )
      &&   ( m_Layers[m_CurrentLayer].Type == Layers.LayerType.TILES ) )
      {
        Layers.TileLayer    tileLayer = (Layers.TileLayer)m_Layers[m_CurrentLayer];

        int   tileAtPos = tileLayer[m_TileX,m_TileY];

        if ( tileAtPos == m_CurrentTile )
        {
          // nothing to do
          return;
        }

        // fill all tileAtPos tiles
        GR.Collections.Set<GR.Math.Point>     tilesToFill = new GR.Collections.Set<GR.Math.Point>();

        tilesToFill.Add( new GR.Math.Point( m_TileX, m_TileY ) );

        while ( tilesToFill.Count > 0 )
        {
          GR.Math.Point   point = tilesToFill.First;
          tilesToFill.Remove( point );

          int curX = point.X;

          tileLayer[curX, point.Y] = (ushort)m_CurrentTile;

          // above?
          if ( ( point.Y > 0 )
          &&   ( tileLayer[curX, point.Y - 1] == tileAtPos )
          &&   ( !tilesToFill.ContainsValue( new GR.Math.Point( curX, point.Y - 1 ) ) ) )
          {
            tilesToFill.Add( new GR.Math.Point( curX, point.Y - 1 ) );
          }
          // below?
          if ( ( point.Y + 1 < tileLayer.LogicalHeight )
          &&   ( tileLayer[curX, point.Y + 1] == tileAtPos )
          &&   ( !tilesToFill.ContainsValue( new GR.Math.Point( curX, point.Y + 1 ) ) ) )
          {
            tilesToFill.Add( new GR.Math.Point( curX, point.Y + 1 ) );
          }

          while ( ( curX > 0 )
          &&      ( tileLayer[curX - 1, point.Y] == tileAtPos ) )
          {
            --curX;

            // above?
            if ( ( point.Y > 0 )
            &&   ( tileLayer[curX,point.Y - 1] == tileAtPos )
            &&   ( !tilesToFill.ContainsValue( new GR.Math.Point( curX, point.Y - 1 ) ) ) )
            {
              tilesToFill.Add( new GR.Math.Point( curX, point.Y - 1 ) );
            }
            // below?
            if ( ( point.Y + 1 < tileLayer.LogicalHeight )
            &&   ( tileLayer[curX,point.Y + 1] == tileAtPos )
            &&   ( !tilesToFill.ContainsValue( new GR.Math.Point( curX, point.Y + 1 ) ) ) )
            {
              tilesToFill.Add( new GR.Math.Point( curX, point.Y + 1 ) );
            }
            tileLayer[curX, point.Y] = (ushort)m_CurrentTile;
          }

          curX = point.X;
          while ( ( curX + 1 < tileLayer.LogicalWidth )
          &&      ( tileLayer[curX + 1, point.Y] == tileAtPos ) )
          {
            ++curX;

            // above?
            if ( ( point.Y > 0 )
            &&   ( tileLayer[curX, point.Y - 1] == tileAtPos )
            &&   ( !tilesToFill.ContainsValue( new GR.Math.Point( curX, point.Y - 1 ) ) ) )
            {
              tilesToFill.Add( new GR.Math.Point( curX, point.Y - 1 ) );
            }
            // below?
            if ( ( point.Y + 1 < tileLayer.LogicalHeight )
            &&   ( tileLayer[curX, point.Y + 1] == tileAtPos )
            &&   ( !tilesToFill.ContainsValue( new GR.Math.Point( curX, point.Y + 1 ) ) ) )
            {
              tilesToFill.Add( new GR.Math.Point( curX, point.Y + 1 ) );
            }
            tileLayer[curX, point.Y] = (ushort)m_CurrentTile;
          }
        }
        Modified = true;
        Invalidate();
      }
    }



    public override void Copy()
    {
      if ( m_HasSelection )
      {
        m_LayerClipboard.Clear();

        foreach ( Layers.Layerbase layer in m_Layers )
        {
          if ( ( layer.Type == Layers.LayerType.TILES )
          ||   ( layer.Type == Layers.LayerType.COLLISION ) )
          {
            Layers.TileLayer tileLayer = (Layers.TileLayer)layer;
            GR.Game.Layer<ushort> copyLayer = new GR.Game.Layer<ushort>();
            copyLayer.Resize( m_SelectionRect.Width, m_SelectionRect.Height );
            for ( int i = 0; i < copyLayer.Width; ++i )
            {
              for ( int j = 0; j < copyLayer.Height; ++j )
              {
                if ( m_Selection[m_SelectionRect.X + i, m_SelectionRect.Y + j] > 0 )
                {
                  copyLayer[i, j] = tileLayer[m_SelectionRect.X + i, m_SelectionRect.Y + j];
                }
                else
                {
                  copyLayer[i, j] = 65535;
                }
              }
            }
            m_LayerClipboard[tileLayer.Name] = copyLayer;
          }
        }
      }
    }



    public override void Paste()
    {
      if ( m_LayerClipboard.Count > 0 )
      {
        m_FloatingSelection = true;
        Invalidate();
      }
    }



    public override void OnKeyDown( System.Windows.Forms.KeyEventArgs e )
    {
      //dh.Log( "Keycode " + e.KeyCode );
      if ( e.Control )
      {
        if ( e.KeyCode == System.Windows.Forms.Keys.D )
        {
          ClearSelection();
          Invalidate();
          e.Handled = true;
          return;
        }
        else if ( e.KeyData == (System.Windows.Forms.Keys)( System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S ) )
        {
          SaveToExternalFile();
          Modified = false;
          e.Handled = true;
          e.SuppressKeyPress = true;
          return;
        }
      }
      else if ( e.KeyCode == System.Windows.Forms.Keys.Escape )
      {
        if ( m_FloatingSelection )
        {
          m_FloatingSelection = false;
          Invalidate();
          e.Handled = true;
          return;
        }
      }
      else if ( e.KeyCode == System.Windows.Forms.Keys.F )
      {
        if ( ( m_Mode == ToolStripEffect.MODE_SET )
        &&   ( m_CurrentLayer != -1 )
        &&   ( m_CurrentLayer < m_Layers.Count )
        &&   ( m_Layers[m_CurrentLayer].Type == Layers.LayerType.TILES ) )
        {
          FillLayer();
          Invalidate();
          e.Handled = true;
          return;
        }
      }

      if ( e.KeyCode == System.Windows.Forms.Keys.D1 )
      {
        if ( ( m_Mode == ToolStripEffect.MODE_SET )
        &&   ( m_CurrentLayer != -1 )
        &&   ( m_CurrentLayer < m_Layers.Count )
        &&   ( m_Layers[m_CurrentLayer].Type == Layers.LayerType.FREE_SECTION )
        &&   ( m_CurrentSectionInfo != null ) )
        {
          // rotate current section
          m_CurrentSectionInfo.Angle += 5.0f;
          OnSectionInfoSelected();
          Invalidate();
          e.Handled = true;
          Modified = true;
          return;
        }
      }

      if ( ( e.KeyCode == System.Windows.Forms.Keys.Add )
      ||   ( e.KeyCode == System.Windows.Forms.Keys.Oemplus ) )
      {
        switch ( m_Mode )
        {
          case ToolStripEffect.MODE_SET:
            if ( ( m_CurrentLayer != -1 )
            &&   ( m_CurrentLayer < m_Layers.Count ) )
            {
              Layers.Layerbase layer = m_Layers[m_CurrentLayer];

              if ( layer.Type == Layers.LayerType.TILES )
              {
                Layers.TileLayer tileLayer = (Layers.TileLayer)layer;

                Assets.Tileset    tileSet = (Assets.Tileset)Project.FindAsset( AssetType.TILESET, tileLayer.Tileset );

                if ( tileSet != null )
                {
                  if ( m_CurrentTile == Assets.LayeredTileMap.INVALID_TILE )
                  {
                    m_CurrentTile = 0;
                  }
                  else
                  {
                    ++m_CurrentTile;
                    if ( m_CurrentTile == tileSet.Tiles.Count )
                    {
                      m_CurrentTile = Assets.LayeredTileMap.INVALID_TILE;
                    }
                  }
                  CurrentTileChanged();
                }
              }
              else if ( layer.Type == Layers.LayerType.FREE_SECTION )
              {
                m_CurrentSection = Project.FindNextAsset( AssetType.PARAMETER_TABLE, m_CurrentSection );
                m_CurrentSectionTemplate = (ParameterTable)Project.FindAsset( AssetType.PARAMETER_TABLE, m_CurrentSection );
              }
            }
            break;
          case ToolStripEffect.MODE_OBJECTS:
            {
              m_CurrentObject = Project.FindNextAsset( AssetType.PARAMETER_TABLE, m_CurrentObject );
              m_CurrentObjectTemplate = (ParameterTable)Project.FindAsset( AssetType.PARAMETER_TABLE, m_CurrentObject );
            }
            break;
        }
        UpdateStatus();
        Invalidate();
        e.Handled = true;
        return;
      }
      else if ( ( e.KeyCode == System.Windows.Forms.Keys.Subtract )
      ||        ( e.KeyCode == System.Windows.Forms.Keys.OemMinus  ) )
      {
        switch ( m_Mode )
        {
          case ToolStripEffect.MODE_SET:
            if ( ( m_CurrentLayer != -1 )
            &&   ( m_CurrentLayer < m_Layers.Count ) )
            {
              Layers.Layerbase layer = m_Layers[m_CurrentLayer];

              if ( layer.Type == Layers.LayerType.TILES )
              {
                Layers.TileLayer tileLayer = (Layers.TileLayer)layer;
                Assets.Tileset    tileSet = (Assets.Tileset)Project.FindAsset( AssetType.TILESET, tileLayer.Tileset );

                if ( tileSet != null )
                {
                  if ( m_CurrentTile == 0 )
                  {
                    m_CurrentTile = Assets.LayeredTileMap.INVALID_TILE;
                  }
                  else if ( m_CurrentTile == Assets.LayeredTileMap.INVALID_TILE )
                  {
                    m_CurrentTile = tileSet.Tiles.Count - 1;
                  }
                  else
                  {
                    --m_CurrentTile;
                  }
                  CurrentTileChanged();
                }
              }

            }
            break;
          case ToolStripEffect.MODE_OBJECTS:
            m_CurrentObject = Project.FindPreviousAsset( AssetType.PARAMETER_TABLE, m_CurrentObject );
            m_CurrentObjectTemplate = (ParameterTable)Project.FindAsset( AssetType.PARAMETER_TABLE, m_CurrentObject );
            break;
        }
        UpdateStatus();
        Invalidate();
        e.Handled = true;
        return;
      }
      else if ( e.KeyCode == System.Windows.Forms.Keys.Left )
      {
        int     delta = 1;
        if ( ( e.Modifiers & System.Windows.Forms.Keys.Control ) == System.Windows.Forms.Keys.Control )
        {
          delta = 10;
        }

        if ( ( e.Modifiers & System.Windows.Forms.Keys.Shift ) == System.Windows.Forms.Keys.Shift )
        {

          if ( m_CurrentSectionInfo != null )
          {
            m_CurrentSectionInfo.Position.X -= delta;
            UpdateStatus();
            Invalidate();
            e.Handled = true;
            Project.Modified = true;
            return;
          }
          if ( m_CurrentObjectInfo != null )
          {
            m_CurrentObjectInfo.Position.X -= delta;
            UpdateStatus();
            Invalidate();
            e.Handled = true;
            Project.Modified = true;
            return;
          }
        }
        System.Drawing.Point scrollPos = Project.MainForm.PanelView.AutoScrollPosition;
        scrollPos.X = -scrollPos.X;
        scrollPos.Y = -scrollPos.Y;
        if ( scrollPos.X <= 32 )
        {
          scrollPos.X = 0;
        }
        else
        {
          scrollPos.X -= 32;
        }
        Project.MainForm.PanelView.AutoScrollPosition = scrollPos;
        e.Handled = true;
        return;
      }
      else if ( e.KeyCode == System.Windows.Forms.Keys.Right )
      {
        int     delta = 1;
        if ( ( e.Modifiers & System.Windows.Forms.Keys.Control ) == System.Windows.Forms.Keys.Control )
        {
          delta = 10;
        }

        if ( ( e.Modifiers & System.Windows.Forms.Keys.Shift ) == System.Windows.Forms.Keys.Shift )
        {
          if ( m_CurrentSectionInfo != null )
          {
            m_CurrentSectionInfo.Position.X += delta;
            UpdateStatus();
            Invalidate();
            e.Handled = true;
            Project.Modified = true;
            return;
          }
          if ( m_CurrentObjectInfo != null )
          {
            m_CurrentObjectInfo.Position.X += delta;
            UpdateStatus();
            Invalidate();
            e.Handled = true;
            Project.Modified = true;
            return;
          }
        }
        System.Drawing.Point scrollPos = Project.MainForm.PanelView.AutoScrollPosition;
        scrollPos.X = -scrollPos.X;
        scrollPos.Y = -scrollPos.Y;
        if ( scrollPos.X >= Project.MainForm.PanelView.HorizontalScroll.Maximum - 32 )
        {
          scrollPos.X = Project.MainForm.PanelView.HorizontalScroll.Maximum;
        }
        else
        {
          scrollPos.X += 32;
        }
        Project.MainForm.PanelView.AutoScrollPosition = scrollPos;
        e.Handled = true;
        return;
      }
      else if ( e.KeyCode == System.Windows.Forms.Keys.Up )
      {
        int     delta = 1;
        if ( ( e.Modifiers & System.Windows.Forms.Keys.Control ) == System.Windows.Forms.Keys.Control )
        {
          delta = 10;
        }
        if ( ( e.Modifiers & System.Windows.Forms.Keys.Shift ) == System.Windows.Forms.Keys.Shift )
        {
          if ( m_CurrentSectionInfo != null )
          {
            m_CurrentSectionInfo.Position.Y -= delta;
            UpdateStatus();
            Invalidate();
            e.Handled = true;
            Project.Modified = true;
            return;
          }
          if ( m_CurrentObjectInfo != null )
          {
            m_CurrentObjectInfo.Position.Y -= delta;
            UpdateStatus();
            Invalidate();
            e.Handled = true;
            Project.Modified = true;
            return;
          }
        }
        System.Drawing.Point scrollPos = Project.MainForm.PanelView.AutoScrollPosition;
        scrollPos.X = -scrollPos.X;
        scrollPos.Y = -scrollPos.Y;
        if ( scrollPos.Y <= 32 )
        {
          scrollPos.Y = 0;
        }
        else
        {
          scrollPos.Y -= 32;
        }
        Project.MainForm.PanelView.AutoScrollPosition = scrollPos;
        e.Handled = true;
        return;
      }
      else if ( e.KeyCode == System.Windows.Forms.Keys.Delete )
      {
        if ( m_CurrentSectionInfo != null )
        {
          if ( ( m_CurrentLayer != -1 )
          &&   ( m_CurrentLayer < m_Layers.Count ) )
          {
            if ( m_Layers[m_CurrentLayer] is Layers.SectionedLayer )
            {
              Layers.SectionedLayer secLayer = m_Layers[m_CurrentLayer] as Layers.SectionedLayer;

              secLayer.RemoveSection( m_CurrentSectionInfo );
              Project.Modified = true;
            }
            m_CurrentSectionInfo = null;
          }
          UpdateStatus();
          Invalidate();
          e.Handled = true;
          return;
        }
        else if ( m_CurrentObjectInfo != null )
        {
          if ( ( m_CurrentLayer != -1 )
          &&   ( m_CurrentLayer < m_Layers.Count ) )
          {
            Layers.ObjectLayer objLayer = m_Layers[m_CurrentLayer] as Layers.ObjectLayer;

            if ( m_CurrentObjectInfo.ExtraDataID != 0 )
            {
              RemoveExtraData( m_CurrentObjectInfo.ExtraDataID );
              m_CurrentObjectInfo.ExtraDataID = 0;
            }

            objLayer.RemoveObject( m_CurrentObjectInfo );
            m_CurrentObjectInfo = null;
            Project.Modified = true;
          }
          UpdateStatus();
          Invalidate();
          e.Handled = true;
          return;
        }
      }
      else if ( e.KeyCode == System.Windows.Forms.Keys.Down )
      {
        int     delta = 1;
        if ( ( e.Modifiers & System.Windows.Forms.Keys.Control ) == System.Windows.Forms.Keys.Control )
        {
          delta = 10;
        }
        if ( ( e.Modifiers & System.Windows.Forms.Keys.Shift ) == System.Windows.Forms.Keys.Shift )
        {
          if ( m_CurrentSectionInfo != null )
          {
            m_CurrentSectionInfo.Position.Y += delta;
            UpdateStatus();
            Invalidate();
            e.Handled = true;
            Project.Modified = true;
            return;
          }
          if ( m_CurrentObjectInfo != null )
          {
            m_CurrentObjectInfo.Position.Y += delta;
            UpdateStatus();
            Invalidate();
            e.Handled = true;
            Project.Modified = true;
            return;
          }
        }
        System.Drawing.Point scrollPos = Project.MainForm.PanelView.AutoScrollPosition;
        scrollPos.X = -scrollPos.X;
        scrollPos.Y = -scrollPos.Y;
        if ( scrollPos.Y >= Project.MainForm.PanelView.VerticalScroll.Maximum - 32 )
        {
          scrollPos.Y = Project.MainForm.PanelView.VerticalScroll.Maximum;
        }
        else
        {
          scrollPos.Y += 32;
        }
        Project.MainForm.PanelView.AutoScrollPosition = scrollPos;
        e.Handled = true;
        return;
      }
      else if ( e.KeyCode == Keys.Space )
      {
        if ( !m_DragLayer )
        {
          m_DragLayer = true;
          Project.MainForm.PanelView.Cursor = System.Windows.Forms.Cursors.Hand;
          e.Handled = true;
          return;
        }
      }
      base.OnKeyDown( e );
    }



    public override void OnKeyUp( KeyEventArgs e )
    {
      if ( e.KeyCode == Keys.Space )
      {
        if ( m_DragLayer )
        {
          Project.MainForm.PanelView.Cursor = System.Windows.Forms.Cursors.Default;
          m_DragLayer = false;
          e.Handled = true;
        }
      }
      base.OnKeyUp( e );
    }



    public override void SaveToExternalFile()
    {
      if ( Filename.Length == 0 )
      {
        System.Windows.Forms.SaveFileDialog  saveDlg = new System.Windows.Forms.SaveFileDialog();

        saveDlg.Filter = "Map Files|*.dat|All Files|*.*";
        if ( saveDlg.ShowDialog() != System.Windows.Forms.DialogResult.OK )
        {
          return;
        }
        Filename = GR.Path.RelativePathTo( Project.BasePath, true, saveDlg.FileName, false );
      }

      GR.IO.FileChunk   chunkMapInfo = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.LAYERED_MAP );

      chunkMapInfo.AppendU32( 1 );
      chunkMapInfo.AppendString( Name );

      GR.Memory.ByteBuffer      completeMapData = chunkMapInfo.ToBuffer();

      foreach ( KeyValuePair<string,string> script in m_Scripts )
      {
        GR.IO.FileChunk   chunkScript = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.SCRIPT );
        chunkScript.AppendString( script.Key );
        chunkScript.AppendString( script.Value );

        completeMapData.Append( chunkScript.ToBuffer() );
      }

      foreach ( List<MapContent.Region> regionList in m_Regions.Values )
      {
        foreach ( MapContent.Region region in regionList )
        {
          GR.IO.FileChunk chunkRegion = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.MAP_REGION );

          chunkRegion.AppendI32( region.Rect.X );
          chunkRegion.AppendI32( region.Rect.Y );
          chunkRegion.AppendI32( region.Rect.Width );
          chunkRegion.AppendI32( region.Rect.Height );

          completeMapData.Append( chunkRegion.ToBuffer() );
        }
      }
      foreach ( var triggerPair in m_Triggers )
      {
        GR.IO.FileChunk chunkTrigger = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.MAP_TRIGGER );

        MapContent.Trigger trigger = triggerPair.Value;

        chunkTrigger.AppendI32( trigger.ID );
        chunkTrigger.AppendI32( trigger.Rect.X );
        chunkTrigger.AppendI32( trigger.Rect.Y );
        chunkTrigger.AppendI32( trigger.Rect.Width );
        chunkTrigger.AppendI32( trigger.Rect.Height );

        chunkTrigger.AppendI32( (int)trigger.TriggerType );
        chunkTrigger.AppendU32( (uint)trigger.TriggerFlags );
        chunkTrigger.AppendString( "" );//trigger.EnterScript );
        chunkTrigger.AppendString( "" );//trigger.LeaveScript );
        chunkTrigger.AppendI32( trigger.ExtraDataID );

        completeMapData.Append( chunkTrigger.ToBuffer() );
      }

      foreach ( var pathPair in m_MovementPaths )
      {
        GR.IO.FileChunk chunkPath = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.MAP_MOVEMENT_PATH );

        var path = pathPair.Value;

        chunkPath.AppendString( pathPair.Key );

        chunkPath.AppendI32( path.Steps.Count );
        foreach ( var step in path.Steps )
        {
          chunkPath.AppendF32( step.FrameLength );
          chunkPath.AppendI32( (int)step.Type );
          chunkPath.AppendF32( step.StartPos.X );
          chunkPath.AppendF32( step.StartPos.Y );
          chunkPath.AppendF32( step.StartPos.Z );
          chunkPath.AppendF32( step.EndPos.X );
          chunkPath.AppendF32( step.EndPos.Y );
          chunkPath.AppendF32( step.EndPos.Z );
        }
        completeMapData.Append( chunkPath.ToBuffer() );
      }
      foreach ( KeyValuePair<int,MapContent.ExtraData> extraDataPair in m_ExtraData )
      {
        GR.IO.FileChunk chunkExtraData = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.MAP_EXTRADATA );

        MapContent.ExtraData extraData = extraDataPair.Value;

        chunkExtraData.AppendI32( extraData.ID );
        chunkExtraData.AppendU32( (uint)extraData.ExtraDataType );
        chunkExtraData.AppendI32( extraData.Param1 );
        chunkExtraData.AppendI32( extraData.Param2 );
        chunkExtraData.AppendI32( extraData.Param3 );
        chunkExtraData.AppendI32( extraData.Param4 );
        chunkExtraData.AppendString( extraData.Param );
        completeMapData.Append( chunkExtraData.ToBuffer() );
      }


      foreach ( Layers.Layerbase layer in m_Layers )
      {
        if ( layer is Layers.TileLayer )
        {
          Layers.TileLayer         tileLayer = (Layers.TileLayer)layer;
          GR.IO.FileChunk   chunkMapLayer = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.LAYER_TILES );

          chunkMapLayer.AppendString( layer.Name );
          chunkMapLayer.AppendU32( (uint)layer.Type );
          chunkMapLayer.AppendString( tileLayer.Tileset );
          chunkMapLayer.AppendU32( (uint)tileLayer.TileSpacingX );
          chunkMapLayer.AppendU32( (uint)tileLayer.TileSpacingY );
          chunkMapLayer.AppendU32( (uint)layer.Width );
          chunkMapLayer.AppendU32( (uint)layer.Height );
          chunkMapLayer.Append( layer.Data() );
          chunkMapLayer.AppendU8( layer.RelativeSpeed ? (byte)1 : (byte)0 );
          chunkMapLayer.AppendU8( (byte)( layer.Visible ? 1 : 0 ) );
          chunkMapLayer.AppendI32( layer.Offset.X );
          chunkMapLayer.AppendI32( layer.Offset.Y );
          chunkMapLayer.AppendF32( layer.Rotation );
          chunkMapLayer.AppendI32( layer.RotationOffset.X );
          chunkMapLayer.AppendI32( layer.RotationOffset.Y );
          chunkMapLayer.AppendU8( layer.Colorkeyed ? (byte)1 : (byte)0 );
          chunkMapLayer.AppendU32( layer.ColorKey );
          chunkMapLayer.AppendU8( layer.Tinted ? (byte)1 : (byte)0 );
          chunkMapLayer.AppendU32( layer.TintColor );
          chunkMapLayer.AppendU32( (uint)layer.Visibility );
          completeMapData.Append( chunkMapLayer.ToBuffer() );
        }
        else if ( layer is Layers.FlagLayer )
        {
          Layers.FlagLayer         flagLayer = (Layers.FlagLayer)layer;
          GR.IO.FileChunk   chunkMapLayer = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.LAYER_FLAGS );

          chunkMapLayer.AppendString( layer.Name );
          chunkMapLayer.AppendU32( (uint)layer.Type );
          chunkMapLayer.AppendU32( (uint)flagLayer.TileSpacingX );
          chunkMapLayer.AppendU32( (uint)flagLayer.TileSpacingY );
          chunkMapLayer.AppendU32( (uint)layer.Width );
          chunkMapLayer.AppendU32( (uint)layer.Height );
          chunkMapLayer.Append( layer.Data() );
          chunkMapLayer.AppendU8( layer.RelativeSpeed ? (byte)1 : (byte)0 );
          chunkMapLayer.AppendU8( (byte)( layer.Visible ? 1 : 0 ) );
          chunkMapLayer.AppendI32( layer.Offset.X );
          chunkMapLayer.AppendI32( layer.Offset.Y );
          chunkMapLayer.AppendF32( layer.Rotation );
          chunkMapLayer.AppendI32( layer.RotationOffset.X );
          chunkMapLayer.AppendI32( layer.RotationOffset.Y );
          chunkMapLayer.AppendU8( layer.Colorkeyed ? (byte)1 : (byte)0 );
          chunkMapLayer.AppendU32( layer.ColorKey );
          chunkMapLayer.AppendU8( layer.Tinted ? (byte)1 : (byte)0 );
          chunkMapLayer.AppendU32( layer.TintColor );
          completeMapData.Append( chunkMapLayer.ToBuffer() );
        }
        else if ( layer is Layers.SectionedLayer )
        {
          Layers.SectionedLayer    sectionedLayer = (Layers.SectionedLayer)layer;
          GR.IO.FileChunk   chunkMapLayer = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.LAYER_FREE_SECTION );

          GR.IO.FileChunk   chunkMapLayerInfo = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.LAYER_INFO );
          GR.IO.FileChunk   chunkMapLayerData = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.LAYER_DATA );

          chunkMapLayerInfo.AppendString( layer.Name );
          chunkMapLayerInfo.AppendU32( (uint)layer.Type );
          chunkMapLayerInfo.AppendU32( (uint)layer.Width );
          chunkMapLayerInfo.AppendU32( (uint)layer.Height );
          chunkMapLayerInfo.AppendU8( layer.RelativeSpeed ? (byte)1 : (byte)0 );
          chunkMapLayerInfo.AppendU8( (byte)( layer.Visible ? 1 : 0 ) );
          chunkMapLayerInfo.AppendI32( layer.Offset.X );
          chunkMapLayerInfo.AppendI32( layer.Offset.Y );
          chunkMapLayerInfo.AppendF32( layer.Rotation );
          chunkMapLayerInfo.AppendI32( layer.RotationOffset.X );
          chunkMapLayerInfo.AppendI32( layer.RotationOffset.Y );
          chunkMapLayerInfo.AppendU8( layer.Colorkeyed ? (byte)1 : (byte)0 );
          chunkMapLayerInfo.AppendU32( layer.ColorKey );
          chunkMapLayerInfo.AppendU8( layer.Tinted ? (byte)1 : (byte)0 );
          chunkMapLayerInfo.AppendU32( layer.TintColor );
          chunkMapLayerInfo.AppendU32( (uint)layer.Visibility );

          chunkMapLayer.Append( chunkMapLayerInfo.ToBuffer() );

          var  data = layer.Data();
          chunkMapLayerData.AppendU32( data.Length );
          chunkMapLayerData.Append( data );

          chunkMapLayer.Append( chunkMapLayerData.ToBuffer() );

          completeMapData.Append( chunkMapLayer.ToBuffer() );
        }
        if ( layer is Layers.ObjectLayer )
        {
          Layers.ObjectLayer objLayer = (Layers.ObjectLayer)layer;

          GR.IO.FileChunk chunkLayerObjects = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.LAYER_OBJECTS );
          foreach ( KeyValuePair<GR.Math.Point, List<Layers.ObjectLayer.ObjectInfo>> pair in objLayer.Objects )
          {
            foreach ( Layers.ObjectLayer.ObjectInfo obj in pair.Value )
            {
              GR.IO.FileChunk chunkObject = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.LAYER_OBJECT );

              chunkObject.AppendString( obj.Template );
              chunkObject.AppendI32( obj.Position.X );
              chunkObject.AppendI32( obj.Position.Y );
              chunkObject.AppendU32( (uint)obj.Flags );
              chunkObject.AppendF32( obj.Angle );
              chunkObject.AppendF32( obj.ScaleX );
              chunkObject.AppendF32( obj.ScaleY );
              chunkObject.AppendU32( (uint)obj.ExtraDataID );
              chunkObject.AppendU32( (uint)obj.ID );

              // TODO - Start-Parameter?
              chunkLayerObjects.Append( chunkObject.ToBuffer() );
            }
          }
          completeMapData.Append( chunkLayerObjects.ToBuffer() );
        }
      }

      string fullPath = System.IO.Path.Combine( Project.BasePath, Filename );

      System.IO.File.WriteAllBytes( fullPath, completeMapData.Data() );
    }



    public override bool LoadFromExternalFile()
    {
      m_Scripts.Clear();
      if ( string.IsNullOrEmpty( Filename ) )
      {
        return false;
      }
      string fullPath = GR.Path.Append( Project.BasePath, Filename );

      GR.Collections.Set<int>     usedExtraDatas = new GR.Collections.Set<int>();

      try
      {
        byte[] fileData = System.IO.File.ReadAllBytes( fullPath );

        GR.Memory.ByteBuffer    buffer = new GR.Memory.ByteBuffer( fileData );

        GR.IO.FileChunk         chunk = new GR.IO.FileChunk();

        GR.IO.BinaryReader      binReader = new GR.IO.BinaryReader( buffer.MemoryStream() );

        while ( chunk.ReadFromStream( binReader ) )
        {
          System.IO.MemoryStream    memIn = chunk.MemoryStream();
          GR.IO.BinaryReader        binIn = new GR.IO.BinaryReader( memIn );
          switch ( (AssetStudio.FileChunks)chunk.Type )
          {
            case FileChunks.SCRIPT:
              {
                string  scriptName = binIn.ReadString();
                string  script = binIn.ReadString();

                m_Scripts[scriptName] = script;
              }
              break;
            case FileChunks.MAP_REGION:
              {
                MapContent.Region region = new AssetStudio.Assets.MapContent.Region();
                region.Rect.X = binIn.ReadInt32();
                region.Rect.Y = binIn.ReadInt32();
                region.Rect.Width = binIn.ReadInt32();
                region.Rect.Height = binIn.ReadInt32();

                AddRegion( region );
              }
              break;
            case FileChunks.MAP_TRIGGER:
              {
                MapContent.Trigger trigger = new AssetStudio.Assets.MapContent.Trigger();

                trigger.ID = binIn.ReadInt32();
                trigger.Rect.X = binIn.ReadInt32();
                trigger.Rect.Y = binIn.ReadInt32();
                trigger.Rect.Width = binIn.ReadInt32();
                trigger.Rect.Height = binIn.ReadInt32();

                trigger.TriggerType = (AssetStudio.Assets.MapContent.Trigger.Type)binIn.ReadUInt32();
                trigger.TriggerFlags = (AssetStudio.Assets.MapContent.Trigger.Flags)binIn.ReadUInt32();
                binIn.ReadString();
                binIn.ReadString();
                //trigger.EnterScript = binIn.ReadString();
                //trigger.LeaveScript = binIn.ReadString();
                trigger.ExtraDataID = binIn.ReadInt32();

                AddTrigger( trigger );
              }
              break;
            case FileChunks.MAP_MOVEMENT_PATH:
              {
                var path = new  MovementPath();

                path.Name = binIn.ReadString();

                int   numSteps = binIn.ReadInt32();

                for ( int i = 0; i < numSteps; ++i )
                {
                  var step = new MovementPath.Step();

                  step.FrameLength = binIn.ReadF32();
                  step.Type = (MovementPath.Type)binIn.ReadInt32();
                  step.StartPos.X = binIn.ReadF32();
                  step.StartPos.Y = binIn.ReadF32();
                  step.StartPos.Z = binIn.ReadF32();
                  step.EndPos.X = binIn.ReadF32();
                  step.EndPos.Y = binIn.ReadF32();
                  step.EndPos.Z = binIn.ReadF32();

                  path.Steps.Add( step );
                }
                m_MovementPaths.Add( path.Name, path );
              }
              break;
            case FileChunks.MAP_EXTRADATA:
              {
                MapContent.ExtraData extraData = new AssetStudio.Assets.MapContent.ExtraData();

                extraData.ID = binIn.ReadInt32();
                extraData.ExtraDataType = (AssetStudio.Assets.MapContent.ExtraData.Type)binIn.ReadUInt32();
                extraData.Param1 = binIn.ReadInt32();
                extraData.Param2 = binIn.ReadInt32();
                extraData.Param3 = binIn.ReadInt32();
                extraData.Param4 = binIn.ReadInt32();
                extraData.Param = binIn.ReadString();

                m_ExtraData[extraData.ID] = extraData;
              }
              break;
            case AssetStudio.FileChunks.LAYERED_MAP:
              // Map-Info
              {
                UInt32    version = binIn.ReadUInt32();
                Name = binIn.ReadString();
              }
              break;
            case AssetStudio.FileChunks.LAYER_TILES:
              // Layer
              {
                Layers.TileLayer layer     = new Layers.TileLayer();

                layer.Name      = binIn.ReadString();
                layer.Type = (Layers.LayerType)binIn.ReadUInt32();
                layer.Tileset = binIn.ReadString();
                layer.TileSpacingX = binIn.ReadInt32();
                layer.TileSpacingY = binIn.ReadInt32();
                int     Width   = binIn.ReadInt32();
                int     Height  = binIn.ReadInt32();

                layer.Resize( Width / layer.TileSpacingX, Height / layer.TileSpacingY );

                GR.Memory.ByteBuffer    layerData = new GR.Memory.ByteBuffer();

                binIn.ReadBlock( layerData, (uint)( layer.LogicalWidth * layer.LogicalHeight * sizeof( UInt16 ) ) );

                layer.FromData( layerData );

                layer.RelativeSpeed = ( binIn.ReadUInt8() != 0 );
                layer.Visible = ( binIn.ReadUInt8() != 0 );

                layer.Offset.X = binIn.ReadInt32();
                layer.Offset.Y = binIn.ReadInt32();
                layer.Rotation = binIn.ReadF32();
                layer.RotationOffset.X = binIn.ReadInt32();
                layer.RotationOffset.Y = binIn.ReadInt32();
                layer.Colorkeyed  = ( binIn.ReadUInt8() != 0 );
                layer.ColorKey    = binIn.ReadUInt32();
                layer.Tinted      = ( binIn.ReadUInt8() != 0 );
                layer.TintColor   = binIn.ReadUInt32();
                layer.Visibility = (Layers.LayerVisibility)binIn.ReadUInt32();

                m_Layers.Add( layer );
              }
              break;
            case AssetStudio.FileChunks.LAYER_FLAGS:
              // Layer
              {
                Layers.FlagLayer layer     = new Layers.FlagLayer();

                layer.Name = binIn.ReadString();
                layer.Type = (Layers.LayerType)binIn.ReadUInt32();
                layer.TileSpacingX = binIn.ReadInt32();
                layer.TileSpacingY = binIn.ReadInt32();
                int     Width   = binIn.ReadInt32();
                int     Height  = binIn.ReadInt32();

                layer.Resize( Width / layer.TileSpacingX, Height / layer.TileSpacingY );

                GR.Memory.ByteBuffer    layerData = new GR.Memory.ByteBuffer();

                binIn.ReadBlock( layerData, (uint)( layer.LogicalWidth * layer.LogicalHeight * sizeof( UInt32 ) ) );

                layer.FromData( layerData );

                layer.RelativeSpeed = ( binIn.ReadUInt8() != 0 );
                layer.Visible = ( binIn.ReadUInt8() != 0 );

                layer.Offset.X = binIn.ReadInt32();
                layer.Offset.Y = binIn.ReadInt32();
                layer.Rotation = binIn.ReadF32();
                layer.RotationOffset.X = binIn.ReadInt32();
                layer.RotationOffset.Y = binIn.ReadInt32();
                layer.Colorkeyed = ( binIn.ReadUInt8() != 0 );
                layer.ColorKey = binIn.ReadUInt32();
                layer.Tinted = ( binIn.ReadUInt8() != 0 );
                layer.TintColor = binIn.ReadUInt32();

                m_Layers.Add( layer );
              }
              break;
            case AssetStudio.FileChunks.LAYER_FREE_SECTION:
              // Layer
              {
                Layers.SectionedLayer layer     = new Layers.SectionedLayer();
                m_Layers.Add( layer );

                GR.IO.FileChunk    objLayerSubChunk = new GR.IO.FileChunk();

                System.IO.MemoryStream    memIn2 = chunk.MemoryStream();
                GR.IO.BinaryReader        binIn2 = new GR.IO.BinaryReader( memIn2 );

                while ( objLayerSubChunk.ReadFromStream( binIn2 ) )
                {
                  System.IO.MemoryStream memInObjLayer = objLayerSubChunk.MemoryStream();
                  GR.IO.BinaryReader      binInSubChunk = new GR.IO.BinaryReader( memInObjLayer );

                  switch ( (AssetStudio.FileChunks)objLayerSubChunk.Type )
                  {
                    case AssetStudio.FileChunks.LAYER_INFO:
                      {
                        layer.Name = binInSubChunk.ReadString();
                        layer.Type = (Layers.LayerType)binInSubChunk.ReadUInt32();
                        int     Width   = binInSubChunk.ReadInt32();
                        int     Height  = binInSubChunk.ReadInt32();
                        layer.RelativeSpeed = ( binInSubChunk.ReadUInt8() != 0 );
                        layer.Visible = ( binInSubChunk.ReadUInt8() != 0 );
                        layer.Offset.X = binInSubChunk.ReadInt32();
                        layer.Offset.Y = binInSubChunk.ReadInt32();
                        layer.Rotation = binInSubChunk.ReadF32();
                        layer.RotationOffset.X = binInSubChunk.ReadInt32();
                        layer.RotationOffset.Y = binInSubChunk.ReadInt32();
                        layer.Colorkeyed = ( binInSubChunk.ReadUInt8() != 0 );
                        layer.ColorKey = binInSubChunk.ReadUInt32();
                        layer.Tinted = ( binInSubChunk.ReadUInt8() != 0 );
                        layer.TintColor = binInSubChunk.ReadUInt32();
                        layer.Visibility = (Layers.LayerVisibility)binIn.ReadUInt32();

                        layer.Resize( Width, Height );
                      }
                      break;
                    case FileChunks.LAYER_DATA:
                      {
                        GR.Memory.ByteBuffer    data = new GR.Memory.ByteBuffer();

                        uint  size = binInSubChunk.ReadUInt32();
                        binInSubChunk.ReadBlock( data, size );

                        layer.FromData( data );
                      }
                      break;
                  }
                }

              }
              break;
            case FileChunks.LAYER_OBJECTS:
              // Objects
              {
                Layers.ObjectLayer objLayer = (Layers.ObjectLayer)m_Layers[m_Layers.Count - 1];

                GR.IO.FileChunk     objLayerSubChunk = new GR.IO.FileChunk();

                while ( objLayerSubChunk.ReadFromStream( binIn ) )
                {
                  System.IO.MemoryStream memInObjLayer = objLayerSubChunk.MemoryStream();
                  GR.IO.BinaryReader      binInObjLayer = new GR.IO.BinaryReader( memInObjLayer );

                  switch ( (AssetStudio.FileChunks)objLayerSubChunk.Type )
                  {
                    case AssetStudio.FileChunks.LAYER_OBJECT:
                      {
                        string template = binInObjLayer.ReadString();
                        int posX        = binInObjLayer.ReadInt32();
                        int posY        = binInObjLayer.ReadInt32();
                        m_CurrentObjectInfo = objLayer.AddObject( template, posX, posY );
                        m_CurrentObjectInfo.Flags = (Layers.ObjectLayer.ObjectInfo.ObjectInfoFlags)binInObjLayer.ReadUInt32();

                        m_CurrentObjectInfo.Angle = binInObjLayer.ReadF32();
                        m_CurrentObjectInfo.ScaleX = binInObjLayer.ReadF32();
                        m_CurrentObjectInfo.ScaleY = binInObjLayer.ReadF32();
                        m_CurrentObjectInfo.ExtraDataID = (int)binInObjLayer.ReadUInt32();
                        m_CurrentObjectInfo.ID      = (int)binInObjLayer.ReadUInt32();

                        if ( m_CurrentObjectInfo.ExtraDataID != 0 )
                        {
                          if ( usedExtraDatas.ContainsValue( m_CurrentObjectInfo.ExtraDataID ) )
                          {
                            Debug.Log( "Reused Extradata " + m_CurrentObjectInfo.ExtraDataID );
                          }
                          else
                          {
                            usedExtraDatas.Add( m_CurrentObjectInfo.ExtraDataID );
                          }
                        }
                      }
                      break;
                  }
                }
              }
              break;
          }
        }
        return true;
      }
      catch ( System.IO.IOException )
      {
        return false;
      }
    }



    public void ToolStripButtonPushed( ToolStripEffect Effect )
    {
      switch ( Effect )
      {
        case ToolStripEffect.MODE_SET:
        case ToolStripEffect.MODE_BRUSH:
        case ToolStripEffect.MODE_OBJECTS:
          m_Mode = Effect;
          UpdateStatus();
          if ( m_Mode != ToolStripEffect.MODE_SET )
          {
            m_DragPoints.Clear();
            m_DraggingPoint = null;
          }
          break;
        case ToolStripEffect.LAYER_OBJECTS:
          if ( ( m_CurrentLayer != -1 )
          &&   ( m_Layers[m_CurrentLayer] is Layers.ObjectLayer ) )
          {
            FormLayerObjects    layerObjects = new FormLayerObjects( this, (Layers.ObjectLayer)m_Layers[m_CurrentLayer], Project );

            layerObjects.ShowDialog();
          }
          break;
        case ToolStripEffect.LAYER_OBJECT:
          if ( ( m_CurrentLayer != -1 )
          &&   ( m_CurrentObjectInfo != null )
          &&   ( m_Layers[m_CurrentLayer] is Layers.ObjectLayer ) )
          {
            FormLayerObjects    layerObjects = new FormLayerObjects( this, (Layers.ObjectLayer)m_Layers[m_CurrentLayer], Project, m_CurrentObjectInfo );

            layerObjects.ShowDialog();
          }
          break;
        case ToolStripEffect.MAP_SCRIPTS:
          {
            FormMapScript  mapScripts = new FormMapScript( m_Scripts, Project );
            mapScripts.ShowDialog();
          }
          break;
        case ToolStripEffect.MAP_REGIONS:
          {
            FormLayerRegions  formRegions = new FormLayerRegions( this, Project );
            formRegions.ShowDialog();
          }
          break;
        case ToolStripEffect.MAP_TRIGGER:
          {
            FormMapTrigger  formTrigger = new FormMapTrigger( this, Project );
            formTrigger.ShowDialog();
          }
          break;
        case ToolStripEffect.MAP_SNAP_OBJECTS:
          m_SnapObjects = !m_SnapObjects;
          break;
        case ToolStripEffect.MAP_PATHS:
          {
            var formPaths = new FormMapPaths( this, Project );
            formPaths.ShowDialog();
          }
          break;
      }
    }



    public void AddRegion( MapContent.Region Region )
    {
      GR.Math.Point regionGrid = new GR.Math.Point( Region.Rect.X / 1024, Region.Rect.Y / 1024 );
      if ( !m_Regions.ContainsKey( regionGrid ) )
      {
        m_Regions[regionGrid] = new List<AssetStudio.Assets.MapContent.Region>();
      }
      m_Regions[regionGrid].Add( Region );
    }



    public int AddTrigger( MapContent.Trigger Trigger )
    {
      int     triggerID = 1;
      while ( m_Triggers.ContainsKey( triggerID ) )
      {
        ++triggerID;
      }
      Trigger.ID = triggerID;
      m_Triggers[triggerID] = Trigger;

      return triggerID;
    }



    public void RemoveRegion( MapContent.Region Region )
    {
      GR.Math.Point regionGrid = new GR.Math.Point( Region.Rect.X / 1024, Region.Rect.Y / 1024 );
      if ( !m_Regions.ContainsKey( regionGrid ) )
      {
        return;
      }
      m_Regions[regionGrid].Remove( Region );
      if ( m_Regions[regionGrid].Count == 0 )
      {
        m_Regions.Remove( regionGrid );
      }
    }



    public void RemoveTrigger( MapContent.Trigger Trigger )
    {
      if ( !m_Triggers.ContainsKey( Trigger.ID ) )
      {
        return;
      }
      m_Triggers.Remove( Trigger.ID );
    }



    public int CreateExtraData()
    {
      int     freeID = 1;

      while ( m_ExtraData.ContainsKey( freeID ) )
      {
        ++freeID;
      }
      m_ExtraData[freeID] = new AssetStudio.Assets.MapContent.ExtraData();
      m_ExtraData[freeID].ID = freeID;
      return freeID;
    }



    public void RemoveExtraData( int ExtraDataID )
    {
      if ( m_ExtraData.ContainsKey( ExtraDataID ) )
      {
        m_ExtraData.Remove( ExtraDataID );
      }
    }



    private void CurrentTileChanged()
    {
      Project.MainForm.TileSetBrowser.SelectTile( m_CurrentTile );
    }



    internal void ExportDataToCSVInClipboard()
    {
      StringBuilder   sb = new StringBuilder();

      foreach ( var layer in m_Layers )
      {
        if ( layer.Type == Layers.LayerType.TILES )
        {
          Layers.TileLayer    tileLayer = (Layers.TileLayer)layer;

          sb.Append( "// " );
          sb.AppendLine( tileLayer.Name );
          for ( int j = 0; j < tileLayer.LogicalHeight; ++j )
          {
            for ( int i = 0; i < tileLayer.LogicalWidth; ++i )
            {
              sb.Append( tileLayer[i, j] );
              if ( i + 1 < tileLayer.LogicalWidth )
              {
                sb.Append( ',' );
              }
            }
            sb.AppendLine();
          }
        }
      }
      System.Windows.Forms.Clipboard.SetText( sb.ToString() );
    }



    internal void ExportDataToTypescriptInClipboard()
    {
      StringBuilder   sb = new StringBuilder();

      foreach ( var layer in m_Layers )
      {
        if ( layer.Type == Layers.LayerType.TILES )
        {
          Layers.TileLayer    tileLayer = (Layers.TileLayer)layer;

          sb.Append( "// " );
          sb.AppendLine( this.Name + "_" + tileLayer.Name );

          sb.AppendLine( "this.levels.push( new LevelInfo( \"" + this.Name + "\", false," );
          sb.Append( "[ " );
          for ( int j = 0; j < tileLayer.LogicalHeight; ++j )
          {
            for ( int i = 0; i < tileLayer.LogicalWidth; ++i )
            {
              sb.Append( tileLayer[i, j] );
              if ( ( j + 1 < tileLayer.LogicalHeight )
              ||   ( i + 1 < tileLayer.LogicalWidth ) )
              {
                sb.Append( ',' );
              }
            }
            sb.AppendLine();
          }
          sb.AppendLine( "] ) );" );
        }
      }
      System.Windows.Forms.Clipboard.SetText( sb.ToString() );
    }



    public override void Cloned( Item TargetItem )
    {
      // clone map file
      string  myFilename = GR.Path.Append( Project.BasePath, Filename );
      string  clonedMapFile = AssetProject.ProposeClonedAssetName( myFilename );
      System.IO.File.Copy( myFilename, clonedMapFile, true );

      ( (LayeredTileMap) TargetItem ).Filename = GR.Path.GetFilename( clonedMapFile );
    }



  }
}
