using System;
using System.Collections.Generic;
using System.Text;
using AssetStudio;

namespace Layers
{
  public class SectionedLayer : ObjectLayer
  {
    private int         m_Width = 0;
    private int         m_Height = 0;

    private Xtreme.XMMatrix m_ViewMatrix = new Xtreme.XMMatrix();
    private Xtreme.XMMatrix m_ProjMatrix = new Xtreme.XMMatrix();

    private GR.Collections.Map<GR.Math.Point, System.Collections.Generic.List<ObjectInfo>> m_Sections = new GR.Collections.Map<GR.Math.Point, List<ObjectInfo>>();



    public SectionedLayer()
    {
      Type = LayerType.FREE_SECTION;
    }



    public override GR.Memory.ByteBuffer Data()
    {
      GR.IO.FileChunk chunkInfos = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.MAP_SECTION_INFOS );

      foreach ( var sections in m_Sections.Values )
      {
        foreach ( var section in sections )
        {
          GR.IO.FileChunk chunkInfo = new GR.IO.FileChunk( (ushort)AssetStudio.FileChunks.MAP_SECTION_INFO );

          chunkInfo.AppendString( section.Template );
          chunkInfo.AppendI32( section.Position.X );
          chunkInfo.AppendI32( section.Position.Y );
          chunkInfo.AppendU32( (uint)section.Flags );
          chunkInfo.AppendF32( section.Angle );
          chunkInfo.AppendF32( section.ScaleX );
          chunkInfo.AppendF32( section.ScaleY );

          chunkInfos.Append( chunkInfo.ToBuffer() );
        }
      }

      return chunkInfos.ToBuffer();
    }



    public override bool FromData( GR.Memory.ByteBuffer Data )
    {
      var inStream = Data.MemoryStream();
      var inReader = new GR.IO.BinaryReader( inStream );

      GR.IO.FileChunk chunk = new GR.IO.FileChunk();


      while ( chunk.ReadFromStream( inReader ) )
      {
        switch ( (AssetStudio.FileChunks)chunk.Type )
        {
          case FileChunks.MAP_SECTION_INFOS:
            {
              System.IO.MemoryStream  subStream = chunk.MemoryStream();
              GR.IO.BinaryReader      subReader = new GR.IO.BinaryReader( subStream );
              GR.IO.FileChunk         subChunk = new GR.IO.FileChunk();

              while ( subChunk.ReadFromStream( subReader ) )
              {
                var subData = subChunk.MemoryReader();
                switch ( (AssetStudio.FileChunks)subChunk.Type )
                {
                  case FileChunks.MAP_SECTION_INFO:
                    {
                      string    template = subData.ReadString();
                      int       x = subData.ReadInt32();
                      int       y = subData.ReadInt32();

                      var info = AddSection( template, x, y );

                      info.Flags = (ObjectInfo.ObjectInfoFlags)subData.ReadUInt32();
                      info.Angle = subData.ReadF32();
                      info.ScaleX = subData.ReadF32();
                      info.ScaleY = subData.ReadF32();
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



    public override int Height
    {
      get
      {
        return m_Height;
      }
    }

    public override int Width
    {
      get
      {
        return m_Width;
      }
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      if ( elementAsset.Attribute( "Type" ) != "FreeSection" )
      {
        return false;
      }
      m_Width = GR.Convert.ToI32( elementAsset.Attribute( "Width" ) );
      m_Height = GR.Convert.ToI32( elementAsset.Attribute( "Height" ) );
      if ( elementAsset.HasAttribute( "Visible" ) )
      {
        Visible = GR.Convert.ToBoolean( elementAsset.Attribute( "Visible" ) );
      }
      Offset.X = GR.Convert.ToI32( elementAsset.Attribute( "OffsetX" ) );
      Offset.Y = GR.Convert.ToI32( elementAsset.Attribute( "OffsetY" ) );
      float.TryParse( elementAsset.Attribute( "Angle" ), out Rotation );
      return true;
    }



    public override void Resize( int Width, int Height )
    {
      m_Width = Width;
      m_Height = Height;
    }



    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement xmlLayer = new GR.Strings.XMLElement( "Layer" );

      xmlLayer.AddAttribute( "Type", "FreeSection" );
      xmlLayer.AddAttribute( "Width", m_Width.ToString() );
      xmlLayer.AddAttribute( "Height", m_Height.ToString() );
      if ( !Visible )
      {
        xmlLayer.AddAttribute( "Visible", false.ToString() );
      }
      if ( Offset.X != 0 )
      {
        xmlLayer.AddAttribute( "OffsetX", Offset.X.ToString() );
      }
      if ( Offset.Y != 0 )
      {
        xmlLayer.AddAttribute( "OffsetY", Offset.Y.ToString() );
      }
      if ( Rotation != 0.0f )
      {
        xmlLayer.AddAttribute( "Angle", Rotation.ToString() );
      }
      return xmlLayer;
    }



    public ObjectLayer.ObjectInfo SectionAt( int X, int Y, AssetStudio.AssetProject Project )
    {
      GR.Math.Vector mousePos = new GR.Math.Vector( X, Y, 0.0f );

      int x1 = X / SectorWidth - 1;
      int y1 = Y / SectorHeight - 1;
      int x2 = X / SectorWidth + 1;
      int y2 = Y / SectorHeight + 1;

      for ( int x = x1; x <= x2; ++x )
      {
        for ( int y = y1; y <= y2; ++y )
        {
          GR.Math.Point gridPos = new GR.Math.Point( x, y );
          if ( m_Sections.ContainsKey( gridPos ) )
          {
            var objList = m_Sections[gridPos];

            foreach ( ObjectInfo objInfo in objList )
            {
              Xtreme.XMMatrix   matRot = new Xtreme.XMMatrix();
              matRot.RotationZ( objInfo.Angle );
  
              matRot *= new Xtreme.XMMatrix().Translation( objInfo.Position.X, objInfo.Position.Y, 0.0f );
              matRot.Inverse();

              GR.Math.Vector localMousePos = matRot.TransformCoord( mousePos );

              AssetStudio.Assets.ParameterTable objTemplate = (AssetStudio.Assets.ParameterTable)Project.FindAsset( AssetType.PARAMETER_TABLE, objInfo.Template );
              if ( objTemplate != null )
              {
                AssetStudio.Assets.ImageSection image = objTemplate.DisplayImage();

                if ( image != null )
                {
                  if ( ( localMousePos.X >= 0.0f )
                  &&   ( localMousePos.X < objInfo.ScaleX * image.Section.m_Width )
                  &&   ( localMousePos.Y >= 0.0f )
                  &&   ( localMousePos.Y < objInfo.ScaleY * image.Section.m_Height ) )
                  {
                    return objInfo;
                  }
                }
              }
            }
          }
        }
      }
      return null;
    }



    public List<ObjectInfo> GetSectionsInSectorRange( int X1, int Y1, int X2, int Y2 )
    {
      List<ObjectInfo> objList = new List<ObjectInfo>();

      for ( int x = X1; x <= X2; ++x )
      {
        for ( int y = Y1; y <= Y2; ++y )
        {
          GR.Math.Point point = new GR.Math.Point( x, y );

          if ( m_Sections.ContainsKey( point ) )
          {
            objList.AddRange( m_Sections[point] );
          }
        }
      }
      return objList;
    }



    private void DrawSection( RenderContext Context, AssetStudio.Assets.ParameterTable Object, Xtreme.XMMatrix MatrixParent )
    {
      var section = Object.DisplaySection();


      Context.Renderer.SetTexture( 0, section.m_pTexture );

      uint    sectionFlags = section.m_Flags;

      sectionFlags |= (uint)( Xtreme.XMTextureSection.Flags.TSF_CENTERED );

      // Flags
      int   DisplayWidth = section.m_Width;
      int   DisplayHeight = section.m_Height;
      int   DisplayX = 0;
      int   DisplayY = 0;

      if ( ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) == (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 )
      || ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) == (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_90 ) )
      {
        int Temp = DisplayWidth;
        DisplayWidth = DisplayHeight;
        DisplayHeight = Temp;
      }

      if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_HCENTER ) > 0 )
      {
        DisplayX -= DisplayWidth / 2;
      }
      if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_VCENTER ) > 0 )
      {
        DisplayY -= DisplayHeight / 2;
      }
      /*
      if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM ) > 0 )
      {
        DisplayY -= DisplayHeight - 1;
      }
      if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT ) > 0 )
      {
        DisplayX -= DisplayWidth - 1;
      }*/

      float[]   TU = new float[4];
      float[]   TV = new float[4];

      float  tuvOffset = -0.5f;

      TU[0] = TU[2] = (float)( section.m_XOffset + tuvOffset ) / section.m_pTexture.SurfaceWidth;
      TU[1] = TU[3] = (float)( section.m_XOffset + section.m_Width + tuvOffset ) / section.m_pTexture.SurfaceWidth;
      TV[0] = TV[1] = (float)( section.m_YOffset + tuvOffset ) / section.m_pTexture.SurfaceHeight;
      TV[2] = TV[3] = (float)( section.m_YOffset + section.m_Height + tuvOffset ) / section.m_pTexture.SurfaceHeight;

      if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_H_MIRROR ) > 0 )
      {
        float     Temp = TU[0];
        TU[0] = TU[1];
        TU[1] = Temp;

        Temp = TU[2];
        TU[2] = TU[3];
        TU[3] = Temp;
      }
      if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_V_MIRROR ) > 0 )
      {
        float     Temp = TV[0];
        TV[0] = TV[2];
        TV[2] = Temp;

        Temp = TV[1];
        TV[1] = TV[3];
        TV[3] = Temp;
      }

      if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 ) == (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270 )
      {
        float   fTempTU = TU[0];
        float   fTempTV = TV[0];

        TU[0] = TU[2];
        TV[0] = TV[2];
        TU[2] = TU[3];
        TV[2] = TV[3];
        TU[3] = TU[1];
        TV[3] = TV[1];
        TU[1] = fTempTU;
        TV[1] = fTempTV;
      }
      else if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_90 ) > 0 )
      {
        float   fTempTU = TU[0];
        float   fTempTV = TV[0];

        TU[0] = TU[1];
        TV[0] = TV[1];
        TU[1] = TU[3];
        TV[1] = TV[3];
        TU[3] = TU[2];
        TV[3] = TV[2];
        TU[2] = fTempTU;
        TV[2] = fTempTV;
      }
      else if ( ( sectionFlags & (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_180 ) > 0 )
      {
        float     Temp = TU[0];
        TU[0] = TU[3];
        TU[3] = Temp;

        Temp = TV[0];
        TV[0] = TV[3];
        TV[3] = Temp;

        Temp = TU[2];
        TU[2] = TU[1];
        TU[1] = Temp;
        Temp = TV[2];
        TV[2] = TV[1];
        TV[1] = Temp;
      }

      Xtreme.XMMatrix matLocal = new Xtreme.XMMatrix().Translation( DisplayX, DisplayY, 0.0f ) * MatrixParent;

      Context.Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, matLocal );

      GR.Math.Vector    v1 = new GR.Math.Vector( 0.0f, 0.0f, 0.0f );
      GR.Math.Vector    v2 = new GR.Math.Vector( (float)DisplayWidth, 0.0f, 0.0f );
      GR.Math.Vector    v3 = new GR.Math.Vector( 0.0f, (float)DisplayHeight, 0.0f );
      GR.Math.Vector    v4 = new GR.Math.Vector( (float)DisplayWidth, (float)DisplayHeight, 0.0f );

      /*
      if ( AutoOffset )
      {
        v1 -= new GR.Math.Vector( 0.5f, 0.5f, 0.0f );
        v2 -= new GR.Math.Vector( 0.5f, 0.5f, 0.0f );
        v3 -= new GR.Math.Vector( 0.5f, 0.5f, 0.0f );
        v4 -= new GR.Math.Vector( 0.5f, 0.5f, 0.0f );
      }*/
      Context.Renderer.RenderQuad( v1, v2, v3, v4,
                           TU[0], TV[0],
                           TU[1], TV[1],
                           TU[2], TV[2],
                           TU[3], TV[3],
                           0xffffffff );
    }



    private System.Drawing.Rectangle GetTemplateBounds( ObjectInfo Obj, AssetStudio.AssetProject Project )
    {
      AssetStudio.Assets.ParameterTable objTemplate = (AssetStudio.Assets.ParameterTable)Project.FindAsset( AssetType.PARAMETER_TABLE, Obj.Template );
      if ( objTemplate != null )
      {
        if ( objTemplate.Values.ContainsKey( "Animation" ) )
        {
          AssetStudio.Assets.Item sectionItem = Project.FindAsset( AssetType.ANIMATION, objTemplate.Values["Animation"] );
          if ( sectionItem != null )
          {
            AssetStudio.Assets.Animation section = (AssetStudio.Assets.Animation)sectionItem;
            return section.Bounds();
          }
        }
        else if ( objTemplate.Values.ContainsKey( "Image" ) )
        {
          AssetStudio.Assets.Item sectionItem = Project.FindAsset( AssetType.IMAGE_SECTION, objTemplate.Values["Image"] );
          if ( sectionItem != null )
          {
            AssetStudio.Assets.ImageSection section = (AssetStudio.Assets.ImageSection)sectionItem;
            return section.Bounds();
          }
        }
      }
      return new System.Drawing.Rectangle();
    }



    private System.Drawing.RectangleF GetTemplateTrueBounds( ObjectInfo Obj, AssetStudio.AssetProject Project )
    {
      System.Drawing.RectangleF bounds = GetTemplateBounds( Obj, Project );
      bounds.Width *= Obj.ScaleX;
      bounds.Height *= Obj.ScaleY;

      return bounds;
    }



    public void Display( RenderContext Context, Xtreme.XMMatrix MatrixParent, int DisplayOffsetX, int DisplayOffsetY, int DisplayWidth, int DisplayHeight, AssetStudio.AssetProject Project )
    {
      int     x1 = DisplayOffsetX / SectorWidth;
      int     x2 = ( DisplayOffsetX + DisplayWidth ) / SectorWidth;
      int     y1 = DisplayOffsetY / SectorHeight;
      int     y2 = ( DisplayOffsetY + DisplayHeight ) / SectorHeight;

      if ( DisplayOffsetX < 0 )
      {
        --x1;
      }
      if ( DisplayOffsetX + DisplayWidth < 0 )
      {
        --x2;
      }
      if ( DisplayOffsetY < 0 )
      {
        --y1;
      }
      if ( DisplayOffsetY + DisplayHeight < 0 )
      {
        --y2;
      }

      Context.Renderer.SetShader( Xtreme.ShaderType.ST_ALPHA_BLEND_AND_TEST );

      for ( int x = x1; x <= x2; ++x )
      {
        for ( int y = y1; y <= y2; ++y )
        {
          GR.Math.Point   point = new GR.Math.Point( x, y );

          if ( m_Sections.ContainsKey( point ) )
          {
            var  objList = m_Sections[point];

            foreach ( ObjectInfo obj in objList )
            {
              AssetStudio.Assets.ParameterTable objTemplate = (AssetStudio.Assets.ParameterTable)Project.FindAsset( AssetType.PARAMETER_TABLE, obj.Template );
              if ( objTemplate != null )
              {
                AssetStudio.Assets.ImageSection image = objTemplate.DisplayImage();
                if ( image != null )
                {
                  Xtreme.XMMatrix matRot = new Xtreme.XMMatrix();
                  matRot.RotationZ( obj.Angle );

                  matRot *= new Xtreme.XMMatrix().Translation( obj.Position.X - DisplayOffsetX, obj.Position.Y - DisplayOffsetY, 0.0f );

                  Context.Renderer.SetTransform( Xtreme.TransformType.TT_WORLD, matRot );

                  System.Drawing.RectangleF    bounds = GetTemplateTrueBounds( obj, Project );
                  Context.Renderer.RenderTextureSection( new GR.Math.Vector( bounds.X, bounds.Y, 0.0f ),
                                                          new GR.Math.Vector( bounds.X + bounds.Width, bounds.Y, 0.0f ),
                                                          new GR.Math.Vector( bounds.X, bounds.Y + bounds.Height, 0.0f ),
                                                          new GR.Math.Vector( bounds.X + bounds.Width, bounds.Y + bounds.Height, 0.0f ),
                                                          image.Section,
                                                          0xffffffff, 0xffffffff, 0xffffffff, 0xffffffff, uint.MaxValue );
                }
                /*
                Xtreme.XMMatrix matLocal = MatrixParent
                                              * new Xtreme.XMMatrix().Translation( obj.Position.X, obj.Position.Y, 0.0f )
                                              * new Xtreme.XMMatrix().Scaling( obj.ScaleX, obj.ScaleY, 1.0f ) 
                                              * new Xtreme.XMMatrix().RotationZ( obj.Angle );

                DrawSection( Context, objTemplate, matLocal );*/
                //objTemplate.DisplayFlagged( Context, obj.Position.X - DisplayOffsetX, obj.Position.Y - DisplayOffsetY, matLocal );
              }
            }
          }
        }
      }
      
    }



    public ObjectInfo AddSection( string CurrentSection, int X, int Y )
    {
      GR.Math.Point gridPos = CalcGridPos( X, Y );

      ObjectInfo    info = new ObjectInfo();
      info.Template = CurrentSection;
      info.Position.X = X;
      info.Position.Y = Y;
      if ( m_Sections[gridPos] == null )
      {
        m_Sections[gridPos] = new List<ObjectInfo>();
      }
      m_Sections[gridPos].Add( info );
      return info;
    }



    private GR.Math.Point CalcGridPos( int X, int Y )
    {
      GR.Math.Point gridPos = new GR.Math.Point( X / SectorWidth, Y / SectorHeight );
      if ( X < 0 )
      {
        gridPos.X--;
      }
      if ( Y < 0 )
      {
        gridPos.Y--;
      }
      return gridPos;
    }



    public void RemoveSection( ObjectInfo Section )
    {
      GR.Math.Point gridPos = CalcGridPos( Section.Position.X, Section.Position.Y );
      m_Sections[gridPos].Remove( Section );
    }

  }
}
