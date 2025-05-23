using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.Assets
{
  public class Mesh : Item
  {
    private class Constants
    {
      public enum FILE_CHUNK
      {
        INVALID = 0,
        MAGIC_NUMBER = 0xABCD,
        OBJECT_HEAD = 0xA000,
        OBJECT_POSITION = 0xA100,
        VERTEX_LIST = 0xA200,
        FACE_LIST = 0xA300,
        MATERIAL_LIST = 0xA400,
        TEXTURE_LIST = 0xA500,
        FRAME_HEAD = 0xA600,
        JOINT_LIST = 0xA700,
        VERTEX_GROUPS           = 0xA800,
        FACE_GROUPS             = 0xA900,
        SURFACE_LIST            = 0xAA00,
        SURFACE                 = 0xAA01,
        SURFACE_FACE_INDICES    = 0xAA02,

        SURFACE_GROUPS          = 0xAB00,

        FACE_ALPHA              = 0xF000,
        FACE_TEXTURE            = 0xF001,
        FACE_DIFFUSE_RGB        = 0xF002,
        FACE_SPECULAR_RGB       = 0xF003,
        FACE_NORMALS            = 0xF004,
        FACE_MATERIAL           = 0xF005,
        FACE_TEXTURE_UV         = 0xF006,
        FACE_DIFFUSE_ARGB       = 0xF012,
        FACE_SPECULAR_ARGB      = 0xF013,
        END_OF_FILE = 0xFFFF,
      };
    }

    public string                   Filename = "";
    public Xtreme.XMVertexBuffer    VertexBuffer = null;
    public Xtreme.XMLight           Light = null;
    private bool                    TriedToLoad = false;
    private float                   RotationX = 0.0f;
    private float                   RotationY = 0.0f;
    private int                     MouseDownX = 0;
    private int                     MouseDownY = 0;
    private bool                    MouseDown = false;
    private float                   Distance = 5.0f;



    public Mesh()
    {
      m_Type = AssetType.MESH;
      m_DisplayType = AssetDisplayType.ACCELLERATED;
      Light = new Xtreme.XMLight();
      Light.Type      = Xtreme.XMLight.LightType.DIRECTIONAL;
      Light.Position  = new GR.Math.Vector( 1, 1, 1 );
      Light.Direction = new GR.Math.Vector( -1, -1, -1 );
      Light.Ambient   = 0xffc0c0c0;
      Light.Diffuse   = 0xffffffff;
      Light.Specular  = 0xffffffff;
      Light.Range     = 60.0f;
      Light.Attenuation0 = 1.0f;
    }



    public override void Display( RenderContext Context, Xtreme.XMMatrix MatParent )
    {
      if ( ( !TriedToLoad )
      && ( VertexBuffer == null ) )
      {
        TriedToLoad = true;
        ActualLoad( Context.Renderer );
      }
      if ( VertexBuffer != null )
      {
        Xtreme.XMMatrix   matView = new Xtreme.XMMatrix();
        Xtreme.XMMatrix   matProj = new Xtreme.XMMatrix();

        //matView = matView.LookAtLH( new Xtreme.XMVector( 0.0f, 5.0f, 0.0f ), new Xtreme.XMVector( 0, 0, 0 ), new Xtreme.XMVector( 0, 1, 0 ) );
        matView.LookAtLH( new GR.Math.Vector( 0, 0, Distance ), new GR.Math.Vector( 0, 0, 0 ), new GR.Math.Vector( 0, 1, 0 ) );

        Xtreme.XMMatrix   matRotationX = new Xtreme.XMMatrix();
        Xtreme.XMMatrix   matRotationY = new Xtreme.XMMatrix();

        matRotationX.RotationX( RotationX );
        matRotationY.RotationY( RotationY );

        matProj.ProjectionPerspectiveFovLH( 60.0f, 1.0f, 0.01f, 100.0f );

        Context.Renderer.SetTransform( Xtreme.TransformType.TT_VIEW, matRotationX * matRotationY * matView );
        Context.Renderer.SetTransform( Xtreme.TransformType.TT_PROJECTION, matProj );

        Context.Renderer.SetState( Xtreme.RenderState.RS_CLEAR_COLOR, 0xff848284 );
        Context.Renderer.Clear( true, true );

        Context.Renderer.SetLight( 0, Light );
        Context.Renderer.SetState( Xtreme.RenderState.RS_LIGHT, Xtreme.RenderStateValue.RSV_ENABLE, 0 );
        Context.Renderer.SetState( Xtreme.RenderState.RS_LIGHTING, Xtreme.RenderStateValue.RSV_ENABLE );
        Context.Renderer.SetState( Xtreme.RenderState.RS_NORMALIZE_NORMALS, Xtreme.RenderStateValue.RSV_ENABLE );

        Context.Renderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
        Context.Renderer.RenderVertexBuffer( VertexBuffer );
      }
    }

    private bool ActualLoad( Xtreme.XMRenderer Renderer )
    {
      Xtreme.XMMesh Mesh = OpenFileT3D( Filename );
      if ( Mesh == null )
      {
        return false;
      }
      Mesh.CalculateNormals();
      VertexBuffer = Renderer.CreateVertexBuffer( Mesh );
      return VertexBuffer != null;
    }

    public override bool LoadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }

    public override bool UnloadResource( Xtreme.XMRenderer Renderer )
    {
      if ( VertexBuffer != null )
      {
        Renderer.DestroyVertexBuffer( VertexBuffer );
        VertexBuffer = null;
      }
      TriedToLoad = false;
      return true;
    }

    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      Filename = elementAsset.Attribute( "File" );
      return true;
    }

    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlImage = new GR.Strings.XMLElement( "Mesh" );

      xmlImage.AddAttribute( "File", Filename );
      xmlImage.AddAttribute( "Name", Name );

      return xmlImage;
    }

    private Xtreme.XMMesh OpenFileT3D( string Filename )
    {
      if ( Filename.Length == 0 )
      {
        return null;
      }
      try
      {
        Xtreme.XMMesh           mesh = new Xtreme.XMMesh();

        System.IO.FileStream    ioIn = new System.IO.FileStream( System.IO.Path.Combine( Project.BasePath, Filename ), System.IO.FileMode.Open, System.IO.FileAccess.Read );
        GR.IO.BinaryReader      BinReader = new GR.IO.BinaryReader( ioIn );

        UInt16  Magic = BinReader.ReadUInt16();

        if ( Magic != 0xabcd )
        {
          BinReader.Close();
          ioIn.Close();
          return null;
        }
        UInt32  FileSize = BinReader.ReadUInt32();

        UInt32  Version = BinReader.ReadUInt32();
        if ( Version != 2 )
        {
          BinReader.Close();
          ioIn.Close();
          return null;
        }

        GR.IO.FileChunk   Chunk = new GR.IO.FileChunk();

        do
        {
          if ( !Chunk.ReadFromStream( BinReader ) )
          {
            BinReader.Close();
            ioIn.Close();
            return mesh;
          }

          //dh.Log( "Read chunk " + Chunk.Type.ToString( "X4" ) + ", size " + Chunk.Size + " bytes" );

          GR.IO.BinaryReader    MemStream = Chunk.BinaryReader();

          switch ( (Constants.FILE_CHUNK)Chunk.Type )
          {
            case Constants.FILE_CHUNK.END_OF_FILE:
              break;
            case Constants.FILE_CHUNK.OBJECT_HEAD:
              // ein neues Objekt
              //vectTextures.clear();
              break;
            case Constants.FILE_CHUNK.FRAME_HEAD:
              {
                UInt32    FrameIndex  = MemStream.ReadUInt32();
                UInt32    MaxFrames   = MemStream.ReadUInt32();

                string    FrameName = MemStream.ReadString();
              }
              break;
            case Constants.FILE_CHUNK.FACE_GROUPS:
              {
                // Selection Groups
                UInt32 dwGroups = MemStream.ReadUInt32();

                for ( UInt32 i = 0; i < dwGroups; ++i )
                {
                  string FaceGroupName = MemStream.ReadString();

                  UInt32       dwEntries = MemStream.ReadUInt32();

                  for ( UInt32 j = 0; j < dwEntries; ++j )
                  {
                    UInt32  FaceIndex = MemStream.ReadUInt32();
                  }

                  //m_pObject->AddFaceGroup( pGroup->m_strName.c_str(), *pGroup );
                }
              }
              break;
            case Constants.FILE_CHUNK.VERTEX_GROUPS:
              {
                // Selection Groups
                UInt32 dwGroups = MemStream.ReadUInt32();

                for ( UInt32 i = 0; i < dwGroups; ++i )
                {
                  string  VertexGroupName = MemStream.ReadString();

                  UInt32       dwEntries = MemStream.ReadUInt32();

                  for ( UInt32 j = 0; j < dwEntries; ++j )
                  {
                    UInt32  VertexIndex = MemStream.ReadUInt32();
                  }

                  //m_pObject->AddVertexGroup( pGroup->m_strName.c_str(), *pGroup );
                }
              }
              break;
            case Constants.FILE_CHUNK.JOINT_LIST:
              /*
              {
                if ( m_pObject == NULL )
                {
                  // ein Fehler!
                  TRACE( "Joint-List without object\n" );
                  return false;
                }

                // TODO - Joints
                UInt32 dwCount = MemStream.ReadUInt32();

                for ( UInt32 i = 0; i < dwCount; i++ )
                {
                  tJoint      Joint;

                  Joint.m_strName       = MemStream.ReadString();
                  Joint.m_vectOffset.x = MemStream.ReadF32();
                  Joint.m_vectOffset.y = MemStream.ReadF32();
                  Joint.m_vectOffset.z = MemStream.ReadF32();
                  Joint.m_vectRotation.x = MemStream.ReadF32();
                  Joint.m_vectRotation.y = MemStream.ReadF32();
                  Joint.m_vectRotation.z = MemStream.ReadF32();

                  m_pObject->m_vectJoints.push_back( Joint );
                }
              }
               */
              break;
            case Constants.FILE_CHUNK.VERTEX_LIST:
              {
                UInt32      VertexCount = MemStream.ReadUInt32();

                for ( UInt32 i = 0; i < VertexCount; i++ )
                {
                  float X = MemStream.ReadF32(),
                        Y = MemStream.ReadF32(),
                        Z = MemStream.ReadF32();

                  mesh.Vertices.Add( new GR.Math.Vector( X, Y, Z ) );
                }
              }
              break;
            case Constants.FILE_CHUNK.FACE_LIST:
              {
                UInt32  FaceCount = MemStream.ReadUInt32();

                for ( UInt32 dwI = 0; dwI < FaceCount; dwI++ )
                {
                  UInt32 V1 = MemStream.ReadUInt32() - 1;
                  UInt32 V2 = MemStream.ReadUInt32() - 1;
                  UInt32 V3 = MemStream.ReadUInt32() - 1;

                  UInt32 Flags = MemStream.ReadUInt32();

                  mesh.Faces.Add( new Xtreme.XMMesh.Face( (int)V1, (int)V2, (int)V3 ) );
                }
              }
              break;
            case Constants.FILE_CHUNK.FACE_TEXTURE_UV:
              {
                /*
                DWORD   dwFaceNumber = MemStream.ReadUInt32() - 1;

                if ( dwFaceNumber >= m_pObject->m_vectFaces.size() )
                {
                  TRACE( "Texture with invalid face number\n" );
                  return false;
                }

                m_pObject->m_vectFaces[dwFaceNumber].m_fTextureX[0] = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber].m_fTextureY[0] = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber].m_fTextureX[1] = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber].m_fTextureY[1] = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber].m_fTextureX[2] = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber].m_fTextureY[2] = MemStream.ReadF32();
                 */
              }
              break;
            case Constants.FILE_CHUNK.FACE_TEXTURE:
              {
                /*
                if ( m_pObject == NULL )
                {
                  // ein Fehler!
                  TRACE( "Texture without object\n" );
                  return false;
                }

                DWORD   dwFaceNumber = MemStream.ReadUInt32() - 1;

                if ( dwFaceNumber >= m_pObject->m_vectFaces.size() )
                {
                  TRACE( "Texture with invalid face number\n" );
                  return false;
                }

                m_pObject->m_vectFaces[dwFaceNumber].m_fTextureX[0] = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber].m_fTextureY[0] = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber].m_fTextureX[1] = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber].m_fTextureY[1] = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber].m_fTextureX[2] = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber].m_fTextureY[2] = MemStream.ReadF32();

                std::string   strName;
                
                MemStream.ReadString( strName );

                C3ditorTexture *pTex = theSettings.LoadTexture( strName.c_str() );

                C3ditorMaterial *pMat = theSettings.FindMaterial( strName.c_str() );

                if ( !pMat )
                {
                }
                //pObject->m_vectFaces[dwFaceNumber]->m_pMaterial = pMat;
                 */
              }
              break;
            case Constants.FILE_CHUNK.FACE_DIFFUSE_ARGB:
              {
                UInt32 Dummy = MemStream.ReadUInt32();

                mesh.Faces[(int)Dummy - 1].Color[0] = MemStream.ReadUInt32();
                mesh.Faces[(int)Dummy - 1].Color[1] = MemStream.ReadUInt32();
                mesh.Faces[(int)Dummy - 1].Color[2] = MemStream.ReadUInt32();
              }
              break;
            case Constants.FILE_CHUNK.FACE_SPECULAR_ARGB:
              {
                UInt32 Dummy = MemStream.ReadUInt32();

                mesh.Faces[(int)Dummy - 1].Color[0] = MemStream.ReadUInt32();
                mesh.Faces[(int)Dummy - 1].Color[1] = MemStream.ReadUInt32();
                mesh.Faces[(int)Dummy - 1].Color[2] = MemStream.ReadUInt32();
              }
              break;
            case Constants.FILE_CHUNK.FACE_DIFFUSE_RGB:
              {
                /*
                if ( m_pObject == NULL )
                {
                  // ein Fehler!
                  TRACE( "Diffuse without object\n" );
                  return false;
                }

                DWORD   dwFaceNumber = MemStream.ReadUInt32();

                if ( dwFaceNumber > m_pObject->m_vectFaces.size() )
                {
                  TRACE( "Diffuse with invalid face number (%d/%d)\n", dwFaceNumber, m_pObject->m_vectFaces.size() );
                  return false;
                }

                m_pObject->m_vectFaces[dwFaceNumber - 1].m_dwDiffuseColor[0] = 0xff000000
                                                               + ( MemStream.ReadU8() << 16 )
                                                               + ( MemStream.ReadU8() <<  8 )
                                                               +   MemStream.ReadU8();
                m_pObject->m_vectFaces[dwFaceNumber - 1].m_dwDiffuseColor[1] = 0xff000000
                                                               + ( MemStream.ReadU8() << 16 )
                                                               + ( MemStream.ReadU8() <<  8 )
                                                               +   MemStream.ReadU8();
                m_pObject->m_vectFaces[dwFaceNumber - 1].m_dwDiffuseColor[2] = 0xff000000
                                                               + ( MemStream.ReadU8() << 16 )
                                                               + ( MemStream.ReadU8() <<  8 )
                                                               +   MemStream.ReadU8();*/
              }
              break;
            case Constants.FILE_CHUNK.FACE_SPECULAR_RGB:
              {
                /*
                if ( m_pObject == NULL )
                {
                  // ein Fehler!
                  TRACE( "Specular without object\n" );
                  return false;
                }

                DWORD   dwFaceNumber = MemStream.ReadUInt32();

                if ( dwFaceNumber > m_pObject->m_vectFaces.size() )
                {
                  TRACE( "Specular with invalid face number\n" );
                  return false;
                }

                m_pObject->m_vectFaces[dwFaceNumber - 1].m_dwSpecularColor[0] = 0xff000000
                                                               + ( MemStream.ReadU8() << 16 )
                                                               + ( MemStream.ReadU8() <<  8 )
                                                               +   MemStream.ReadU8();
                m_pObject->m_vectFaces[dwFaceNumber - 1].m_dwSpecularColor[1] = 0xff000000
                                                               + ( MemStream.ReadU8() << 16 )
                                                               + ( MemStream.ReadU8() <<  8 )
                                                               +   MemStream.ReadU8();
                m_pObject->m_vectFaces[dwFaceNumber - 1].m_dwSpecularColor[2] = 0xff000000
                                                               + ( MemStream.ReadU8() << 16 )
                                                               + ( MemStream.ReadU8() <<  8 )
                                                               +   MemStream.ReadU8();*/
              }
              break;
            case Constants.FILE_CHUNK.FACE_NORMALS:
              {
                /*
                if ( m_pObject == NULL )
                {
                  // ein Fehler!
                  TRACE( "Normals without object\n" );
                  return false;
                }

                DWORD   dwFaceNumber = MemStream.ReadUInt32();

                if ( dwFaceNumber > m_pObject->m_vectFaces.size() )
                {
                  TRACE( "Normals with invalid face number\n" );
                  return false;
                }

                m_pObject->m_vectFaces[dwFaceNumber - 1].m_vectNormal[0].x = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber - 1].m_vectNormal[0].y = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber - 1].m_vectNormal[0].z = MemStream.ReadF32();

                m_pObject->m_vectFaces[dwFaceNumber - 1].m_vectNormal[1].x = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber - 1].m_vectNormal[1].y = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber - 1].m_vectNormal[1].z = MemStream.ReadF32();

                m_pObject->m_vectFaces[dwFaceNumber - 1].m_vectNormal[2].x = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber - 1].m_vectNormal[2].y = MemStream.ReadF32();
                m_pObject->m_vectFaces[dwFaceNumber - 1].m_vectNormal[2].z = MemStream.ReadF32();
                 */
              }
              break;
            case Constants.FILE_CHUNK.TEXTURE_LIST:
              {
                /*
                // Texturen
                DWORD   dwTextureCount = MemStream.ReadUInt32();

                for ( DWORD i = 0; i < dwTextureCount; i++ )
                {
                  std::string     strLine;
                  
                  MemStream.ReadString( strLine );

                  vectTextures.push_back( theSettings.LoadTexture( strLine.c_str() ) );
                }
                 */
              }
              break;
            case Constants.FILE_CHUNK.MATERIAL_LIST:
              {
                /*
                // Material-Liste
                DWORD dwMaterialCount = MemStream.ReadUInt32();

                for ( DWORD i = 0; i < dwMaterialCount; i++ )
                {
                  C3ditorMaterial *pMat = new C3ditorMaterial();

                  MemStream.ReadString( pMat->m_strName );

                  DWORD   dwTextureIndex = MemStream.ReadUInt32();

                  if ( dwTextureIndex > 0 )
                  {
                    // Texturindex raussuchen
                    tVectTextures::iterator   it( vectTextures.begin() );
                    while ( it != vectTextures.end() )
                    {
                      dwTextureIndex--;
                      if ( dwTextureIndex == 0 )
                      {
                        // das ist die Textur
                        pMat->m_pTexture = *it;
                        break;
                      }
                      it++;
                    }
                  }

                  MemStream.ReadBlock( &pMat->m_mat, sizeof( pMat->m_mat ) );

                  theSettings.AddMaterial( pMat );
                }
                 */
              }
              break;
            case Constants.FILE_CHUNK.SURFACE_LIST:
            case Constants.FILE_CHUNK.SURFACE_GROUPS:
              // not needed, skip
              break;
            default:
              {
                Debug.Log( "unprocessed Chunk read " + Chunk.Type.ToString( "X4" ) + "," + Chunk.Length );
              }
              break;
          }
        }
        while ( Chunk.Type != (UInt16)Constants.FILE_CHUNK.END_OF_FILE );

        BinReader.Close();
        ioIn.Close();
        return mesh;
      }
      catch ( System.IO.FileNotFoundException )
      {
        return null;
      }
    }



    public override void OnMouse( int X, int Y, int Buttons, int Delta )
    {
      if ( Delta > 0 )
      {
        if ( Distance > 1.0f )
        {
          Distance -= 0.2f;
          Invalidate();
        }
      }
      else if ( Delta < 0 )
      {
        Distance += 0.2f;
        Invalidate();
      }

      if ( ( Buttons & 1 ) != 0 )
      {
        if ( !MouseDown )
        {
          MouseDown = true;
          MouseDownX = X;
          MouseDownY = Y;
        }
        RotationX += ( X - MouseDownX ) * 0.8f;
        RotationY += ( Y - MouseDownY ) * 0.8f;
        MouseDownX = X;
        MouseDownY = Y;
        Invalidate();
      }
      else
      {
        MouseDown = false;
      }
    }

  }
}
