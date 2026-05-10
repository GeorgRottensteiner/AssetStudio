namespace DecentForms
{
  [Flags]
  public enum ComponentFlagType : uint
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
  }


}
