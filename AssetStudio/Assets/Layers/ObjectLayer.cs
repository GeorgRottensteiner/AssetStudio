using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Layers
{
  public abstract class ObjectLayer : Layerbase
  {
    public class ObjectInfo
    {
      [Flags]
      public enum ObjectInfoFlags
      {
        NONE                = 0,
        SPAWNABLE           = 0x00000001,
        SPAWNED             = 0x00000002,
        RESPAWN_OFFSCREEN   = 0x00000004
      };

      public string                 Template = "";
      public GR.Math.Point          Position = new GR.Math.Point();
      public ObjectInfoFlags        Flags = ObjectInfoFlags.NONE;
      public float                  Angle = 0.0f;
      public float                  ScaleX = 1.0f;
      public float                  ScaleY = 1.0f;
      public int                    ExtraDataID = 0;
      public int                    ID = 0;
    };



    public int SectorWidth = 512;
    public int SectorHeight = 512;

    public GR.Collections.Map<GR.Math.Point, System.Collections.Generic.List<ObjectInfo>> Objects = new GR.Collections.Map<GR.Math.Point, List<ObjectInfo>>();


    public ObjectInfo AddObject( string Object, int X, int Y )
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
      ObjectInfo    info = new ObjectInfo();
      info.Template = Object;
      info.Position.X = X;
      info.Position.Y = Y;
      if ( Objects[gridPos] == null )
      {
        Objects[gridPos] = new List<ObjectInfo>();
      }
      Objects[gridPos].Add( info );
      return info;
    }



    public void RemoveObject( ObjectInfo ObjectToRemove )
    {
      GR.Math.Point gridPos = new GR.Math.Point( ObjectToRemove.Position.X / SectorWidth, ObjectToRemove.Position.Y / SectorHeight );
      if ( ObjectToRemove.Position.X < 0 )
      {
        gridPos.X--;
      }
      if ( ObjectToRemove.Position.Y < 0 )
      {
        gridPos.Y--;
      }
      if ( !Objects.Keys.Contains( gridPos ) )
      {
        return;
      }
      Objects[gridPos].Remove( ObjectToRemove );
    }



    public ObjectInfo ObjectAt( AssetStudio.AssetProject Project, int X, int Y )
    {
      foreach ( KeyValuePair<GR.Math.Point, List<Layers.ObjectLayer.ObjectInfo>> pair in Objects )
      {
        foreach ( Layers.ObjectLayer.ObjectInfo obj in pair.Value )
        {
          AssetStudio.Assets.ParameterTable objTemplate = (AssetStudio.Assets.ParameterTable)Project.FindAsset( AssetStudio.AssetType.PARAMETER_TABLE, obj.Template );
          if ( objTemplate != null )
          {
            System.Drawing.Rectangle objBounds = objTemplate.DisplayImageBounds();
            objBounds.Offset( obj.Position.X, obj.Position.Y );
            if ( objBounds.Contains( X, Y ) )
            {
              return obj;
            }
          }
        }
      }
      return null;
    }

  }
}
