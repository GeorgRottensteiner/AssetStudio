using System.Windows.Forms;

namespace AssetStudio.AssetProps
{
  public partial class TilesetProps : LayerProps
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
      this.groupTiles = new System.Windows.Forms.GroupBox();
      this.listFrames = new System.Windows.Forms.ListView();
      this.columnHeader3 = ( (System.Windows.Forms.ColumnHeader)( new System.Windows.Forms.ColumnHeader() ) );
      this.columnHeader2 = ( (System.Windows.Forms.ColumnHeader)( new System.Windows.Forms.ColumnHeader() ) );
      this.columnHeader1 = ( (System.Windows.Forms.ColumnHeader)( new System.Windows.Forms.ColumnHeader() ) );
      this.btnMoveDown = new System.Windows.Forms.Button();
      this.btnRemoveFrame = new System.Windows.Forms.Button();
      this.btnMoveUp = new System.Windows.Forms.Button();
      this.btnCopyFrame = new System.Windows.Forms.Button();
      this.btnAddFrame = new System.Windows.Forms.Button();
      this.labelImage = new System.Windows.Forms.Label();
      this.comboSections = new System.Windows.Forms.ComboBox();
      this.groupAnimation = new System.Windows.Forms.GroupBox();
      this.pictureCustomCollision = new System.Windows.Forms.PictureBox();
      this.comboCustomCollision = new System.Windows.Forms.ComboBox();
      this.checkTileFloatR = new System.Windows.Forms.CheckBox();
      this.checkTileFloatD = new System.Windows.Forms.CheckBox();
      this.checkTileFloatL = new System.Windows.Forms.CheckBox();
      this.checkTileConveyorRight = new System.Windows.Forms.CheckBox();
      this.checkTileCustomCollision = new System.Windows.Forms.CheckBox();
      this.checkTileClimbable = new System.Windows.Forms.CheckBox();
      this.checkTileConveyorLeft = new System.Windows.Forms.CheckBox();
      this.checkTileFenceR = new System.Windows.Forms.CheckBox();
      this.checkTileFenceL = new System.Windows.Forms.CheckBox();
      this.checkTileFenceD = new System.Windows.Forms.CheckBox();
      this.checkTileFenceU = new System.Windows.Forms.CheckBox();
      this.checkTileFloatU = new System.Windows.Forms.CheckBox();
      this.checkTileWater = new System.Windows.Forms.CheckBox();
      this.checkTileDeadly = new System.Windows.Forms.CheckBox();
      this.checkTilePlatform = new System.Windows.Forms.CheckBox();
      this.checkTileBlocking = new System.Windows.Forms.CheckBox();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.editSortGroup = new System.Windows.Forms.TextBox();
      this.comboSortCategory = new System.Windows.Forms.ComboBox();
      this.groupBox2 = new System.Windows.Forms.GroupBox();
      this.comboCollisionTileSet = new System.Windows.Forms.ComboBox();
      this.groupTiles.SuspendLayout();
      this.groupAnimation.SuspendLayout();
      ( (System.ComponentModel.ISupportInitialize)( this.pictureCustomCollision ) ).BeginInit();
      this.groupBox1.SuspendLayout();
      this.groupBox2.SuspendLayout();
      this.SuspendLayout();
      // 
      // groupTiles
      // 
      this.groupTiles.Anchor = ( (System.Windows.Forms.AnchorStyles)( ( ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom )
            | System.Windows.Forms.AnchorStyles.Left )
            | System.Windows.Forms.AnchorStyles.Right ) ) );
      this.groupTiles.Controls.Add( this.listFrames );
      this.groupTiles.Controls.Add( this.btnMoveDown );
      this.groupTiles.Controls.Add( this.btnRemoveFrame );
      this.groupTiles.Controls.Add( this.btnMoveUp );
      this.groupTiles.Controls.Add( this.btnCopyFrame );
      this.groupTiles.Controls.Add( this.btnAddFrame );
      this.groupTiles.Location = new System.Drawing.Point( 3, 257 );
      this.groupTiles.Name = "groupTiles";
      this.groupTiles.Size = new System.Drawing.Size( 313, 260 );
      this.groupTiles.TabIndex = 5;
      this.groupTiles.TabStop = false;
      this.groupTiles.Text = "Tiles";
      // 
      // listFrames
      // 
      this.listFrames.Anchor = ( (System.Windows.Forms.AnchorStyles)( ( ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom )
            | System.Windows.Forms.AnchorStyles.Left )
            | System.Windows.Forms.AnchorStyles.Right ) ) );
      this.listFrames.Columns.AddRange( new System.Windows.Forms.ColumnHeader[] {
          this.columnHeader3,
          this.columnHeader2,
          this.columnHeader1} );
      this.listFrames.FullRowSelect = true;
      this.listFrames.HideSelection = false;
      this.listFrames.Location = new System.Drawing.Point( 6, 48 );
      this.listFrames.Name = "listFrames";
      this.listFrames.Size = new System.Drawing.Size( 300, 206 );
      this.listFrames.TabIndex = 1;
      this.listFrames.UseCompatibleStateImageBehavior = false;
      this.listFrames.View = System.Windows.Forms.View.Details;
      this.listFrames.SelectedIndexChanged += new System.EventHandler( this.listFrames_SelectedIndexChanged );
      // 
      // columnHeader3
      // 
      this.columnHeader3.Text = "Nr.";
      this.columnHeader3.Width = 30;
      // 
      // columnHeader2
      // 
      this.columnHeader2.Text = "Section";
      this.columnHeader2.Width = 135;
      // 
      // columnHeader1
      // 
      this.columnHeader1.Text = "Categories";
      // 
      // btnMoveDown
      // 
      this.btnMoveDown.Enabled = false;
      this.btnMoveDown.Location = new System.Drawing.Point( 217, 19 );
      this.btnMoveDown.Name = "btnMoveDown";
      this.btnMoveDown.Size = new System.Drawing.Size( 24, 23 );
      this.btnMoveDown.TabIndex = 0;
      this.btnMoveDown.Text = "▼";
      this.btnMoveDown.UseVisualStyleBackColor = true;
      this.btnMoveDown.Click += new System.EventHandler( this.btnMoveDown_Click );
      // 
      // btnRemoveFrame
      // 
      this.btnRemoveFrame.Enabled = false;
      this.btnRemoveFrame.Location = new System.Drawing.Point( 131, 19 );
      this.btnRemoveFrame.Name = "btnRemoveFrame";
      this.btnRemoveFrame.Size = new System.Drawing.Size( 56, 23 );
      this.btnRemoveFrame.TabIndex = 0;
      this.btnRemoveFrame.Text = "Remove";
      this.btnRemoveFrame.UseVisualStyleBackColor = true;
      this.btnRemoveFrame.Click += new System.EventHandler( this.btnRemoveFrame_Click );
      // 
      // btnMoveUp
      // 
      this.btnMoveUp.Enabled = false;
      this.btnMoveUp.Location = new System.Drawing.Point( 192, 19 );
      this.btnMoveUp.Name = "btnMoveUp";
      this.btnMoveUp.Size = new System.Drawing.Size( 24, 23 );
      this.btnMoveUp.TabIndex = 0;
      this.btnMoveUp.Text = "▲";
      this.btnMoveUp.UseVisualStyleBackColor = true;
      this.btnMoveUp.Click += new System.EventHandler( this.btnMoveUp_Click );
      // 
      // btnCopyFrame
      // 
      this.btnCopyFrame.Enabled = false;
      this.btnCopyFrame.Location = new System.Drawing.Point( 69, 19 );
      this.btnCopyFrame.Name = "btnCopyFrame";
      this.btnCopyFrame.Size = new System.Drawing.Size( 56, 23 );
      this.btnCopyFrame.TabIndex = 0;
      this.btnCopyFrame.Text = "Copy";
      this.btnCopyFrame.UseVisualStyleBackColor = true;
      this.btnCopyFrame.Click += new System.EventHandler( this.btnCopyFrame_Click );
      // 
      // btnAddFrame
      // 
      this.btnAddFrame.Enabled = false;
      this.btnAddFrame.Location = new System.Drawing.Point( 7, 19 );
      this.btnAddFrame.Name = "btnAddFrame";
      this.btnAddFrame.Size = new System.Drawing.Size( 56, 23 );
      this.btnAddFrame.TabIndex = 0;
      this.btnAddFrame.Text = "Add";
      this.btnAddFrame.UseVisualStyleBackColor = true;
      this.btnAddFrame.Click += new System.EventHandler( this.btnAddFrame_Click );
      // 
      // labelImage
      // 
      this.labelImage.AutoSize = true;
      this.labelImage.Location = new System.Drawing.Point( 7, 20 );
      this.labelImage.Name = "labelImage";
      this.labelImage.Size = new System.Drawing.Size( 39, 13 );
      this.labelImage.TabIndex = 0;
      this.labelImage.Text = "Image:";
      // 
      // comboSections
      // 
      this.comboSections.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboSections.FormattingEnabled = true;
      this.comboSections.Location = new System.Drawing.Point( 78, 17 );
      this.comboSections.Name = "comboSections";
      this.comboSections.Size = new System.Drawing.Size( 127, 21 );
      this.comboSections.TabIndex = 2;
      this.comboSections.SelectedIndexChanged += new System.EventHandler( this.comboImages_SelectedIndexChanged );
      // 
      // groupAnimation
      // 
      this.groupAnimation.Anchor = ( (System.Windows.Forms.AnchorStyles)( ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left )
            | System.Windows.Forms.AnchorStyles.Right ) ) );
      this.groupAnimation.Controls.Add( this.pictureCustomCollision );
      this.groupAnimation.Controls.Add( this.comboCustomCollision );
      this.groupAnimation.Controls.Add( this.checkTileFloatR );
      this.groupAnimation.Controls.Add( this.checkTileFloatD );
      this.groupAnimation.Controls.Add( this.checkTileFloatL );
      this.groupAnimation.Controls.Add( this.checkTileConveyorRight );
      this.groupAnimation.Controls.Add( this.checkTileCustomCollision );
      this.groupAnimation.Controls.Add( this.checkTileClimbable );
      this.groupAnimation.Controls.Add( this.checkTileConveyorLeft );
      this.groupAnimation.Controls.Add( this.checkTileFenceR );
      this.groupAnimation.Controls.Add( this.checkTileFenceL );
      this.groupAnimation.Controls.Add( this.checkTileFenceD );
      this.groupAnimation.Controls.Add( this.checkTileFenceU );
      this.groupAnimation.Controls.Add( this.checkTileFloatU );
      this.groupAnimation.Controls.Add( this.checkTileWater );
      this.groupAnimation.Controls.Add( this.checkTileDeadly );
      this.groupAnimation.Controls.Add( this.checkTilePlatform );
      this.groupAnimation.Controls.Add( this.checkTileBlocking );
      this.groupAnimation.Controls.Add( this.comboSections );
      this.groupAnimation.Controls.Add( this.labelImage );
      this.groupAnimation.Location = new System.Drawing.Point( 3, 3 );
      this.groupAnimation.Name = "groupAnimation";
      this.groupAnimation.Size = new System.Drawing.Size( 313, 190 );
      this.groupAnimation.TabIndex = 4;
      this.groupAnimation.TabStop = false;
      this.groupAnimation.Text = "Current Tile";
      // 
      // pictureCustomCollision
      // 
      this.pictureCustomCollision.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.pictureCustomCollision.Location = new System.Drawing.Point( 184, 115 );
      this.pictureCustomCollision.Name = "pictureCustomCollision";
      this.pictureCustomCollision.Size = new System.Drawing.Size( 57, 55 );
      this.pictureCustomCollision.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
      this.pictureCustomCollision.TabIndex = 5;
      this.pictureCustomCollision.TabStop = false;
      // 
      // comboCustomCollision
      // 
      this.comboCustomCollision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboCustomCollision.Enabled = false;
      this.comboCustomCollision.FormattingEnabled = true;
      this.comboCustomCollision.Location = new System.Drawing.Point( 177, 88 );
      this.comboCustomCollision.Name = "comboCustomCollision";
      this.comboCustomCollision.Size = new System.Drawing.Size( 121, 21 );
      this.comboCustomCollision.TabIndex = 4;
      this.comboCustomCollision.SelectedIndexChanged += new System.EventHandler( this.comboCustomCollision_SelectedIndexChanged );
      // 
      // checkTileFloatR
      // 
      this.checkTileFloatR.AutoSize = true;
      this.checkTileFloatR.Location = new System.Drawing.Point( 96, 98 );
      this.checkTileFloatR.Name = "checkTileFloatR";
      this.checkTileFloatR.Size = new System.Drawing.Size( 60, 17 );
      this.checkTileFloatR.TabIndex = 3;
      this.checkTileFloatR.Text = "Float R";
      this.checkTileFloatR.UseVisualStyleBackColor = true;
      this.checkTileFloatR.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileFloatD
      // 
      this.checkTileFloatD.AutoSize = true;
      this.checkTileFloatD.Location = new System.Drawing.Point( 96, 80 );
      this.checkTileFloatD.Name = "checkTileFloatD";
      this.checkTileFloatD.Size = new System.Drawing.Size( 60, 17 );
      this.checkTileFloatD.TabIndex = 3;
      this.checkTileFloatD.Text = "Float D";
      this.checkTileFloatD.UseVisualStyleBackColor = true;
      this.checkTileFloatD.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileFloatL
      // 
      this.checkTileFloatL.AutoSize = true;
      this.checkTileFloatL.Location = new System.Drawing.Point( 10, 98 );
      this.checkTileFloatL.Name = "checkTileFloatL";
      this.checkTileFloatL.Size = new System.Drawing.Size( 58, 17 );
      this.checkTileFloatL.TabIndex = 3;
      this.checkTileFloatL.Text = "Float L";
      this.checkTileFloatL.UseVisualStyleBackColor = true;
      this.checkTileFloatL.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileConveyorRight
      // 
      this.checkTileConveyorRight.AutoSize = true;
      this.checkTileConveyorRight.Location = new System.Drawing.Point( 96, 116 );
      this.checkTileConveyorRight.Name = "checkTileConveyorRight";
      this.checkTileConveyorRight.Size = new System.Drawing.Size( 82, 17 );
      this.checkTileConveyorRight.TabIndex = 3;
      this.checkTileConveyorRight.Text = "Conveyor R";
      this.checkTileConveyorRight.UseVisualStyleBackColor = true;
      this.checkTileConveyorRight.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileCustomCollision
      // 
      this.checkTileCustomCollision.AutoSize = true;
      this.checkTileCustomCollision.Location = new System.Drawing.Point( 177, 62 );
      this.checkTileCustomCollision.Name = "checkTileCustomCollision";
      this.checkTileCustomCollision.Size = new System.Drawing.Size( 102, 17 );
      this.checkTileCustomCollision.TabIndex = 3;
      this.checkTileCustomCollision.Text = "Custom Collision";
      this.checkTileCustomCollision.UseVisualStyleBackColor = true;
      this.checkTileCustomCollision.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileClimbable
      // 
      this.checkTileClimbable.AutoSize = true;
      this.checkTileClimbable.Location = new System.Drawing.Point( 177, 44 );
      this.checkTileClimbable.Name = "checkTileClimbable";
      this.checkTileClimbable.Size = new System.Drawing.Size( 71, 17 );
      this.checkTileClimbable.TabIndex = 3;
      this.checkTileClimbable.Text = "Climbable";
      this.checkTileClimbable.UseVisualStyleBackColor = true;
      this.checkTileClimbable.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileConveyorLeft
      // 
      this.checkTileConveyorLeft.AutoSize = true;
      this.checkTileConveyorLeft.Location = new System.Drawing.Point( 10, 116 );
      this.checkTileConveyorLeft.Name = "checkTileConveyorLeft";
      this.checkTileConveyorLeft.Size = new System.Drawing.Size( 80, 17 );
      this.checkTileConveyorLeft.TabIndex = 3;
      this.checkTileConveyorLeft.Text = "Conveyor L";
      this.checkTileConveyorLeft.UseVisualStyleBackColor = true;
      this.checkTileConveyorLeft.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileFenceR
      // 
      this.checkTileFenceR.AutoSize = true;
      this.checkTileFenceR.Location = new System.Drawing.Point( 96, 153 );
      this.checkTileFenceR.Name = "checkTileFenceR";
      this.checkTileFenceR.Size = new System.Drawing.Size( 67, 17 );
      this.checkTileFenceR.TabIndex = 3;
      this.checkTileFenceR.Text = "Fence R";
      this.checkTileFenceR.UseVisualStyleBackColor = true;
      this.checkTileFenceR.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileFenceL
      // 
      this.checkTileFenceL.AutoSize = true;
      this.checkTileFenceL.Location = new System.Drawing.Point( 10, 153 );
      this.checkTileFenceL.Name = "checkTileFenceL";
      this.checkTileFenceL.Size = new System.Drawing.Size( 65, 17 );
      this.checkTileFenceL.TabIndex = 3;
      this.checkTileFenceL.Text = "Fence L";
      this.checkTileFenceL.UseVisualStyleBackColor = true;
      this.checkTileFenceL.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileFenceD
      // 
      this.checkTileFenceD.AutoSize = true;
      this.checkTileFenceD.Location = new System.Drawing.Point( 96, 135 );
      this.checkTileFenceD.Name = "checkTileFenceD";
      this.checkTileFenceD.Size = new System.Drawing.Size( 67, 17 );
      this.checkTileFenceD.TabIndex = 3;
      this.checkTileFenceD.Text = "Fence D";
      this.checkTileFenceD.UseVisualStyleBackColor = true;
      this.checkTileFenceD.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileFenceU
      // 
      this.checkTileFenceU.AutoSize = true;
      this.checkTileFenceU.Location = new System.Drawing.Point( 10, 135 );
      this.checkTileFenceU.Name = "checkTileFenceU";
      this.checkTileFenceU.Size = new System.Drawing.Size( 67, 17 );
      this.checkTileFenceU.TabIndex = 3;
      this.checkTileFenceU.Text = "Fence U";
      this.checkTileFenceU.UseVisualStyleBackColor = true;
      this.checkTileFenceU.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileFloatU
      // 
      this.checkTileFloatU.AutoSize = true;
      this.checkTileFloatU.Location = new System.Drawing.Point( 10, 80 );
      this.checkTileFloatU.Name = "checkTileFloatU";
      this.checkTileFloatU.Size = new System.Drawing.Size( 60, 17 );
      this.checkTileFloatU.TabIndex = 3;
      this.checkTileFloatU.Text = "Float U";
      this.checkTileFloatU.UseVisualStyleBackColor = true;
      this.checkTileFloatU.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileWater
      // 
      this.checkTileWater.AutoSize = true;
      this.checkTileWater.Location = new System.Drawing.Point( 96, 62 );
      this.checkTileWater.Name = "checkTileWater";
      this.checkTileWater.Size = new System.Drawing.Size( 55, 17 );
      this.checkTileWater.TabIndex = 3;
      this.checkTileWater.Text = "Water";
      this.checkTileWater.UseVisualStyleBackColor = true;
      this.checkTileWater.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileDeadly
      // 
      this.checkTileDeadly.AutoSize = true;
      this.checkTileDeadly.Location = new System.Drawing.Point( 96, 44 );
      this.checkTileDeadly.Name = "checkTileDeadly";
      this.checkTileDeadly.Size = new System.Drawing.Size( 59, 17 );
      this.checkTileDeadly.TabIndex = 3;
      this.checkTileDeadly.Text = "Deadly";
      this.checkTileDeadly.UseVisualStyleBackColor = true;
      this.checkTileDeadly.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTilePlatform
      // 
      this.checkTilePlatform.AutoSize = true;
      this.checkTilePlatform.Location = new System.Drawing.Point( 10, 62 );
      this.checkTilePlatform.Name = "checkTilePlatform";
      this.checkTilePlatform.Size = new System.Drawing.Size( 64, 17 );
      this.checkTilePlatform.TabIndex = 3;
      this.checkTilePlatform.Text = "Platform";
      this.checkTilePlatform.UseVisualStyleBackColor = true;
      this.checkTilePlatform.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // checkTileBlocking
      // 
      this.checkTileBlocking.AutoSize = true;
      this.checkTileBlocking.Location = new System.Drawing.Point( 10, 44 );
      this.checkTileBlocking.Name = "checkTileBlocking";
      this.checkTileBlocking.Size = new System.Drawing.Size( 67, 17 );
      this.checkTileBlocking.TabIndex = 3;
      this.checkTileBlocking.Text = "Blocking";
      this.checkTileBlocking.UseVisualStyleBackColor = true;
      this.checkTileBlocking.CheckedChanged += new System.EventHandler( this.checkTileFlag_CheckedChanged );
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add( this.editSortGroup );
      this.groupBox1.Controls.Add( this.comboSortCategory );
      this.groupBox1.Location = new System.Drawing.Point( 3, 199 );
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size( 156, 52 );
      this.groupBox1.TabIndex = 6;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Sorting";
      // 
      // editSortGroup
      // 
      this.editSortGroup.Location = new System.Drawing.Point( 96, 19 );
      this.editSortGroup.Name = "editSortGroup";
      this.editSortGroup.Size = new System.Drawing.Size( 46, 20 );
      this.editSortGroup.TabIndex = 1;
      this.editSortGroup.TextChanged += new System.EventHandler( this.editSortGroup_TextChanged );
      // 
      // comboSortCategory
      // 
      this.comboSortCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboSortCategory.FormattingEnabled = true;
      this.comboSortCategory.Location = new System.Drawing.Point( 6, 19 );
      this.comboSortCategory.Name = "comboSortCategory";
      this.comboSortCategory.Size = new System.Drawing.Size( 84, 21 );
      this.comboSortCategory.TabIndex = 0;
      this.comboSortCategory.SelectedIndexChanged += new System.EventHandler( this.comboSortCategory_SelectedIndexChanged );
      // 
      // groupBox2
      // 
      this.groupBox2.Anchor = ( (System.Windows.Forms.AnchorStyles)( ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left )
            | System.Windows.Forms.AnchorStyles.Right ) ) );
      this.groupBox2.Controls.Add( this.comboCollisionTileSet );
      this.groupBox2.Location = new System.Drawing.Point( 165, 199 );
      this.groupBox2.Name = "groupBox2";
      this.groupBox2.Size = new System.Drawing.Size( 151, 52 );
      this.groupBox2.TabIndex = 7;
      this.groupBox2.TabStop = false;
      this.groupBox2.Text = "Collision Tileset";
      // 
      // comboCollisionTileSet
      // 
      this.comboCollisionTileSet.Anchor = ( (System.Windows.Forms.AnchorStyles)( ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left )
            | System.Windows.Forms.AnchorStyles.Right ) ) );
      this.comboCollisionTileSet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboCollisionTileSet.FormattingEnabled = true;
      this.comboCollisionTileSet.Location = new System.Drawing.Point( 6, 19 );
      this.comboCollisionTileSet.Name = "comboCollisionTileSet";
      this.comboCollisionTileSet.Size = new System.Drawing.Size( 138, 21 );
      this.comboCollisionTileSet.TabIndex = 0;
      this.comboCollisionTileSet.SelectedIndexChanged += new System.EventHandler( this.comboCollisionTileSet_SelectedIndexChanged );
      // 
      // TilesetProps
      // 
      this.ClientSize = new System.Drawing.Size( 324, 524 );
      this.Controls.Add( this.groupBox2 );
      this.Controls.Add( this.groupBox1 );
      this.Controls.Add( this.groupAnimation );
      this.Controls.Add( this.groupTiles );
      this.Name = "TilesetProps";
      this.groupTiles.ResumeLayout( false );
      this.groupAnimation.ResumeLayout( false );
      this.groupAnimation.PerformLayout();
      ( (System.ComponentModel.ISupportInitialize)( this.pictureCustomCollision ) ).EndInit();
      this.groupBox1.ResumeLayout( false );
      this.groupBox1.PerformLayout();
      this.groupBox2.ResumeLayout( false );
      this.ResumeLayout( false );

    }

    #endregion

    private GroupBox groupTiles;
    public ListView listFrames;
    private ColumnHeader columnHeader2;
    private Button btnMoveDown;
    private Button btnRemoveFrame;
    private Button btnMoveUp;
    private Button btnCopyFrame;
    private Button btnAddFrame;
    private Label labelImage;
    private ComboBox comboSections;
    private GroupBox groupAnimation;
    private ColumnHeader columnHeader1;
    private CheckBox checkTileDeadly;
    private CheckBox checkTilePlatform;
    private CheckBox checkTileBlocking;
    private CheckBox checkTileWater;
    private CheckBox checkTileFloatR;
    private CheckBox checkTileFloatD;
    private CheckBox checkTileFloatL;
    private CheckBox checkTileFloatU;
    private CheckBox checkTileConveyorRight;
    private CheckBox checkTileConveyorLeft;
    private ColumnHeader columnHeader3;
    private CheckBox checkTileClimbable;
    private GroupBox groupBox1;
    private TextBox editSortGroup;
    private ComboBox comboSortCategory;
    private ComboBox comboCustomCollision;
    private CheckBox checkTileCustomCollision;
    private PictureBox pictureCustomCollision;
    private GroupBox groupBox2;
    private ComboBox comboCollisionTileSet;
    private CheckBox checkTileFenceR;
    private CheckBox checkTileFenceL;
    private CheckBox checkTileFenceD;
    private CheckBox checkTileFenceU;
  }



}
