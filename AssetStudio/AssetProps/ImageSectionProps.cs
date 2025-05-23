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
    public partial class ImageSectionProps : AssetPropsGrid
    {
      private bool                    m_Changing = false;

      public Assets.ImageSection      m_Section = null;

      public ImageSectionProps( Assets.ImageSection Section )
      {
        m_Section = Section;
        m_Bag.UserData = Section.Project;

        RefreshPropertiesFromAsset( Section );
      }

      protected override void RefreshPropertiesFromAsset( AssetStudio.Assets.Item Asset )
      {
        m_Section = (Assets.ImageSection)Asset;

        m_Changing = true;

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Image",
                                                                        typeof( Editor.UIBrowseAssetImageEditor ),
                                                                        "General",
                                                                        "Choose an image asset",
                                                                        "None",
                                                                        typeof( Editor.UIBrowseAssetImageEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        m_Section ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "X", typeof( int ), "General" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Y", typeof( int ), "General" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Width", typeof( int ), "General" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Height", typeof( int ), "General" ) );

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Align Bottom", typeof( bool ), "Alignment" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Align Right", typeof( bool ), "Alignment" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Center Horizontal", typeof( bool ), "Alignment" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Center Vertical", typeof( bool ), "Alignment" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Mirror Horizontal", typeof( bool ), "Alignment" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Mirror Vertical", typeof( bool ), "Alignment" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Wrap Horizontal", typeof( bool ), "Alignment" ) );
        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Wrap Vertical", typeof( bool ), "Alignment" ) );

        m_Bag.Properties.Add( new Flobbster.Windows.Forms.PropertySpec( "Rotation",
                                                                        typeof( Editor.UIBrowseImageSectionRotationEditor ),
                                                                        "Alignment",
                                                                        "Sets an rotation",
                                                                        "None",
                                                                        typeof( Editor.UIBrowseImageSectionRotationEditor ),
                                                                        typeof( System.Drawing.Design.UITypeEditor ),
                                                                        m_Section ) );

        

        m_Bag["Image"]    = m_Section.AssetImageName;
        m_Bag["X"]        = m_Section.Section.m_XOffset;
        m_Bag["Y"]        = m_Section.Section.m_YOffset;
        m_Bag["Width"]    = m_Section.Section.m_Width;
        m_Bag["Height"]   = m_Section.Section.m_Height;

        m_Bag["Align Bottom"] = ( ( m_Section.Section.m_Flags & 0x00000040 ) != 0 );
        m_Bag["Align Right"] = ( ( m_Section.Section.m_Flags & 0x00000080 ) != 0 );
        m_Bag["Center Horizontal"] = ( ( m_Section.Section.m_Flags & 0x00000010 ) != 0 );
        m_Bag["Center Vertical"] = ( ( m_Section.Section.m_Flags & 0x00000020 ) != 0 );
        m_Bag["Mirror Horizontal"] = ( ( m_Section.Section.m_Flags & 0x00000004 ) != 0 );
        m_Bag["Mirror Vertical"] = ( ( m_Section.Section.m_Flags & 0x00000008 ) != 0 );
        m_Bag["Wrap Horizontal"] = ( ( m_Section.Section.m_Flags & 0x00000100 ) != 0 );
        m_Bag["Wrap Vertical"] = ( ( m_Section.Section.m_Flags & 0x00000200 ) != 0 );

        switch ( (int)( m_Section.Section.m_Flags & 0x03 ) )
        {
          case 0:
            m_Bag["Rotation"] = "None";
            break;
          case 1:
            m_Bag["Rotation"] = "90 degrees";
            break;
          case 2:
            m_Bag["Rotation"] = "180 degrees";
            break;
          case 3:
            m_Bag["Rotation"] = "270 degrees";
            break;
        }
        m_Changing = false;
      }



      protected override void OnSetValue( object sender, Flobbster.Windows.Forms.PropertySpecEventArgs e )
      {
        if ( m_Changing )
        {
          return;
        }
        if ( e.Property.Name == "Image" )
        {
          if ( e.Value != null )
          {
            m_Section.AssetImageName = (string)e.Value;
            m_Section.AssetImage = (Assets.Image)m_Project.FindAsset( AssetType.IMAGE, (string)e.Value );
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
        else if ( e.Property.Name == "X" )
        {
          m_Section.Section.m_XOffset = (int)e.Value;
          m_Section.Invalidate();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Y" )
        {
          m_Section.Section.m_YOffset = (int)e.Value;
          m_Section.Invalidate();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Width" )
        {
          m_Section.Section.m_Width = (int)e.Value;
          m_Section.Invalidate();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Height" )
        {
          m_Section.Section.m_Height = (int)e.Value;
          m_Section.Invalidate();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Align Bottom" )
        {
          m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM;

          if ( (bool)e.Value )
          {
            m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_BOTTOM;
          }
          m_Section.Invalidate();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Align Right" )
        {
          m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT;

          if ( (bool)e.Value )
          {
            m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_ALIGN_RIGHT;
          }
          m_Section.Invalidate();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Center Horizontal" )
        {
          m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_HCENTER;

          if ( (bool)e.Value )
          {
            m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_HCENTER;
          }
          m_Section.Invalidate();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Center Vertical" )
        {
          m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_VCENTER;

          if ( (bool)e.Value )
          {
            m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_VCENTER;
          }
          m_Section.Invalidate();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Mirror Horizontal" )
        {
          m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_H_MIRROR;

          if ( (bool)e.Value )
          {
            m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_H_MIRROR;
          }
          m_Section.Invalidate();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Mirror Vertical" )
        {
          m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_V_MIRROR;

          if ( (bool)e.Value )
          {
            m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_V_MIRROR;
          }
          m_Section.Invalidate();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Wrap Horizontal" )
        {
          m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_WRAPPED_H;

          if ( (bool)e.Value )
          {
            m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_WRAPPED_H;
          }
          m_Section.Invalidate();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Wrap Vertical" )
        {
          m_Section.Section.m_Flags &= ~(uint)Xtreme.XMTextureSection.Flags.TSF_WRAPPED_V;

          if ( (bool)e.Value )
          {
            m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_WRAPPED_V;
          }
          m_Section.Invalidate();
          m_Project.Modified = true;
        }
        else if ( e.Property.Name == "Rotation" )
        {
          m_Section.Section.m_Flags &= ~0x03u;
          if ( (string)e.Value == "90 degrees" )
          {
            m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_90;
          }
          else if ( (string)e.Value == "180 degrees" )
          {
            m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_180;
          }
          else if ( (string)e.Value == "270 degrees" )
          {
            m_Section.Section.m_Flags |= (uint)Xtreme.XMTextureSection.Flags.TSF_ROTATE_270;
          }
          m_Project.Modified = true;
          m_Section.Invalidate();
        }
      }
    }

  }
}
