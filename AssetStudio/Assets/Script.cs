using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetStudio.Assets
{
  public class Script : Item
  {
    public string             Filename = "";
    public string             ScriptContent = "";

    float                     TimeDelay = 0.0f;


    private System.Windows.Forms.TextBox      editScript = new System.Windows.Forms.TextBox();


    public Script()
    {
      m_Type = AssetType.SCRIPT;
      m_DisplayType = AssetDisplayType.CONTROL;

      editScript.Font = new System.Drawing.Font( "Consolas", 11 );
      editScript.Dock = System.Windows.Forms.DockStyle.Fill;
      editScript.TextChanged += editScript_TextChanged;
      editScript.Multiline = true;
      editScript.ScrollBars = System.Windows.Forms.ScrollBars.Both;
      editScript.KeyDown += EditScript_KeyDown;
    }



    private void EditScript_KeyDown( object sender, System.Windows.Forms.KeyEventArgs e )
    {
      if ( e.KeyData == (System.Windows.Forms.Keys)( System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S ) )
      {
        SaveToExternalFile();
        Modified = false;
        e.Handled = true;
        e.SuppressKeyPress = true;
      }
    }



    void editScript_TextChanged( object sender, EventArgs e )
    {
      Modified = true;
    }


    public override void Display( RenderContext Context, Xtreme.XMMatrix MatrixParent )
    {
    }



    public override void Update( float ElapsedTime )
    {
      TimeDelay += ElapsedTime;

      if ( TimeDelay >= 1.0f )
      {
        TimeDelay = 0.0f;

        int     location = editScript.SelectionStart;

        int charIndexAtLineStart = editScript.GetFirstCharIndexOfCurrentLine();
        int lineIndex = editScript.GetLineFromCharIndex( charIndexAtLineStart );
        int charPosInLine = location - charIndexAtLineStart;

        Project.MainForm.StatusDetails( "Line: " + lineIndex + ", Pos: " + charPosInLine );
      }

      base.Update( ElapsedTime );
    }



    public override void SaveToExternalFile()
    {
      if ( string.IsNullOrEmpty( Filename ) )
      {
        return;
      }

      GR.IO.File.WriteAllText( Project.Path( Filename ), editScript.Text );
    }



    public override bool LoadFromExternalFile()
    {
      if ( string.IsNullOrEmpty( Filename ) )
      {
        return false;
      }

      string    content = GR.IO.File.ReadAllText( Project.Path( Filename ) );

      editScript.Text = content;
      return true;
    }



    public override GR.Strings.XMLElement ToXML()
    {
      GR.Strings.XMLElement   xmlImage = new GR.Strings.XMLElement( "Script" );

      xmlImage.AddAttribute( "File", Filename );
      xmlImage.AddAttribute( "Name", Name );

      return xmlImage;
    }



    public override bool ParseFromXML( GR.Strings.XMLElement elementAsset )
    {
      Filename = elementAsset.Attribute( "File" );
      return true;
    }



    public override void CreatePreview( DXPanel panelView )
    {
      panelView.Controls.Add( editScript );
    }



    public override void ReleasePreview( DXPanel panelView )
    {
      panelView.Controls.Remove( editScript );
    }

  }
}
