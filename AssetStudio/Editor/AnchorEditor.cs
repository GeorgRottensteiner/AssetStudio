using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class AnchorEditor : Form
  {
    private DecentForms.Control       _control = null;
    private System.Windows.Forms.Button btnAnchorTop;
    private System.Windows.Forms.Button btnAnchorBottom;
    private System.Windows.Forms.Button btnAnchorLeft;
    private System.Windows.Forms.Button btnAnchorRight;
    private System.Windows.Forms.Button btnAnchorNone;
    private AssetProject Project = null;



#if NET10_0_OR_GREATER
    [DesignerSerializationVisibility( DesignerSerializationVisibility.Hidden )]
#endif
    public DecentForms.AnchorStyles AnchorValue
    {
      get;
      internal set;
    }



    public AnchorEditor( AssetProject project, object value, DecentForms.Control control )
    {
      Project   = project;
      _control  = control;
      InitializeComponent();

      btnAnchorBottom.Tag = DecentForms.AnchorStyles.BOTTOM;
      btnAnchorLeft.Tag   = DecentForms.AnchorStyles.LEFT;
      btnAnchorRight.Tag  = DecentForms.AnchorStyles.RIGHT;
      btnAnchorTop.Tag    = DecentForms.AnchorStyles.TOP;

      btnAnchorBottom.BackColor = ( _control.Anchor & DecentForms.AnchorStyles.BOTTOM ) != 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightGray;
      btnAnchorTop.BackColor = ( _control.Anchor & DecentForms.AnchorStyles.TOP ) != 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightGray;
      btnAnchorLeft.BackColor = ( _control.Anchor & DecentForms.AnchorStyles.LEFT ) != 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightGray;
      btnAnchorRight.BackColor = ( _control.Anchor & DecentForms.AnchorStyles.RIGHT ) != 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightGray;

      AnchorValue = _control.Anchor;
    }



    private void InitializeComponent()
    {
      btnAnchorTop = new System.Windows.Forms.Button();
      btnAnchorBottom = new System.Windows.Forms.Button();
      btnAnchorLeft = new System.Windows.Forms.Button();
      btnAnchorRight = new System.Windows.Forms.Button();
      btnAnchorNone = new System.Windows.Forms.Button();
      SuspendLayout();
      // 
      // btnAnchorTop
      // 
      btnAnchorTop.Anchor = System.Windows.Forms.AnchorStyles.Top;
      btnAnchorTop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      btnAnchorTop.Location = new System.Drawing.Point( 63, 0 );
      btnAnchorTop.Name = "btnAnchorTop";
      btnAnchorTop.Size = new System.Drawing.Size( 10, 30 );
      btnAnchorTop.TabIndex = 0;
      btnAnchorTop.UseVisualStyleBackColor = true;
      btnAnchorTop.Click +=  btnAnchorTop_Click ;
      // 
      // btnAnchorBottom
      // 
      btnAnchorBottom.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
      btnAnchorBottom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      btnAnchorBottom.Location = new System.Drawing.Point( 63, 57 );
      btnAnchorBottom.Name = "btnAnchorBottom";
      btnAnchorBottom.Size = new System.Drawing.Size( 10, 30 );
      btnAnchorBottom.TabIndex = 0;
      btnAnchorBottom.UseVisualStyleBackColor = true;
      btnAnchorBottom.Click +=  btnAnchorBottom_Click ;
      // 
      // btnAnchorLeft
      // 
      btnAnchorLeft.Anchor = System.Windows.Forms.AnchorStyles.Left;
      btnAnchorLeft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      btnAnchorLeft.Location = new System.Drawing.Point( 0, 39 );
      btnAnchorLeft.Name = "btnAnchorLeft";
      btnAnchorLeft.Size = new System.Drawing.Size( 32, 10 );
      btnAnchorLeft.TabIndex = 0;
      btnAnchorLeft.UseVisualStyleBackColor = true;
      btnAnchorLeft.Click +=  btnAnchorLeft_Click ;
      // 
      // btnAnchorRight
      // 
      btnAnchorRight.Anchor = System.Windows.Forms.AnchorStyles.Right;
      btnAnchorRight.BackColor = System.Drawing.SystemColors.Control;
      btnAnchorRight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      btnAnchorRight.Location = new System.Drawing.Point( 104, 39 );
      btnAnchorRight.Name = "btnAnchorRight";
      btnAnchorRight.Size = new System.Drawing.Size( 32, 10 );
      btnAnchorRight.TabIndex = 0;
      btnAnchorRight.UseVisualStyleBackColor = false;
      btnAnchorRight.Click +=  btnAnchorRight_Click ;
      // 
      // btnAnchorNone
      // 
      btnAnchorNone.Anchor =    System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Bottom   |  System.Windows.Forms.AnchorStyles.Left   |  System.Windows.Forms.AnchorStyles.Right ;
      btnAnchorNone.BackColor = System.Drawing.SystemColors.Control;
      btnAnchorNone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      btnAnchorNone.Location = new System.Drawing.Point( 32, 30 );
      btnAnchorNone.Name = "btnAnchorNone";
      btnAnchorNone.Size = new System.Drawing.Size( 72, 27 );
      btnAnchorNone.TabIndex = 0;
      btnAnchorNone.Text = "None";
      btnAnchorNone.UseVisualStyleBackColor = false;
      btnAnchorNone.Click +=  btnAnchorNone_Click ;
      // 
      // AnchorEditor
      // 
      ClientSize = new System.Drawing.Size( 137, 89 );
      Controls.Add( btnAnchorNone );
      Controls.Add( btnAnchorBottom );
      Controls.Add( btnAnchorRight );
      Controls.Add( btnAnchorLeft );
      Controls.Add( btnAnchorTop );
      FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
      MaximizeBox = false;
      MinimizeBox = false;
      Name = "AnchorEditor";
      ShowIcon = false;
      ShowInTaskbar = false;
      Text = "Column Editor";
      ResumeLayout( false );

    }



    private void btnClose_Click( object sender, EventArgs e )
    {
      Close();
    }



    private void btnAnchorTop_Click( object sender, EventArgs e )
    {
      AnchorValue ^= DecentForms.AnchorStyles.TOP;
      _control.Anchor = AnchorValue;
      btnAnchorTop.BackColor = ( _control.Anchor & DecentForms.AnchorStyles.TOP ) != 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightGray;
      Project.Modified = true;
    }



    private void btnAnchorLeft_Click( object sender, EventArgs e )
    {
      AnchorValue ^= DecentForms.AnchorStyles.LEFT;
      _control.Anchor = AnchorValue;
      btnAnchorLeft.BackColor = ( _control.Anchor & DecentForms.AnchorStyles.LEFT ) != 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightGray;
      Project.Modified = true;
    }



    private void btnAnchorRight_Click( object sender, EventArgs e )
    {
      AnchorValue ^= DecentForms.AnchorStyles.RIGHT;
      _control.Anchor = AnchorValue;
      btnAnchorRight.BackColor = ( _control.Anchor & DecentForms.AnchorStyles.RIGHT ) != 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightGray;
      Project.Modified = true;
    }



    private void btnAnchorBottom_Click( object sender, EventArgs e )
    {
      AnchorValue ^= DecentForms.AnchorStyles.BOTTOM;
      _control.Anchor = AnchorValue;
      btnAnchorBottom.BackColor = ( _control.Anchor & DecentForms.AnchorStyles.BOTTOM ) != 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightGray;
      Project.Modified = true;
    }



    private void btnAnchorNone_Click( object sender, EventArgs e )
    {
      AnchorValue = DecentForms.AnchorStyles.NONE;
      _control.Anchor = AnchorValue;
      btnAnchorBottom.BackColor = ( _control.Anchor & DecentForms.AnchorStyles.BOTTOM ) != 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightGray;
      btnAnchorTop.BackColor = ( _control.Anchor & DecentForms.AnchorStyles.TOP ) != 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightGray;
      btnAnchorLeft.BackColor = ( _control.Anchor & DecentForms.AnchorStyles.LEFT ) != 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightGray;
      btnAnchorRight.BackColor = ( _control.Anchor & DecentForms.AnchorStyles.RIGHT ) != 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightGray;
      Project.Modified = true;
    }



  }
}
