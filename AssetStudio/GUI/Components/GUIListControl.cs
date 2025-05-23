using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI.Components
{
  public class GUIListControl : Component
  {
    public class Column
    {
      public string                               Name = "";
      public GUI.GUIConstants.AlignmentFlagType   Alignment = GUIConstants.AlignmentFlagType.LEFT | GUIConstants.AlignmentFlagType.VCENTER;
      public int                                  Width = 20;
      public System.Int32                         DBTextID = -1;
    };

    public class ListControlItem
    {
      public string            Text = "";
      public object            ItemData = null;
    };

    public List<Column>                     Columns = new List<Column>();

    public class ListControlRow
    {
      public List<ListControlItem> Items = new List<ListControlItem>();
    }

    public List<ListControlRow>             Rows = new List<ListControlRow>();

    private int                             m_HorzOffset = 0;
    private int                             m_VertOffset = 0;

    public int HeaderHeight
    {
      get;
      set;
    }



    public int ItemHeight
    {
      get;
      set;
    }



    public GUIListControl()
    {
      Style = GUI.GUIConstants.ComponentStyle.LISTCONTROL_DEFAULT;
      VisualFlags = GUI.GUIConstants.VisualFlagType.SUNKEN_BORDER;

      ItemHeight    = 20;
      HeaderHeight  = 20;
    }



    public System.Drawing.Rectangle GetHeaderRect( int ColumnIndex )
    {
      if ( ColumnIndex >= Columns.Count )
      {
        return new System.Drawing.Rectangle();
      }
      System.Drawing.Rectangle rect;

      if ( ( Style & GUI.GUIConstants.ComponentStyle.LISTCONTROL_SHOW_HEADER ) != 0 )
      {
        rect = new System.Drawing.Rectangle( 0, 0, Columns[ColumnIndex].Width, HeaderHeight );
      }
      else
      {
        rect = new System.Drawing.Rectangle( 0, 0, ClientRect.Width, 0 );
      }
      for ( int i = 0; i < ColumnIndex; ++i )
      {
        rect.Offset( Columns[i].Width, 0 );
      }
      rect.Offset( -m_HorzOffset, 0 );

      // -1 means use the rest of the list
      if ( Columns[ColumnIndex].Width == -1 )
      {
        rect.Width = ClientRect.Width - rect.Left;
      }
      return rect;
    }



    bool GetItemRect( int iItem, int iColumn, out System.Drawing.Rectangle rectItem )
    {
      rectItem = new System.Drawing.Rectangle();
      if ( ( iItem >= Rows.Count )
      ||   ( iItem < m_VertOffset ) )
      {
        return false;
      }
      if ( ( iColumn >= Columns.Count )
      &&   ( iColumn != -1 ) )
      {
        return false;
      }

      int     iX = 0;

      if ( iColumn != -1 )
      {
        int  iTempColumn = 0;

        while ( iTempColumn < iColumn )
        {
          iX += Columns[iTempColumn].Width;
          ++iTempColumn;
        }
        rectItem.Location = new System.Drawing.Point( iX, (int)( iItem - m_VertOffset ) * ItemHeight );
        rectItem.Size = new System.Drawing.Size( Columns[iTempColumn].Width, ItemHeight );
      }
      else
      {
        rectItem.Location = new System.Drawing.Point( 0, (int)( iItem - m_VertOffset ) * ItemHeight );
        //rectItem.Size = new System.Drawing.Size( ClientRect.Width + m_pScrollBarH->GetMax() - m_pScrollBar->Width(), ItemHeight );
      }

      if ( ( Style & GUI.GUIConstants.ComponentStyle.LISTCONTROL_SHOW_HEADER ) != 0 )
      {
        rectItem.Offset( 0, HeaderHeight );
      }

      if ( rectItem.Bottom < 0 )
      {
        rectItem.Size = new System.Drawing.Size( 0, 0 );
        rectItem.Location = new System.Drawing.Point( 0, 0 );
        return false;
      }
      if ( rectItem.Top >= ClientRect.Height )
      {
        rectItem.Size = new System.Drawing.Size( 0, 0 );
        rectItem.Location = new System.Drawing.Point( 0, 0 );
        return false;
      }
      if ( rectItem.Top < 0 )
      {
        rectItem.Size = new System.Drawing.Size( rectItem.Width, rectItem.Height + rectItem.Top );
        rectItem.Location = new System.Drawing.Point( rectItem.Left, 0 );
      }
      rectItem.Offset( -m_HorzOffset, 0 );

      return true;
    }



    public override void Draw()
    {
      // show header
      if ( ( Style & GUI.GUIConstants.ComponentStyle.LISTCONTROL_SHOW_HEADER ) != 0 )
      {
        for ( int i = 0; i < Columns.Count; ++i )
        {
          System.Drawing.Rectangle  rc = GetHeaderRect( i );

          //Renderer.SetTexture( 0, null );
          //Renderer.RenderQuad2d( rc.Left, rc.Top, rc.Width, rc.Height, Color( GUI.GUIConstants.ColorIndex.BTNSHADOW ) );
          DrawEdge( GUIConstants.VisualFlagType.RAISED_BORDER, rc, false );
          
          if ( Font != null )
          {
            DisplayText( Columns[i].Name, Columns[i].Alignment | GUIConstants.AlignmentFlagType.VCENTER, 
                         Color( GUI.GUIConstants.ColorIndex.WINDOWTEXT ),
                         rc );
          }
        }
      }

      // Selection
      _currentComponentRenderer.SetTexture( 0, null );
      /*
      if ( GetLineRect( m_iSelectedItem, rc ) )
      {
        pRenderer->RenderQuad2d( OffsetX + rc.Left, OffsetY + rc.Top, rc.width(), rc.height(), GetColor( GUI::COL_HIGHLIGHT ) );
      }
      if ( GetLineRect( m_iMouseOverItem, rc ) )
      {
        pRenderer->RenderQuad2d( OffsetX + rc.Left, OffsetY + rc.Top, rc.width(), rc.height(), GetColor( GUI::COL_HOTLIGHT ) );
      }
      */


      if ( Columns.Count > 0 )
      {
        int iItem = m_VertOffset;

        bool bDone = false;

        Xtreme.XMViewport vpOrig = _currentComponentRenderer.Viewport();
        Xtreme.XMViewport vpTemp = new Xtreme.XMViewport();
        vpTemp.X = vpOrig.X;
        vpTemp.Y = vpOrig.X;
        vpTemp.Width = vpOrig.Width;
        vpTemp.Height = vpOrig.Height;
        vpTemp.NearZ = vpOrig.NearZ;
        vpTemp.FarZ = vpOrig.FarZ;

        System.Drawing.Rectangle rcItem;

        if ( Rows.Count > 0 )
        {
          do
          {
            for ( int column = 0; column < Columns.Count; ++column )
            {
              if ( GetItemRect( iItem, column, out rcItem ) )
              {
                bDone = true;
                break;
              }
              if ( Font != null )
              {
                vpTemp.X = _currentComponentRenderOffset.X + rcItem.Left;
                vpTemp.Width = rcItem.Width;

                _currentComponentRenderer.SetViewport( vpTemp );
                /*
                if ( GetSelectedItem() == iItem )
                {
                  DisplayText( pRenderer, OffsetX, OffsetY, 
                              GetItemText( iItem, iColumn ).c_str(),
                              m_vectColumns[iColumn].m_TextAlignment,
                              GetColor( GUI::COL_HIGHLIGHTTEXT ),
                              &rc );
                }
                else if ( iItem == m_iMouseOverItem )
                {
                  DisplayText( pRenderer, OffsetX, OffsetY, 
                              GetItemText( iItem, iColumn ).c_str(),
                              m_vectColumns[iColumn].m_TextAlignment,
                              GetColor( GUI::COL_HOTLIGHTTEXT ),
                              &rc );
                }
                else*/
                {
                  DisplayText( Rows[iItem].Items[column].Text,
                               Columns[column].Alignment,
                               Color( GUI.GUIConstants.ColorIndex.WINDOWTEXT ),
                               rcItem );
                }
              }
            }
            ++iItem;
          }
          while ( !bDone );
          _currentComponentRenderer.SetViewport( vpOrig );
        }
      }
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      if ( !base.ParseFromXML( elementAsset ) )
      {
        return false;
      }
      if ( elementAsset.HasAttribute( "ItemHeight" ) )
      {
        ItemHeight = GR.Convert.ToI32( elementAsset.Attribute( "ItemHeight" ) );
      }
      if ( elementAsset.HasAttribute( "HeaderHeight" ) )
      {
        HeaderHeight = GR.Convert.ToI32( elementAsset.Attribute( "HeaderHeight" ) );
      }
      foreach ( GR.Strings.XMLElement elementChild in elementAsset )
      {
        if ( elementChild.Type == "Column" )
        {
          Column column = new Column();

          if ( elementChild.HasAttribute( "ID" ) )
          {
            column.DBTextID = GR.Convert.ToI32( elementChild.Attribute( "ID" ) );
          }
          else
          {
            column.Name = elementChild.Attribute( "Name" );
          }
          column.Width = GR.Convert.ToI32( elementChild.Attribute( "Width" ) );
          column.Alignment = (GUIConstants.AlignmentFlagType)GR.Convert.ToI32( elementChild.Attribute( "TextAlignment" ) );

          Columns.Add( column );
        }
      }
      return true;
    }



    public override void OnProjectLoadComplete( AssetProject Project )
    {
      Assets.Textbase textAsset = (Assets.Textbase)Project.FindAsset( AssetType.TEXT_BASE, Project.GUIManager.DatabaseAsset );
      GR.Text.Textbase.Table table = null;
      if ( textAsset != null )
      {
        table = textAsset.m_Textbase.FindTable( Project.GUIManager.DatabaseTable );
      }

      foreach ( GUI.Components.GUIListControl.Column column in Columns )
      {
        if ( ( column.DBTextID != -1 )
        &&   ( table != null ) )
        {
          column.Name = table.Entry( column.DBTextID );
        }
      }

      base.OnProjectLoadComplete( Project );
    }



  }
}
