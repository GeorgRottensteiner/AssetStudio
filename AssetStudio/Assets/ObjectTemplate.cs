using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.Assets
{
  public class ParameterTable : Item
  {
    public Dictionary<string,string>    Values = new Dictionary<string,string>();


    public ParameterTable()
    {
      CanZoom = true;
      m_Type = AssetType.PARAMETER_TABLE;
      m_DisplayType = AssetDisplayType.ACCELLERATED;
    }



    public override void Display( RenderContext Context, int X, int Y, Xtreme.XMMatrix MatrixParent )
    {
      if ( Values.ContainsKey( "Animation" ) )
      {
        Assets.Item   sectionItem = Project.FindAsset( AssetType.ANIMATION, Values["Animation"] );

        if ( sectionItem != null )
        {
          sectionItem.Display( Context, X, Y, MatrixParent );
        }
        return;
      }
      Assets.ImageSection image = DisplayImage();
      if ( image != null )
      {
        uint    imageFlags = image.Section.m_Flags;
        imageFlags &= ~( (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM | (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT | (uint)Xtreme.XMTextureSection.Flags.TSF_CENTERED );
        image.Display( Context, X, Y, imageFlags, MatrixParent );
      }
    }



    public void DisplayFlagged( RenderContext Context, int X, int Y )
    {
      Xtreme.XMMatrix matLocal = new Xtreme.XMMatrix().Identity();
      DisplayFlagged( Context, X, Y, matLocal );
    }



    public void DisplayFlagged( RenderContext Context, int X, int Y, Xtreme.XMMatrix MatrixParent )
    {
      uint    sectionOverrideFlags = 0;
      if ( Values.ContainsKey( "AlignVBottom" ) )
      {
        sectionOverrideFlags |= (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM;
      }
      if ( Values.ContainsKey( "AlignVCenter" ) )
      {
        sectionOverrideFlags |= (uint)Xtreme.XMTextureSection.Flags.TSF_VCENTER;
      }
      if ( Values.ContainsKey( "AlignHCenter" ) )
      {
        sectionOverrideFlags |= (uint)Xtreme.XMTextureSection.Flags.TSF_HCENTER;
      }
      if ( Values.ContainsKey( "AlignHRight" ) )
      {
        sectionOverrideFlags |= (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT;
      }

      if ( sectionOverrideFlags == 0 )
      {
        sectionOverrideFlags = uint.MaxValue;
      }

      if ( Values.ContainsKey( "Animation" ) )
      {
        Assets.Item   sectionItem = Project.FindAsset( AssetType.ANIMATION, Values["Animation"] );
        if ( sectionItem != null )
        {
          Assets.Animation  anim = sectionItem as Assets.Animation;
          anim.Display( Context, X, Y, sectionOverrideFlags, MatrixParent );
        }
        return;
      }
      Assets.ImageSection image = DisplayImage();
      if ( image != null )
      {
        image.Display( Context, X, Y, sectionOverrideFlags, MatrixParent );
      }
    }



    public void DisplayFlagged( RenderContext Context, int X, int Y, Xtreme.XMMatrix MatrixParent, bool ForceCentered )
    {
      if ( Values.ContainsKey( "Animation" ) )
      {
        Assets.Item   sectionItem = Project.FindAsset( AssetType.ANIMATION, Values["Animation"] );
        if ( sectionItem != null )
        {
          Assets.Animation  anim = sectionItem as Assets.Animation;
          anim.Display( Context, X, Y, (uint)Xtreme.XMTextureSection.Flags.TSF_CENTERED, MatrixParent );
        }
        return;
      }
      Assets.ImageSection image = DisplayImage();
      if ( image != null )
      {
        image.Display( Context, X, Y, (uint)Xtreme.XMTextureSection.Flags.TSF_CENTERED, MatrixParent );
      }
    }



    public override void Update( float ElapsedTime )
    {
      base.Update( ElapsedTime );
      if ( Values.ContainsKey( "Animation" ) )
      {
        Assets.Item   sectionItem = Project.FindAsset( AssetType.ANIMATION, Values["Animation"] );

        if ( sectionItem != null )
        {
          sectionItem.Update( ElapsedTime );
        }
      }
    }



    public System.Drawing.Rectangle Bounds()
    {
      System.Drawing.Rectangle    bounds = DisplayImageBounds();

      if ( Values.ContainsKey( "Bounds.Left" ) )
      {
        bounds.X = GR.Convert.ToI32( Values["Bounds.Left"] );
      }
      if ( Values.ContainsKey( "Bounds.Top" ) )
      {
        bounds.Y = GR.Convert.ToI32( Values["Bounds.Top"] );
      }
      if ( Values.ContainsKey( "Bounds.W" ) )
      {
        bounds.Width = GR.Convert.ToI32( Values["Bounds.W"] );
      }
      if ( Values.ContainsKey( "Bounds.H" ) )
      {
        bounds.Height = GR.Convert.ToI32( Values["Bounds.H"] );
      }

      if ( Values.ContainsKey( "AlignHCenter" ) )
      {
        bounds.X -= bounds.Width / 2;
      }
      if ( Values.ContainsKey( "AlignHRight" ) )
      {
        bounds.X -= bounds.Width - 1;
      }
      if ( Values.ContainsKey( "AlignVCenter" ) )
      {
        bounds.Y -= bounds.Height / 2;
      }
      if ( Values.ContainsKey( "AlignVBottom" ) )
      {
        bounds.Y -= bounds.Height - 1;
      }
      return bounds;
    }



    public System.Drawing.Rectangle DisplayImageBounds()
    {
      int     xOffset = 0;
      int     yOffset = 0;
      int     width = 0;
      int     height = 0;
      System.Drawing.Rectangle    bounds = new System.Drawing.Rectangle( 0, 0, 0, 0 );

      if ( Values.ContainsKey( "Animation" ) )
      {
        Assets.Animation sectionAnim = (Assets.Animation)Project.FindAsset( AssetType.ANIMATION, Values["Animation"] );

        if ( sectionAnim != null )
        {
          bounds = sectionAnim.Bounds();

          xOffset = bounds.Left;
          yOffset = bounds.Top;
          width = bounds.Width;
          height = bounds.Height;
        }
        else
        {
          return System.Drawing.Rectangle.Empty;
        }
      }
      else if ( !Values.ContainsKey( "Image" ) )
      {
        return System.Drawing.Rectangle.Empty;
      }
      else
      {
        Assets.Item sectionItem = Project.FindAsset( AssetType.IMAGE_SECTION, Values["Image"] );
        if ( sectionItem == null )
        {
          return System.Drawing.Rectangle.Empty;
        }
        bounds = ( (Assets.ImageSection)sectionItem ).Bounds();
        xOffset = bounds.Left;
        yOffset = bounds.Top;
        width = bounds.Width;
        height = bounds.Height;
      }
      /*
      if ( Values.ContainsKey( "Bounds.Left" ) )
      {
        xOffset = GR.Convert.ToI32( Values["Bounds.Left"] );
      }
      if ( Values.ContainsKey( "Bounds.Top" ) )
      {
        yOffset = GR.Convert.ToI32( Values["Bounds.Top"] );
      }
      if ( Values.ContainsKey( "Bounds.W" ) )
      {
        width = GR.Convert.ToI32( Values["Bounds.W"] );
      }
      if ( Values.ContainsKey( "Bounds.H" ) )
      {
        height = GR.Convert.ToI32( Values["Bounds.H"] );
      }*/

      if ( Values.ContainsKey( "AlignHCenter" ) )
      {
        xOffset -= width / 2;
      }
      if ( Values.ContainsKey( "AlignHRight" ) )
      {
        xOffset -= width - 1;
      }
      if ( Values.ContainsKey( "AlignVCenter" ) )
      {
        yOffset -= height / 2;
      }
      if ( Values.ContainsKey( "AlignVBottom" ) )
      {
        yOffset -= height - 1;
      }
      return new System.Drawing.Rectangle( xOffset, yOffset, width, height );
    }



    public Xtreme.XMTextureSection DisplaySection()
    {
      if ( Values.ContainsKey( "Image" ) )
      {
        ImageSection   sec = DisplayImage();
        if ( sec == null )
        {
          return null;
        }
        return sec.Section;
      }
      Animation anim = (Animation)Project.FindAsset( AssetType.ANIMATION, Values["Animation"] );
      if ( anim == null )
      {
        return null;
      }
      return anim.DisplaySection();
    }



    public Assets.ImageSection DisplayImage()
    {
      if ( !Values.ContainsKey( "Image" ) )
      {
        return null;
      }
      Assets.Item sectionItem = Project.FindAsset( AssetType.IMAGE_SECTION, Values["Image"] );
      if ( sectionItem == null )
      {
        return null;
      }
      return (Assets.ImageSection)sectionItem;
    }



    public override bool LoadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }



    public override bool UnloadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      /*
      foreach ( GR.Strings.XMLElement.XMLAttribute attr in elementAsset.Attributes )
      {
        if ( attr.Name != "Name" )
        {
          Values.Add( attr.Name, attr.Content );
        }
      }*/
      foreach ( GR.Strings.XMLElement value in elementAsset )
      {
        Values.Add( value.Attribute( "Name" ), value.Attribute( "Value" ) );
      }
      return true;
    }



    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlTable = new GR.Strings.XMLElement( "ParameterTable" );

      xmlTable.AddAttribute( "Name", Name );
      foreach ( KeyValuePair<string,string> pair in Values )
      {
        //xmlAnimation.AddAttribute( pair.Key, pair.Value );
        GR.Strings.XMLElement   xmlValue = new GR.Strings.XMLElement( "Value" );
        xmlValue.AddAttribute( "Name", pair.Key );
        xmlValue.AddAttribute( "Value", pair.Value );

        xmlTable.AddChild( xmlValue );

      }
      return xmlTable;
    }

  }
}
