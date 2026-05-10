using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;



namespace DecentForms
{
  public partial class Control
  {
    public virtual WidgetRole AccessibilityRole
    {
      get
      {
        return WidgetRole.PANEL;
      }
    }



    public virtual List<Widget> EnumerateWidgets
    {
      get
      {
        var list = new List<Widget>();

        return list;
      }
    }


  }



}
