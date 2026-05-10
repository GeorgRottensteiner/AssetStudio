using System.Collections;



namespace DecentForms
{
  public class ControlCollection : IEnumerable<Control>
  {
    public Control?             _Owner = null; 
    private List<Control>       _Controls = new List<Control>();



    internal ControlCollection( Control? owner )
    {
      _Owner = owner;
    }




    public int Count
    {
      get
      {
        return _Controls.Count;
      }
    }



    public void Add( Control control )
    {
      if ( control.Parent == _Owner )
      {
        Debug.Log( $"Control {control.ID}:{control.GetType().Name} is being added as child twice!" );
        return;
      }
      if ( _Owner != null )
      {
        if ( _Owner.RaiseControlEvent( new ControlEvent()
              {
                Type    = ControlEvent.EventType.ADD_CHILD,
                Control = control
              } ) )
        {
          return;
        }
      }
      if ( control.Parent != _Owner )
      {
        control.Parent = _Owner;
        _Controls.Add( control );
      }
    }



    public void AddRange( IEnumerable<Control> controls )
    {
      foreach ( var control in controls )
      {
        Add( control );
      }
    }



    public bool Remove( Control control )
    {
      if ( control.Parent != _Owner )
      {
        return false;
      }
      bool removed = false;
      if ( _Owner != null )
      {
        if ( _Owner.Controls.Contains( control ) )
        {
          removed = _Controls.Remove( control );
          control.Parent = null;
          _Owner.RaiseControlEvent( new ControlEvent()
          {
            Type = ControlEvent.EventType.REMOVE_CHILD,
            Control = control
          } );
          
        }
      }
      return removed;
    }



    public int IndexOf( Control control )
    {
      if ( control.Parent != _Owner )
      {
        return -1;
      }
      return _Controls.IndexOf( control );
    }



    public void RemoveAt( int Index )
    {
      if ( ( Index < 0 )
      ||   ( Index >= _Controls.Count ) )
      {
        return;
      }
      if ( _Controls[Index].Parent != _Owner )
      {
        return;
      }
      _Controls[Index].Parent = null;
      _Controls.RemoveAt( Index );
    }



    public void RemoveRange( int Index, int Count )
    {
      if ( Index < 0 )
      {
        Index = 0;
      }
      if ( Count <= 0 )
      {
        return;
      }
      if ( Index + Count > _Controls.Count )
      {
        Count = _Controls.Count - Index;
      }
      if ( Count > 0 )
      {
        foreach ( var control in _Controls.Skip( Index ).Take( Count ) )
        {
          control.Parent = null;
        }
        _Controls.RemoveRange( Index, Count );
      }
    }



    public void Clear()
    {
      if ( _Controls.Count > 0 )
      {
        _Controls.ForEach( c => c.Parent = null );
        _Controls.Clear();
      }
    }



    public Control this[int Index]
    {
      get
      {
        if ( ( Index < 0 )
        ||   ( Index >= _Controls.Count ) )
        {
          throw new ArgumentOutOfRangeException( $"Tried to access control {Index} of {_Controls.Count}" );
        }
        return _Controls[Index];
      }
      set
      {
        if ( ( Index < 0 )
        ||   ( Index >= _Controls.Count ) )
        {
          throw new ArgumentOutOfRangeException( $"Tried to access control {Index} of {_Controls.Count}" );
        }
        _Controls[Index].Parent = null;
        _Controls[Index] = value;
        value.Parent = _Owner;
      }
    }



    public IEnumerator<Control> GetEnumerator()
    {
      return _Controls.GetEnumerator();
    }



    IEnumerator IEnumerable.GetEnumerator()
    {
      return _Controls.GetEnumerator();
    }



    public void Insert( int Index, Control control )
    {
      if ( ( Index < 0 )
      ||   ( Index > _Controls.Count ) )
      {
        throw new ArgumentOutOfRangeException( $"Index {Index} is out of bounds!" );
      }
      if ( control.Parent != null )
      {
        control.Parent.Controls.Remove( control );
      }
      control.Parent = _Owner;
      _Controls.Insert( Index, control );
    }


  }


}