using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace AssetStudio.PropertyGrid
{
  public enum PropertyType
  {
    String,
    Bool,
    List,
    Custom,
    UnsignedInt,
    Integer, 
    Long
  }

  public class CustomPropertyDescriptor
  {
    internal CustomPropertyGrid     _owner;
    internal int                    _itemIndex = -1;

    private object                  _value = null;


    public string           Name;
    public string           Category;
    public string           Description;
    public PropertyType     Type = PropertyType.String;
    public IPropertyEditor  Editor = null;
    public object           Tag = null;



    public object Value
    {
      get
      {
        return _value;
      }
      set
      {
        if ( _value != value )
        {
          _value = value;
          if ( ( _owner != null )
          &&   ( _itemIndex >= 0 ) )
          {
            _owner.Invalidate();
          }
        }
      }
    }



  }



}
