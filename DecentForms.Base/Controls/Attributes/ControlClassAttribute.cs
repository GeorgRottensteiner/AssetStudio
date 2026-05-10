
namespace DecentForms
{
  public class ControlClassAttribute : Attribute
  {
    public string ClassName
    {
      get;
    }



    public ControlClassAttribute( string className )
    {
      ClassName = className;
    }
    
    
    
    public override string ToString()
    {
      return $"ControlClassAttribute: {ClassName}";
    }



  }
}