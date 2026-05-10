using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using DecentForms;
using DecentForms.WinForms;
using GR;
using GR.Collections;



namespace AssetStudio.Assets
{
  public class GUIElement : Item
  {
    public enum SnapCategory
    {
      LO_BORDER,
      HI_BORDER,
      CENTER,
      LO_OFFSET_BORDER,
      HI_OFFSET_BORDER,
      TEXT_BOTTOM_LINE
    };

    public class PotentialSnapInfo
    {
      public Control        SnapToElement = null;
      public int            SnapPos = 0;
      public bool           SnapHorz = true;
      public SnapCategory   Category = SnapCategory.CENTER;
    }

    public class DragHelpLine
    {
      // either x or y, depending on SnapHorz
      public int            LinePos = 0;
      public bool           SnapHorz = true;
      public uint           Color = 0xffffffff;
      public Control        ReferenceComponent = null;
      public SnapCategory   Category = SnapCategory.CENTER;
    }



    public class DragPoint
    {
      public enum Type
      {
        MOVE,
        LEFT_RIGHT,
        UP_DOWN,
        DIAGONAL_UL_LR,
        DIAGONAL_UR_LL
      }

      public enum Edge
      {
        CENTER,
        TOP_LEFT,
        TOP,
        TOP_RIGHT,
        LEFT,
        RIGHT,
        BOTTOM_LEFT,
        BOTTOM,
        BOTTOM_RIGHT,
        INNER
      }

      public System.Drawing.Point     Position = new System.Drawing.Point();
      public Type                     DragType = Type.MOVE;
      public Edge                     DragEdge = Edge.CENTER;
      public bool                     SnapCoords = true;

      public int                      DragOffsetLeft = 4;
      public int                      DragOffsetRight = 4;
      public int                      DragOffsetTop = 4;
      public int                      DragOffsetBottom = 4;



      public DragPoint( int X, int Y, Type Type, Edge Edge )
      {
        Position.X = X;
        Position.Y = Y;
        DragType = Type;
        DragEdge = Edge;
      }
    }


    public enum ToolStripEffect
    {
      LAYOUT_CENTER_HORZ = 0,
      LAYOUT_CENTER_VERT,
      LAYOUT_CENTER_BOTH
    };



    public DecentForms.Control          Component = null;
    public string                       ComponentClass = "Component";

    public List<GUIElement>             Childs = new List<GUIElement>();
    protected GUIElement                m_Parent;
    private bool                        m_ButtonReleased = false;
    private bool                        m_Button2Released = false;

    public static List<GUIElement>      m_SelectedElements = new List<GUIElement>();

    public List<DragPoint>              m_DragPoints = new List<DragPoint>();

    private bool                        m_Dragging = false;
    private DecentForms.Control         m_DraggingComponent = null;
    private DragPoint                   m_DragPoint = null;

    private List<DragHelpLine>          m_DragHelpLines = new List<DragHelpLine>();

    private GUIElement                  _ContextMenuElement = null;




    public GUIElement()
    {
      m_Type = AssetType.GUI_COMPONENT;
      m_DisplayType = AssetDisplayType.ACCELLERATED;
    }



    public GUIElement Parent
    {
      get
      {
        return m_Parent;
      }
      set
      {
        if ( m_Parent != null )
        {
          m_Parent.Childs.Remove( this );
          m_Parent = null;
        }
        m_Parent = value;
        if ( m_Parent != null )
        {
          m_Parent.Childs.Add( this );
        }
      }
    }



    public void AddChild( GUIElement Child )
    {
      if ( Child.Parent != null )
      {
        Child.Parent.Childs.Remove( Child );
        Child.m_Parent = null;
      }
      Child.m_Parent = this;
      Childs.Add( Child );
    }



    public DecentForms.Control TopParentComponent()
    {
      DecentForms.Control topComponent = Component;
      if ( topComponent == null )
      {
        return null;
      }
      while ( topComponent.Parent != null )
      {
        topComponent = topComponent.Parent;
        if ( !topComponent.Visible )
        {
          return null;
        }
      }
      return topComponent;
    }



    public GUIElement TopParentElement()
    {
      GUIElement topElement = m_Parent;
      if ( topElement == null )
      {
        return this;
      }
      while ( topElement.Parent != null )
      {
        topElement = topElement.Parent;
      }
      return topElement;
    }



    public override void Display( RenderContext Context, Xtreme.XMMatrix MatParent )
    {
      Context.Renderer.SetState( Xtreme.RenderState.RS_ZBUFFER, Xtreme.RenderStateValue.RSV_DISABLE );
      if ( Component != null )
      {
        // find topmost component
        GUIElement  topElement = TopParentElement();
        var         displayedComponent = TopParentComponent();
        if ( ( displayedComponent != null )
        &&   ( displayedComponent.Visible ) )
        {
          Xtreme.XMViewport viewOrig = Context.Renderer.Viewport();

          Project.GUIManager.Renderer.RenderFullControl( displayedComponent );

          Context.Renderer.SetViewport( viewOrig );

          Context.Renderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
          foreach ( System.Windows.Forms.TreeNode node in Project.AssetTree.SelectedNodes )
          {
            if ( node.Tag is GUIElement )
            {
              GUIElement element = (GUIElement)node.Tag;
              if ( element.TopParentElement() == topElement )
              {
                Context.Renderer.RenderRect2d( element.Component.Location.X, element.Component.Location.Y,
                                               element.Component.Width, element.Component.Height, 0xffff00ff );

                List<DragPoint> dragPoints = BuildDragPointList( element.Component );
                foreach ( DragPoint point in dragPoints )
                {
                  Context.Renderer.RenderRect2d( point.Position.X - point.DragOffsetLeft, point.Position.Y - point.DragOffsetTop, 
                                                 point.DragOffsetRight + point.DragOffsetLeft + 1, point.DragOffsetBottom + point.DragOffsetTop + 1, 
                                                 0xffffffff );
                  Context.Renderer.RenderRect2d( point.Position.X - point.DragOffsetLeft + 1, point.Position.Y - point.DragOffsetTop + 1,
                                                 point.DragOffsetRight + point.DragOffsetLeft + 1 - 1, point.DragOffsetBottom + point.DragOffsetTop + 1 - 1,
                                                 0xff000000 );
                }
              }
            }
          }
        }
      }
      if ( m_Dragging )
      {
        // all other components snap info
        foreach ( var dragLine in m_DragHelpLines )
        {
          if ( dragLine.Category == SnapCategory.TEXT_BOTTOM_LINE )
          {
            Context.Renderer.RenderLine2d( dragLine.ReferenceComponent.X, dragLine.LinePos, dragLine.ReferenceComponent.X + dragLine.ReferenceComponent.Width - 1, dragLine.LinePos, 0xffff00ff );
          }
          else if ( dragLine.SnapHorz )
          {
            Context.Renderer.RenderLine2d( dragLine.LinePos, 0, dragLine.LinePos, Context.Renderer.Height, dragLine.Color );
          }
          else
          {
            Context.Renderer.RenderLine2d( 0, dragLine.LinePos, Context.Renderer.Width, dragLine.LinePos, dragLine.Color );
          }
          // highlight reference component
          if ( dragLine.ReferenceComponent != null )
          {
            int     x = dragLine.ReferenceComponent.Location.X;
            int     y = dragLine.ReferenceComponent.Location.Y;
            Context.Renderer.RenderRect2d( x, y, 
                                           dragLine.ReferenceComponent.Width, dragLine.ReferenceComponent.Height,
                                           0xffc0c0c0 );
          }
        }

        // dragged component snap info
        var draggedSnapInfo = new Set<PotentialSnapInfo>();
        CollectControlSpecificSnapInfos( m_DraggingComponent, draggedSnapInfo );
        Context.Renderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
        foreach ( var dragLine in draggedSnapInfo )
        {
          if ( dragLine.Category == SnapCategory.TEXT_BOTTOM_LINE )
          {
            Context.Renderer.RenderLine2d( m_DraggingComponent.X, dragLine.SnapPos, m_DraggingComponent.X + m_DraggingComponent.Width - 1, dragLine.SnapPos, 0xffff00ff );
          }
          else if ( dragLine.SnapHorz )
          {
            Context.Renderer.RenderLine2d( dragLine.SnapPos, 0, dragLine.SnapPos, Context.Renderer.Height, 0xffffffff );
          }
          else
          {
            Context.Renderer.RenderLine2d( 0, dragLine.SnapPos, Context.Renderer.Width, dragLine.SnapPos, 0xffffffff );
          }
        }
      }
    }



    private void ParseColorFromAttribute( DecentForms.ColorIndex ColorIndex, string AttributeName, GR.Strings.XMLElement elementAsset, DecentForms.Control Component )
    {
      if ( elementAsset.HasAttribute( AttributeName ) )
      {
        // TODO - set component color
        Component.SetColor( ColorIndex, GR.Convert.ToU32( elementAsset.Attribute( AttributeName ), 16 ) );

        //DecentForms.ColorIndex.ACTIVEBORDER, "Color.ActiveBorder", elementAsset, Component );  
      }
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      ComponentClass = elementAsset.Attribute( "Class" );
      if ( string.IsNullOrEmpty( ComponentClass ) )
      {
        return false;
      }

      Component = Project.GUIManager.CreateComponent( ComponentClass );
      if ( Component != null )
      {
        Component.SuspendLayout();

        Name = elementAsset.Attribute( "Name" );
        Component.Text = elementAsset.Attribute( "Caption" );
        Component.DefaultEventScript = elementAsset.Attribute( "DefaultEventScript" );
        Component.FontName = elementAsset.Attribute( "Font" );
        Component.CustomClass = elementAsset.Attribute( "CustomClass" );


        // overridden colors
        ParseColorFromAttribute( DecentForms.ColorIndex.ACTIVEBORDER, "Color.ACTIVEBORDER", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.ACTIVECAPTION, "Color.ACTIVECAPTION", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.APPWORKSPACE, "Color.APPWORKSPACE", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.BACKGROUND, "Color.BACKGROUND", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.BTNFACE, "Color.BTNFACE", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.BTNHIGHLIGHT, "Color.BTNHIGHLIGHT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.BTNSHADOW, "Color.BTNSHADOW", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.BTNTEXT, "Color.BTNTEXT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.CAPTIONTEXT, "Color.CAPTIONTEXT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.CURSOR, "Color.CURSOR", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.FOCUS_RECT, "Color.FOCUS_RECT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.GRADIENTACTIVECAPTION, "Color.GRADIENTACTIVECAPTION", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.GRADIENTINACTIVECAPTION, "Color.GRADIENTINACTIVECAPTION", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.GRAYTEXT, "Color.GRAYTEXT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.HIGHLIGHT, "Color.HIGHLIGHT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.HIGHLIGHTTEXT, "Color.HIGHLIGHTTEXT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.HOTLIGHT, "Color.HOTLIGHT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.HOTLIGHTTEXT, "Color.HOTLIGHTTEXT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.HOTTIP_BACKGROUND, "Color.COL_HOTTIP_BACKGROUND", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.HOTTIP_TEXT, "Color.HOTTIP_TEXT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.INACTIVEBORDER, "Color.INACTIVEBORDER", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.INACTIVECAPTION, "Color.INACTIVECAPTION", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.INACTIVECAPTIONTEXT, "Color.INACTIVECAPTIONTEXT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.INFOBK, "Color.INFOBK", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.INFOTEXT, "Color.INFOTEXT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.MENU, "Color.MENU", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.MENUBAR, "Color.MENUBAR", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.MENUHILIGHT, "Color.MENUHILIGHT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.MENUTEXT, "Color.MENUTEXT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.NC_AREA, "Color.NC_AREA", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.SCROLLBAR, "Color.SCROLLBAR", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.THIN_BORDER, "Color.THIN_BORDER", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.THREEDDKSHADOW, "Color.THREEDDKSHADOW", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.THREEDDLIGHT, "Color.THREEDDLIGHT", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.WINDOW, "Color.WINDOW", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.WINDOWFRAME, "Color.WINDOWFRAME", elementAsset, Component );
        ParseColorFromAttribute( DecentForms.ColorIndex.WINDOWTEXT, "Color.WINDOWTEXT", elementAsset, Component );

        bool result = Component.ParseFromXML( elementAsset );

        Component.ResumeLayout();

        return result;
      }
      else
      {
        Debug.Log( "Failed to create GUI component from class " + ComponentClass );
      }
      return false;
    }



    public void SaveColorToAttribute( DecentForms.ColorIndex ColorIndex, string Attribute, GR.Strings.XMLElement xmlComponent, DecentForms.Control Component )
    {
      if ( Component.IsColorCustom( ColorIndex ) )
      {
        xmlComponent.AddAttribute( Attribute, Component.Color( ColorIndex ).ToString( "X" ) );
      }
    }



    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlComponent = new GR.Strings.XMLElement( ComponentClass );

      xmlComponent.AddAttribute( "Class", ComponentClass );
      xmlComponent.AddAttribute( "Name", Name );

      if ( Component != null )
      {
        xmlComponent.AddOptionalAttribute( "Caption", Component.Text );
        xmlComponent.AddOptionalAttribute( "DefaultEventScript", Component.DefaultEventScript );
        xmlComponent.AddOptionalAttribute( "Name", Component.Name );
        xmlComponent.AddOptionalAttribute( "CustomClass", Component.CustomClass );
        xmlComponent.AddAttribute( "X", Component.X.ToString() );
        xmlComponent.AddAttribute( "Y", Component.Y.ToString() );
        xmlComponent.AddAttribute( "W", Component.Width.ToString() );
        xmlComponent.AddAttribute( "H", Component.Height.ToString() );
        //if ( Component.Edge != 0 )
        {
          xmlComponent.AddAttribute( "Edge", ( (uint)Component.VisualFlags ).ToString() );
        }
        if ( Component.Flags != 0 )
        {
          xmlComponent.AddAttribute( "Flags", ( (uint)Component.Flags ).ToString() );
        }
        if ( Component.TextAlignment != 0 )
        {
          xmlComponent.AddAttribute( "TextAlignment", ( (uint)Component.TextAlignment ).ToString() );
        }
        if ( ( Component.FontName.Length != 0 )
        &&   ( Component.FontName != Constants.ASSET_DEFAULT ) )
        {
          xmlComponent.AddAttribute( "Font", Component.FontName );
        }
        if ( !Component.Visible )
        {
          xmlComponent.AddAttribute( "Visible", Component.Visible.ToString() );
        }
        if ( !Component.Enabled )
        {
          xmlComponent.AddAttribute( "Enabled", Component.Enabled.ToString() );
        }
        if ( Component.Style != 0 )
        {
          xmlComponent.AddAttribute( "Style", ( (uint)Component.Style ).ToString() );
        }
        if ( Component.Dock != 0 )
        {
          xmlComponent.AddAttribute( "Dock", ( (uint)Component.Dock ).ToString() );
        }
        if ( Component.Anchor != 0 )
        {
          xmlComponent.AddAttribute( "Anchor", ( (uint)Component.Anchor ).ToString() );
        }
        if ( Component.HotTipID != -1 )
        {
          xmlComponent.AddAttribute( "HottipID", Component.HotTipID.ToString() );
        }
        if ( !string.IsNullOrEmpty( Component.HotTipText ) )
        {
          xmlComponent.AddAttribute( "HotTipText", Component.HotTipText );
        }
        xmlComponent.AddAttribute( "ID", Component.ID.ToString() );
        if ( Component.UserData != 0 )
        {
          xmlComponent.AddAttribute( "UserData", Component.UserData.ToString() );
        }
        if ( !string.IsNullOrEmpty( Component.UserText ) )
        {
          xmlComponent.AddAttribute( "UserText", Component.UserText );
        }

        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.EDGE_TOP_LEFT ) )
        {
          xmlComponent.AddAttribute( "EdgeTopLeft", Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_LEFT] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.EDGE_TOP ) )
        {
          xmlComponent.AddAttribute( "EdgeTop", Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.EDGE_TOP_RIGHT ) )
        {
          xmlComponent.AddAttribute( "EdgeTopRight", Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_TOP_RIGHT] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.EDGE_LEFT ) )
        {
          xmlComponent.AddAttribute( "EdgeLeft", Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_LEFT] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.EDGE_RIGHT ) )
        {
          xmlComponent.AddAttribute( "EdgeRight", Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_RIGHT] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.EDGE_BOTTOM_LEFT ) )
        {
          xmlComponent.AddAttribute( "EdgeBottomLeft", Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM_LEFT] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.EDGE_BOTTOM ) )
        {
          xmlComponent.AddAttribute( "EdgeBottom", Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.EDGE_BOTTOM_RIGHT ) )
        {
          xmlComponent.AddAttribute( "EdgeBottomRight", Component.TextureSectionNames[(int)DecentForms.SectionType.EDGE_BOTTOM_RIGHT] );
        }

        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeTopLeft", Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP_LEFT] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.SUNKEN_EDGE_TOP ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeTop", Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeTopRight", Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_TOP_RIGHT] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.SUNKEN_EDGE_LEFT ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeLeft", Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_LEFT] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.SUNKEN_EDGE_RIGHT ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeRight", Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_RIGHT] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeBottomLeft", Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.SUNKEN_EDGE_BOTTOM ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeBottom", Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM] );
        }
        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeBottomRight", Component.TextureSectionNames[(int)DecentForms.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] );
        }

        if ( IsTextureSectionNameSet( Component, DecentForms.SectionType.BACKGROUND ) )
        {
          xmlComponent.AddAttribute( "Background", Component.TextureSectionNames[(int)DecentForms.SectionType.BACKGROUND] );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.BUTTON ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.Button", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.BUTTON_MOUSEOVER ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ButtonMouseOver", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_MOUSEOVER ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.BUTTON_PUSHED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ButtonPushed", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_PUSHED ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.BUTTON_DISABLED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ButtonDisabled", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.BUTTON_DISABLED ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.TOGGLE_MINUS ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ToggleMinus", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.TOGGLE_MINUS ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.TOGGLE_PLUS ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.TogglePlus", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.TOGGLE_PLUS ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.ARROW_UP ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowUp", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.ARROW_UP_MOUSEOVER ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowUpMouseOver", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_MOUSEOVER ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.ARROW_UP_PUSHED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowUpPushed", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_PUSHED ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.ARROW_UP_DISABLED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowUpDisabled", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_UP_DISABLED ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.ARROW_DOWN ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowDown", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.ARROW_DOWN_MOUSEOVER ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowDownMouseOver", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_MOUSEOVER ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.ARROW_DOWN_PUSHED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowDownPushed", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_PUSHED ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.ARROW_DOWN_DISABLED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowDownDisabled", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.ARROW_DOWN_DISABLED ) );
        }

        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.CHECKBOX_CHECK ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.CheckboxCheck", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.CHECKBOX_CHECK ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.CHECKBOX_CHECKED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.CheckboxChecked", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.CHECKBOX_CHECKED ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.CHECKBOX_UNCHECKED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.CheckboxUnchecked", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.CHECKBOX_UNCHECKED ) );
        }

        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.RADIOBUTTON_CHECKED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.RadioChecked", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.RADIOBUTTON_CHECKED ) );
        }
        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.RADIOBUTTON_UNCHECKED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.RadioUnchecked", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.RADIOBUTTON_UNCHECKED ) );
        }

        if ( Component.DirectCustomSection( DecentForms.CustomTextureSections.SLIDER ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.Slider", Component.CustomTextureSectionName( DecentForms.CustomTextureSections.SLIDER ) );
        }

        // overridden colors
        SaveColorToAttribute( DecentForms.ColorIndex.ACTIVEBORDER, "Color.ACTIVEBORDER", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.ACTIVECAPTION, "Color.ACTIVECAPTION", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.APPWORKSPACE, "Color.APPWORKSPACE", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.BACKGROUND, "Color.BACKGROUND", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.BTNFACE, "Color.BTNFACE", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.BTNHIGHLIGHT, "Color.BTNHIGHLIGHT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.BTNSHADOW, "Color.BTNSHADOW", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.BTNTEXT, "Color.BTNTEXT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.CAPTIONTEXT, "Color.CAPTIONTEXT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.CURSOR, "Color.CURSOR", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.FOCUS_RECT, "Color.FOCUS_RECT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.GRADIENTACTIVECAPTION, "Color.GRADIENTACTIVECAPTION", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.GRADIENTINACTIVECAPTION, "Color.GRADIENTINACTIVECAPTION", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.GRAYTEXT, "Color.GRAYTEXT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.HIGHLIGHT, "Color.HIGHLIGHT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.HIGHLIGHTTEXT, "Color.HIGHLIGHTTEXT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.HOTLIGHT, "Color.HOTLIGHT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.HOTLIGHTTEXT, "Color.HOTLIGHTTEXT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.HOTTIP_BACKGROUND, "Color.HOTTIP_BACKGROUND", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.HOTTIP_TEXT, "Color.HOTTIP_TEXT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.INACTIVEBORDER, "Color.INACTIVEBORDER", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.INACTIVECAPTION, "Color.INACTIVECAPTION", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.INACTIVECAPTIONTEXT, "Color.COL_INACTIVECAPTIONTEXT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.INFOBK, "Color.INFOBK", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.INFOTEXT, "Color.INFOTEXT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.MENU, "Color.MENU", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.MENUBAR, "Color.MENUBAR", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.MENUHILIGHT, "Color.MENUHILIGHT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.MENUTEXT, "Color.MENUTEXT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.NC_AREA, "Color.NC_AREA", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.SCROLLBAR, "Color.SCROLLBAR", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.THIN_BORDER, "Color.THIN_BORDER", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.THREEDDKSHADOW, "Color.THREEDDKSHADOW", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.THREEDDLIGHT, "Color.THREEDDLIGHT", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.WINDOW, "Color.WINDOW", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.WINDOWFRAME, "Color.WINDOWFRAME", xmlComponent, Component );
        SaveColorToAttribute( DecentForms.ColorIndex.WINDOWTEXT, "Color.WINDOWTEXT", xmlComponent, Component );

        Component.PropertiesToXML( xmlComponent );

        if ( Component is SplitterPanel )
        {
          int x = 2;
        }

        foreach ( GUIElement guiElement in Childs )
        {
          if ( guiElement.Component.IsHiddenInDesigner )
          {
            continue;
          }

          GR.Strings.XMLElement   xmlElementChild = guiElement.ToXML();
          xmlComponent.AddChild( xmlElementChild );
        }
      }

      return xmlComponent;
    }



    private bool IsTextureSectionNameSet( DecentForms.Control Component, DecentForms.SectionType SectionType )
    {
      if ( ( Component.TextureSectionNames[(int)SectionType] != null )
      &&   ( Component.TextureSectionNames[(int)SectionType] != Constants.ASSET_DEFAULT ) )
      {
        return true;
      }
      return false;
    }



    private DragPoint DetermineDragPoint( int x, int y, out GUIElement dragElement )
    {
      dragElement = null;
      GUIElement topElement = TopParentElement();
      foreach ( System.Windows.Forms.TreeNode node in Project.AssetTree.SelectedNodes )
      {
        if ( node.Tag is GUIElement )
        {
          GUIElement element = (GUIElement)node.Tag;
          if ( element.TopParentElement() == topElement )
          {
            List<DragPoint> dragPoints = BuildDragPointList( element.Component );
            foreach ( DragPoint point in dragPoints )
            {
              if ( ( x >= point.Position.X - point.DragOffsetLeft )
              &&   ( x <= point.Position.X + point.DragOffsetRight )
              &&   ( y >= point.Position.Y - point.DragOffsetTop )
              &&   ( y <= point.Position.Y + point.DragOffsetBottom ) )
              {
                dragElement = element;
                return point;
              }
            }
          }
        }
      }
      return null;
    }



    private bool HandleStartDrag( DragPoint point, GUIElement dragElement )
    {
      if ( point == null )
      {
        return false;
      }
      m_Dragging          = true;
      m_DraggingComponent = dragElement.Component;
      m_DragPoint         = point;

      if ( point.DragType == DragPoint.Type.MOVE )
      {
        if ( System.Windows.Forms.Control.ModifierKeys == System.Windows.Forms.Keys.Control )
        {
          // clone!
          List<GUIElement>    clonedElements = new List<GUIElement>();
          List<System.Windows.Forms.TreeNode>   clonedElementNodes = new List<System.Windows.Forms.TreeNode>();

          foreach ( var component in m_SelectedElements )
          {
            System.Windows.Forms.TreeNode cloneNode = Project.ProjectForm.CloneNodeAndAsset( component.m_Node );
            if ( cloneNode != null )
            {
              clonedElements.Add( (AssetStudio.Assets.GUIElement)cloneNode.Tag );
              clonedElementNodes.Add( cloneNode );
            }
            if ( ( cloneNode != null )
            &&   ( component.Component == m_DraggingComponent ) )
            {
              m_DraggingComponent = ( (AssetStudio.Assets.GUIElement)cloneNode.Tag ).Component;
            }
          }
          Project.AssetTree.SelectedNodes = clonedElementNodes;
          m_SelectedElements = clonedElements;
          Modified = true;
        }
      }
      return true;
    }



    private void SnapCoordinates( DecentForms.Control ComponentToSnapTo, Set<PotentialSnapInfo> PotentialPos, ref int X, ref int Y )
    {
      if ( ( m_DragPoint.DragType == DragPoint.Type.MOVE )
      ||   ( m_DragPoint.DragType == DragPoint.Type.LEFT_RIGHT )
      ||   ( m_DragPoint.DragType == DragPoint.Type.DIAGONAL_UL_LR )
      ||   ( m_DragPoint.DragType == DragPoint.Type.DIAGONAL_UR_LL ) )
      {
        int closestDistance = 2048;
        int closestX = 0;
        PotentialSnapInfo   potSnapInfo = null;

        foreach ( var pos in PotentialPos )
        {
          if ( !pos.SnapHorz )
          {
            continue;
          }
          int distance = Math.Abs( pos.SnapPos - X );
          if ( ( distance < 10 )
          &&   ( distance < closestDistance ) )
          {
            closestX          = pos.SnapPos;
            closestDistance   = distance;
            potSnapInfo       = pos;
          }
        }
        if ( potSnapInfo != null )
        {
          //Debug.Log( "Snapped X: " + potSnapInfo.Category + " of " + potSnapInfo.SnapToElement.Caption + "/" + potSnapInfo.SnapToElement.ID + " at " + X + " to " + closestX );
          X = closestX;

          var color = 0xffffffff;
          if ( potSnapInfo.Category == SnapCategory.TEXT_BOTTOM_LINE )
          {
            color = 0xffff00ff;
          }
          m_DragHelpLines.Add( new DragHelpLine() { LinePos = X, SnapHorz = true, ReferenceComponent = potSnapInfo.SnapToElement, Color = color } );
        }
      }
      if ( ( m_DragPoint.DragType == DragPoint.Type.MOVE )
      ||   ( m_DragPoint.DragType == DragPoint.Type.UP_DOWN )
      ||   ( m_DragPoint.DragType == DragPoint.Type.DIAGONAL_UL_LR )
      ||   ( m_DragPoint.DragType == DragPoint.Type.DIAGONAL_UR_LL ) )
      {
        int closestDistance = 2048;
        int closestY = 0;
        PotentialSnapInfo   potSnapInfo = null;

        foreach ( var pos in PotentialPos )
        {
          if ( pos.SnapHorz )
          {
            continue;
          }

          int distance = Math.Abs( pos.SnapPos - Y );
          if ( ( distance < 10 )
          &&   ( distance < closestDistance ) )
          {
            closestY = pos.SnapPos;
            closestDistance = distance;
            potSnapInfo     = pos;
          }
        }
        if ( potSnapInfo != null )
        {
          Y = closestY;
          var color = 0xffffffff;
          if ( potSnapInfo.Category == SnapCategory.TEXT_BOTTOM_LINE )
          {
            color = 0xffff00ff;
          }

          m_DragHelpLines.Add( new DragHelpLine() { LinePos = Y, SnapHorz = false, ReferenceComponent = potSnapInfo.SnapToElement, Color = color } );
          //Debug.Log( "Snapped Y: " + potSnapInfo.Category + " of " + potSnapInfo.SnapToElement.Caption );
        }
      }
    }



    private void SnapCoordinate( ref int X, ref int Y )
    {
      GUIElement  topElement = TopParentElement();
      var         displayedComponent = TopParentComponent();

      var potentialPos = new GR.Collections.Set<PotentialSnapInfo>();

      CollectSnapCoordinates( displayedComponent, potentialPos );

      SnapCoordinates( displayedComponent, potentialPos, ref X, ref Y );
    }



    private void CollectSnapCoordinates( DecentForms.Control ComponentToSnapTo, Set<PotentialSnapInfo> PotentialPos )
    {
      //Debug.Log( "Collect snap coords from " + ComponentToSnapTo.Caption + "/" + ComponentToSnapTo.ID );
      if ( ComponentToSnapTo == this.Component )
      {
        return;
      }
      foreach ( var child in ComponentToSnapTo.Controls )
      {
        if ( child != m_DraggingComponent )
        {
          CollectSnapCoordinates( child, PotentialPos );
        }
      }
      int     componentDistance = 4;

      if ( Component.Parent != null )
      {
        int     insetDistance = 10;

        // client rect
        int     x = 0;
        int     y = 0;
        Component.Parent.ClientToScreen( ref x, ref y );

        // client upper left
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = Component.Parent, SnapPos = x, Category = SnapCategory.LO_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = Component.Parent, SnapPos = y, Category = SnapCategory.LO_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = Component.Parent, SnapPos = x + insetDistance, Category = SnapCategory.LO_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = Component.Parent, SnapPos = y + insetDistance, Category = SnapCategory.LO_BORDER } );

        // client lower right
        x = Component.Parent.ClientRectangle.Width - 1;
        y = Component.Parent.ClientRectangle.Height - 1;
        Component.Parent.ClientToScreen( ref x, ref y );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = Component.Parent, SnapPos = x, Category = SnapCategory.HI_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = Component.Parent, SnapPos = y, Category = SnapCategory.HI_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = Component.Parent, SnapPos = x - insetDistance, Category = SnapCategory.HI_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = Component.Parent, SnapPos = y - insetDistance, Category = SnapCategory.HI_BORDER } );

        // client center
        x = Component.Parent.ClientRectangle.Width / 2;
        y = Component.Parent.ClientRectangle.Height / 2;
        Component.Parent.ClientToScreen( ref x, ref y );

        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = Component.Parent, SnapPos = x, Category = SnapCategory.CENTER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = Component.Parent, SnapPos = y, Category = SnapCategory.CENTER } );
      }
      if ( ComponentToSnapTo != null )
      {
        // window pos
        int x = ComponentToSnapTo.Location.X;
        int y = ComponentToSnapTo.Location.Y;
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = ComponentToSnapTo, SnapPos = x, Category = SnapCategory.LO_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = ComponentToSnapTo, SnapPos = y, Category = SnapCategory.LO_BORDER } );

        // window lower right
        x = ComponentToSnapTo.Location.X + ComponentToSnapTo.Width - 1;
        y = ComponentToSnapTo.Location.Y + ComponentToSnapTo.Height - 1;
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = ComponentToSnapTo, SnapPos = x, Category = SnapCategory.HI_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = ComponentToSnapTo, SnapPos = y, Category = SnapCategory.HI_BORDER } );

        // window center
        x = ComponentToSnapTo.Location.X + ComponentToSnapTo.Width / 2;
        y = ComponentToSnapTo.Location.Y + ComponentToSnapTo.Height / 2;
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = ComponentToSnapTo, SnapPos = x, Category = SnapCategory.CENTER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = ComponentToSnapTo, SnapPos = y, Category = SnapCategory.CENTER } );

        // with 5px distance between borders
        int xOffsetToLeftBorder = 0;
        int yOffsetToTopBorder = 0;
        if ( ( m_DragPoint.DragEdge == DragPoint.Edge.CENTER )
        ||   ( m_DragPoint.DragEdge == DragPoint.Edge.BOTTOM )
        ||   ( m_DragPoint.DragEdge == DragPoint.Edge.TOP ) )
        {
          xOffsetToLeftBorder = -Component.Width / 2;
        }
        if ( ( m_DragPoint.DragEdge == DragPoint.Edge.BOTTOM_RIGHT )
        ||   ( m_DragPoint.DragEdge == DragPoint.Edge.RIGHT )
        ||   ( m_DragPoint.DragEdge == DragPoint.Edge.TOP_RIGHT ) )
        {
          xOffsetToLeftBorder = -Component.Width;
        }
        if ( ( m_DragPoint.DragEdge == DragPoint.Edge.CENTER )
        ||   ( m_DragPoint.DragEdge == DragPoint.Edge.LEFT )
        ||   ( m_DragPoint.DragEdge == DragPoint.Edge.RIGHT ) )
        {
          yOffsetToTopBorder = -Component.Height / 2;
        }
        if ( ( m_DragPoint.DragEdge == DragPoint.Edge.BOTTOM_RIGHT )
        ||   ( m_DragPoint.DragEdge == DragPoint.Edge.BOTTOM )
        ||   ( m_DragPoint.DragEdge == DragPoint.Edge.BOTTOM_LEFT ) )
        {
          yOffsetToTopBorder = -Component.Height;
        }
        xOffsetToLeftBorder = 0;
        yOffsetToTopBorder = 0;

        // edges
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = ComponentToSnapTo, SnapPos = ComponentToSnapTo.Location.X + ComponentToSnapTo.Width - 1 - componentDistance - xOffsetToLeftBorder, Category = SnapCategory.LO_OFFSET_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = ComponentToSnapTo, SnapPos = ComponentToSnapTo.Location.X + ComponentToSnapTo.Width - 1 + componentDistance - xOffsetToLeftBorder, Category = SnapCategory.HI_OFFSET_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = ComponentToSnapTo, SnapPos = ComponentToSnapTo.Location.Y + ComponentToSnapTo.Height - 1 - componentDistance - yOffsetToTopBorder, Category = SnapCategory.LO_OFFSET_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = ComponentToSnapTo, SnapPos = ComponentToSnapTo.Location.Y + ComponentToSnapTo.Height - 1 + componentDistance - yOffsetToTopBorder, Category = SnapCategory.HI_OFFSET_BORDER } );

        // text bottom line snap
        CollectControlSpecificSnapInfos( ComponentToSnapTo, PotentialPos );
      }
    }



    private void CollectControlSpecificSnapInfos( Control componentToSnapTo, Set<PotentialSnapInfo> potentialPos )
    {
      if ( ( componentToSnapTo is DecentForms.TextBox )
      ||   ( componentToSnapTo is DecentForms.Label ) )
      {
        if ( ( componentToSnapTo.TextAlignment & TextAlignment.MULTILINE ) == 0 )
        {
          int textBottomLine = componentToSnapTo.Font.MeasureText().Height;
          potentialPos.Add( new PotentialSnapInfo() 
            { 
              SnapHorz      = false, 
              SnapToElement = componentToSnapTo, 
              SnapPos       = componentToSnapTo.Location.Y + textBottomLine, 
              Category      = SnapCategory.TEXT_BOTTOM_LINE 
            } );
        }
      }
    }



    private void HandleDragging( int X, int Y )
    {
      if ( !m_Dragging )
      {
        return;
      }

      m_DragHelpLines.Clear();

      if ( m_DragPoint.SnapCoords )
      {
        SnapCoordinate( ref X, ref Y );
      }

      var parent = m_DraggingComponent.Parent;
      if ( parent != null )
      {
        parent.ScreenToClient( ref X, ref Y );
      }

      int newX      = m_DraggingComponent.X;
      int newY      = m_DraggingComponent.Y;
      int newWidth  = m_DraggingComponent.Width;
      int newHeight = m_DraggingComponent.Height;
      var anchorBitsToIgnore = AnchorStyles.NONE;

      switch ( m_DragPoint.DragType )
      {
        case DragPoint.Type.MOVE:
          if ( m_DragPoint.DragEdge == DragPoint.Edge.CENTER )
          {
            newX = X - m_DraggingComponent.Width / 2;
            newY = Y - m_DraggingComponent.Height / 2;
          }
          break;
        case DragPoint.Type.DIAGONAL_UL_LR:
          if ( m_DragPoint.DragEdge == DragPoint.Edge.TOP_LEFT )
          {
            newWidth = m_DraggingComponent.X + m_DraggingComponent.Width - X;
            newX = X;
            newHeight = m_DraggingComponent.Y + m_DraggingComponent.Height - Y;
            newY = Y;

            anchorBitsToIgnore = AnchorStyles.LEFT | AnchorStyles.TOP;
          }
          else if ( m_DragPoint.DragEdge == DragPoint.Edge.BOTTOM_RIGHT )
          {
            newWidth = X - m_DraggingComponent.X;
            newHeight = Y - m_DraggingComponent.Y;

            anchorBitsToIgnore = AnchorStyles.BOTTOM | AnchorStyles.RIGHT;
          }
          break;
        case DragPoint.Type.DIAGONAL_UR_LL:
          if ( m_DragPoint.DragEdge == DragPoint.Edge.BOTTOM_LEFT )
          {
            newWidth = m_DraggingComponent.X + m_DraggingComponent.Width - X;
            newX = X;
            newHeight = Y - m_DraggingComponent.Y;

            anchorBitsToIgnore = AnchorStyles.LEFT | AnchorStyles.BOTTOM;
          }
          else if ( m_DragPoint.DragEdge == DragPoint.Edge.TOP_RIGHT )
          {
            newWidth = X - m_DraggingComponent.X;
            newHeight = m_DraggingComponent.Y + m_DraggingComponent.Height - Y;
            newY = Y;

            anchorBitsToIgnore = AnchorStyles.RIGHT | AnchorStyles.TOP;
          }
          break;
        case DragPoint.Type.LEFT_RIGHT:
          if ( m_DragPoint.DragEdge == DragPoint.Edge.LEFT )
          {
            newWidth = m_DraggingComponent.X + m_DraggingComponent.Width - X;
            newX = X;
            anchorBitsToIgnore = AnchorStyles.LEFT;
          }
          else if ( m_DragPoint.DragEdge == DragPoint.Edge.RIGHT )
          {
            newWidth = X - m_DraggingComponent.X + 1;
            anchorBitsToIgnore = AnchorStyles.RIGHT;
          }
          else if ( m_DragPoint.DragEdge == DragPoint.Edge.INNER )
          {
            int x = X - m_DraggingComponent.X;
            if ( m_DraggingComponent is DecentForms.SplitterPanel )
            {
              var panel = (DecentForms.SplitterPanel)m_DraggingComponent;
              {
                panel.SetSplitterOffset( x );
                Invalidate();
              }
              /*
              else
              {
                newWidth = m_DraggingComponent.Width - x;
                newX = X;
                anchorBitsToIgnore = AnchorStyles.RIGHT;
              }*/
              return;
            }
          }
          break;
        case DragPoint.Type.UP_DOWN:
          if ( m_DragPoint.DragEdge == DragPoint.Edge.TOP )
          {
            newHeight = m_DraggingComponent.Y + m_DraggingComponent.Height - Y;
            newY = Y;
            anchorBitsToIgnore = AnchorStyles.TOP;
          }
          else if ( m_DragPoint.DragEdge == DragPoint.Edge.BOTTOM )
          {
            newHeight = Y - m_DraggingComponent.Y + 1;
            anchorBitsToIgnore = AnchorStyles.BOTTOM;
          }
          break;
      }

      if ( ( newX != m_DraggingComponent.X )
      ||   ( newY != m_DraggingComponent.Y )
      ||   ( newWidth != m_DraggingComponent.Width )
      ||   ( newHeight != m_DraggingComponent.Height ) )
      {
        int     deltaX = newX - m_DraggingComponent.X;
        int     deltaY = newY - m_DraggingComponent.Y;

        m_DraggingComponent.SuspendLayout();
        m_DraggingComponent.X       = newX;
        m_DraggingComponent.Y       = newY;
        m_DraggingComponent.Width   = newWidth;
        m_DraggingComponent.Height  = newHeight;

        m_DraggingComponent.UpdateAnchorOffsets();
        m_DraggingComponent.ResumeLayout();

        if ( m_DragPoint.DragType == DragPoint.Type.MOVE )
        {
          // also move other selected components
          foreach ( var component in m_SelectedElements )
          {
            if ( component.Component != m_DraggingComponent )
            {
              component.Component.X += deltaX;
              component.Component.Y += deltaY;
            }
          }
        }

        if ( m_DraggingComponent == ( (Assets.GUIElement)Project.m_CurrentItem ).Component )
        {
          // adjust properties
          AssetProps.GUIComponentProps props = (AssetProps.GUIComponentProps)Project.m_CurrentProps;
          props.RefreshProperties( Project.m_CurrentItem );
          Modified = true;
        }
        Invalidate();
      }
    }



    public override void OnSetCursor( int x, int y )
    {
      if ( m_Dragging )
      {
        return;
      }
      var point = DetermineDragPoint( x, y, out var dragElement );
      if ( point == null )
      {
        Component.RaiseControlEvent( ControlEvent.EventType.SET_CURSOR, x, y );
        return;
      }
      switch ( point.DragType )
      {
        case DragPoint.Type.MOVE:
          Cursor = System.Windows.Forms.Cursors.SizeAll;
          break;
        case DragPoint.Type.DIAGONAL_UL_LR:
          Cursor = System.Windows.Forms.Cursors.SizeNWSE;
          break;
        case DragPoint.Type.DIAGONAL_UR_LL:
          Cursor = System.Windows.Forms.Cursors.SizeNESW;
          break;
        case DragPoint.Type.LEFT_RIGHT:
          Cursor = System.Windows.Forms.Cursors.SizeWE;
          break;
        case DragPoint.Type.UP_DOWN:
          Cursor = System.Windows.Forms.Cursors.SizeNS;
          break;
      }
    }




    public override void OnMouse( int X, int Y, int Buttons, int Delta )
    {
      if ( ( Buttons & 1 ) == 1 )
      {
        if ( m_Dragging )
        {
          HandleDragging( X, Y );
          return;
        }
        if ( m_ButtonReleased )
        {
          GUIElement topElement = TopParentElement();
          var componentClicked = TopParentComponent();
          if ( componentClicked != null )
          {
            // start drag?
            var point = DetermineDragPoint( X, Y, out var dragElement );
            if ( HandleStartDrag( point, dragElement ) )
            {
              return;
            }

            componentClicked = componentClicked.ComponentAt( X - componentClicked.X, Y - componentClicked.Y );

            if ( componentClicked != null )
            {
              GUIElement    element = Project.FindGUIElementByComponent( componentClicked );

              bool handled = HandleLeftClickOnElement( element, componentClicked, X - componentClicked.X, Y - componentClicked.Y );

              if ( componentClicked != ( (Assets.GUIElement)Project.m_CurrentItem ).Component )
              {
                Project.ProjectForm.SelectItem( element );
              }

              if ( !handled )
              {
                if ( ( System.Windows.Forms.Control.ModifierKeys & System.Windows.Forms.Keys.Control ) == System.Windows.Forms.Keys.Control )
                {
                  if ( Project.AssetTree.SelectedNodes.Contains( element.m_Node ) )
                  {
                    Project.AssetTree.UnselectNode( element.m_Node );
                    m_SelectedElements.Remove( element );
                  }
                  else
                  {
                    Project.AssetTree.SelectNode( element.m_Node, true );
                    m_SelectedElements.Add( element );
                  }
                }
                else if ( element != null )
                {
                  // replace selection
                  Project.AssetTree.SelectNode( element.m_Node );
                  Project.AssetTree.SelectedNode = element.m_Node;

                  m_SelectedElements.Clear();
                  m_SelectedElements.Add( element );
                }
              }
              Invalidate();
            }
            else if ( m_SelectedElements.Any() )
            {
              Project.ProjectForm.SelectItem( topElement );
              m_SelectedElements.Clear();
              Project.AssetTree.SelectedNode = null;
              Invalidate();
            }
          }
          
          m_ButtonReleased = false;
        }
      }
      else
      {
        m_ButtonReleased = true;
        if ( m_Dragging )
        {
          OnDragRelease( X, Y );
        }
      }

      if ( ( Buttons & 2 ) == 2 )
      {
        if ( m_Button2Released )
        {
          m_Button2Released = false;

          // context menu?
          GUIElement topElement = TopParentElement();
          var componentClicked = TopParentComponent();
          if ( componentClicked != null )
          {
            componentClicked = componentClicked.ComponentAt( X - componentClicked.X, Y - componentClicked.Y );
            if ( componentClicked != null )
            {
              GUIElement    element = Project.FindGUIElementByComponent( componentClicked );

              HandleRightClickOnElement( element, X, Y );
            }
          }
        }
      }
      else
      {
        m_Button2Released = true;
      }
      base.OnMouse( X, Y, Buttons, Delta );
    }



    private void OnDragRelease( int x, int y )
    {
      GUIElement topElement = TopParentElement();
      var componentClicked = TopParentComponent();
      if ( componentClicked != null )
      {
        m_DraggingComponent.Visible = false;
        var componentAt = componentClicked.ComponentAt( x - componentClicked.X, y - componentClicked.Y );
        m_DraggingComponent.Visible = true;
        if ( ( componentAt != null )
        &&   ( componentAt != m_DraggingComponent )
        &&   ( componentAt != m_DraggingComponent.Parent )
        &&   ( !componentAt.IsAncestor( m_DraggingComponent ) )
        &&   ( !componentAt.HasAttribute<DecentForms.ControlNonParentAttribute>() )
        &&   ( !m_DraggingComponent.HasAttribute<DecentForms.ControlCannotChangeParent>() ) )
        {
          var parent = m_DraggingComponent.Parent;
          if ( parent != null )
          {
            // detach
            var location = m_DraggingComponent.Location;

            parent.Controls.Remove( m_DraggingComponent );
            m_DraggingComponent.Parent = null;

            var parentElement = Project.FindGUIElementByComponent( parent );
            var draggedElement = Project.FindGUIElementByComponent( m_DraggingComponent );
            parentElement.m_Node.Nodes.Remove( draggedElement.m_Node );

            // attach
            var newParentElement = Project.FindGUIElementByComponent( componentAt );
            componentAt.Controls.Add( m_DraggingComponent );
            m_DraggingComponent.Parent = componentAt;
            newParentElement.m_Node.Nodes.Add( draggedElement.m_Node );

            componentAt.ScreenToClient( ref location.X, ref location.Y );
            m_DraggingComponent.X = location.X;
            m_DraggingComponent.Y = location.Y;

            Invalidate();
          }
        }
      }
      m_Dragging          = false;
      m_DraggingComponent = null;
      m_DragPoint         = null;
      m_DragHelpLines.Clear();
    }



    private bool HandleLeftClickOnElement( GUIElement element, DecentForms.Control component, int x, int y )
    {
      if ( element != null )
      {
        switch ( element.ComponentClass.ToUpper() )
        {
          case "TABCONTROL":
            {
              var tab = element.Component as TabControl;

              for ( int i = 0; i < tab.Tabs.Count; ++i )
              {
                if ( tab.GetTabButtonRect( i ).Contains( x, y ) )
                {
                  tab.SelectedTabIndex = i;
                  Invalidate();
                  return true;
                }
              }
            }
            break;
        }
      }
      return false;
    }



    private void HandleRightClickOnElement( GUIElement element, int x, int y )
    {
      _ContextMenuElement = element;
      var contextMenu = new System.Windows.Forms.ContextMenuStrip();

      switch ( element.ComponentClass.ToUpper() )
      {
        case "TABCONTROL":
          {
            var tab = element.Component as DecentForms.TabControl;
            contextMenu.Items.Add( "Add Tab", null, OnAddTab );
            if ( tab.SelectedTabIndex != -1 )
            {
              contextMenu.Items.Add( "Delete Tab", null, OnDeleteTab );
            }
          }
          break;
      }
      if ( contextMenu.Items.Count > 0 )
      {
        contextMenu.Items.Add( new System.Windows.Forms.ToolStripSeparator() );
      }
      contextMenu.Items.Add( "Delete", null, OnDeleteComponent );

      contextMenu.Show( Project.MainForm.PanelView, new System.Drawing.Point( x, y ) );
    }



    private void OnDeleteTab( object sender, EventArgs e )
    {
      var element = _ContextMenuElement as GUIElement;
      var tab = element.Component as DecentForms.TabControl;
      var tabElement = element.Childs[tab.SelectedTabIndex];

      var parentNode = element.m_Node;
      element.m_Node.Nodes[tab.SelectedTabIndex].Remove();
      tab.RemoveTab( tab.SelectedTabIndex );
      element.Childs.Remove( tabElement );

      Project.AssetTree.SelectNode( parentNode, false );
      Invalidate();
    }



    private void OnAddTab( object sender, EventArgs e )
    {
      var element = _ContextMenuElement as GUIElement;
      var tab = element.Component as DecentForms.TabControl;

      tab.AddTab( "New Tab" );
      Invalidate();

      var tabElement = new GUIElement();
      tabElement.Component      = tab.Tabs[tab.Tabs.Count - 1];
      tabElement.ComponentClass = "TabPage";
      element.AddChild( tabElement );
      tabElement.Project = element.Project;

      var tabNode = new System.Windows.Forms.TreeNode( tab.Tabs[tab.Tabs.Count - 1].Name );
      tabNode.Tag = tabElement;
      tabElement.m_Node = tabNode;  
      element.m_Node.Nodes.Add( tabNode );
    }



    private void OnDeleteComponent( object sender, EventArgs e )
    {
      Project.MainForm.DeleteItemByNode( _ContextMenuElement.m_Node );
    }



    public override void OnInit()
    {
      base.OnInit();

      foreach ( GUIElement child in Childs )
      {
        child.OnInit();
      }

      if ( Component == null )
      {
        return;
      }

    }



    public override void AddChild( Item NewChild )
    {
      if ( !( NewChild is GUIElement ) )
      {
        throw new Exception( "Added a non GUI element to a GUI element!" );
      }
      GUIElement element = (GUIElement)NewChild;
      AddChild( element );
      Component.Controls.Add( element.Component );
    }



    public override void RemoveChild( Item NewChild )
    {
      if ( !( NewChild is GUIElement ) )
      {
        throw new Exception( "Added a non GUI element to a GUI element!" );
      }

      GUIElement element = (GUIElement)NewChild;

      GUIElement.m_SelectedElements.Remove( element );
      Childs.Remove( element );
      Component.Controls.Remove( element.Component );
    }



    public override bool LoadResource( Xtreme.XMRenderer Renderer )
    {
      if ( Component is DecentForms.Screen )
      {
        var screen = (DecentForms.Screen)Component;

        if ( screen.ImageName.Length > 0 )
        {
          Assets.Image  img = (Assets.Image)Project.FindAsset(AssetType.IMAGE, screen.ImageName );
          if ( img != null )
          {
            screen.Image = new ImageX( new Xtreme.XMTextureSection( img.Texture, 0, 0, img.Texture.ImageSourceWidth, img.Texture.ImageSourceHeight, 0 ) );
          }
        }
      }
      return base.LoadResource( Renderer );
    }



    public override bool UnloadResource( Xtreme.XMRenderer Renderer )
    {

      return base.UnloadResource( Renderer );
    }



    private List<DragPoint> BuildDragPointList( DecentForms.Control Component )
    {
      List<DragPoint> dragPoints = new List<DragPoint>();

      if ( Component is DecentForms.SplitterPanel )
      {
        var panel = (DecentForms.SplitterPanel)Component;

        var rect = panel.GetSplitterRect();
        rect.Offset( Component.Location.X, Component.Location.Y );

        var dp = new DragPoint( rect.X, rect.Y, DragPoint.Type.LEFT_RIGHT, DragPoint.Edge.INNER );
        dp.DragOffsetLeft = 0;
        dp.DragOffsetTop = 0;
        dp.DragOffsetRight = rect.Width - 1;
        dp.DragOffsetBottom = rect.Height - 1;
        dp.SnapCoords = false;
        dragPoints.Add( dp );
      }

      if ( !Component.HasAttribute<DecentForms.ControlNonSizeableAttribute>() )
      {
        if ( ( Component.Dock != DockStyle.TOP )
        &&   ( Component.Dock != DockStyle.LEFT )
        &&   ( Component.Dock != DockStyle.RIGHT ) )
        {
          dragPoints.Add( new DragPoint( Component.Location.X + Component.Width / 2, Component.Location.Y, DragPoint.Type.UP_DOWN, DragPoint.Edge.TOP ) );
        }
        if ( ( Component.Dock != DockStyle.LEFT )
        &&   ( Component.Dock != DockStyle.TOP )
        &&   ( Component.Dock != DockStyle.BOTTOM ) )
        {
          dragPoints.Add( new DragPoint( Component.Location.X, Component.Location.Y + Component.Height / 2, DragPoint.Type.LEFT_RIGHT, DragPoint.Edge.LEFT ) );
        }
        if ( ( Component.Dock != DockStyle.RIGHT )
        &&   ( Component.Dock != DockStyle.TOP )
        &&   ( Component.Dock != DockStyle.BOTTOM ) )
        {
          dragPoints.Add( new DragPoint( Component.Location.X + Component.Width - 1, Component.Location.Y + Component.Height / 2, DragPoint.Type.LEFT_RIGHT, DragPoint.Edge.RIGHT ) );
        }
        if ( ( Component.Dock != DockStyle.BOTTOM )
        &&   ( Component.Dock != DockStyle.LEFT )
        &&   ( Component.Dock != DockStyle.RIGHT ) )
        {
          dragPoints.Add( new DragPoint( Component.Location.X + Component.Width / 2, Component.Location.Y + Component.Height - 1, DragPoint.Type.UP_DOWN, DragPoint.Edge.BOTTOM ) );
        }
      }
      if ( Component.Dock == DockStyle.NONE )
      {
        if ( !Component.HasAttribute<DecentForms.ControlNonMovableAttribute>() )
        {
          dragPoints.Add( new DragPoint( Component.Location.X + Component.Width / 2, Component.Location.Y + Component.Height / 2, DragPoint.Type.MOVE, DragPoint.Edge.CENTER ) );
        }
        if ( !Component.HasAttribute<DecentForms.ControlNonSizeableAttribute>() )
        {
          dragPoints.Add( new DragPoint( Component.Location.X, Component.Location.Y, DragPoint.Type.DIAGONAL_UL_LR, DragPoint.Edge.TOP_LEFT ) );
          dragPoints.Add( new DragPoint( Component.Location.X + Component.Width - 1, Component.Location.Y, DragPoint.Type.DIAGONAL_UR_LL, DragPoint.Edge.TOP_RIGHT ) );
          dragPoints.Add( new DragPoint( Component.Location.X, Component.Location.Y + Component.Height - 1, DragPoint.Type.DIAGONAL_UR_LL, DragPoint.Edge.BOTTOM_LEFT ) );
          dragPoints.Add( new DragPoint( Component.Location.X + Component.Width - 1, Component.Location.Y + Component.Height - 1, DragPoint.Type.DIAGONAL_UL_LR, DragPoint.Edge.BOTTOM_RIGHT ) );
        }
      }
      return dragPoints;
    }



    private void LayoutEvenlySpaceHorz()
    {
      if ( m_SelectedElements.Count <= 2 )
      {
        return;
      }

      GR.Collections.MultiMap<int,GUIElement>     sortedItems = new GR.Collections.MultiMap<int,GUIElement>(); 

      foreach ( GUIElement element in m_SelectedElements )
      {
        sortedItems.Add( element.Component.Location.X, element );
      }
      int   minx = sortedItems.FirstKey;
      int   maxx = sortedItems.LastKey;

      int   elementIndex = 0;
      foreach ( KeyValuePair<int,GUIElement> gui in sortedItems )
      {
        int     X = minx + (int)( ( ( maxx - minx ) * elementIndex ) / ( sortedItems.Count - 1 ) );
        int     Y = gui.Value.Component.Location.Y;

        var parent = gui.Value.Component.Parent;
        if ( parent != null )
        {
          parent.ScreenToClient( ref X, ref Y );
        }

        if ( X != gui.Value.Component.X )
        {
          gui.Value.Component.X       = X;

          if ( gui.Value.Component == ( (Assets.GUIElement)Project.m_CurrentItem ).Component )
          {
            // adjust properties
            AssetProps.GUIComponentProps props = (AssetProps.GUIComponentProps)Project.m_CurrentProps;

            props.RefreshProperties( Project.m_CurrentItem );
          }
        }
        ++elementIndex;
      }
      Invalidate();
      Modified = true;
    }



    private void LayoutCenterHorz()
    {
      if ( ( m_SelectedElements.Count == 0 )
      ||   ( m_SelectedElements[0].Parent == null ) )
      {
        return;
      }

      int minX = 1000000;
      int maxX = -1000000;
      var leftMostComponent = new DecentForms.Control( Project.GUIManager );

      foreach ( GUIElement element in m_SelectedElements )
      {
        if ( element.Component.Location.X < minX )
        {
          minX = element.Component.Location.X;
          leftMostComponent = element.Component;
        }
        if ( element.Component.Location.X + element.Component.Width > maxX )
        {
          maxX = element.Component.Location.X + element.Component.Width;
        }
      }
      int dx = ( m_SelectedElements[0].Parent.Component.ClientRectangle.Width - ( maxX - minX ) ) / 2 - leftMostComponent.Location.X;

      foreach ( GUIElement element in m_SelectedElements )
      {
        element.Component.X += dx;
        if ( element.Component == ( (Assets.GUIElement)Project.m_CurrentItem ).Component )
        {
          // adjust properties
          AssetProps.GUIComponentProps props = (AssetProps.GUIComponentProps)Project.m_CurrentProps;

          props.RefreshProperties( Project.m_CurrentItem );
        }
      }
      Invalidate();
      Modified = true;
    }



    private void LayoutCenterVert()
    {
      if ( ( m_SelectedElements.Count == 0 )
      ||   ( m_SelectedElements[0].Parent == null ) )
      {
        return;
      }

      int minY = 1000000;
      int maxY = -1000000;
     var topMostComponent = new DecentForms.Control( Project.GUIManager );

      foreach ( GUIElement element in m_SelectedElements )
      {
        if ( element.Component.Location.Y < minY )
        {
          minY = element.Component.Location.Y;
          topMostComponent = element.Component;
        }
        if ( element.Component.Location.Y + element.Component.Height > maxY )
        {
          maxY = element.Component.Location.Y + element.Component.Height;
        }
      }
      int dy = ( m_SelectedElements[0].Parent.Component.ClientRectangle.Height - ( maxY - minY ) ) / 2 - topMostComponent.Location.Y;

      foreach ( GUIElement element in m_SelectedElements )
      {
        element.Component.Y += dy;
        if ( element.Component == ( (Assets.GUIElement)Project.m_CurrentItem ).Component )
        {
          // adjust properties
          AssetProps.GUIComponentProps props = (AssetProps.GUIComponentProps)Project.m_CurrentProps;

          props.RefreshProperties( Project.m_CurrentItem );
        }
      }
      Invalidate();
      Modified = true;
    }



    public void ToolStripButtonPushed( ToolStripEffect Effect )
    {
      switch ( Effect )
      {
        case ToolStripEffect.LAYOUT_CENTER_HORZ:
          LayoutCenterHorz();
          break;
        case ToolStripEffect.LAYOUT_CENTER_VERT:
          LayoutCenterVert();
          break;
        case ToolStripEffect.LAYOUT_CENTER_BOTH:
          LayoutCenterHorz();
          LayoutCenterVert();
          break;
      }
    }



    public override void OnProjectLoadComplete()
    {
      if ( Component != null )
      {
        //Component.OnProjectLoadComplete( Project );

        if ( Component.FontName.Length != 0 )
        {
          var projectFont = ( (Assets.Font)Project.FindAsset( AssetType.FONT, Component.FontName ) );
          if ( projectFont != null )
          {
            Component.Font = new DecentForms.FontX( projectFont.XFont );
          }
        }
      }
      base.OnProjectLoadComplete();

      string captionFromDB = "";

      Assets.AssetTextbase textAsset = (Assets.AssetTextbase)Project.FindAsset( AssetType.TEXT_BASE, Project.GUIManager.DatabaseAsset );
      if ( textAsset != null )
      {
        GR.Text.Textbase.Table table = textAsset.m_Textbase.FindTable( Project.GUIManager.DatabaseTable );
        if ( table != null )
        {
          captionFromDB = table.Entry( (int)Component.ID );
        }
      }
      if ( Component != null )
      {
        if ( ( Component.Flags & DecentForms.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 )
        {
          Component.Text = captionFromDB;
          m_Node.Text = captionFromDB;
        }
        else if ( Component.Name != "" )
        {
          m_Node.Text = Component.ID.ToString() + ":" + Component.Name;
        }
        else
        {
          m_Node.Text = Component.ID.ToString() + ":" + Component.Text;
        }

        for ( int i = 0; i < Component.TextureSectionNames.Length; ++i )
        {
          ImageSection  section = Project.FindAsset( AssetType.IMAGE_SECTION, Component.TextureSectionNames[i] ) as ImageSection;
          if ( section != null )
          {
            Component.TextureSection[i] = new DecentForms.ImageX( section.Section );
          }
        }
        foreach ( DecentForms.CustomTextureSections customSection in System.Enum.GetValues( typeof( DecentForms.CustomTextureSections ) ) )
        {
          var sectionName = Component.CustomTextureSectionName( customSection );
          if ( sectionName != null )
          {
            ImageSection section = Project.FindAsset( AssetType.IMAGE_SECTION, sectionName ) as ImageSection;
            if ( section != null )
            {
              Component.SetCustomTextureSection( customSection, new DecentForms.ImageX( section.Section ) );
            }
          }
        }
        if ( Component is DecentForms.ImagePanel )
        {
          var image = (DecentForms.ImagePanel)Component;

          ImageSection section = Project.FindAsset( AssetType.IMAGE_SECTION, image.ImageName ) as ImageSection;
          if ( section != null )
          {
            image.Image = new ImageX( section.Section );
          }
        }
        if ( Component is DecentForms.SplitterPanel )
        {
          if ( Component.Controls.Count == 4 )
          {
            var panel = (DecentForms.SplitterPanel)Component;
            panel.Panel1 = (DecentForms.SplitterPanelPane)Component.Controls[2];
            panel.Panel2 = (DecentForms.SplitterPanelPane)Component.Controls[3];

            Project.ProjectForm.DeleteItemFromNode( Childs[0].m_Node );
            Project.ProjectForm.DeleteItemFromNode( Childs[0].m_Node );
            //Component.Controls.RemoveAt( 0 );
            //Component.Controls.RemoveAt( 0 );
          }
          /*
          var guiElement = (Assets.GUIElement)AItem;
          if ( guiElement.Component is DecentForms.SplitterPanelPane )
          {
            var parent = (DecentForms.SplitterPanel)guiElement.Component.Parent;

            if ( guiElement.Component.Name == "Panel 1" )
            {
              parent.Controls.Remove( parent.Panel1 );
              parent.Panel1 = (DecentForms.SplitterPanelPane)guiElement.Component;
              parent.Controls.Insert( 0, parent.Panel1 );
            }
            else if ( guiElement.Component.Name == "Panel 2" )
            {
              parent.Controls.Remove( parent.Panel2 );
              parent.Panel2 = (DecentForms.SplitterPanelPane)guiElement.Component;
              parent.Controls.Add( parent.Panel2 );
            }
          }*/
        }
        Component.RecalcClientRect();
      }
    }

  }
}
