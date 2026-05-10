using GR.Math;

namespace DecentForms
{
  [ControlClass( "TabPage" )]
  [ControlNonMovable]
  [ControlNonSizeable]
  [ControlNonDeletable]
  [ControlCannotChangeParent]
  [ControlNonCloneable]
  public class TabPage : Screen
  {
    public TabPage( GUIManager manager ) : base( manager )
    {
      Flags = ComponentFlagType.TAB_STOP;
      Dock = DockStyle.FILL;
    }



    public TabPage( TabControl owner ) : base( owner.GUIManager )
    {
      Flags = ComponentFlagType.TAB_STOP;
      Dock = DockStyle.FILL;
    }



  }
}