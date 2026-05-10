using GR.Math;

namespace DecentForms
{
  [ControlClass( "SplitterPanelPane" )]
  [ControlNonMovable]
  [ControlNonSizeable]
  [ControlNonDeletable]
  [ControlCannotChangeParent]
  [ControlNonCloneable]
  [ControlReplacedOnLoad]
  public class SplitterPanelPane : Screen
  {
    public SplitterPanelPane( GUIManager manager ) : base( manager )
    {
      Flags = ComponentFlagType.TAB_STOP;
    }



    public SplitterPanelPane( TabControl owner ) : base( owner.GUIManager )
    {
      Flags = ComponentFlagType.TAB_STOP;
    }



  }
}