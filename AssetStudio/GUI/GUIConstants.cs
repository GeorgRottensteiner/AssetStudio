using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.GUI
{
  public class GUIConstants
  {
    [Flags]
    public enum ComponentFlagType
    {
      DEFAULT             = 0x00000000,
      INVISIBLE           = 0x00000001,
      DISABLED            = 0x00000002,
      FOCUSED             = 0x00000004,
      MOUSE_INSIDE        = 0x00000008,
      DRAG_ENABLED        = 0x00000010,
      DRAGGED             = 0x00000020,
      DESTROYED           = 0x00000040,   // die Komponente ist nicht mehr anzusprechen
      TAB_STOP            = 0x00000080,   // kann per Tastatur fokussiert werden
      ACTIVE              = 0x00000200,   // aktiv
      NOT_FOCUSABLE       = 0x00000400,   // bekommt nicht automatisch den Fokus bei Draufklicken
      DONT_CATCH_MOUSE    = 0x00000800,   // wird von Maus ignoriert (Maus klickt durch)
      CAPTION_FROM_DBASE  = 0x00001000,   // Text wird beim Erzeugen aus der Datenbank übernommen
      NOT_SERIALIZABLE    = 0x00002000,   // Komponente ist eine interne Subkomponente
      OWNER_DRAW          = 0x00004000,   // Komponente wird über Event gezeichnet
      DRAG_CONTENT        = 0x00008000,   // hat drag-baren Content
      DRAG_CONTENT_TARGET = 0x00010000,   // kann drag-baren Content annehmen
      OWNER_DRAW_ITEM     = 0x00020000,   // Items werden über Event gezeichnet
      ROOT_WINDOW         = 0x00040000,   // is a independent root window (receives native "parent")
      NATIVE_CAPTION      = 0x00080000,
      NATIVE_RESIZABLE    = 0x00100000,
      NATIVE_MINIMIZABLE  = 0x00200000,
      NATIVE_MAXIMIZABLE  = 0x00400000,
      NATIVE_CLOSEABLE    = 0x00800000,
      NATIVE_TASKABLE     = 0x01080000    // if without parent 
    };

    [Flags]
    public enum VisualFlagType
    {
      DEFAULT               = 0,
      SUNKEN_BORDER         = 0x00000001,
      FLAT_BORDER           = 0x00000002,
      RAISED_BORDER         = 0x00000004,
      TRANSPARENT_BKGND     = 0x00000008,   // es wird kein Hintergrund dargestellt
      REPEAT_BKGND          = 0x00000010,   // Hintergrund wird gekachelt
      REPEAT_BORDER         = 0x00000020,   // repeat border to fill area instead of scaling
      HIDE_FOCUS_RECT       = 0x00000100    // Focusrect nicht anzeigen
    };

    [Flags]
    public enum AlignmentFlagType
    {
      LEFT                   = 0x00000001,
      RIGHT                  = 0x00000002,
      CENTER                 = 0x00000003,
      TOP                    = 0x00000004,
      BOTTOM                 = 0x00000008,
      VCENTER                = 0x0000000c,
      MULTILINE              = 0x00000010,
      AUTOWRAP               = 0x00000020,
      SHADOW_OFFSET          = 0x00000040,
      DEFAULT                = LEFT | VCENTER
    };

    [Flags]
    public enum ComponentStyle
    {
      BUTTON_NO_BORDER          = unchecked( (int)(uint)0x80000000 ),
      BUTTON_DEFAULT            = 0,

      TREE_SINGLE_SELECT        = 0x00000001,
      TREE_SHOW_BUTTONS         = 0x00000002,
      TREE_HAS_ICONS            = 0x00000004,
      TREE_AUTOHIDE_SCROLLBAR   = 0x00000008,
      TREE_DEFAULT              = TREE_SINGLE_SELECT | TREE_SHOW_BUTTONS | TREE_AUTOHIDE_SCROLLBAR,

      DIALOG_SHOW_CAPTION       = 0x00000001,
      DIALOG_CLIP_DRAG          = 0x00000002, // caption cannot be dragged out of screen
      DIALOG_CLIP_DRAG_FULL     = 0x00000004, // dialog cannot be dragged out of screen
      DIALOG_DEFAULT            = DIALOG_SHOW_CAPTION | DIALOG_CLIP_DRAG_FULL,

      CHECKBOX_PUSHED           = 0x00000001,
      CHECKBOX_RIGHT            = 0x00000002,
      CHECKBOX_CHECKED          = unchecked( (int)(uint)0x80000000 ),
      CHECKBOX_DEFAULT          = 0,

      LISTCONTROL_SINGLE_SELECT = 0x00000001,
      LISTCONTROL_SHOW_HEADER   = 0x00000002,
      LISTCONTROL_AUTOHIDE_SCROLLBAR = 0x00000004,
      LISTCONTROL_HEADER_SORT   = 0x00000008,
      LISTCONTROL_SORT          = 0x00000010,
      LISTCONTROL_DEFAULT       = LISTCONTROL_SINGLE_SELECT | LISTCONTROL_SHOW_HEADER | LISTCONTROL_AUTOHIDE_SCROLLBAR,

      LISTBOX_SINGLE_SELECT     = 0x00000001,
      LISTBOX_MULTI_COLUMN      = 0x00000002,
      LISTBOX_AUTOHIDE_SCROLLBAR = 0x00000004,
      LISTBOX_DEFAULT           = LISTBOX_SINGLE_SELECT | LISTBOX_AUTOHIDE_SCROLLBAR,

      RADIOBUTTON_PUSHED        = 0x00000001,
      RADIOBUTTON_GROUPED       = 0x40000000,
      RADIOBUTTON_CHECKED       = unchecked( (int)(uint)0x80000000 ),
      RADIOBUTTON_DEFAULT       = RADIOBUTTON_PUSHED,

      SCROLLBAR_VERTICAL        = 0x00000000,
      SCROLLBAR_HORIZONTAL      = unchecked( (int)(uint)0x80000000 ),
      SCROLLBAR_DEFAULT         = SCROLLBAR_VERTICAL,

      SLIDER_VERTICAL           = 0x00000000,
      SLIDER_HORIZONTAL         = unchecked( (int)(uint)0x80000000 ),
      SLIDER_DEFAULT            = SLIDER_VERTICAL,

      EDIT_REAL_NUMBERS = 0x00000001,
      EDIT_INT_NUMBERS          = 0x00000002,
      EDIT_UPPERCASE            = 0x00000004,     // wandelt alles in Uppercase
      EDIT_LOWERCASE            = 0x00000008,     // wandelt alles in Lowercase
      EDIT_ONLY_POSITIVE        = 0x00000010,     // Zahlen nur positiv
      EDIT_WANT_RETURN          = 0x00000100,     // gibt Return/Enter als speziellen Code weiter
      EDIT_MULTILINE            = 0x00000200,     // mehrzeilige Eingabe
      EDIT_READ_ONLY            = 0x00000400,
      EDIT_WORDBREAK            = 0x00000800,     // Auto-Wordbreak
      EDIT_AUTO_H_SCROLL        = 0x00001000,

      PULLIN_BOTTOM             = 0x00000000,
      PULLIN_TOP                = 0x00000001,
      PULLIN_LEFT               = 0x00000002,
      PULLIN_RIGHT              = 0x00000003,
      PULLIN_SIDE_MASK          = 0x00000003,
      PULLIN_ALWAYS_OUT         = 0x00000004,
      PULLIN_DEFAULT            = PULLIN_BOTTOM,

      SCROLL_CONTAINER_SHOW_H_SCROLLBAR     = 0x00000001,
      SCROLL_CONTAINER_SHOW_V_SCROLLBAR     = 0x00000002,
      SCROLL_CONTAINER_AUTO_HIDE_SCROLLBAR  = 0x00000004,

      SCROLL_CONTAINER_DEFAULT              = SCROLL_CONTAINER_SHOW_V_SCROLLBAR | SCROLL_CONTAINER_AUTO_HIDE_SCROLLBAR
    }

    public enum SectionType
    {
      EDGE_TOP_LEFT = 0,
      EDGE_TOP,
      EDGE_TOP_RIGHT,
      EDGE_LEFT,
      EDGE_RIGHT,
      EDGE_BOTTOM_LEFT,
      EDGE_BOTTOM,
      EDGE_BOTTOM_RIGHT,

      SUNKEN_EDGE_TOP_LEFT,
      SUNKEN_EDGE_TOP,
      SUNKEN_EDGE_TOP_RIGHT,
      SUNKEN_EDGE_LEFT,
      SUNKEN_EDGE_RIGHT,
      SUNKEN_EDGE_BOTTOM_LEFT,
      SUNKEN_EDGE_BOTTOM,
      SUNKEN_EDGE_BOTTOM_RIGHT,

      BACKGROUND,

      EDGE_LAST_ENTRY,
    };

    public enum ColorIndex
    {
      SCROLLBAR     = 0,
      BACKGROUND,
      ACTIVECAPTION,
      INACTIVECAPTION,
      MENU,
      WINDOW,
      WINDOWFRAME,
      MENUTEXT,
      WINDOWTEXT,
      CAPTIONTEXT,
      ACTIVEBORDER,
      INACTIVEBORDER,
      APPWORKSPACE,
      HIGHLIGHT,
      HIGHLIGHTTEXT,
      BTNFACE,
      BTNSHADOW,
      GRAYTEXT,
      BTNTEXT,
      INACTIVECAPTIONTEXT,
      BTNHIGHLIGHT,
      THREEDDKSHADOW,
      THREEDDLIGHT,
      INFOTEXT,
      INFOBK,
      HOTLIGHT,
      GRADIENTACTIVECAPTION,
      GRADIENTINACTIVECAPTION,
      MENUHILIGHT,
      MENUBAR,
      NC_AREA,
      THIN_BORDER,
      CURSOR,
      HOTLIGHTTEXT,
      HOTTIP_BACKGROUND,
      HOTTIP_TEXT,

      LAST_ENTRY
    };

    public enum CustomTextureSections
    {
      ARROW_UP = 0,
      ARROW_DOWN,
      ARROW_LEFT,
      ARROW_RIGHT,
      TOGGLE_MINUS,
      TOGGLE_PLUS,
      CHECKBOX_UNCHECKED,
      CHECKBOX_CHECKED,
      CHECKBOX_CHECK,       // nur der Haken an sich
      SLIDER,
      BUTTON,
      BUTTON_MOUSEOVER,
      BUTTON_PUSHED,
      COMBO_BUTTON,
      RADIOBUTTON_CHECKED,
      RADIOBUTTON_UNCHECKED,
      BUTTON_DISABLED,
      ARROW_UP_MOUSEOVER,
      ARROW_UP_PUSHED,
      ARROW_UP_DISABLED,
      ARROW_DOWN_MOUSEOVER,
      ARROW_DOWN_PUSHED,
      ARROW_DOWN_DISABLED,
      ARROW_LEFT_MOUSEOVER,
      ARROW_LEFT_PUSHED,
      ARROW_LEFT_DISABLED,
      ARROW_RIGHT_MOUSEOVER,
      ARROW_RIGHT_PUSHED,
      ARROW_RIGHT_DISABLED,
      SLIDER_TOP,
      SLIDER_VCENTER,
      SLIDER_BOTTOM,
      SLIDER_LEFT,
      SLIDER_HCENTER,
      SLIDER_RIGHT,
      USER_FIRST = 10000,
    };
  }
}
