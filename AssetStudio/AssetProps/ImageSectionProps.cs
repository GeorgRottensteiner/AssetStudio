using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.AssetProps
{
  public partial class ImageSectionProps : AssetPropsGrid
  {
    private bool                    m_Changing = false;

    public Assets.ImageSection      m_Section = null;

    public ImageSectionProps( Assets.ImageSection Section )
    {
      RefreshPropertiesFromAsset( Section );
    }



    protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
    {
      m_Section = (Assets.ImageSection)Asset;

      m_Changing = true;

      customPropertyGrid.AddProperty( "Image",
                                      m_Section.AssetImageName,
                                      "General",
                                      "Choose an image asset",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseAssetImageEditor() );

      customPropertyGrid.AddProperty( "X",
                                      m_Section.Section.m_XOffset,
                                      "General",
                                      "",
                                      PropertyGrid.PropertyType.String );
      customPropertyGrid.AddProperty( "Y",
                                      m_Section.Section.m_YOffset,
                                      "General",
                                      "",
                                      PropertyGrid.PropertyType.String );
      customPropertyGrid.AddProperty( "Width",
                                      m_Section.Section.m_Width,
                                      "General",
                                      "",
                                      PropertyGrid.PropertyType.String );
      customPropertyGrid.AddProperty( "Height",
                                      m_Section.Section.m_Height,
                                      "General",
                                      "",
                                      PropertyGrid.PropertyType.String );

      customPropertyGrid.AddProperty( "Align Bottom",
                                      ( ( m_Section.Section.m_Flags & 0x00000040 ) != 0 ),
                                      "Alignment",
                                      "",
                                      PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Align Right",
                                      ( ( m_Section.Section.m_Flags & 0x00000080 ) != 0 ),
                                      "Alignment",
                                      "",
                                      PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Center Horizontal",
                                      ( ( m_Section.Section.m_Flags & 0x00000010 ) != 0 ),
                                      "Alignment",
                                      "",
                                      PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Center Vertical",
                                      ( ( m_Section.Section.m_Flags & 0x00000020 ) != 0 ),
                                      "Alignment",
                                      "",
                                      PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Mirror Horizontal",
                                      ( ( m_Section.Section.m_Flags & 0x00000004 ) != 0 ),
                                      "Alignment",
                                      "",
                                      PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Mirror Vertical",
                                      ( ( m_Section.Section.m_Flags & 0x00000008 ) != 0 ),
                                      "Alignment",
                                      "",
                                      PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Wrap Horizontal",
                                      ( ( m_Section.Section.m_Flags & 0x00000100 ) != 0 ),
                                      "Alignment",
                                      "",
                                      PropertyGrid.PropertyType.Bool );
      customPropertyGrid.AddProperty( "Wrap Vertical",
                                      ( ( m_Section.Section.m_Flags & 0x00000200 ) != 0 ),
                                      "Alignment",
                                      "",
                                      PropertyGrid.PropertyType.Bool );

      string rotation = "None";
      switch ( (int)( m_Section.Section.m_Flags & 0x03 ) )
      {
        case 1:
          rotation = "90 degrees";
          break;
        case 2:
          rotation = "180 degrees";
          break;
        case 3:
          rotation = "270 degrees";
          break;
      }
      customPropertyGrid.AddProperty( "Rotation",
                                      rotation,
                                      "Alignment",
                                      "Sets the image orientation",
                                      PropertyGrid.PropertyType.Custom,
                                      new Editor.UIBrowseImageSectionRotationEditor() );

      m_Changing = false;
    }



    public override void OnChangeValue( AssetPropsContext context, object newValue )
    {
      if ( m_Changing )
      {
        return;
      }
      if ( context.Property.Name == "Image" )
      {
        if ( newValue != null )
        {
          m_Section.AssetImageName = (string)newValue;
          m_Section.AssetImage = (Assets.Image)m_Project.FindAsset( AssetType.IMAGE, (string)newValue );
          if ( m_Section.AssetImage != null )
          {
            m_Section.Section.m_pTexture = m_Section.AssetImage.Texture;
          }
          else
          {
            m_Section.Section.m_pTexture = null;
          }
          m_Section.Invalidate();
          m_Project.Modified = true;
        }
      }
      else if ( context.Property.Name == "X" )
      {
        m_Section.Section.m_XOffset = GR.Convert.ToI32( (string)newValue );
        m_Section.Invalidate();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Y" )
      {
        m_Section.Section.m_YOffset = GR.Convert.ToI32( (string)newValue );
        m_Section.Invalidate();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Width" )
      {
        m_Section.Section.m_Width = GR.Convert.ToI32( (string)newValue );
        m_Section.Invalidate();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Height" )
      {
        m_Section.Section.m_Height = GR.Convert.ToI32( (string)newValue );
        m_Section.Invalidate();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Align Bottom" )
      {
        m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM;

        if ( (bool)newValue )
        {
          m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM;
        }
        m_Section.Invalidate();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Align Right" )
      {
        m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT;

        if ( (bool)newValue )
        {
          m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT;
        }
        m_Section.Invalidate();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Center Horizontal" )
      {
        m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_HCENTER;

        if ( (bool)newValue )
        {
          m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_HCENTER;
        }
        m_Section.Invalidate();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Center Vertical" )
      {
        m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_VCENTER;

        if ( (bool)newValue )
        {
          m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_VCENTER;
        }
        m_Section.Invalidate();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Mirror Horizontal" )
      {
        m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_H_MIRROR;

        if ( (bool)newValue )
        {
          m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_H_MIRROR;
        }
        m_Section.Invalidate();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Mirror Vertical" )
      {
        m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_V_MIRROR;

        if ( (bool)newValue )
        {
          m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_V_MIRROR;
        }
        m_Section.Invalidate();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Wrap Horizontal" )
      {
        m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_WRAPPED_H;

        if ( (bool)newValue )
        {
          m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_WRAPPED_H;
        }
        m_Section.Invalidate();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Wrap Vertical" )
      {
        m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_WRAPPED_V;

        if ( (bool)newValue )
        {
          m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_WRAPPED_V;
        }
        m_Section.Invalidate();
        m_Project.Modified = true;
      }
      else if ( context.Property.Name == "Rotation" )
      {
        m_Section.Section.m_Flags &= ~0x03u;
        if ( (string)newValue == "90 degrees" )
        {
          m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_90;
        }
        else if ( (string)newValue == "180 degrees" )
        {
          m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_180;
        }
        else if ( (string)newValue == "270 degrees" )
        {
          m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270;
        }
        m_Project.Modified = true;
        m_Section.Invalidate();
      }
    }



  }

}
