using System;
using System.Collections.Generic;
using System.Text;

namespace AssetStudio.Assets
{
  public class Textbase : Item
  {
    public GR.Text.Textbase                   m_Textbase = new GR.Text.Textbase();
    private GR.Text.Textbase.Table    m_CurrentTable = null;
    public string                     Filename = "";

    public System.Windows.Forms.ListView      listTable = new System.Windows.Forms.ListView();
    private System.Windows.Forms.TextBox      editInPlace = null;
    private string                            editOldKey = "";
    private bool                              editKey = false;


    public Textbase()
    {
      m_Type = AssetType.TEXT_BASE;
      m_DisplayType = AssetDisplayType.CONTROL;

      listTable.View = System.Windows.Forms.View.Details;
      listTable.Dock = System.Windows.Forms.DockStyle.Fill;
      listTable.FullRowSelect = true;
      listTable.Columns.Add( "Index", 40 );
      listTable.Columns.Add( "Text", 320 );
      listTable.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler( listTable_ItemSelectionChanged );
      listTable.ItemActivate += new EventHandler( listTable_ItemActivate );
      listTable.KeyDown += new System.Windows.Forms.KeyEventHandler( listTable_KeyDown );
    }



    public override void OnInit()
    {
      Project.MainForm.toolStripComboTables.SelectedIndexChanged += new EventHandler( toolStripComboTables_SelectedIndexChanged );
      Project.MainForm.toolStripComboLanguage.SelectedIndexChanged += new EventHandler( toolStripComboLanguage_SelectedIndexChanged );
    }



    public override void OnRelease()
    {
      Project.MainForm.toolStripComboTables.SelectedIndexChanged -= new EventHandler( toolStripComboTables_SelectedIndexChanged );
    }



    void listTable_ItemSelectionChanged( object sender, System.Windows.Forms.ListViewItemSelectionChangedEventArgs e )
    {
      UpdateToolbarState();
    }



    void listTable_KeyDown( object sender, System.Windows.Forms.KeyEventArgs e )
    {
      if ( e.KeyCode == System.Windows.Forms.Keys.Delete )
      {
        if ( listTable.SelectedItems.Count == 0 )
        {
          return;
        }
        e.Handled = true;

        foreach ( System.Windows.Forms.ListViewItem item in listTable.SelectedItems )
        {
          string key = item.SubItems[0].Text;

          if ( m_CurrentTable is GR.Text.Textbase.KeyTable )
          {
            GR.Text.Textbase.KeyTable  keyTable = (GR.Text.Textbase.KeyTable)m_CurrentTable;

            keyTable.DeleteEntry( key );
          }
          else if ( m_CurrentTable is GR.Text.Textbase.SequentialTable )
          {
            int keyIndex = GR.Convert.ToI32( key );
            m_CurrentTable.DeleteEntry( keyIndex );
          }
          listTable.Items.Remove( item );
          Modified = true;
        }
      }
    }



    void editInPlace_Leave( object sender, EventArgs e )
    {
      if ( editInPlace != null )
      {
        editInPlace.Dispose();
        editInPlace = null;
      }
    }



    void listTable_ItemActivate( object sender, EventArgs e )
    {
      if ( editInPlace != null )
      {
        return;
      }
      if ( listTable.SelectedItems.Count == 0 )
      {
        return;
      }
      System.Drawing.Point mousePos     = listTable.PointToClient( System.Windows.Forms.Cursor.Position );
      System.Drawing.Rectangle rectItem = listTable.SelectedItems[0].SubItems[1].Bounds;

      editInPlace         = new System.Windows.Forms.TextBox();
      editInPlace.Parent  = listTable;
      editInPlace.Leave   += new EventHandler( editInPlace_Leave );
      editInPlace.KeyDown += new System.Windows.Forms.KeyEventHandler( editInPlace_KeyDown );

      System.Drawing.Rectangle subItemBounds = listTable.SelectedItems[0].SubItems[0].Bounds;
      subItemBounds.Width = listTable.SelectedItems[0].SubItems[1].Bounds.X;

      if ( ( m_CurrentTable is GR.Text.Textbase.KeyTable )
      &&   ( subItemBounds.Contains( mousePos ) ) )
      {
        // double click on key
        rectItem          = listTable.SelectedItems[0].SubItems[0].Bounds;
        editInPlace.Text  = listTable.SelectedItems[0].SubItems[0].Text;
        editKey           = true;
        editOldKey        = listTable.SelectedItems[0].SubItems[0].Text;
      }
      else
      {
        editInPlace.Text = listTable.SelectedItems[0].SubItems[1].Text;
        editKey          = false;
      }
      editInPlace.SetBounds( rectItem.Left, rectItem.Top, rectItem.Width, rectItem.Height );
      editInPlace.SelectAll();
      editInPlace.Show();
      editInPlace.Focus();
    }



    void editInPlace_KeyDown( object sender, System.Windows.Forms.KeyEventArgs e )
    {
      if ( e.KeyCode == System.Windows.Forms.Keys.Enter )
      {
        string key = listTable.SelectedItems[0].SubItems[0].Text;
        if ( editKey )
        {
          GR.Text.Textbase.KeyTable keyTable = (GR.Text.Textbase.KeyTable)m_CurrentTable;

          if ( keyTable.RenameKey( editOldKey, editInPlace.Text ) )
          {
            /*
            string value = keyTable.Entry( editOldKey );
            keyTable.DeleteEntry( editOldKey );
            keyTable.SetEntry( editInPlace.Text, value );
             */
            listTable.SelectedItems[0].SubItems[0].Text = editInPlace.Text;
            Modified = true;
          }
        }
        else
        {
          listTable.SelectedItems[0].SubItems[1].Text = editInPlace.Text;

          if ( m_CurrentTable is GR.Text.Textbase.SequentialTable )
          {
            int index = -1;
            if ( int.TryParse( key, out index ) )
            {
              m_CurrentTable.SetEntry( index, editInPlace.Text );
              Modified = true;
            }
          }
          else if ( m_CurrentTable is GR.Text.Textbase.KeyTable )
          {
            GR.Text.Textbase.KeyTable keyTable = (GR.Text.Textbase.KeyTable)m_CurrentTable;

            keyTable.SetEntry( key, editInPlace.Text );
            Modified = true;
          }
        }

        editInPlace.Dispose();
        editInPlace = null;
      }
      else if ( e.KeyCode == System.Windows.Forms.Keys.Escape )
      {
        editInPlace.Dispose();
        editInPlace = null;
      }
    }



    public override void Display( RenderContext Context, Xtreme.XMMatrix MatParent )
    {
    }



    public override bool LoadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }



    public override bool UnloadResource( Xtreme.XMRenderer Renderer )
    {
      return true;
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      Filename = elementAsset.Attribute( "File" );
      return true;
    }



    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlImage = new GR.Strings.XMLElement( "Textbase" );

      xmlImage.AddAttribute( "File", Filename );
      xmlImage.AddAttribute( "Name", Name );

      return xmlImage;
    }



    public int AddEntry( string Tablename, string Language, string Entry )
    {
      GR.Text.Textbase.Table  table = m_Textbase.FindTable( Tablename );
      if ( table == null )
      {
        return -1;
      }
      if ( table is GR.Text.Textbase.SequentialTable )
      {
        GR.Text.Textbase.SequentialTable  seqTable = (GR.Text.Textbase.SequentialTable)table;

        int result = seqTable.AddEntry( Entry );
        if ( result != -1 )
        {
          Modified = true;
        }
        return result;
      }
      else if ( table is GR.Text.Textbase.KeyTable )
      {
        GR.Text.Textbase.KeyTable keyTable = (GR.Text.Textbase.KeyTable)table;
        keyTable.SetEntry( keyTable.EntryCount, Entry );
        Modified = true;
        return keyTable.EntryCount;
      }
      return -1;
    }



    public override bool LoadFromExternalFile()
    {
      if ( Filename.Length == 0 )
      {
        return false;
      }
      System.IO.FileStream    ioStream = new System.IO.FileStream( Project.Path( Filename ), System.IO.FileMode.Open );
      GR.IO.BinaryReader      ioIn = new GR.IO.BinaryReader( ioStream );
      if ( !m_Textbase.Load( ioIn ) )
      {
        ioIn.Close();
        ioStream.Close();
        ioStream.Dispose();
        return false;
      }
      ioIn.Close();
      ioStream.Close();
      ioStream.Dispose();

      m_Textbase.FindSuitableLanguageForAllTables();

      // Fill Combo with tables
      for ( int i = 0; i < m_Textbase.TableCount; ++i )
      {
        GR.Text.Textbase.Table table = m_Textbase.TableByIndex( i );
        Project.MainForm.toolStripComboTables.Items.Add( table.Name );
      }
      return true;
    }



    public override void SaveToExternalFile()
    {
      if ( Filename.Length == 0 )
      {
        System.Windows.Forms.SaveFileDialog  saveDlg = new System.Windows.Forms.SaveFileDialog();

        saveDlg.Filter = "Text Database Files|*.dat|All Files|*.*";
        if ( saveDlg.ShowDialog() != System.Windows.Forms.DialogResult.OK )
        {
          return;
        }
        Filename = GR.Path.RelativePathTo( Project.BasePath, true, saveDlg.FileName, false );
      }

      System.IO.FileStream ioStream = new System.IO.FileStream( Project.Path( Filename ), System.IO.FileMode.Create );
      GR.IO.BinaryWriter      ioOut = new GR.IO.BinaryWriter( ioStream );
      m_Textbase.Save( ioOut );
      ioOut.Close();
      ioStream.Close();
      ioStream.Dispose();
    }



    public override void CreatePreview( DXPanel panelView )
    {
      panelView.Controls.Add( listTable );
      Project.MainForm.tsbtnAddTable.Click += new EventHandler( tsbtnAddTable_Click );
      Project.MainForm.tsbtnAddLanguage.Click += new EventHandler( tsbtnAddLanguage_Click );
      Project.MainForm.tsbtnChangeLanguage.Click += new EventHandler( tsbtnChangeLanguage_Click );
      Project.MainForm.tsbtnAddEntry.Click += new EventHandler( tsbtnAddEntry_Click );
      Project.MainForm.tsbtnRemoveLanguage.Click += new EventHandler( tsbtnRemoveLanguage_Click );
      Project.MainForm.tsbtnRemoveTable.Click += TsbtnRemoveTable_Click;
      Project.MainForm.toolStripComboTables.SelectedIndexChanged += new EventHandler( toolStripComboTables_SelectedIndexChanged );
      Project.MainForm.toolStripComboLanguage.SelectedIndexChanged += new EventHandler( toolStripComboLanguage_SelectedIndexChanged );
      Project.MainForm.tsBtnExport.Click += TsBtnExport_Click;
    }



    private void TsBtnExport_Click( object sender, EventArgs e )
    {
      for ( int i = 0; i < m_Textbase.TableCount; ++i )
      {
        var table = m_Textbase.TableByIndex( i );

        for ( int j = 0; j < table.LangCount; ++j )
        {
          uint langID = table.Language( j );

          table.LangID = langID;

          string     exportFilename = table.Name + "_" + langID.ToString() + ".csv";

          StringBuilder   sb = new StringBuilder();

          for ( int k = 0; k < table.EntryCount; ++k )
          {
            if ( table is GR.Text.Textbase.KeyTable )
            {
              var keyTable = table as GR.Text.Textbase.KeyTable;

              string    key = keyTable.Key( k );
              string    entry = keyTable.Entry( key );

              sb.Append( key );
              sb.Append( ';' );
              sb.AppendLine( entry );
            }
            else
            {
              string    entry = table.Entry( k );

              sb.Append( k );
              sb.Append( ';' );
              sb.AppendLine( entry );
            }
          }
          GR.IO.File.WriteAllText( exportFilename, sb.ToString() );
        }
      }
    }



    private void TsbtnRemoveTable_Click( object sender, EventArgs e )
    {
      if ( m_CurrentTable == null )
      {
        return;
      }
      m_Textbase.RemoveTable( m_CurrentTable.Name );
      Project.MainForm.toolStripComboTables.Items.Remove( m_CurrentTable.Name );
      Modified = true;
    }



    void tsbtnRemoveLanguage_Click( object sender, EventArgs e )
    {
      if ( m_CurrentTable == null )
      {
        return;
      }
      uint oldLang = m_CurrentTable.LangID;
      m_CurrentTable.RemoveLanguage( oldLang );
      for ( int i = 0; i < Project.MainForm.toolStripComboLanguage.Items.Count; ++i )
      {
        GR.Generic.Tupel<uint, string> tupel = (GR.Generic.Tupel<uint, string>)Project.MainForm.toolStripComboLanguage.Items[i];
        if ( tupel.first == oldLang )
        {
          Project.MainForm.toolStripComboLanguage.Items.RemoveAt( i );
          break;
        }
      }
    }



    void tsbtnChangeLanguage_Click( object sender, EventArgs e )
    {
      if ( m_CurrentTable == null )
      {
        return;
      }
      uint    oldLang = m_CurrentTable.LangID;

      FormNewLanguage  frmNewLang = new FormNewLanguage( Project );

      if ( frmNewLang.ShowDialog() == System.Windows.Forms.DialogResult.OK )
      {
        if ( oldLang != frmNewLang.TableLanguage )
        {
          m_CurrentTable.ChangeLanguage( oldLang, frmNewLang.TableLanguage );
          m_CurrentTable.LangID = frmNewLang.TableLanguage;
          RefillEntryList();
          Modified = true;

          Project.MainForm.toolStripComboLanguage.Items.Clear();
          for ( int langIndex = 0; langIndex < m_CurrentTable.LangCount; ++langIndex )
          {
            GR.Generic.Tupel<uint,string> tupel = new GR.Generic.Tupel<uint, string>();

            tupel.first = m_CurrentTable.Language( langIndex );
            tupel.second = LanguageNameFromID( tupel.first );
            Project.MainForm.toolStripComboLanguage.Items.Add( tupel );

            if ( tupel.first == frmNewLang.TableLanguage )
            {
              Project.MainForm.toolStripComboLanguage.SelectedItem = tupel;
            }
          }
        }
      }
    }



    void tsbtnAddLanguage_Click( object sender, EventArgs e )
    {
      if ( m_CurrentTable == null )
      {
        return;
      }

      FormNewLanguage  frmNewLang = new FormNewLanguage( Project );

      if ( frmNewLang.ShowDialog() == System.Windows.Forms.DialogResult.OK )
      {
        m_CurrentTable.AddLanguage( frmNewLang.TableLanguage );
        Project.MainForm.toolStripComboLanguage.Items.Add( new GR.Generic.Tupel<uint, string>( frmNewLang.TableLanguage, LanguageNameFromID( frmNewLang.TableLanguage ) ) );
        Modified = true;
      }
    }



    void toolStripComboLanguage_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( m_CurrentTable == null )
      {
        return;
      }
      GR.Generic.Tupel<uint,string> tupel = (GR.Generic.Tupel<uint, string>)Project.MainForm.toolStripComboLanguage.SelectedItem;
      m_CurrentTable.LangID = tupel.first;


      if ( m_CurrentTable.Type == GR.Text.Textbase.TableType.KEY_TABLE )
      {
        GR.Text.Textbase.KeyTable  keyTable = (GR.Text.Textbase.KeyTable)m_CurrentTable;

        int keyIndex = 0;
        foreach ( string key in keyTable.Keys )
        {
          listTable.Items[keyIndex].SubItems[0].Text = key;
          listTable.Items[keyIndex].SubItems[1].Text = keyTable.Entry( key );
          ++keyIndex;
        }
      }
      else
      {
        for ( int i = 0; i < m_CurrentTable.EntryCount; ++i )
        {
          listTable.Items[i].SubItems[1].Text = m_CurrentTable.Entry( i );
        }
      }
      UpdateToolbarState();
    }



    string LanguageNameFromID( uint langID )
    {
      if ( langID == 0 )
      {
        return "Neutral";
      }
      System.Globalization.CultureInfo  cInfo = new System.Globalization.CultureInfo( (int)langID );

      return cInfo.DisplayName;
    }



    void UpdateToolbarState()
    {
      bool validTableSelected     = ( Project.MainForm.toolStripComboTables.SelectedItem != null );
      bool validLanguageSelected  = ( Project.MainForm.toolStripComboLanguage.SelectedItem != null );
      bool validEntrySelected     = ( listTable.SelectedItems.Count > 0 );

      Project.MainForm.tsbtnAddEntry.Enabled        = validTableSelected;
      Project.MainForm.tsbtnRemoveEntry.Enabled     = validEntrySelected;

      Project.MainForm.tsbtnAddLanguage.Enabled     = validTableSelected;
      Project.MainForm.tsbtnRemoveLanguage.Enabled  = ( validTableSelected && validLanguageSelected );
      Project.MainForm.tsbtnChangeLanguage.Enabled  = ( validTableSelected && validLanguageSelected );
      Project.MainForm.tsbtnRemoveTable.Enabled     = validTableSelected;
    }



    void toolStripComboTables_SelectedIndexChanged( object sender, EventArgs e )
    {
      Project.MainForm.toolStripComboLanguage.Items.Clear();
      if ( Project.MainForm.toolStripComboTables.SelectedItem == null )
      {
        m_CurrentTable = null;
        RefillEntryList();
        UpdateToolbarState();
        return;
      }
      GR.Text.Textbase.Table table = m_Textbase.FindTable( Project.MainForm.toolStripComboTables.SelectedItem.ToString() );
      if ( table == null )
      {
        m_CurrentTable = null;
        RefillEntryList();
        UpdateToolbarState();
        return;
      }
      for ( int langIndex = 0; langIndex < table.LangCount; ++langIndex )
      {
        GR.Generic.Tupel<uint,string> tupel = new GR.Generic.Tupel<uint, string>();

        tupel.first = table.Language( langIndex );
        tupel.second = LanguageNameFromID( tupel.first );
        
        Project.MainForm.toolStripComboLanguage.Items.Add( tupel );
      }
      m_CurrentTable = table;
      RefillEntryList();
      UpdateToolbarState();
    }



    void RefillEntryList()
    {
      listTable.Items.Clear();
      if ( m_CurrentTable == null )
      {
        return;
      }

      for ( int i = 0; i < m_CurrentTable.EntryCount; ++i )
      {
        System.Windows.Forms.ListViewItem   lvItem = new System.Windows.Forms.ListViewItem();

        if ( m_CurrentTable.Type == GR.Text.Textbase.TableType.KEY_TABLE )
        {
          GR.Text.Textbase.KeyTable  keyTable = (GR.Text.Textbase.KeyTable)m_CurrentTable;
          lvItem.Text = keyTable.Key( i );
          lvItem.SubItems.Add( keyTable.Entry( lvItem.Text ) );
        }
        else
        {
          lvItem.Text = i.ToString();
          lvItem.SubItems.Add( m_CurrentTable.Entry( i ) );
        }

        listTable.Items.Add( lvItem );
      }
    }



    void tsbtnAddTable_Click( object sender, EventArgs e )
    {
      FormNewTable  frmNewTable = new FormNewTable( Project );

      if ( frmNewTable.ShowDialog() == System.Windows.Forms.DialogResult.OK )
      {
        GR.Text.Textbase.Table    newTable = null;
        if ( frmNewTable.TableType == GR.Text.Textbase.TableType.SIMPLE_TABLE )
        {
          newTable = new GR.Text.Textbase.SequentialTable();
        }
        else
        {
          newTable = new GR.Text.Textbase.KeyTable();
        }
        newTable.Name = frmNewTable.TableName;
        m_Textbase.AddTable( frmNewTable.TableName, newTable );

        Project.MainForm.toolStripComboTables.Items.Add( frmNewTable.TableName );

        m_CurrentTable = newTable;
      }
    }



    void tsbtnAddEntry_Click( object sender, EventArgs e )
    {
      if ( m_CurrentTable == null )
      {
        return;
      }
      AddEntry( m_CurrentTable.Name, LanguageNameFromID( m_CurrentTable.LangID ), "" );

      System.Windows.Forms.ListViewItem   newItem = new System.Windows.Forms.ListViewItem( listTable.Items.Count.ToString() );
      newItem.SubItems.Add( "" );

      listTable.Items.Add( newItem );
    }



    public override void ReleasePreview( DXPanel panelView )
    {
      panelView.Controls.Remove( listTable );
      Project.MainForm.tsbtnAddTable.Click -= tsbtnAddTable_Click;
      Project.MainForm.toolStripComboTables.SelectedIndexChanged -= toolStripComboTables_SelectedIndexChanged;
      Project.MainForm.tsbtnAddLanguage.Click -= tsbtnAddLanguage_Click;
      Project.MainForm.toolStripComboLanguage.SelectedIndexChanged -= toolStripComboLanguage_SelectedIndexChanged;
      Project.MainForm.tsbtnChangeLanguage.Click -= tsbtnChangeLanguage_Click;
      Project.MainForm.tsbtnAddEntry.Click -= tsbtnAddEntry_Click;
    }
  }
}
