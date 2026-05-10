namespace DecentForms
{
  public partial class ListControl
  {
    public class ListControlItem
    {
      internal bool           _Selected = false;
      internal int            _Index = -1;
      private string          _Text = "";

      internal ListControl?   _Owner = null;



      public int Index
      {
        get
        {
          return _Index;
        }
      }



      public string Text
      {
        get
        {
          return _Text;
        }
        set
        {
          if ( _Text != value )
          {
            _Text = value;
            _Owner?.ItemModified( this );
          }
        }
      }



      public bool Selected
      {
        get
        {
          return _Selected;
        }
        set
        {
          if ( _Selected == value )
          {
            return;
          }
          if ( _Selected )
          {
            _Selected = false;
            _Owner?.UnselectItem( this );
          }
          else
          {
            _Selected = true;
            _Owner?.SelectItem( this );
          }
        }
      }



      public List<ListControlSubItem> SubItems = new List<ListControlSubItem>();



      public ListControlItem()
      {
      }



      public ListControlItem( string text )
      {
        Text = text;
      }
    }



  }


}