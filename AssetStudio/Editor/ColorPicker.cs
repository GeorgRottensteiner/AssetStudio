using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AssetStudio.Editor
{
  public class ColorPicker : ModalForm
  {
    private GR.Forms.FastPictureBox pictureColorWheel;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.Button btnCancel;

    private GR.Image.IImage       _CachedColorBox = null;
    private System.Drawing.Point  _SelectedBoxPos = new System.Drawing.Point();
    private float                 _SelectedCirclePos = 0.0f;
    private uint                  _ChosenBoxColor = 0xffffffff;
    private uint                  _ChosenWorkColor = 0xffffffff;
    private uint                  _StartColor = 0xffffffff;
    private int                   _Alpha = 255;
    private bool                  _CaptureBox = false;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label label6;
    private bool                  _CaptureWheel = false;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.Label label8;
    private System.Windows.Forms.TextBox editColorHex;
    private bool                  _DoNotUpdate = false;
    private RangeEdit editR;
    private RangeEdit editG;
    private RangeEdit editB;
    private RangeEdit editHue;
    private RangeEdit editSaturation;
    private RangeEdit editLuminance;
    private RangeEdit editAlpha;
    private System.Windows.Forms.Button[]     btnColors = new System.Windows.Forms.Button[36];
    private System.Windows.Forms.Button[]     btnColorCache = new System.Windows.Forms.Button[36];
    private Button btnOrigColor;
    private Button btnCurrentColor;

    private uint[]                            _ColorCache = new uint[36];
    private Button btnMixColor1;
    private Button btnMixColor2;
    private RangeEdit rangeEditColorMix;
    private uint[]                            _ExternalColorCache = null;



    public uint SelectedColor
    {
      get
      {
        return _ChosenWorkColor;
      }
    }



    public uint[] ColorCache
    {
      get
      {
        return _ColorCache;
      }
    }



    public ColorPicker()
    {
      Init( 0xffffffff, null );
    }



    public ColorPicker( uint StartColor )
    {
      Init( StartColor, null );
    }



    public ColorPicker( uint StartColor, uint[] ColorCache )
    {
      Init( StartColor, ColorCache );
    }



    private void Init( uint StartColor, uint[] ColorCache )
    {
      InitializeComponent();

      _ExternalColorCache = ColorCache;
      uint[]    fixedColor = new uint[6] { 0xffff0000, 0xffffff00, 0xff00ff00, 0xff00ffff, 0xff0000ff, 0xffff00ff };
      for ( int i = 0; i < 36; ++i )
      {
        var btn = new System.Windows.Forms.Button();
        btn.Location = new System.Drawing.Point( 20 + ( i % 6 ) * 20, 12 + ( i / 6 ) * 20 );
        btn.Size = new System.Drawing.Size( 20, 20 );

        uint    colorBtn = 0;
        int     y = i / 6;
        if ( ( i % 6 ) == 5 )
        {
          int     gradientValue = 255 * y / 5;
          colorBtn = (uint)( 0xff000000 | ( ( gradientValue << 16 ) | ( gradientValue << 8 ) | gradientValue ) );
        }
        else if ( ( i % 6 ) == 0 )
        {
          colorBtn = fixedColor[y];
        }
        else
        {
          byte    r = (byte)( ( fixedColor[y] & 0xff0000 ) >> 16 );
          byte    g = (byte)( ( fixedColor[y] & 0x00ff00 ) >> 8 );
          byte    b = (byte)( ( fixedColor[y] & 0x0000ff ) );

          r = (byte)( r * ( i % 6 ) * 255 / 5 );
          g = (byte)( g * ( i % 6 ) * 255 / 5 );
          b = (byte)( b * ( i % 6 ) * 255 / 5 );

          colorBtn = (uint)( 0xff000000 | ( ( r << 16 ) | ( g << 8 ) | b ) );
        }
        btn.BackColor = System.Drawing.Color.FromArgb( (int)colorBtn );
        btn.Click += Btn_Click;

        btnColors[i] = btn;

        Controls.Add( btn );
      }

      btnMixColor1.BackColor = System.Drawing.Color.Black;
      btnMixColor2.BackColor = System.Drawing.Color.White;

      for ( int i = 0; i < 36; ++i )
      {
        var btn = new System.Windows.Forms.Button();
        btn.Location = new System.Drawing.Point( 160 + ( i % 6 ) * 20, 12 + ( i / 6 ) * 20 );
        btn.Size = new System.Drawing.Size( 20, 20 );

        if ( ( ColorCache != null )
        &&   ( i < ColorCache.Length ) )
        {
          _ColorCache[i] = ColorCache[i];
        }

        btn.BackColor = System.Drawing.Color.FromArgb( (int)_ColorCache[i] );
        btn.Click += Btn_Click;
        btn.MouseDown += Btn_MouseDown;

        btnColorCache[i] = btn;

        Controls.Add( btn );
      }

      pictureColorWheel.DisplayPage.Create( 256, 256, System.Drawing.Imaging.PixelFormat.Format24bppRgb );
      pictureColorWheel.DisplayPage.Box( 0, 0, 256, 256, (uint)System.Drawing.SystemColors.ButtonFace.ToArgb() );

      _ChosenWorkColor  = StartColor;
      _StartColor       = StartColor;

      DrawColorWheel();
      _CachedColorBox = pictureColorWheel.DisplayPage.GetImage( 0, 0, 256, 256 );
      DrawColorBox();

      _DoNotUpdate = true;
      editR.Value = (int)( ( _ChosenWorkColor & 0xff0000 ) >> 16 );
      editG.Value = (int)( ( _ChosenWorkColor & 0x00ff00 ) >> 8 );
      editB.Value = (int)( ( _ChosenWorkColor & 0x0000ff ) );

      int     x, lum;
      int     circlePos;

      RGBToHSV( (int)( ( _ChosenWorkColor & 0xff0000 ) >> 16 ),
                (int)( ( _ChosenWorkColor & 0xff00 ) >> 8 ),
                (int)( ( _ChosenWorkColor & 0xff ) ),
                out circlePos, out x, out lum );

      editHue.Value         = circlePos;
      editSaturation.Value  = x;
      editLuminance.Value   = lum;
      editColorHex.Text = _ChosenWorkColor.ToString( "X8" );
      editAlpha.Value = (int)( ( _ChosenWorkColor & 0xff000000 ) >> 24 );

      _SelectedBoxPos.X = x;
      _SelectedBoxPos.Y = lum;
      RedrawPage();

      btnOrigColor.BackColor = System.Drawing.Color.FromArgb( (int)_StartColor );
      btnCurrentColor.BackColor = System.Drawing.Color.FromArgb( (int)_ChosenWorkColor );

      _DoNotUpdate = false;
    }



    private void Btn_MouseDown( object sender, MouseEventArgs e )
    {
      if ( e.Button == MouseButtons.Right )
      {
        ( (Button)sender ).BackColor = System.Drawing.Color.FromArgb( (int)_ChosenWorkColor );
      }
    }



    private void Btn_Click( object sender, EventArgs e )
    {
      uint    color = (uint)( (Button)sender ).BackColor.ToArgb();

      _ChosenWorkColor = color;

      _DoNotUpdate = true;
      editR.Value = (int)( ( color & 0x00ff0000 ) >> 16 );
      editG.Value = (int)( ( color & 0x0000ff00 ) >> 8 );
      editB.Value = (int)( color & 0x000000ff );
      editColorHex.Text = _ChosenWorkColor.ToString( "X8" );
      _Alpha = (int)( ( _ChosenWorkColor >> 24 ) & 0xff );
      editAlpha.Value = _Alpha;

      _DoNotUpdate = false;
      ColorChangedByEditRGB();
    }



    private void DrawColorWheel()
    {
      float   pos = 0.0f;
      float   radius = 100.0f;

      do
      {
        uint dwColor = GetWheelColor( (uint)pos );
        for ( int i = 0; i < 10; i++ )
        {
          pictureColorWheel.DisplayPage.SetPixel( 130 + (int)( ( radius + i ) * Math.Cos( pos * 3.1415926 / 180 ) ),
                             130 - (int)( ( radius + i ) * Math.Sin( pos * 3.1415926 / 180 ) ),
                             dwColor );
        }
        pos += ( 1 / radius );
      }
      while ( pos < 360.0f );
    }



    #region Designer
    private void InitializeComponent()
    {
      GR.Image.FastImage fastImage2 = new GR.Image.FastImage();
      this.btnCancel = new System.Windows.Forms.Button();
      this.pictureColorWheel = new GR.Forms.FastPictureBox();
      this.btnOK = new System.Windows.Forms.Button();
      this.label1 = new System.Windows.Forms.Label();
      this.label2 = new System.Windows.Forms.Label();
      this.label3 = new System.Windows.Forms.Label();
      this.label4 = new System.Windows.Forms.Label();
      this.label5 = new System.Windows.Forms.Label();
      this.label6 = new System.Windows.Forms.Label();
      this.label7 = new System.Windows.Forms.Label();
      this.label8 = new System.Windows.Forms.Label();
      this.editColorHex = new System.Windows.Forms.TextBox();
      this.editR = new AssetStudio.RangeEdit();
      this.editG = new AssetStudio.RangeEdit();
      this.editB = new AssetStudio.RangeEdit();
      this.editHue = new AssetStudio.RangeEdit();
      this.editSaturation = new AssetStudio.RangeEdit();
      this.editLuminance = new AssetStudio.RangeEdit();
      this.editAlpha = new AssetStudio.RangeEdit();
      this.btnOrigColor = new System.Windows.Forms.Button();
      this.btnCurrentColor = new System.Windows.Forms.Button();
      this.btnMixColor1 = new System.Windows.Forms.Button();
      this.btnMixColor2 = new System.Windows.Forms.Button();
      this.rangeEditColorMix = new AssetStudio.RangeEdit();
      ((System.ComponentModel.ISupportInitialize)(this.pictureColorWheel)).BeginInit();
      this.SuspendLayout();
      // 
      // btnCancel
      // 
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point(521, 300);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(75, 23);
      this.btnCancel.TabIndex = 6;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.btnClose_Click);
      // 
      // pictureColorWheel
      // 
      this.pictureColorWheel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.pictureColorWheel.DisplayPage = fastImage2;
      this.pictureColorWheel.Image = null;
      this.pictureColorWheel.Location = new System.Drawing.Point(336, 12);
      this.pictureColorWheel.Name = "pictureColorWheel";
      this.pictureColorWheel.Size = new System.Drawing.Size(258, 258);
      this.pictureColorWheel.TabIndex = 7;
      this.pictureColorWheel.TabStop = false;
      this.pictureColorWheel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureColorWheel_MouseDown);
      this.pictureColorWheel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureColorWheel_MouseMove);
      this.pictureColorWheel.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureColorWheel_MouseUp);
      // 
      // btnOK
      // 
      this.btnOK.Location = new System.Drawing.Point(440, 300);
      this.btnOK.Name = "btnOK";
      this.btnOK.Size = new System.Drawing.Size(75, 23);
      this.btnOK.TabIndex = 6;
      this.btnOK.Text = "OK";
      this.btnOK.UseVisualStyleBackColor = true;
      this.btnOK.Click += new System.EventHandler(this.btnCloseOK_Click);
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(8, 156);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(18, 13);
      this.label1.TabIndex = 9;
      this.label1.Text = "R:";
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(8, 186);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(18, 13);
      this.label2.TabIndex = 9;
      this.label2.Text = "G:";
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point(8, 217);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(17, 13);
      this.label3.TabIndex = 9;
      this.label3.Text = "B:";
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Location = new System.Drawing.Point(123, 156);
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size(18, 13);
      this.label4.TabIndex = 9;
      this.label4.Text = "H:";
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Location = new System.Drawing.Point(123, 191);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(17, 13);
      this.label5.TabIndex = 9;
      this.label5.Text = "S:";
      // 
      // label6
      // 
      this.label6.AutoSize = true;
      this.label6.Location = new System.Drawing.Point(123, 217);
      this.label6.Name = "label6";
      this.label6.Size = new System.Drawing.Size(16, 13);
      this.label6.TabIndex = 9;
      this.label6.Text = "L:";
      // 
      // label7
      // 
      this.label7.AutoSize = true;
      this.label7.Location = new System.Drawing.Point(9, 248);
      this.label7.Name = "label7";
      this.label7.Size = new System.Drawing.Size(17, 13);
      this.label7.TabIndex = 9;
      this.label7.Text = "A:";
      // 
      // label8
      // 
      this.label8.AutoSize = true;
      this.label8.Location = new System.Drawing.Point(101, 248);
      this.label8.Name = "label8";
      this.label8.Size = new System.Drawing.Size(40, 13);
      this.label8.TabIndex = 9;
      this.label8.Text = "HTML:";
      // 
      // editColorHex
      // 
      this.editColorHex.Location = new System.Drawing.Point(147, 245);
      this.editColorHex.MaxLength = 8;
      this.editColorHex.Name = "editColorHex";
      this.editColorHex.Size = new System.Drawing.Size(74, 20);
      this.editColorHex.TabIndex = 8;
      this.editColorHex.TextChanged += new System.EventHandler(this.editColorHex_TextChanged);
      // 
      // editR
      // 
      this.editR.Location = new System.Drawing.Point(32, 153);
      this.editR.MaximumSize = new System.Drawing.Size(1000, 24);
      this.editR.MinimumSize = new System.Drawing.Size(20, 25);
      this.editR.Name = "editR";
      this.editR.RangeMaximum = 255;
      this.editR.RangeMinimum = 0;
      this.editR.Size = new System.Drawing.Size(62, 25);
      this.editR.SliderColor = System.Drawing.Color.Red;
      this.editR.TabIndex = 10;
      this.editR.Value = 0;
      this.editR.ValueChanged += new AssetStudio.RangeEdit.ValueChangedHandler(this.editR_ValueChanged);
      // 
      // editG
      // 
      this.editG.Location = new System.Drawing.Point(32, 183);
      this.editG.MaximumSize = new System.Drawing.Size(1000, 24);
      this.editG.MinimumSize = new System.Drawing.Size(20, 25);
      this.editG.Name = "editG";
      this.editG.RangeMaximum = 255;
      this.editG.RangeMinimum = 0;
      this.editG.Size = new System.Drawing.Size(62, 25);
      this.editG.SliderColor = System.Drawing.Color.Lime;
      this.editG.TabIndex = 10;
      this.editG.Value = 0;
      this.editG.ValueChanged += new AssetStudio.RangeEdit.ValueChangedHandler(this.editG_ValueChanged);
      // 
      // editB
      // 
      this.editB.Location = new System.Drawing.Point(32, 214);
      this.editB.MaximumSize = new System.Drawing.Size(1000, 24);
      this.editB.MinimumSize = new System.Drawing.Size(20, 25);
      this.editB.Name = "editB";
      this.editB.RangeMaximum = 255;
      this.editB.RangeMinimum = 0;
      this.editB.Size = new System.Drawing.Size(62, 25);
      this.editB.SliderColor = System.Drawing.Color.Blue;
      this.editB.TabIndex = 10;
      this.editB.Value = 0;
      this.editB.ValueChanged += new AssetStudio.RangeEdit.ValueChangedHandler(this.editB_ValueChanged);
      // 
      // editHue
      // 
      this.editHue.Location = new System.Drawing.Point(147, 153);
      this.editHue.MaximumSize = new System.Drawing.Size(1000, 24);
      this.editHue.MinimumSize = new System.Drawing.Size(20, 25);
      this.editHue.Name = "editHue";
      this.editHue.RangeMaximum = 359;
      this.editHue.RangeMinimum = 0;
      this.editHue.Size = new System.Drawing.Size(62, 25);
      this.editHue.SliderColor = System.Drawing.SystemColors.Highlight;
      this.editHue.TabIndex = 10;
      this.editHue.Value = 0;
      this.editHue.ValueChanged += new AssetStudio.RangeEdit.ValueChangedHandler(this.editHue_ValueChanged);
      // 
      // editSaturation
      // 
      this.editSaturation.Location = new System.Drawing.Point(147, 183);
      this.editSaturation.MaximumSize = new System.Drawing.Size(1000, 24);
      this.editSaturation.MinimumSize = new System.Drawing.Size(20, 25);
      this.editSaturation.Name = "editSaturation";
      this.editSaturation.RangeMaximum = 255;
      this.editSaturation.RangeMinimum = 0;
      this.editSaturation.Size = new System.Drawing.Size(62, 25);
      this.editSaturation.SliderColor = System.Drawing.SystemColors.Highlight;
      this.editSaturation.TabIndex = 10;
      this.editSaturation.Value = 0;
      this.editSaturation.ValueChanged += new AssetStudio.RangeEdit.ValueChangedHandler(this.editSaturation_ValueChanged);
      // 
      // editLuminance
      // 
      this.editLuminance.Location = new System.Drawing.Point(147, 214);
      this.editLuminance.MaximumSize = new System.Drawing.Size(1000, 24);
      this.editLuminance.MinimumSize = new System.Drawing.Size(20, 25);
      this.editLuminance.Name = "editLuminance";
      this.editLuminance.RangeMaximum = 255;
      this.editLuminance.RangeMinimum = 0;
      this.editLuminance.Size = new System.Drawing.Size(62, 25);
      this.editLuminance.SliderColor = System.Drawing.SystemColors.Highlight;
      this.editLuminance.TabIndex = 10;
      this.editLuminance.Value = 0;
      this.editLuminance.ValueChanged += new AssetStudio.RangeEdit.ValueChangedHandler(this.editLuminance_ValueChanged);
      // 
      // editAlpha
      // 
      this.editAlpha.Location = new System.Drawing.Point(32, 245);
      this.editAlpha.MaximumSize = new System.Drawing.Size(1000, 24);
      this.editAlpha.MinimumSize = new System.Drawing.Size(20, 25);
      this.editAlpha.Name = "editAlpha";
      this.editAlpha.RangeMaximum = 255;
      this.editAlpha.RangeMinimum = 0;
      this.editAlpha.Size = new System.Drawing.Size(62, 25);
      this.editAlpha.SliderColor = System.Drawing.Color.Orange;
      this.editAlpha.TabIndex = 10;
      this.editAlpha.Value = 0;
      this.editAlpha.ValueChanged += new AssetStudio.RangeEdit.ValueChangedHandler(this.editAlpha_ValueChanged);
      // 
      // btnOrigColor
      // 
      this.btnOrigColor.Location = new System.Drawing.Point(246, 153);
      this.btnOrigColor.Name = "btnOrigColor";
      this.btnOrigColor.Size = new System.Drawing.Size(75, 23);
      this.btnOrigColor.TabIndex = 11;
      this.btnOrigColor.Text = "Original";
      this.btnOrigColor.UseVisualStyleBackColor = true;
      this.btnOrigColor.Click += new System.EventHandler(this.btnOrigColor_Click);
      // 
      // btnCurrentColor
      // 
      this.btnCurrentColor.Enabled = false;
      this.btnCurrentColor.Location = new System.Drawing.Point(246, 181);
      this.btnCurrentColor.Name = "btnCurrentColor";
      this.btnCurrentColor.Size = new System.Drawing.Size(75, 23);
      this.btnCurrentColor.TabIndex = 11;
      this.btnCurrentColor.Text = "Current";
      this.btnCurrentColor.UseVisualStyleBackColor = true;
      // 
      // btnMixColor1
      // 
      this.btnMixColor1.Location = new System.Drawing.Point(11, 288);
      this.btnMixColor1.Name = "btnMixColor1";
      this.btnMixColor1.Size = new System.Drawing.Size(23, 23);
      this.btnMixColor1.TabIndex = 12;
      this.btnMixColor1.UseVisualStyleBackColor = true;
      this.btnMixColor1.Click += new System.EventHandler(this.btnMixColor1_Click);
      // 
      // btnMixColor2
      // 
      this.btnMixColor2.Location = new System.Drawing.Point(147, 288);
      this.btnMixColor2.Name = "btnMixColor2";
      this.btnMixColor2.Size = new System.Drawing.Size(23, 23);
      this.btnMixColor2.TabIndex = 12;
      this.btnMixColor2.UseVisualStyleBackColor = true;
      this.btnMixColor2.Click += new System.EventHandler(this.btnMixColor2_Click);
      // 
      // rangeEditColorMix
      // 
      this.rangeEditColorMix.Location = new System.Drawing.Point(44, 288);
      this.rangeEditColorMix.MaximumSize = new System.Drawing.Size(1000, 24);
      this.rangeEditColorMix.MinimumSize = new System.Drawing.Size(20, 25);
      this.rangeEditColorMix.Name = "rangeEditColorMix";
      this.rangeEditColorMix.RangeMaximum = 255;
      this.rangeEditColorMix.RangeMinimum = 0;
      this.rangeEditColorMix.Size = new System.Drawing.Size(95, 25);
      this.rangeEditColorMix.SliderColor = System.Drawing.Color.Orange;
      this.rangeEditColorMix.TabIndex = 10;
      this.rangeEditColorMix.Value = 0;
      this.rangeEditColorMix.PaintPopupSlider += new System.Windows.Forms.PaintEventHandler(this.rangeEditColorMix_PaintPopupSlider);
      this.rangeEditColorMix.ValueChanged += new AssetStudio.RangeEdit.ValueChangedHandler(this.editColorMix_ValueChanged);
      // 
      // ColorPicker
      // 
      this.AcceptButton = this.btnOK;
      this.CancelButton = this.btnCancel;
      this.ClientSize = new System.Drawing.Size(608, 335);
      this.Controls.Add(this.btnMixColor2);
      this.Controls.Add(this.btnMixColor1);
      this.Controls.Add(this.btnCurrentColor);
      this.Controls.Add(this.btnOrigColor);
      this.Controls.Add(this.editLuminance);
      this.Controls.Add(this.rangeEditColorMix);
      this.Controls.Add(this.editAlpha);
      this.Controls.Add(this.editB);
      this.Controls.Add(this.editSaturation);
      this.Controls.Add(this.editG);
      this.Controls.Add(this.editHue);
      this.Controls.Add(this.editR);
      this.Controls.Add(this.label6);
      this.Controls.Add(this.label3);
      this.Controls.Add(this.label5);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.label4);
      this.Controls.Add(this.label8);
      this.Controls.Add(this.label7);
      this.Controls.Add(this.label1);
      this.Controls.Add(this.editColorHex);
      this.Controls.Add(this.pictureColorWheel);
      this.Controls.Add(this.btnOK);
      this.Controls.Add(this.btnCancel);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "ColorPicker";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.Text = "Color Picker";
      ((System.ComponentModel.ISupportInitialize)(this.pictureColorWheel)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

    }
    #endregion



    // H = 0.0 to 360.0 (corresponding to 0..360.0 degrees around hexcone)
    // S = 0.0 (shade of gray) to 1.0 (pure color)
    // V = 0.0 (black) to 1.0 {white)

    // Based on C Code in "Computer Graphics -- Principles and Practice,"
    // Foley et al, 1996, p. 592. 

    void RGBToHSV( int iR, int iG, int iB, out int iH, out int iS, out int iV )
    {
      float   Delta,
              Min;

      float   H = 0.0f,
              S = 0.0f,
              V = 0.0f;

      float   R = (float)iR / 255.0f,
              G = (float)iG / 255.0f,
              B = (float)iB / 255.0f;


      Min = R;
      if ( G < Min )
      {
        Min = G;
      }
      if ( B < Min )
      {
        Min = B;
      }
      V = R;
      if ( G > V )
      {
        V = G;
      }
      if ( B > V )
      {
        V = B;
      }

      Delta = V - Min;

      // Calculate saturation: saturation is 0 if r, g and b are all 0
      if ( V == 0 )
      {
        S = 0;
      }
      else
      {
        S = ( 255 * Delta ) / V;
      }

      if ( S == 0 )
      {
        // Achromatic: When s = 0, h is undefined
        H = 0;
      }
      else
      {
        if ( R == V )
        {
          // between yellow and magenta [degrees]
          H = 60.0f * ( G - B ) / Delta;
        }
        else if ( G == V )
        {
          // between cyan and yellow
          H = 120 + 60 * ( B - R ) / Delta;
        }
        else if ( B == V )
        {
          // between magenta and cyan
          H = 240 + 60 * ( R - G ) / Delta;
        }
        if ( H < 0 )
        {
          H += 360;
        }
      }


      iV = (int)( 255.0f * V );
      iH = (int)H;
      iS = (int)S;
    }



    // H = 0.0 to 360.0 (corresponding to 0..360 degrees around hexcone)
    // NaN (undefined) for S = 0
    // S = 0.0 (shade of gray) to 1.0 (pure color)
    // V = 0.0 (black) to 1.0 (white)

    void HSVToRGB( int iH, int iS, int iV, out int iR, out int iG, out int iB )
    {
      float   hTemp,
          f,
          S,
          V;

      int     i;

      float   p,
          q,
          t,
          R = 0.0f,
          G = 0.0f,
          B = 0.0f;


      S = (float)iS / 255.0f;
      V = (float)iV / 255.0f;
      if ( iS == 0 )
      {
        R = V;
        G = V;
        B = V;
      }
      else
      {
        if ( iH == 360 )
        {
          hTemp = 0;
        }
        else
        {
          hTemp = (float)iH;
        }

        hTemp = hTemp / 60.0f;     // h is now IN [0,6)
        i = (int)hTemp;        // largest integer <= h
        f = hTemp - i;                  // fractional part of h

        p = (float)( V * ( 1.0 - S ) );
        q = (float)( V * ( 1.0 - ( S * f ) ) );
        t = (float)( V * ( 1.0 - ( S * ( 1.0 - f ) ) ) );

        switch ( i )
        {
          case 0:
            {
              R = V;
              G = t;
              B = p;
            }
            break;
          case 1:
            {
              R = q;
              G = V;
              B = p;
            }
            break;
          case 2:
            {
              R = p;
              G = V;
              B = t;
            }
            break;
          case 3:
            {
              R = p;
              G = q;
              B = V;
            }
            break;
          case 4:
            {
              R = t;
              G = p;
              B = V;
            }
            break;
          case 5:
            {
              R = V;
              G = p;
              B = q;
            }
            break;
        }

      }

      iR = (int)( R * 255 );
      iG = (int)( G * 255 );
      iB = (int)( B * 255 );
    }



    uint GetWheelColor( uint Pos )
    {
      int   r, g, b;

      HSVToRGB( (int)Pos,
                255,
                255,
                out r,
                out g,
                out b );

      return (uint)( ( b & 0xff ) | ( ( g << 8 ) & 0xff00 ) | ( ( r << 16 ) & 0xff0000 ) | ( _Alpha << 24 ) );
    }



    void DrawCross( int iX, int iY )
    {
      pictureColorWheel.DisplayPage.Line( iX - 4,
                     iY - 3,
                     iX + 3,
                     iY + 4,
                     0 );
      pictureColorWheel.DisplayPage.Line( iX - 3,
                     iY - 4,
                     iX + 4,
                     iY + 3,
                     0 );

      pictureColorWheel.DisplayPage.Line( iX + 3,
                     iY - 4,
                     iX - 4,
                     iY + 3,
                     0 );
      pictureColorWheel.DisplayPage.Line( iX + 4,
                     iY - 3,
                     iX - 3,
                     iY + 4,
                     0 );

      pictureColorWheel.DisplayPage.Line( iX - 3,
                     iY - 3,
                     iX + 3,
                     iY + 3,
                     0xffffff );
      pictureColorWheel.DisplayPage.Line( iX + 3,
                     iY - 3,
                     iX - 3,
                     iY + 3,
                     0xffffff );
    }



    uint GetBoxColor( int iHue, int j, int i )
    {
      int     r, g, b;

      HSVToRGB( iHue, j, i, out r, out g, out b );

      return (uint)( ( ( r << 16 ) + ( g << 8 ) + b ) | ( _Alpha << 24 ) );
    }



    private void DrawColorBox()
    {
      int   r = (int)( ( _ChosenWorkColor >> 16 ) & 0xff ),
            g = (int)( ( _ChosenWorkColor >>  8 ) & 0xff ),
            b = (int)( ( _ChosenWorkColor       ) & 0xff );

      uint  gridColor1 = 0xffffffff;
      uint  gridColor2 = 0xffe0e0e0;

      int   huePos = (int)_SelectedCirclePos;
      for ( int j = 0; j < 128; j++ )
      {
        int  saturation = ( 255 * j ) / 127;
        for ( int i = 0; i <= 128; i++ )
        {
          if ( _Alpha == 255 )
          {
            _CachedColorBox.SetPixel( 260 / 2 - 64 + j,
                                      260 / 2 - 64 + i,
                                      GetBoxColor( huePos, saturation, ( 255 * i ) / 128 ) );
          }
          else if ( _Alpha == 0 )
          {
            uint  gridColor = ( ( ( ( i / 16 ) + ( j / 16 ) ) % 2 ) == 0 ) ? gridColor1 : gridColor2;

            _CachedColorBox.SetPixel( 260 / 2 - 64 + j,
                                      260 / 2 - 64 + i,
                                      gridColor );
          }
          else
          {
            uint  gridColor = ( ( ( ( i / 16 ) + ( j / 16 ) ) % 2 ) == 0 ) ? gridColor1 : gridColor2;

            _CachedColorBox.SetPixel( 260 / 2 - 64 + j,
                                      260 / 2 - 64 + i,
                                      FadeColor( gridColor, GetBoxColor( huePos, saturation, ( 255 * i ) / 128 ), 255 - _Alpha ) );
          }
        }
      }
    }



    private uint FadeColor( uint Color1, uint Color2, int Alpha )
    {
      uint     a = Color1 & 0xff000000;
      uint     r1 = ( Color1 >> 16 ) & 0xff;
      uint     g1 = ( Color1 >> 8 ) & 0xff;
      uint     b1 = ( Color1 ) & 0xff;
      uint     r2 = ( Color2 >> 16 ) & 0xff;
      uint     g2 = ( Color2 >> 8 ) & 0xff;
      uint     b2 = ( Color2 ) & 0xff;

      uint      r = (uint)( ( r1 * Alpha + r2 * ( 255 - Alpha ) ) / 255 );
      uint      g = (uint)( ( g1 * Alpha + g2 * ( 255 - Alpha ) ) / 255 );
      uint      b = (uint)( ( b1 * Alpha + b2 * ( 255 - Alpha ) ) / 255 );

      return (uint)( a | ( r << 16 ) | ( g << 8 ) | b );
    }



    private void RedrawPage()
    {
      pictureColorWheel.DisplayPage.DrawFromImage( _CachedColorBox, 0, 0 );

      // Kreuz auf ColorWheel
      float radius = 100.0f,
            pos = _SelectedCirclePos;
      int   x = 130 + (int)( ( radius + 5 ) * Math.Cos( pos * 3.1415926 / 180 ) ),
            y = 130 - (int)( ( radius + 5 ) * Math.Sin( pos * 3.1415926 / 180 ) );

      DrawCross( x, y );

      // Kreuz in ColorBox
      DrawCross( 260 / 2 - 64 + _SelectedBoxPos.X / 2,
                 260 / 2 - 64 + _SelectedBoxPos.Y / 2 );

      pictureColorWheel.Invalidate();
    }



    private void btnClose_Click( object sender, EventArgs e )
    {
      DialogResult = DialogResult.Cancel;

      _ChosenWorkColor  = _StartColor;
      Close();
    }



    private void pictureColorWheel_MouseDown( object sender, System.Windows.Forms.MouseEventArgs e )
    {
      UpdateColorFromMouse( e.X, e.Y );
      RedrawPage();
    }



    private void UpdateColorFromMouse( int X, int Y )
    {
      _CaptureWheel = false;
      _CaptureBox = false;
      if ( ( X >= 260 / 2 - 64 )
      &&   ( Y >= 260 / 2 - 64 )
      &&   ( X < 260 / 2 + 64 )
      &&   ( Y <= 260 / 2 + 64 ) )
      {
        _CaptureBox = true;

        int leftPos = 260 / 2 - 64;
        int topPos = 260 / 2 - 64;

        _SelectedBoxPos.X = ( ( X - leftPos ) * 255 ) / 127;
        _SelectedBoxPos.Y = ( ( Y - topPos ) * 255 ) / 128;

        _ChosenBoxColor = GetBoxColor( (int)_SelectedCirclePos,
                                       _SelectedBoxPos.X,
                                       _SelectedBoxPos.Y );

        ColorChangedByHue();
      }
      else if ( ( X >= 0 )
      &&        ( Y >= 0 )
      &&        ( X < 260 )
      &&        ( Y <= 260 ) )
      {
        _CaptureWheel = true;

        float   fWinkel;

        fWinkel = (float)Math.Atan2( (float)-( Y - 130 ), (float)( X - 130 ) ) * 180.0f / 3.1415926f;
        _SelectedCirclePos = fWinkel;
        while ( _SelectedCirclePos < 0 )
        {
          _SelectedCirclePos += 360;
        }
        editHue.Value = (int)_SelectedCirclePos;

        var rect = new System.Drawing.Rectangle( 0, 0, 260, 260 );
        rect = pictureColorWheel.RectangleToScreen( rect );
        System.Windows.Forms.Cursor.Clip = rect;
      }
    }



    private void ColorChangedByHue()
    {
      int     hue = editHue.Value;
      int     sat = editSaturation.Value;
      int     lum = editLuminance.Value;

      int     r;
      int     g;
      int     b;

      HSVToRGB( hue, sat, lum, out r, out g, out b );

      _SelectedCirclePos = hue;
      _ChosenBoxColor = GetWheelColor( (uint)_SelectedCirclePos );

      _ChosenWorkColor = GetBoxColor( (int)_SelectedCirclePos,
                                      _SelectedBoxPos.X,
                                      _SelectedBoxPos.Y );
      btnCurrentColor.BackColor = System.Drawing.Color.FromArgb( (int)_ChosenWorkColor );

      _DoNotUpdate = true;
      editR.Value = r;
      editG.Value = g;
      editB.Value = b;
      editColorHex.Text = _ChosenWorkColor.ToString( "X8" );
      _DoNotUpdate = false;
      RedrawPage();
    }



    private void pictureColorWheel_MouseMove( object sender, System.Windows.Forms.MouseEventArgs e )
    {
      if ( ( e.Button & System.Windows.Forms.MouseButtons.Left ) == System.Windows.Forms.MouseButtons.Left )
      {
        if ( _CaptureBox )
        {
          if ( ( e.X >= 260 / 2 - 64 )
          &&   ( e.Y >= 260 / 2 - 64 )
          &&   ( e.X < 260 / 2 + 64 )
          &&   ( e.Y <= 260 / 2 + 64 ) )
          {
            int leftPos = 260 / 2 - 64;
            int topPos = 260 / 2 - 64;

            _SelectedBoxPos.X = ( ( e.X - leftPos ) * 255 ) / 127;
            _SelectedBoxPos.Y = ( ( e.Y - topPos ) * 255 ) / 128;

            _ChosenWorkColor = GetBoxColor( (int)_SelectedCirclePos,
                                            _SelectedBoxPos.X,
                                            _SelectedBoxPos.Y );

            var rect = new System.Drawing.Rectangle( leftPos, topPos, 128, 129 );
            rect = pictureColorWheel.RectangleToScreen( rect );
            System.Windows.Forms.Cursor.Clip = rect;

            _DoNotUpdate = true;
            editLuminance.Value = _SelectedBoxPos.Y;
            _DoNotUpdate = false;
            editSaturation.Value = _SelectedBoxPos.X;
            ColorChangedByHue();
            RedrawPage();
          }
        }
        else if ( _CaptureWheel )
        {
          if ( ( e.X >= 0 )
          &&   ( e.Y >= 0 )
          &&   ( e.X < 260 )
          &&   ( e.Y <= 260 ) )
          {
            _SelectedCirclePos = (float)Math.Atan2( (float)-( e.Y - 130 ), (float)( e.X - 130 ) ) * 180.0f / 3.1415926f;
            while ( _SelectedCirclePos < 0 )
            {
              _SelectedCirclePos += 360;
            }

            if ( editHue.Value != (int)_SelectedCirclePos )
            {
              editHue.Value = (int)_SelectedCirclePos;
              DrawColorBox();
            }
            ColorChangedByHue();
          }
        }
      }
    }



    private void pictureColorWheel_MouseUp( object sender, System.Windows.Forms.MouseEventArgs e )
    {
      System.Windows.Forms.Cursor.Clip = System.Drawing.Rectangle.Empty;

      _CaptureWheel = false;
      _CaptureBox = false;
    }



    private void ColorChangedByEditHex()
    {
      int     x, y;
      int     circlePos;
      int     r = (int)( ( _ChosenWorkColor & 0xff0000 ) >> 16 );
      int     g = (int)( ( _ChosenWorkColor & 0xff00 ) >> 8 );
      int     b = (int)( ( _ChosenWorkColor & 0xff ) );
      RGBToHSV( r,
                g,
                b,
                out circlePos, out x, out y );

      bool  colorBoxNeedsRedraw = ( _SelectedCirclePos != (float)circlePos );

      _SelectedCirclePos = (float)circlePos;
      _SelectedBoxPos.X = x;
      _SelectedBoxPos.Y = y;

      _ChosenBoxColor = GetWheelColor( (uint)circlePos );

      _DoNotUpdate = true;
      if ( editHue.Value != (int)circlePos )
      {
        editHue.Value = (int)circlePos;
        colorBoxNeedsRedraw = true;
      }
      int   newAlpha = (int)( ( _ChosenWorkColor & 0xff000000 ) >> 24 );

      if ( _Alpha != newAlpha )
      {
        _Alpha = newAlpha;
        colorBoxNeedsRedraw = true;
      }

      editSaturation.Value = x;
      editLuminance.Value = y;
      editR.Value = r;
      editG.Value = g;
      editB.Value = b;
      editAlpha.Value = _Alpha;
      btnCurrentColor.BackColor = System.Drawing.Color.FromArgb( (int)_ChosenWorkColor );
      _DoNotUpdate = false;

      if ( colorBoxNeedsRedraw )
      {
        DrawColorBox();
      }
      RedrawPage();
    }



    private void ColorChangedByEditRGB()
    {
      int     x, y;
      int     circlePos;
      RGBToHSV( (int)( ( _ChosenWorkColor & 0xff0000 ) >> 16 ),
                (int)( ( _ChosenWorkColor & 0xff00 ) >> 8 ),
                (int)( ( _ChosenWorkColor & 0xff ) ),
                out circlePos, out x, out y );

      bool  colorBoxNeedsRedraw = ( _SelectedCirclePos != (float)circlePos );

      _SelectedCirclePos = (float)circlePos;
      _SelectedBoxPos.X = x;
      _SelectedBoxPos.Y = y;
      btnCurrentColor.BackColor = System.Drawing.Color.FromArgb( (int)_ChosenWorkColor );
      _ChosenBoxColor = GetWheelColor( (uint)circlePos );

      _DoNotUpdate = true;
      if ( editHue.Value != (int)circlePos )
      {
        editHue.Value = (int)circlePos;
        colorBoxNeedsRedraw = true;
      }
      editSaturation.Value = x;
      editLuminance.Value = y;
      editColorHex.Text = _ChosenWorkColor.ToString( "X8" );
      _DoNotUpdate = false;

      if ( colorBoxNeedsRedraw )
      {
        DrawColorBox();
      }
      RedrawPage();
    }



    private void editColorHex_TextChanged( object sender, EventArgs e )
    {
      if ( _DoNotUpdate )
      {
        return;
      }

      uint    hexColor = GR.Convert.ToU32( editColorHex.Text, 16 );

      if ( hexColor != _ChosenWorkColor )
      {
        _ChosenWorkColor = hexColor;
        ColorChangedByEditHex();
        //DrawColorBox();
        //RedrawPage();
      }
    }



    private void editR_ValueChanged( int Value )
    {
      if ( _DoNotUpdate )
      {
        return;
      }
      int     r = Value;
      _ChosenWorkColor &= 0xff00ffff;
      _ChosenWorkColor |= (uint)( r << 16 );

      ColorChangedByEditRGB();
    }



    private void editG_ValueChanged( int Value )
    {
      if ( _DoNotUpdate )
      {
        return;
      }
      int     g =Value;

      _ChosenWorkColor &= 0xffff00ff;
      _ChosenWorkColor |= (uint)( g << 8 );

      ColorChangedByEditRGB();
    }



    private void editB_ValueChanged( int Value )
    {
      if ( _DoNotUpdate )
      {
        return;
      }
      int     b = Value;

      _ChosenWorkColor &= 0xffffff00;
      _ChosenWorkColor |= (uint)( b );

      ColorChangedByEditRGB();
    }



    private void editHue_ValueChanged( int Value )
    {
      if ( _DoNotUpdate )
      {
        return;
      }

      _SelectedCirclePos = Value;

      ColorChangedByHue();
      RedrawPage();
    }



    private void editSaturation_ValueChanged( int Value )
    {
      if ( _DoNotUpdate )
      {
        return;
      }
      _SelectedBoxPos.X = Value;

      ColorChangedByHue();
      RedrawPage();
    }



    private void editLuminance_ValueChanged( int Value )
    {
      if ( _DoNotUpdate )
      {
        return;
      }
      _SelectedBoxPos.Y = Value;

      ColorChangedByHue();
      RedrawPage();
    }



    private void editAlpha_ValueChanged( int Value )
    {
      _DoNotUpdate = true;

      int   origAlpha = (int)( ( _ChosenWorkColor & 0xff000000 ) >> 24 );

      if ( origAlpha != Value )
      {
        _Alpha = Value;
        _ChosenWorkColor = (uint)( ( (byte)_Alpha << 24 ) | (int)( _ChosenWorkColor & 0x00ffffff ) );
        editColorHex.Text = _ChosenWorkColor.ToString( "X8" );
        btnCurrentColor.BackColor = System.Drawing.Color.FromArgb( (int)_ChosenWorkColor );
        DrawColorBox();
        RedrawPage();
      }

      _DoNotUpdate = false;
    }



    private void btnOrigColor_Click( object sender, EventArgs e )
    {
      _ChosenWorkColor = _StartColor;

      _DoNotUpdate = true;
      editR.Value = (int)( ( _StartColor & 0x00ff0000 ) >> 16 );
      editG.Value = (int)( ( _StartColor & 0x0000ff00 ) >> 8 );
      editB.Value = (int)( _StartColor & 0x000000ff );
      editColorHex.Text = _ChosenWorkColor.ToString( "X8" );
      _Alpha = (int)( ( _StartColor >> 24 ) & 0xff );
      editAlpha.Value = _Alpha;
      btnCurrentColor.BackColor = System.Drawing.Color.FromArgb( (int)_ChosenWorkColor );
      _DoNotUpdate = false;
      ColorChangedByEditRGB();
    }



    private void btnCloseOK_Click( object sender, EventArgs e )
    {
      DialogResult = DialogResult.OK;
      Close();
    }



    private void btnMixColor1_Click( object sender, EventArgs e )
    {
      btnMixColor1.BackColor = System.Drawing.Color.FromArgb( (int)_ChosenWorkColor );
      rangeEditColorMix.Invalidate();
    }



    private void btnMixColor2_Click( object sender, EventArgs e )
    {
      btnMixColor2.BackColor = System.Drawing.Color.FromArgb( (int)_ChosenWorkColor );
      rangeEditColorMix.Invalidate();
    }



    private void editColorMix_ValueChanged( int Value )
    {
      uint    color1 = (uint)btnMixColor1.BackColor.ToArgb();
      uint    color2 = (uint)btnMixColor2.BackColor.ToArgb();
      int     value = rangeEditColorMix.Value;

      uint    finalColor = (uint)( ( ( ( btnMixColor1.BackColor.A * ( 255 - value ) + btnMixColor2.BackColor.A * value ) / 255 ) << 24 )
                                 | ( ( ( btnMixColor1.BackColor.R * ( 255 - value ) + btnMixColor2.BackColor.R * value ) / 255 ) << 16 )
                                 | ( ( ( btnMixColor1.BackColor.G * ( 255 - value ) + btnMixColor2.BackColor.G * value ) / 255 ) <<  8 )
                                 | ( ( ( btnMixColor1.BackColor.B * ( 255 - value ) + btnMixColor2.BackColor.B * value ) / 255 )       ) );

      if ( _ChosenWorkColor != finalColor )
      {
        _ChosenWorkColor = finalColor;

        _DoNotUpdate = true;
        editR.Value = (int)( ( _ChosenWorkColor & 0x00ff0000 ) >> 16 );
        editG.Value = (int)( ( _ChosenWorkColor & 0x0000ff00 ) >> 8 );
        editB.Value = (int)( _ChosenWorkColor & 0x000000ff );
        editColorHex.Text = _ChosenWorkColor.ToString( "X8" );
        _Alpha = (int)( ( _ChosenWorkColor >> 24 ) & 0xff );
        editAlpha.Value = _Alpha;
        btnCurrentColor.BackColor = System.Drawing.Color.FromArgb( (int)_ChosenWorkColor );
        _DoNotUpdate = false;
        ColorChangedByEditRGB();
      }
    }



    private void rangeEditColorMix_PaintPopupSlider( object sender, PaintEventArgs e )
    {
      uint    color1 = (uint)btnMixColor1.BackColor.ToArgb();
      uint    color2 = (uint)btnMixColor2.BackColor.ToArgb();

      e.Graphics.FillRectangle( System.Drawing.SystemBrushes.Control, e.ClipRectangle );

      for ( int i = 0; i < rangeEditColorMix.Value; ++i )
      {
        uint    finalColor = (uint)( ( ( ( btnMixColor1.BackColor.A * ( 255 - i ) + btnMixColor2.BackColor.A * i ) / 255 ) << 24 )
                                   | ( ( ( btnMixColor1.BackColor.R * ( 255 - i ) + btnMixColor2.BackColor.R * i ) / 255 ) << 16 )
                                   | ( ( ( btnMixColor1.BackColor.G * ( 255 - i ) + btnMixColor2.BackColor.G * i ) / 255 ) <<  8 )
                                   | ( ( ( btnMixColor1.BackColor.B * ( 255 - i ) + btnMixColor2.BackColor.B * i ) / 255 )       ) );
        e.Graphics.FillRectangle( new System.Drawing.SolidBrush( System.Drawing.Color.FromArgb( (int)finalColor ) ),
                                  i, 0, 1, e.ClipRectangle.Height );
      }
      /*
      if ( rangeEditColorMix.Value < 255 )
      {
        e.Graphics.FillRectangle( System.Drawing.SystemBrushes.Control,
                                  rangeEditColorMix.Value, 0, 255 - rangeEditColorMix.Value + 1, e.ClipRectangle.Height );
      }*/
    }

  }
}
