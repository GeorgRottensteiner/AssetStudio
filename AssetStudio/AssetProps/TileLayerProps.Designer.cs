using System.Windows.Forms;

namespace AssetStudio
{
  namespace AssetProps
  {
    public partial class TileLayerProps : LayerProps
    {
      /// <summary> 
      /// Erforderliche Designervariable.
      /// </summary>
      private System.ComponentModel.IContainer components = null;

      /// <summary> 
      /// Verwendete Ressourcen bereinigen.
      /// </summary>
      /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
      protected override void Dispose( bool disposing )
      {
        if ( disposing && ( components != null ) )
        {
          components.Dispose();
        }
        base.Dispose( disposing );
      }

      #region Vom Komponenten-Designer generierter Code

      /// <summary> 
      /// Erforderliche Methode für die Designerunterstützung. 
      /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
      /// </summary>
      private void InitializeComponent()
      {
      this.components = new System.ComponentModel.Container();
      this.editLayerTint = new System.Windows.Forms.TextBox();
      this.editLayerColorKey = new System.Windows.Forms.TextBox();
      this.checkLayerTinted = new System.Windows.Forms.CheckBox();
      this.checkLayerColorkeyed = new System.Windows.Forms.CheckBox();
      this.btnRotationCenter = new System.Windows.Forms.Button();
      this.comboTilesets = new System.Windows.Forms.ComboBox();
      this.editLayerOffsetY = new System.Windows.Forms.TextBox();
      this.editRotationOffsetY = new System.Windows.Forms.TextBox();
      this.editRotationOffsetX = new System.Windows.Forms.TextBox();
      this.editLayerRotation = new System.Windows.Forms.TextBox();
      this.editLayerOffsetX = new System.Windows.Forms.TextBox();
      this.label3 = new System.Windows.Forms.Label();
      this.label2 = new System.Windows.Forms.Label();
      this.labelImage = new System.Windows.Forms.Label();
      this.m_ToolTip = new System.Windows.Forms.ToolTip(this.components);
      this.btnArrangeTiles = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // editLayerTint
      // 
      this.editLayerTint.Location = new System.Drawing.Point(100, 109);
      this.editLayerTint.Name = "editLayerTint";
      this.editLayerTint.Size = new System.Drawing.Size(117, 20);
      this.editLayerTint.TabIndex = 5;
      this.editLayerTint.TextChanged += new System.EventHandler(this.editLayerTint_TextChanged);
      // 
      // editLayerColorKey
      // 
      this.editLayerColorKey.Location = new System.Drawing.Point(100, 86);
      this.editLayerColorKey.Name = "editLayerColorKey";
      this.editLayerColorKey.Size = new System.Drawing.Size(117, 20);
      this.editLayerColorKey.TabIndex = 5;
      this.editLayerColorKey.TextChanged += new System.EventHandler(this.editLayerColorKey_TextChanged);
      // 
      // checkLayerTinted
      // 
      this.checkLayerTinted.AutoSize = true;
      this.checkLayerTinted.Location = new System.Drawing.Point(11, 111);
      this.checkLayerTinted.Name = "checkLayerTinted";
      this.checkLayerTinted.Size = new System.Drawing.Size(56, 17);
      this.checkLayerTinted.TabIndex = 4;
      this.checkLayerTinted.Text = "Tinted";
      this.checkLayerTinted.UseVisualStyleBackColor = true;
      this.checkLayerTinted.CheckedChanged += new System.EventHandler(this.checkLayerTinted_CheckedChanged);
      // 
      // checkLayerColorkeyed
      // 
      this.checkLayerColorkeyed.AutoSize = true;
      this.checkLayerColorkeyed.Location = new System.Drawing.Point(11, 88);
      this.checkLayerColorkeyed.Name = "checkLayerColorkeyed";
      this.checkLayerColorkeyed.Size = new System.Drawing.Size(83, 17);
      this.checkLayerColorkeyed.TabIndex = 4;
      this.checkLayerColorkeyed.Text = "Color Keyed";
      this.checkLayerColorkeyed.UseVisualStyleBackColor = true;
      this.checkLayerColorkeyed.CheckedChanged += new System.EventHandler(this.checkLayerColorkeyed_CheckedChanged);
      // 
      // btnRotationCenter
      // 
      this.btnRotationCenter.Location = new System.Drawing.Point(223, 62);
      this.btnRotationCenter.Name = "btnRotationCenter";
      this.btnRotationCenter.Size = new System.Drawing.Size(15, 20);
      this.btnRotationCenter.TabIndex = 3;
      this.btnRotationCenter.Text = "C";
      this.m_ToolTip.SetToolTip(this.btnRotationCenter, "Center rotation anchor");
      this.btnRotationCenter.UseVisualStyleBackColor = true;
      this.btnRotationCenter.Click += new System.EventHandler(this.btnRotationCenter_Click);
      // 
      // comboTilesets
      // 
      this.comboTilesets.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboTilesets.FormattingEnabled = true;
      this.comboTilesets.Location = new System.Drawing.Point(79, 8);
      this.comboTilesets.Name = "comboTilesets";
      this.comboTilesets.Size = new System.Drawing.Size(159, 21);
      this.comboTilesets.TabIndex = 2;
      this.comboTilesets.SelectedIndexChanged += new System.EventHandler(this.comboTilesets_SelectedIndexChanged);
      // 
      // editLayerOffsetY
      // 
      this.editLayerOffsetY.Location = new System.Drawing.Point(152, 37);
      this.editLayerOffsetY.Name = "editLayerOffsetY";
      this.editLayerOffsetY.Size = new System.Drawing.Size(67, 20);
      this.editLayerOffsetY.TabIndex = 1;
      this.editLayerOffsetY.TextChanged += new System.EventHandler(this.editLayerOffsetY_TextChanged);
      // 
      // editRotationOffsetY
      // 
      this.editRotationOffsetY.Location = new System.Drawing.Point(182, 62);
      this.editRotationOffsetY.Name = "editRotationOffsetY";
      this.editRotationOffsetY.Size = new System.Drawing.Size(35, 20);
      this.editRotationOffsetY.TabIndex = 1;
      this.m_ToolTip.SetToolTip(this.editRotationOffsetY, "Rotation center offset Y");
      this.editRotationOffsetY.TextChanged += new System.EventHandler(this.editLayerRotationOffsetY_TextChanged);
      // 
      // editRotationOffsetX
      // 
      this.editRotationOffsetX.Location = new System.Drawing.Point(141, 62);
      this.editRotationOffsetX.Name = "editRotationOffsetX";
      this.editRotationOffsetX.Size = new System.Drawing.Size(35, 20);
      this.editRotationOffsetX.TabIndex = 1;
      this.m_ToolTip.SetToolTip(this.editRotationOffsetX, "Rotation center offset X");
      this.editRotationOffsetX.TextChanged += new System.EventHandler(this.editLayerRotationOffsetX_TextChanged);
      // 
      // editLayerRotation
      // 
      this.editLayerRotation.Location = new System.Drawing.Point(79, 62);
      this.editLayerRotation.Name = "editLayerRotation";
      this.editLayerRotation.Size = new System.Drawing.Size(56, 20);
      this.editLayerRotation.TabIndex = 1;
      this.editLayerRotation.TextChanged += new System.EventHandler(this.editLayerRotation_TextChanged);
      // 
      // editLayerOffsetX
      // 
      this.editLayerOffsetX.Location = new System.Drawing.Point(79, 37);
      this.editLayerOffsetX.Name = "editLayerOffsetX";
      this.editLayerOffsetX.Size = new System.Drawing.Size(67, 20);
      this.editLayerOffsetX.TabIndex = 1;
      this.editLayerOffsetX.TextChanged += new System.EventHandler(this.editLayerOffsetX_TextChanged);
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point(8, 65);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(50, 13);
      this.label3.TabIndex = 0;
      this.label3.Text = "Rotation:";
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(8, 40);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(38, 13);
      this.label2.TabIndex = 0;
      this.label2.Text = "Offset:";
      // 
      // labelImage
      // 
      this.labelImage.AutoSize = true;
      this.labelImage.Location = new System.Drawing.Point(8, 11);
      this.labelImage.Name = "labelImage";
      this.labelImage.Size = new System.Drawing.Size(41, 13);
      this.labelImage.TabIndex = 0;
      this.labelImage.Text = "Tileset:";
      // 
      // btnArrangeTiles
      // 
      this.btnArrangeTiles.Location = new System.Drawing.Point(250, 6);
      this.btnArrangeTiles.Name = "btnArrangeTiles";
      this.btnArrangeTiles.Size = new System.Drawing.Size(108, 23);
      this.btnArrangeTiles.TabIndex = 6;
      this.btnArrangeTiles.Text = "Auto Arrange Tiles";
      this.btnArrangeTiles.UseVisualStyleBackColor = true;
      this.btnArrangeTiles.Click += new System.EventHandler(this.btnArrangeTiles_Click);
      // 
      // TileLayerProps
      // 
      this.ClientSize = new System.Drawing.Size(370, 174);
      this.Controls.Add(this.btnArrangeTiles);
      this.Controls.Add(this.editLayerColorKey);
      this.Controls.Add(this.editLayerTint);
      this.Controls.Add(this.editRotationOffsetX);
      this.Controls.Add(this.checkLayerTinted);
      this.Controls.Add(this.labelImage);
      this.Controls.Add(this.checkLayerColorkeyed);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.btnRotationCenter);
      this.Controls.Add(this.label3);
      this.Controls.Add(this.comboTilesets);
      this.Controls.Add(this.editLayerOffsetX);
      this.Controls.Add(this.editLayerOffsetY);
      this.Controls.Add(this.editLayerRotation);
      this.Controls.Add(this.editRotationOffsetY);
      this.Name = "TileLayerProps";
      this.ResumeLayout(false);
      this.PerformLayout();

      }

      #endregion

      private ComboBox comboTilesets;
      private Label labelImage;
      private TextBox editLayerOffsetX;
      private Label label2;
      private TextBox editLayerOffsetY;
      private TextBox editLayerRotation;
      private Label label3;
      private TextBox editRotationOffsetX;
      private TextBox editRotationOffsetY;
      private ToolTip m_ToolTip;
      private Button btnRotationCenter;
      private TextBox editLayerColorKey;
      private CheckBox checkLayerColorkeyed;
      private TextBox editLayerTint;
      private CheckBox checkLayerTinted;
      private Button btnArrangeTiles;
    }
  }
}
