
namespace DecentForms
{
  /// <summary>
  /// Controls with this attribute cannot be parents of other controls. 
  /// This is used for controls that are designed to be intermediate parent controls (e.g. tab control or splitter panel)
  /// </summary>
  public class ControlNonParentAttribute : Attribute
  {
  }
}