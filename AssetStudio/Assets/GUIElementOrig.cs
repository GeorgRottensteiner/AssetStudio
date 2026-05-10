using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GR.Collections;

namespace AssetStudio.Assets
{
  public class GUIElementOrig : Item
  {
    public enum SnapCategory
    {
      LO_BORDER,
      HI_BORDER,
      CENTER,
      LO_OFFSET_BORDER,
      HI_OFFSET_BORDER
    };

    public class PotentialSnapInfo
    {
      public DecentForms.Control  SnapToElement = null;
      public int                  SnapPos = 0;
      public bool                 SnapHorz = true;
      public SnapCategory         Category = SnapCategory.CENTER;
    }

    public class DragHelpLine
    {
      // either x or y, depending on SnapHorz
      public int                        LinePos = 0;
      public bool                       SnapHorz = true;
      public uint                       Color = 0xffffffff;
      public DecentForms.Control        ReferenceComponent = null;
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
        BOTTOM_RIGHT
      }

      public System.Drawing.Point     Position = new System.Drawing.Point();
      public Type                     DragType = Type.MOVE;
      public Edge                     DragEdge = Edge.CENTER;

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



    public GUI.Component                Component = null;
    public string                       ComponentClass = "Component";

    public List<GUIElementOrig>         Childs = new List<GUIElementOrig>();
    protected GUIElementOrig            m_Parent;
    private bool                        m_ButtonReleased = false;
    private bool                        m_Button2Released = false;

    public static List<GUIElementOrig>      m_SelectedElements = new List<GUIElementOrig>();

    public List<DragPoint>              m_DragPoints = new List<DragPoint>();

    private bool                        m_Dragging = false;
    private GUI.Component               m_DraggingComponent = null;
    private DragPoint                   m_DragPoint = null;

    private List<DragHelpLine>          m_DragHelpLines = new List<DragHelpLine>();

    private GUIElementOrig              _ContextMenuElement = null;




    public GUIElementOrig()
    {
      m_Type = AssetType.GUI_COMPONENT;
      m_DisplayType = AssetDisplayType.ACCELLERATED;
    }



    public GUIElementOrig Parent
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



    public void AddChild( GUIElementOrig Child )
    {
      if ( Child.Parent != null )
      {
        Child.Parent.Childs.Remove( Child );
        Child.m_Parent = null;
      }
      Child.m_Parent = this;
      Childs.Add( Child );
    }



    public DecentForms.ControlComponent TopParentComponent()
    {
      GUI.Component topComponent = Component;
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



    public GUIElementOrig TopParentElement()
    {
      GUIElementOrig topElement = m_Parent;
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
        GUIElementOrig      topElement = TopParentElement();
        GUI.Component   displayedComponent = TopParentComponent();
        if ( ( displayedComponent != null )
        &&   ( displayedComponent.Visible ) )
        {
          Xtreme.XMViewport viewOrig = Context.Renderer.Viewport();

          displayedComponent.Display( Context.Renderer, new System.Drawing.Point() );

          Context.Renderer.SetViewport( viewOrig );

          Context.Renderer.SetShader( Xtreme.ShaderType.ST_FLAT_NO_TEXTURE );
          foreach ( System.Windows.Forms.TreeNode node in Project.AssetTree.SelectedNodes )
          {
            if ( node.Tag is GUIElementOrig )
            {
              GUIElementOrig element = (GUIElementOrig)node.Tag;
              if ( element.TopParentElement() == topElement )
              {
                Context.Renderer.RenderRect2d( element.Component.Location.X, element.Component.Location.Y,
                                               element.Component.Width, element.Component.Height, 0xffff00ff );

                List<DragPoint> dragPoints = BuildDragPointList( element.Component );
                foreach ( DragPoint point in dragPoints )
                {
                  Context.Renderer.RenderRect2d( point.Position.X - 4, point.Position.Y - 4, 9, 9, 0xffffffff );
                }
              }
            }
          }
        }
      }
      if ( ( m_Dragging )
      &&   ( m_DragHelpLines.Count > 0 ) )
      {
        foreach ( var dragLine in m_DragHelpLines )
        {
          if ( dragLine.SnapHorz )
          {
            Context.Renderer.RenderLine2d( dragLine.LinePos, 0, dragLine.LinePos, Context.Renderer.Height, dragLine.Color );
          }
          else
          {
            Context.Renderer.RenderLine2d( 0, dragLine.LinePos, Context.Renderer.Width, dragLine.LinePos, dragLine.Color );
          }
          if ( dragLine.ReferenceComponent != null )
          {
            int     x = dragLine.ReferenceComponent.ScreenLocation.X;
            int     y = dragLine.ReferenceComponent.ScreenLocation.Y;
            Context.Renderer.RenderRect2d( x, y, 
                                           dragLine.ReferenceComponent.Width, dragLine.ReferenceComponent.Height,
                                           0xffc0c0c0 );
          }
        }
      }
    }



    private void ParseColorFromAttribute( GUI.GUIConstants.ColorIndex ColorIndex, string AttributeName, GR.Strings.XMLElement elementAsset, GUI.Component Component )
    {
      if ( elementAsset.HasAttribute( AttributeName ) )
      {
        // TODO - set component color
        Component.SetColor( ColorIndex, GR.Convert.ToU32( elementAsset.Attribute( AttributeName ), 16 ) );

        //GUI.GUIConstants.ColorIndex.ACTIVEBORDER, "Color.ActiveBorder", elementAsset, Component );  
      }
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      ComponentClass = elementAsset.Attribute( "Class" );
      if ( string.IsNullOrEmpty( ComponentClass ) )
      {
        return false;
      }

      //Component = Project.GUIManager.CreateComponent( ComponentClass );
      if ( Component != null )
      {
        Name = elementAsset.Attribute( "Name" );
        Component.Caption = elementAsset.Attribute( "Caption" );
        Component.DefaultEventScript = elementAsset.Attribute( "DefaultEventScript" );
        Component.FontName = elementAsset.Attribute( "Font" );
        Component.CustomClass = elementAsset.Attribute( "CustomClass" );


        // overridden colors
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.ACTIVEBORDER, "Color.ActiveBorder", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.ACTIVECAPTION, "Color.ActiveCaption", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.APPWORKSPACE, "Color.AppWorkspace", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.BACKGROUND, "Color.Background", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.BTNFACE, "Color.ButtonFace", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.BTNHIGHLIGHT, "Color.ButtonHighlight", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.BTNSHADOW, "Color.ButtonShadow", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.BTNTEXT, "Color.ButtonText", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.CAPTIONTEXT, "Color.CaptionText", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.CURSOR, "Color.Cursor", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.GRADIENTACTIVECAPTION, "Color.GradientActiveCaption", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.GRADIENTINACTIVECAPTION, "Color.GradientInactiveCaption", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.GRAYTEXT, "Color.GrayText", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.HIGHLIGHT, "Color.Highlight", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.HIGHLIGHTTEXT, "Color.HighlightText", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.HOTLIGHT, "Color.Hotlight", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.HOTLIGHTTEXT, "Color.HotlightText", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.INACTIVEBORDER, "Color.InactiveBorder", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.INACTIVECAPTION, "Color.InactiveCaption", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.INACTIVECAPTIONTEXT, "Color.InactiveCaptionText", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.INFOBK, "Color.InfoBack", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.INFOTEXT, "Color.InfoText", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.MENU, "Color.Menu", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.MENUBAR, "Color.MenuBar", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.MENUHILIGHT, "Color.MenuHighlight", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.MENUTEXT, "Color.MenuText", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.NC_AREA, "Color.NCArea", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.SCROLLBAR, "Color.Scrollbar", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.THIN_BORDER, "Color.ThinBorder", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.THREEDDKSHADOW, "Color.3dDarkShadow", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.THREEDDLIGHT, "Color.3dLight", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.WINDOW, "Color.Window", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.WINDOWFRAME, "Color.WindowFrame", elementAsset, Component );
        ParseColorFromAttribute( GUI.GUIConstants.ColorIndex.WINDOWTEXT, "Color.WindowText", elementAsset, Component );

        return Component.ParseFromXML( elementAsset );
      }
      else
      {
        Debug.Log( "Failed to create GUI component from class " + ComponentClass );
      }
      return false;
    }



    public void SaveColorToAttribute( GUI.GUIConstants.ColorIndex ColorIndex, string Attribute, GR.Strings.XMLElement xmlComponent, GUI.Component Component )
    {
      GUI.Component.ColorHolder colorHolder = Component.GetColorHolder( ColorIndex );
      if ( !colorHolder.UseDefault )
      {
        xmlComponent.AddAttribute( Attribute, colorHolder.ToString() );
      }
    }



    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlComponent = new GR.Strings.XMLElement( ComponentClass );

      xmlComponent.AddAttribute( "Class", ComponentClass );
      xmlComponent.AddAttribute( "Name", Name );

      if ( Component != null )
      {
        xmlComponent.AddOptionalAttribute( "Caption", Component.Caption );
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
        && ( Component.FontName != Constants.ASSET_DEFAULT ) )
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

        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.EDGE_TOP_LEFT ) )
        {
          xmlComponent.AddAttribute( "EdgeTopLeft", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_LEFT] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.EDGE_TOP ) )
        {
          xmlComponent.AddAttribute( "EdgeTop", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.EDGE_TOP_RIGHT ) )
        {
          xmlComponent.AddAttribute( "EdgeTopRight", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_TOP_RIGHT] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.EDGE_LEFT ) )
        {
          xmlComponent.AddAttribute( "EdgeLeft", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_LEFT] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.EDGE_RIGHT ) )
        {
          xmlComponent.AddAttribute( "EdgeRight", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_RIGHT] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.EDGE_BOTTOM_LEFT ) )
        {
          xmlComponent.AddAttribute( "EdgeBottomLeft", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_LEFT] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.EDGE_BOTTOM ) )
        {
          xmlComponent.AddAttribute( "EdgeBottom", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.EDGE_BOTTOM_RIGHT ) )
        {
          xmlComponent.AddAttribute( "EdgeBottomRight", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.EDGE_BOTTOM_RIGHT] );
        }

        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeTopLeft", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_LEFT] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeTop", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeTopRight", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_TOP_RIGHT] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.SUNKEN_EDGE_LEFT ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeLeft", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_LEFT] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.SUNKEN_EDGE_RIGHT ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeRight", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_RIGHT] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeBottomLeft", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_LEFT] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeBottom", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM] );
        }
        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT ) )
        {
          xmlComponent.AddAttribute( "SunkenEdgeBottomRight", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.SUNKEN_EDGE_BOTTOM_RIGHT] );
        }

        if ( IsTextureSectionNameSet( Component, GUI.GUIConstants.SectionType.BACKGROUND ) )
        {
          xmlComponent.AddAttribute( "Background", Component.TextureSectionNames[(int)GUI.GUIConstants.SectionType.BACKGROUND] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.BUTTON ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.Button", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.BUTTON] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.BUTTON_MOUSEOVER ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ButtonMouseOver", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.BUTTON_MOUSEOVER] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.BUTTON_PUSHED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ButtonPushed", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.BUTTON_PUSHED] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.BUTTON_DISABLED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ButtonDisabled", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.BUTTON_DISABLED] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.TOGGLE_MINUS ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ToggleMinus", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.TOGGLE_MINUS] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.TOGGLE_PLUS ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.TogglePlus", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.TOGGLE_PLUS] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_UP ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowUp", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_UP_MOUSEOVER ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowUpMouseOver", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_MOUSEOVER] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_UP_PUSHED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowUpPushed", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_PUSHED] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_UP_DISABLED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowUpDisabled", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_UP_DISABLED] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_DOWN ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowDown", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_MOUSEOVER ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowDownMouseOver", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_MOUSEOVER] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_PUSHED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowDownPushed", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_PUSHED] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_DISABLED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.ArrowDownDisabled", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.ARROW_DOWN_DISABLED] );
        }

        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECK ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.CheckboxCheck", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECK] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECKED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.CheckboxChecked", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.CHECKBOX_CHECKED] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.CHECKBOX_UNCHECKED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.CheckboxUnchecked", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.CHECKBOX_UNCHECKED] );
        }

        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_CHECKED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.RadioChecked", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_CHECKED] );
        }
        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_UNCHECKED ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.RadioUnchecked", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.RADIOBUTTON_UNCHECKED] );
        }

        if ( Component.DirectCustomSection( AssetStudio.GUI.GUIConstants.CustomTextureSections.SLIDER ) != null )
        {
          xmlComponent.AddAttribute( "CustomSection.Slider", Component.CustomTextureSectionName[GUI.GUIConstants.CustomTextureSections.SLIDER] );
        }

        // overridden colors
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.ACTIVEBORDER, "Color.ActiveBorder", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.ACTIVECAPTION, "Color.ActiveCaption", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.APPWORKSPACE, "Color.AppWorkspace", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.BACKGROUND, "Color.Background", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.BTNFACE, "Color.ButtonFace", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.BTNHIGHLIGHT, "Color.ButtonHighlight", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.BTNSHADOW, "Color.ButtonShadow", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.BTNTEXT, "Color.ButtonText", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.CAPTIONTEXT, "Color.CaptionText", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.CURSOR, "Color.Cursor", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.GRADIENTACTIVECAPTION, "Color.GradientActiveCaption", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.GRADIENTINACTIVECAPTION, "Color.GradientInactiveCaption", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.GRAYTEXT, "Color.GrayText", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.HIGHLIGHT, "Color.Highlight", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.HIGHLIGHTTEXT, "Color.HighlightText", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.HOTLIGHT, "Color.Hotlight", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.HOTLIGHTTEXT, "Color.HotlightText", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.INACTIVEBORDER, "Color.InactiveBorder", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.INACTIVECAPTION, "Color.InactiveCaption", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.INACTIVECAPTIONTEXT, "Color.InactiveCaptionText", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.INFOBK, "Color.InfoBack", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.INFOTEXT, "Color.InfoText", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.MENU, "Color.Menu", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.MENUBAR, "Color.MenuBar", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.MENUHILIGHT, "Color.MenuHighlight", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.MENUTEXT, "Color.MenuText", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.NC_AREA, "Color.NCArea", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.SCROLLBAR, "Color.Scrollbar", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.THIN_BORDER, "Color.ThinBorder", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.THREEDDKSHADOW, "Color.3dDarkShadow", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.THREEDDLIGHT, "Color.3dLight", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.WINDOW, "Color.Window", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.WINDOWFRAME, "Color.WindowFrame", xmlComponent, Component );
        SaveColorToAttribute( GUI.GUIConstants.ColorIndex.WINDOWTEXT, "Color.WindowText", xmlComponent, Component );
        if ( Component is GUI.Components.GUIImage )
        {
          GUI.Components.GUIImage image = (GUI.Components.GUIImage)Component;

          if ( image.ImageName != "" )
          {
            xmlComponent.AddAttribute( "Image", image.ImageName );
          }
        }
        if ( Component is GUI.Components.GUIScreen )
        {
          GUI.Components.GUIScreen screen = (GUI.Components.GUIScreen)Component;

          if ( screen.ImageName != "" )
          {
            xmlComponent.AddAttribute( "Image", screen.ImageName );
          }
        }
        if ( Component is GUI.Components.GUIListbox )
        {
          GUI.Components.GUIListbox list = (GUI.Components.GUIListbox)Component;

          if ( list.ItemWidth != 0 )
          {
            xmlComponent.AddAttribute( "ItemWidth", list.ItemWidth.ToString() );
          }
          if ( list.ItemHeight != 12 )
          {
            xmlComponent.AddAttribute( "ItemHeight", list.ItemHeight.ToString() );
          }
        }
        if ( Component is GUI.Components.GUIEdit )
        {
          GUI.Components.GUIEdit edit = (GUI.Components.GUIEdit)Component;

          if ( edit.MaxCharacters != 0 )
          {
            xmlComponent.AddAttribute( "MaxCharacters", edit.MaxCharacters.ToString() );
          }
          if ( !string.IsNullOrEmpty( edit.AllowedCharacters ) )
          {
            xmlComponent.AddAttribute( "AllowedCharacters", edit.AllowedCharacters );
          }
        }
        if ( Component is GUI.Components.GUIPullIn )
        {
          GUI.Components.GUIPullIn pullIn = (GUI.Components.GUIPullIn)Component;

          xmlComponent.AddAttribute( "CaptionSize", pullIn.CaptionSize.ToString() );
        }
        if ( Component is GUI.Components.GUIScrollbar )
        {
          GUI.Components.GUIScrollbar scrollbar = (GUI.Components.GUIScrollbar)Component;

          if ( scrollbar.Min != 0 )
          {
            xmlComponent.AddAttribute( "Min", scrollbar.Min.ToString() );
          }
          if ( scrollbar.Max != 0 )
          {
            xmlComponent.AddAttribute( "Max", scrollbar.Max.ToString() );
          }
        }
        if ( Component is GUI.Components.GUISlider )
        {
          GUI.Components.GUISlider slider = (GUI.Components.GUISlider)Component;

          if ( slider.Range != 100 )
          {
            xmlComponent.AddAttribute( "FullLength", slider.Range.ToString() );
          }
        }
        if ( Component is GUI.Components.GUIListControl )
        {
          GUI.Components.GUIListControl listControl = (GUI.Components.GUIListControl)Component;

          xmlComponent.AddAttribute( "HeaderHeight", listControl.HeaderHeight.ToString() );
          xmlComponent.AddAttribute( "ItemHeight", listControl.ItemHeight.ToString() );

          foreach ( GUI.Components.GUIListControl.Column column in listControl.Columns )
          {
            GR.Strings.XMLElement   xmlColumn = new GR.Strings.XMLElement( "Column" );
            if ( column.DBTextID != -1 )
            {
              xmlColumn.AddAttribute( "ID", column.DBTextID.ToString() );
            }
            else
            {
              xmlColumn.AddAttribute( "Name", column.Name );
            }
            xmlColumn.AddAttribute( "Width", column.Width.ToString() );
            xmlColumn.AddAttribute( "TextAlignment", ( (int)column.Alignment ).ToString() );

            xmlComponent.AddChild( xmlColumn );
          }
        }

        foreach ( GUIElementOrig guiElement in Childs )
        {
          GR.Strings.XMLElement   xmlElementChild = guiElement.ToXML();
          xmlComponent.AddChild( xmlElementChild );
        }
      }

      return xmlComponent;
    }



    private bool IsTextureSectionNameSet( Component Component, GUIConstants.SectionType SectionType )
    {
      if ( ( Component.TextureSectionNames[(int)SectionType] != null )
      &&   ( Component.TextureSectionNames[(int)SectionType] != Constants.ASSET_DEFAULT ) )
      {
        return true;
      }
      return false;
    }



    private bool HandleStartDrag( int X, int Y )
    {
      GUIElementOrig topElement = TopParentElement();
      foreach ( System.Windows.Forms.TreeNode node in Project.AssetTree.SelectedNodes )
      {
        if ( node.Tag is GUIElementOrig )
        {
          GUIElementOrig element = (GUIElementOrig)node.Tag;
          if ( element.TopParentElement() == topElement )
          {
            List<DragPoint> dragPoints = BuildDragPointList( element.Component );
            foreach ( DragPoint point in dragPoints )
            {
              if ( ( X >= point.Position.X - 4 )
              &&   ( X <= point.Position.X + 4 )
              &&   ( Y >= point.Position.Y - 4 )
              &&   ( Y <= point.Position.Y + 4 ) )
              {
                m_Dragging          = true;
                m_DraggingComponent = element.Component;
                m_DragPoint         = point;

                if ( point.DragType == DragPoint.Type.MOVE )
                {
                  if ( System.Windows.Forms.Control.ModifierKeys == System.Windows.Forms.Keys.Control )
                  {
                    // clone!
                    List<GUIElementOrig>    clonedElements = new List<GUIElementOrig>();
                    List<System.Windows.Forms.TreeNode>   clonedElementNodes = new List<System.Windows.Forms.TreeNode>();

                    foreach ( var component in m_SelectedElements )
                    {
                      System.Windows.Forms.TreeNode cloneNode = Project.ProjectForm.CloneNodeAndAsset( component.m_Node );
                      if ( cloneNode != null )
                      {
                        clonedElements.Add( (AssetStudio.Assets.GUIElementOrig)cloneNode.Tag );
                        clonedElementNodes.Add( cloneNode );
                      }
                      if ( ( cloneNode != null )
                      &&   ( component.Component == m_DraggingComponent ) )
                      {
                        m_DraggingComponent = ( (AssetStudio.Assets.GUIElementOrig)cloneNode.Tag ).Component;
                      }
                    }
                    Project.AssetTree.SelectedNodes = clonedElementNodes;
                    m_SelectedElements = clonedElements;
                    //Project.MainForm.m_CurrentItem = m_DraggingComponent.Tr
                    Modified = true;
                  }
                }
                return true;
              }
            }
          }
        }
      }
      return false;
    }



    private void SnapCoordinates( GUI.Component ComponentToSnapTo, Set<PotentialSnapInfo> PotentialPos, ref int X, ref int Y )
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
          m_DragHelpLines.Add( new DragHelpLine() { LinePos = X, SnapHorz = true, ReferenceComponent = potSnapInfo.SnapToElement } );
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
          m_DragHelpLines.Add( new DragHelpLine() { LinePos = Y, SnapHorz = false, ReferenceComponent = potSnapInfo.SnapToElement } );
          //Debug.Log( "Snapped Y: " + potSnapInfo.Category + " of " + potSnapInfo.SnapToElement.Caption );
        }
      }
    }



    private void SnapCoordinate( ref int X, ref int Y )
    {
      GUIElementOrig    topElement = TopParentElement();
      GUI.Component displayedComponent = TopParentComponent();

      var potentialPos = new GR.Collections.Set<PotentialSnapInfo>();

      CollectSnapCoordinates( displayedComponent, potentialPos );

      SnapCoordinates( displayedComponent, potentialPos, ref X, ref Y );
    }



    private void CollectSnapCoordinates( Component ComponentToSnapTo, Set<PotentialSnapInfo> PotentialPos )
    {
      //Debug.Log( "Collect snap coords from " + ComponentToSnapTo.Caption + "/" + ComponentToSnapTo.ID );
      if ( ComponentToSnapTo == this.Component )
      {
        return;
      }
      foreach ( GUI.Component child in ComponentToSnapTo.Childs )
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
        x = Component.Parent.ClientRect.Width - 1;
        y = Component.Parent.ClientRect.Height - 1;
        Component.Parent.ClientToScreen( ref x, ref y );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = Component.Parent, SnapPos = x, Category = SnapCategory.HI_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = Component.Parent, SnapPos = y, Category = SnapCategory.HI_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = Component.Parent, SnapPos = x - insetDistance, Category = SnapCategory.HI_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = Component.Parent, SnapPos = y - insetDistance, Category = SnapCategory.HI_BORDER } );

        // client center
        x = Component.Parent.ClientRect.Width / 2;
        y = Component.Parent.ClientRect.Height / 2;
        Component.Parent.ClientToScreen( ref x, ref y );

        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = Component.Parent, SnapPos = x, Category = SnapCategory.CENTER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = Component.Parent, SnapPos = y, Category = SnapCategory.CENTER } );
      }
      if ( ComponentToSnapTo != null )
      {
        // window pos
        int x = ComponentToSnapTo.ScreenLocation.X;
        int y = ComponentToSnapTo.ScreenLocation.Y;
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = ComponentToSnapTo, SnapPos = x, Category = SnapCategory.LO_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = ComponentToSnapTo, SnapPos = y, Category = SnapCategory.LO_BORDER } );

        // window lower right
        x = ComponentToSnapTo.ScreenLocation.X + ComponentToSnapTo.Width - 1;
        y = ComponentToSnapTo.ScreenLocation.Y + ComponentToSnapTo.Height - 1;
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = ComponentToSnapTo, SnapPos = x, Category = SnapCategory.HI_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = ComponentToSnapTo, SnapPos = y, Category = SnapCategory.HI_BORDER } );

        // window center
        x = ComponentToSnapTo.ScreenLocation.X + ComponentToSnapTo.Width / 2;
        y = ComponentToSnapTo.ScreenLocation.Y + ComponentToSnapTo.Height / 2;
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


        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = ComponentToSnapTo, SnapPos = ComponentToSnapTo.ScreenLocation.X + ComponentToSnapTo.Width - 1 - componentDistance - xOffsetToLeftBorder, Category = SnapCategory.LO_OFFSET_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = true, SnapToElement = ComponentToSnapTo, SnapPos = ComponentToSnapTo.ScreenLocation.X + ComponentToSnapTo.Width - 1 + componentDistance - xOffsetToLeftBorder, Category = SnapCategory.HI_OFFSET_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = ComponentToSnapTo, SnapPos = ComponentToSnapTo.ScreenLocation.Y + ComponentToSnapTo.Height - 1 - componentDistance - yOffsetToTopBorder, Category = SnapCategory.LO_OFFSET_BORDER } );
        PotentialPos.Add( new PotentialSnapInfo() { SnapHorz = false, SnapToElement = ComponentToSnapTo, SnapPos = ComponentToSnapTo.ScreenLocation.Y + ComponentToSnapTo.Height - 1 + componentDistance - yOffsetToTopBorder, Category = SnapCategory.HI_OFFSET_BORDER } ); 
      }
    }



    private void HandleDragging( int X, int Y )
    {
      if ( !m_Dragging )
      {
        return;
      }

      m_DragHelpLines.Clear();

      SnapCoordinate( ref X, ref Y );

      GUI.Component parent = m_DraggingComponent.Parent;
      if ( parent != null )
      {
        parent.ScreenToClient( ref X, ref Y );
      }

      int newX      = m_DraggingComponent.X;
      int newY      = m_DraggingComponent.Y;
      int newWidth  = m_DraggingComponent.Width;
      int newHeight = m_DraggingComponent.Height;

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
          }
          else if ( m_DragPoint.DragEdge == DragPoint.Edge.BOTTOM_RIGHT )
          {
            newWidth = X - m_DraggingComponent.X;
            newHeight = Y - m_DraggingComponent.Y;
          }
          break;
        case DragPoint.Type.DIAGONAL_UR_LL:
          if ( m_DragPoint.DragEdge == DragPoint.Edge.BOTTOM_LEFT )
          {
            newWidth = m_DraggingComponent.X + m_DraggingComponent.Width - X;
            newX = X;
            newHeight = Y - m_DraggingComponent.Y;
          }
          else if ( m_DragPoint.DragEdge == DragPoint.Edge.TOP_RIGHT )
          {
            newWidth = X - m_DraggingComponent.X;
            newHeight = m_DraggingComponent.Y + m_DraggingComponent.Height - Y;
            newY = Y;
          }
          break;
        case DragPoint.Type.LEFT_RIGHT:
          if ( m_DragPoint.DragEdge == DragPoint.Edge.LEFT )
          {
            newWidth = m_DraggingComponent.X + m_DraggingComponent.Width - X;
            newX = X;
          }
          else if ( m_DragPoint.DragEdge == DragPoint.Edge.RIGHT )
          {
            newWidth = X - m_DraggingComponent.X + 1;
          }
          break;
        case DragPoint.Type.UP_DOWN:
          if ( m_DragPoint.DragEdge == DragPoint.Edge.TOP )
          {
            newHeight = m_DraggingComponent.Y + m_DraggingComponent.Height - Y;
            newY = Y;
          }
          else if ( m_DragPoint.DragEdge == DragPoint.Edge.BOTTOM )
          {
            newHeight = Y - m_DraggingComponent.Y + 1;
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

        m_DraggingComponent.X       = newX;
        m_DraggingComponent.Y       = newY;
        m_DraggingComponent.Width   = newWidth;
        m_DraggingComponent.Height  = newHeight;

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

        if ( m_DraggingComponent == ( (Assets.GUIElementOrig)Project.m_CurrentItem ).Component )
        {
          // adjust properties

          AssetProps.GUIComponentProps props = (AssetProps.GUIComponentProps)Project.m_CurrentProps;

          props.m_Bag["X"] = m_DraggingComponent.X;
          props.m_Bag["Y"] = m_DraggingComponent.Y;
          props.m_Bag["Width"] = m_DraggingComponent.Width;
          props.m_Bag["Height"] = m_DraggingComponent.Height;
          props.propertyGrid.Refresh();
          Modified = true;
        }
        Invalidate();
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
          GUIElementOrig topElement = TopParentElement();
          GUI.Component componentClicked = TopParentComponent();
          if ( componentClicked != null )
          {
            // start drag?
            if ( HandleStartDrag( X, Y ) )
            {
              return;
            }

            componentClicked = componentClicked.ComponentAt( X - componentClicked.X, Y - componentClicked.Y );

            if ( componentClicked != null )
            {
              GUIElementOrig    element = null;//Project.FindGUIElementByComponent( componentClicked );

              HandleLeftClickOnElement( element, componentClicked, X - componentClicked.X, Y - componentClicked.Y );

              if ( componentClicked != ( (Assets.GUIElementOrig)Project.m_CurrentItem ).Component )
              {
                Project.ProjectForm.SelectItem( element );
              }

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
          m_Dragging          = false;
          m_DraggingComponent = null;
          m_DragPoint         = null;
          m_DragHelpLines.Clear();
        }
      }

      if ( ( Buttons & 2 ) == 2 )
      {
        if ( m_Button2Released )
        {
          m_Button2Released = false;

          // context menu?
          GUIElementOrig topElement = TopParentElement();
          GUI.Component componentClicked = TopParentComponent();
          if ( componentClicked != null )
          {
            componentClicked = componentClicked.ComponentAt( X - componentClicked.X, Y - componentClicked.Y );
            if ( componentClicked != null )
            {
              /*
              GUIElementOrig    element = Project.FindGUIElementByComponent( componentClicked );

              HandleRightClickOnElement( element, X, Y );*/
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



    private void HandleLeftClickOnElement( GUIElementOrig element, Component component, int x, int y )
    {
      switch ( element.ComponentClass.ToUpper() )
      {
        case "TABCONTROL":
          {
            var tab = element.Component as GUI.Components.GUITabControl;

            for ( int i = 0; i < tab.Tabs.Count; ++i )
            {
              if ( tab.GetTabButtonRect( i ).Contains( x, y ) )
              {
                tab.SelectedTabIndex = i;
                Invalidate();
                break;
              }
            }
          }
          break;
      }
    }



    private void HandleRightClickOnElement( GUIElementOrig element, int x, int y )
    {
      _ContextMenuElement = element;
      var contextMenu = new ContextMenuStrip();

      switch ( element.ComponentClass.ToUpper() )
      {
        case "TABCONTROL":
          {
            var tab = element.Component as GUI.Components.GUITabControl;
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
        contextMenu.Items.Add( new ToolStripSeparator() );
      }
      contextMenu.Items.Add( "Delete", null, OnDeleteComponent );

      contextMenu.Show( Project.MainForm.PanelView, new System.Drawing.Point( x, y ) );
    }



    private void OnDeleteTab( object sender, EventArgs e )
    {
      var element = _ContextMenuElement as GUIElementOrig;
      var tab = element.Component as GUI.Components.GUITabControl;
      var tabElement = element.Childs[tab.SelectedTabIndex];

      tab.RemoveTab( tab.SelectedTabIndex );

      element.Childs.Remove( tabElement );
      element.m_Node.Nodes[tab.SelectedTabIndex].Remove();
      Invalidate();
    }



    private void OnAddTab( object sender, EventArgs e )
    {
      var element = _ContextMenuElement as GUIElementOrig;
      var tab = element.Component as GUI.Components.GUITabControl;

      tab.AddTab( "New Tab" );
      Invalidate();

      var tabElement = new GUIElementOrig();
      tabElement.Component      = tab.Tabs[tab.Tabs.Count - 1];
      tabElement.ComponentClass = "Screen";
      element.AddChild( tabElement );
      tabElement.Project = element.Project;

      var tabNode = new TreeNode( tab.Tabs[tab.Tabs.Count - 1].Name );
      tabNode.Tag = tabElement;
      tabElement.m_Node = tabNode;  
      element.m_Node.Nodes.Add( tabNode );
    }



    private void OnDeleteComponent( object sender, EventArgs e )
    {
    }



    public override void OnInit()
    {
      base.OnInit();

      foreach ( GUIElementOrig child in Childs )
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
      if ( !( NewChild is GUIElementOrig ) )
      {
        throw new Exception( "Added a non GUI element to a GUI element!" );
      }
      GUIElementOrig element = (GUIElementOrig)NewChild;
      AddChild( element );
      Component.AddChild( element.Component );
    }



    public override void RemoveChild( Item NewChild )
    {
      if ( !( NewChild is GUIElementOrig ) )
      {
        throw new Exception( "Added a non GUI element to a GUI element!" );
      }

      GUIElementOrig element = (GUIElementOrig)NewChild;

      GUIElementOrig.m_SelectedElements.Remove( element );
      Childs.Remove( element );
      Component.RemoveChild( element.Component );
    }



    public override bool LoadResource( Xtreme.XMRenderer Renderer )
    {
      if ( Component is GUI.Components.GUIScreen )
      {
        GUI.Components.GUIScreen screen = (GUI.Components.GUIScreen)Component;

        if ( screen.ImageName.Length > 0 )
        {
          Assets.Image  img = (Assets.Image)Project.FindAsset(AssetType.IMAGE, screen.ImageName );
          if ( img != null )
          {
            screen.Image = img.Texture;
          }
        }
      }
      return base.LoadResource( Renderer );
    }



    public override bool UnloadResource( Xtreme.XMRenderer Renderer )
    {

      return base.UnloadResource( Renderer );
    }



    private List<DragPoint> BuildDragPointList( GUI.Component Component )
    {
      List<DragPoint> dragPoints = new List<DragPoint>();

      if ( Component.Parent is GUITabControl )
      {
        return dragPoints;
      }

      dragPoints.Add( new DragPoint( Component.Location.X, Component.Location.Y, DragPoint.Type.DIAGONAL_UL_LR, DragPoint.Edge.TOP_LEFT ) );
      dragPoints.Add( new DragPoint( Component.Location.X + Component.Width / 2, Component.Location.Y, DragPoint.Type.UP_DOWN, DragPoint.Edge.TOP ) );
      dragPoints.Add( new DragPoint( Component.Location.X + Component.Width - 1, Component.Location.Y, DragPoint.Type.DIAGONAL_UR_LL, DragPoint.Edge.TOP_RIGHT ) );
      dragPoints.Add( new DragPoint( Component.Location.X, Component.Location.Y + Component.Height / 2, DragPoint.Type.LEFT_RIGHT, DragPoint.Edge.LEFT ) );
      dragPoints.Add( new DragPoint( Component.Location.X + Component.Width - 1, Component.Location.Y + Component.Height / 2, DragPoint.Type.LEFT_RIGHT, DragPoint.Edge.RIGHT ) );
      dragPoints.Add( new DragPoint( Component.Location.X, Component.Location.Y + Component.Height - 1, DragPoint.Type.DIAGONAL_UR_LL, DragPoint.Edge.BOTTOM_LEFT ) );
      dragPoints.Add( new DragPoint( Component.Location.X + Component.Width / 2, Component.Location.Y + Component.Height - 1, DragPoint.Type.UP_DOWN, DragPoint.Edge.BOTTOM ) );
      dragPoints.Add( new DragPoint( Component.Location.X + Component.Width - 1, Component.Location.Y + Component.Height - 1, DragPoint.Type.DIAGONAL_UL_LR, DragPoint.Edge.BOTTOM_RIGHT ) );

      dragPoints.Add( new DragPoint( Component.Location.X + Component.Width / 2, Component.Location.Y + Component.Height / 2, DragPoint.Type.MOVE, DragPoint.Edge.CENTER ) );

      return dragPoints;
    }



    private void LayoutEvenlySpaceHorz()
    {
      if ( m_SelectedElements.Count <= 2 )
      {
        return;
      }

      GR.Collections.MultiMap<int,GUIElementOrig>     sortedItems = new GR.Collections.MultiMap<int,GUIElementOrig>(); 

      foreach ( GUIElementOrig element in m_SelectedElements )
      {
        sortedItems.Add( element.Component.ScreenLocation.X, element );
      }
      int   minx = sortedItems.FirstKey;
      int   maxx = sortedItems.LastKey;

      int   elementIndex = 0;
      foreach ( KeyValuePair<int, GUIElementOrig> gui in sortedItems )
      {
        int     X = minx + (int)( ( ( maxx - minx ) * elementIndex ) / ( sortedItems.Count - 1 ) );
        int     Y = gui.Value.Component.ScreenLocation.Y;

        GUI.Component parent = gui.Value.Component.Parent;
        if ( parent != null )
        {
          parent.ScreenToClient( ref X, ref Y );
        }

        if ( X != gui.Value.Component.X )
        {
          gui.Value.Component.X       = X;

          if ( gui.Value.Component == ( (Assets.GUIElementOrig)Project.m_CurrentItem ).Component )
          {
            // adjust properties
            AssetProps.GUIComponentProps props = (AssetProps.GUIComponentProps)Project.m_CurrentProps;

            props.m_Bag["X"] = gui.Value.Component.X;
            props.propertyGrid.Refresh();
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
      GUI.Component leftMostComponent = new AssetStudio.GUI.Component();

      foreach ( GUIElementOrig element in m_SelectedElements )
      {
        if ( element.Component.ScreenLocation.X < minX )
        {
          minX = element.Component.ScreenLocation.X;
          leftMostComponent = element.Component;
        }
        if ( element.Component.ScreenLocation.X + element.Component.Width > maxX )
        {
          maxX = element.Component.ScreenLocation.X + element.Component.Width;
        }
      }
      int dx = ( m_SelectedElements[0].Parent.Component.ClientRect.Width - ( maxX - minX ) ) / 2 - leftMostComponent.ScreenLocation.X;

      foreach ( GUIElementOrig element in m_SelectedElements )
      {
        element.Component.X += dx;
        if ( element.Component == ( (Assets.GUIElementOrig)Project.m_CurrentItem ).Component )
        {
          // adjust properties
          AssetProps.GUIComponentProps props = (AssetProps.GUIComponentProps)Project.m_CurrentProps;

          props.m_Bag["X"] = element.Component.X;
          props.propertyGrid.Refresh();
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
      GUI.Component topMostComponent = new AssetStudio.GUI.Component();

      foreach ( GUIElementOrig element in m_SelectedElements )
      {
        if ( element.Component.ScreenLocation.Y < minY )
        {
          minY = element.Component.ScreenLocation.Y;
          topMostComponent = element.Component;
        }
        if ( element.Component.ScreenLocation.Y + element.Component.Height > maxY )
        {
          maxY = element.Component.ScreenLocation.Y + element.Component.Height;
        }
      }
      int dy = ( m_SelectedElements[0].Parent.Component.ClientRect.Height - ( maxY - minY ) ) / 2 - topMostComponent.ScreenLocation.Y;

      foreach ( GUIElementOrig element in m_SelectedElements )
      {
        element.Component.Y += dy;
        if ( element.Component == ( (Assets.GUIElementOrig)Project.m_CurrentItem ).Component )
        {
          // adjust properties
          AssetProps.GUIComponentProps props = (AssetProps.GUIComponentProps)Project.m_CurrentProps;

          props.m_Bag["Y"] = element.Component.Y;
          props.propertyGrid.Refresh();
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
        Component.OnProjectLoadComplete( Project );

        if ( Component.FontName.Length != 0 )
        {
          var projectFont = ( (Assets.Font)Project.FindAsset( AssetType.FONT, Component.FontName ) );
          if ( projectFont != null )
          {
            Component.Font = projectFont.XFont;
          }
        }
      }
      base.OnProjectLoadComplete();

      string captionFromDB = "";

      Assets.Textbase textAsset = (Assets.Textbase)Project.FindAsset( AssetType.TEXT_BASE, Project.GUIManager.DatabaseAsset );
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
        if ( ( Component.Flags & GUI.GUIConstants.ComponentFlagType.CAPTION_FROM_DBASE ) != 0 )
        {
          Component.Caption = captionFromDB;
          m_Node.Text = captionFromDB;
        }
        else if ( Component.Name != "" )
        {
          m_Node.Text = Component.ID.ToString() + ":" + Component.Name;
        }
        else
        {
          m_Node.Text = Component.ID.ToString() + ":" + Component.Caption;
        }

        for ( int i = 0; i < Component.TextureSectionNames.Length; ++i )
        {
          ImageSection  section = Project.FindAsset( AssetType.IMAGE_SECTION, Component.TextureSectionNames[i] ) as ImageSection;
          if ( section != null )
          {
            Component.TextureSection[i] = section.Section;
          }
        }
        foreach ( GUI.GUIConstants.CustomTextureSections customSection in Component.CustomTextureSectionName.Keys )
        {
          ImageSection section = Project.FindAsset( AssetType.IMAGE_SECTION, Component.CustomTextureSectionName[customSection] ) as ImageSection;
          if ( section != null )
          {
            Component.CustomTextureSection[customSection] = section.Section;
          }
        }
        if ( Component is GUI.Components.GUIImage )
        {
          GUI.Components.GUIImage image = (GUI.Components.GUIImage)Component;

          ImageSection section = Project.FindAsset( AssetType.IMAGE_SECTION, image.ImageName ) as ImageSection;
          if ( section != null )
          {
            image.ImageSection = section.Section;
          }
        }

        Component.RecalcClientRect();
      }
    }

  }
}
