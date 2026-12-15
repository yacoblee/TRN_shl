using System.Windows.Forms;
namespace RTPM.Recipe {
  partial class RecipeSettingView {
    /// <summary> 
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;


    private CheckBox[] checkBoxs = new CheckBox[6];
    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panel10 = new System.Windows.Forms.Panel();
            this.uiRecipeSettingPanel = new System.Windows.Forms.Panel();
            this.uiBtnChangeImage = new System.Windows.Forms.Button();
            this.uiPwiRange = new System.Windows.Forms.Label();
            this.uiPwiLimitLbl = new System.Windows.Forms.Label();
            this.uiPwiLimitTxt = new NamkangControls.NNumberUpDown();
            this.uiPwiLimitUnit = new System.Windows.Forms.Label();
            this.uiDefaultButton = new System.Windows.Forms.Button();
            this.uiSect6Enabled = new System.Windows.Forms.CheckBox();
            this.uiConveyorSpeedUnit = new System.Windows.Forms.Label();
            this.uiSaveButton = new System.Windows.Forms.Button();
            this.uiCvsLbl = new System.Windows.Forms.Label();
            this.uiCoolZonePanel = new System.Windows.Forms.Panel();
            this.chkUseMaxSlope_spec6 = new System.Windows.Forms.CheckBox();
            this.lblCool_TimeUnit = new System.Windows.Forms.Label();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.lblCool_TimeUcl = new System.Windows.Forms.Label();
            this.lblCool_SlopeName = new System.Windows.Forms.TextBox();
            this.lblCool_TimeTilde = new System.Windows.Forms.Label();
            this.lblCool_TempName = new System.Windows.Forms.TextBox();
            this.lblCool_TimeLcl = new System.Windows.Forms.Label();
            this.nNumberUpDown11 = new NamkangControls.NNumberUpDown();
            this.nNumberUpDown12 = new NamkangControls.NNumberUpDown();
            this.lblCool_SlopeTilde = new System.Windows.Forms.Label();
            this.lblCool_TempTilde = new System.Windows.Forms.Label();
            this.nbxCool_SlopeUcl = new NamkangControls.NNumberUpDown();
            this.nbxCool_SlopeLcl = new NamkangControls.NNumberUpDown();
            this.nbxCool_TempUcl = new NamkangControls.NNumberUpDown();
            this.nbxCool_TempLcl = new NamkangControls.NNumberUpDown();
            this.lblCool_SlopeUnit = new System.Windows.Forms.Label();
            this.lblCool_TempUnit = new System.Windows.Forms.Label();
            this.chkUsePeakTemp_spec6 = new System.Windows.Forms.CheckBox();
            this.panel9 = new System.Windows.Forms.Panel();
            this.uiSect5Enabled = new System.Windows.Forms.CheckBox();
            this.uiRamp1ZonePanel = new System.Windows.Forms.Panel();
            this.uiRamp1ZoneUnit3 = new System.Windows.Forms.Label();
            this.uiSect1Ucl3 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.uiSect1Lcl3 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.uiSect1Lbl2 = new System.Windows.Forms.TextBox();
            this.uiSect1Lbl1 = new System.Windows.Forms.TextBox();
            this.nNumberUpDown2 = new NamkangControls.NNumberUpDown();
            this.nNumberUpDown1 = new NamkangControls.NNumberUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.uiSect1Ucl2 = new NamkangControls.NNumberUpDown();
            this.uiSect1Lcl2 = new NamkangControls.NNumberUpDown();
            this.uiSect1Ucl1 = new NamkangControls.NNumberUpDown();
            this.uiSect1Lcl1 = new NamkangControls.NNumberUpDown();
            this.uiRamp1ZoneUnit2 = new System.Windows.Forms.Label();
            this.uiRamp1ZoneUnit1 = new System.Windows.Forms.Label();
            this.uiPeakZonePanel = new System.Windows.Forms.Panel();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.uiSect5Lbl1 = new System.Windows.Forms.TextBox();
            this.nNumberUpDown9 = new NamkangControls.NNumberUpDown();
            this.nNumberUpDown10 = new NamkangControls.NNumberUpDown();
            this.label26 = new System.Windows.Forms.Label();
            this.uiSect5Ucl1 = new NamkangControls.NNumberUpDown();
            this.uiSect5Lcl1 = new NamkangControls.NNumberUpDown();
            this.uiSect5Unit1 = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.uiSect1Enabled = new System.Windows.Forms.CheckBox();
            this.label27 = new System.Windows.Forms.Label();
            this.uiConveyorSpeedLimitLabel = new System.Windows.Forms.Label();
            this.uiSoakZonePanel = new System.Windows.Forms.Panel();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.uiSect2Lbl2 = new System.Windows.Forms.TextBox();
            this.uiSect2Lbl1 = new System.Windows.Forms.TextBox();
            this.nNumberUpDown3 = new NamkangControls.NNumberUpDown();
            this.nNumberUpDown4 = new NamkangControls.NNumberUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.uiSect2Ucl2 = new NamkangControls.NNumberUpDown();
            this.uiSect2Lcl2 = new NamkangControls.NNumberUpDown();
            this.uiSect2Ucl1 = new NamkangControls.NNumberUpDown();
            this.uiSect2Lcl1 = new NamkangControls.NNumberUpDown();
            this.uiSoakZoneUnit2 = new System.Windows.Forms.Label();
            this.uiSoakZoneUnit1 = new System.Windows.Forms.Label();
            this.uiCvsTxt = new NamkangControls.NNumberUpDown();
            this.uiSect4Enabled = new System.Windows.Forms.CheckBox();
            this.uiConveyorSpeedLimit = new NamkangControls.NNumberUpDown();
            this.uiReflowZonePanel = new System.Windows.Forms.Panel();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.uiSect4Lbl2 = new System.Windows.Forms.TextBox();
            this.uiSect4Lbl1 = new System.Windows.Forms.TextBox();
            this.nNumberUpDown7 = new NamkangControls.NNumberUpDown();
            this.nNumberUpDown8 = new NamkangControls.NNumberUpDown();
            this.label19 = new System.Windows.Forms.Label();
            this.uiSect4Ucl2 = new NamkangControls.NNumberUpDown();
            this.uiSect4Lcl2 = new NamkangControls.NNumberUpDown();
            this.uiSect4Lcl1 = new NamkangControls.NNumberUpDown();
            this.uiSect4Unit2 = new System.Windows.Forms.Label();
            this.uiSect4Unit1 = new System.Windows.Forms.Label();
            this.uiSect3Enabled = new System.Windows.Forms.CheckBox();
            this.uiRamp2ZonePanel = new System.Windows.Forms.Panel();
            this.chkRamp2_UsePeak = new System.Windows.Forms.CheckBox();
            this.chkRamp2_UseSoak2Temp = new System.Windows.Forms.CheckBox();
            this.lblRamp2_TimeUnit = new System.Windows.Forms.Label();
            this.lblRamp2_TimeUcl = new System.Windows.Forms.Label();
            this.lblRamp2_TimeTilde = new System.Windows.Forms.Label();
            this.lblRamp2_TimeLcl = new System.Windows.Forms.Label();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.txtRamp2_Name2 = new System.Windows.Forms.TextBox();
            this.txtRamp2_Name1 = new System.Windows.Forms.TextBox();
            this.nNumberUpDown5 = new NamkangControls.NNumberUpDown();
            this.nNumberUpDown6 = new NamkangControls.NNumberUpDown();
            this.uiRamp2ZoneTilde2 = new System.Windows.Forms.Label();
            this.lblRamp2_TempTilde = new System.Windows.Forms.Label();
            this.nbxRamp2_SlopeUcl = new NamkangControls.NNumberUpDown();
            this.nbxRamp2_SlopeLcl = new NamkangControls.NNumberUpDown();
            this.nbxRamp2_TempUcl = new NamkangControls.NNumberUpDown();
            this.nbxRamp2_TempLcl = new NamkangControls.NNumberUpDown();
            this.uiRamp2_SlopeUnit = new System.Windows.Forms.Label();
            this.lblRamp2_TempUnit = new System.Windows.Forms.Label();
            this.uiSect2Enabled = new System.Windows.Forms.CheckBox();
            this.uiPbxReferencePicture = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel10.SuspendLayout();
            this.uiRecipeSettingPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiPwiLimitTxt)).BeginInit();
            this.uiCoolZonePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxCool_SlopeUcl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxCool_SlopeLcl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxCool_TempUcl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxCool_TempLcl)).BeginInit();
            this.uiRamp1ZonePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect1Ucl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect1Lcl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect1Ucl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect1Lcl1)).BeginInit();
            this.uiPeakZonePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect5Ucl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect5Lcl1)).BeginInit();
            this.uiSoakZonePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect2Ucl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect2Lcl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect2Ucl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect2Lcl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiCvsTxt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiConveyorSpeedLimit)).BeginInit();
            this.uiReflowZonePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect4Ucl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect4Lcl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect4Lcl1)).BeginInit();
            this.uiRamp2ZonePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxRamp2_SlopeUcl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxRamp2_SlopeLcl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxRamp2_TempUcl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxRamp2_TempLcl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiPbxReferencePicture)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Location = new System.Drawing.Point(16, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1330, 723);
            this.panel1.TabIndex = 0;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panel10);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.splitContainer1.Panel2.Controls.Add(this.uiPbxReferencePicture);
            this.splitContainer1.Size = new System.Drawing.Size(1328, 721);
            this.splitContainer1.SplitterDistance = 416;
            this.splitContainer1.TabIndex = 9;
            // 
            // panel10
            // 
            this.panel10.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel10.Controls.Add(this.uiBtnChangeImage);
            this.panel10.Controls.Add(this.uiRecipeSettingPanel);
            this.panel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel10.Location = new System.Drawing.Point(0, 0);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(416, 721);
            this.panel10.TabIndex = 21;
            // 
            // uiRecipeSettingPanel
            // 
            this.uiRecipeSettingPanel.Controls.Add(this.uiPwiRange);
            this.uiRecipeSettingPanel.Controls.Add(this.uiPwiLimitLbl);
            this.uiRecipeSettingPanel.Controls.Add(this.uiPwiLimitTxt);
            this.uiRecipeSettingPanel.Controls.Add(this.uiPwiLimitUnit);
            this.uiRecipeSettingPanel.Controls.Add(this.uiDefaultButton);
            this.uiRecipeSettingPanel.Controls.Add(this.uiSect6Enabled);
            this.uiRecipeSettingPanel.Controls.Add(this.uiConveyorSpeedUnit);
            this.uiRecipeSettingPanel.Controls.Add(this.uiSaveButton);
            this.uiRecipeSettingPanel.Controls.Add(this.uiCvsLbl);
            this.uiRecipeSettingPanel.Controls.Add(this.uiCoolZonePanel);
            this.uiRecipeSettingPanel.Controls.Add(this.panel9);
            this.uiRecipeSettingPanel.Controls.Add(this.uiSect5Enabled);
            this.uiRecipeSettingPanel.Controls.Add(this.uiRamp1ZonePanel);
            this.uiRecipeSettingPanel.Controls.Add(this.uiPeakZonePanel);
            this.uiRecipeSettingPanel.Controls.Add(this.label41);
            this.uiRecipeSettingPanel.Controls.Add(this.uiSect1Enabled);
            this.uiRecipeSettingPanel.Controls.Add(this.label27);
            this.uiRecipeSettingPanel.Controls.Add(this.uiConveyorSpeedLimitLabel);
            this.uiRecipeSettingPanel.Controls.Add(this.uiSoakZonePanel);
            this.uiRecipeSettingPanel.Controls.Add(this.uiCvsTxt);
            this.uiRecipeSettingPanel.Controls.Add(this.uiSect4Enabled);
            this.uiRecipeSettingPanel.Controls.Add(this.uiConveyorSpeedLimit);
            this.uiRecipeSettingPanel.Controls.Add(this.uiReflowZonePanel);
            this.uiRecipeSettingPanel.Controls.Add(this.uiSect3Enabled);
            this.uiRecipeSettingPanel.Controls.Add(this.uiRamp2ZonePanel);
            this.uiRecipeSettingPanel.Controls.Add(this.uiSect2Enabled);
            this.uiRecipeSettingPanel.Location = new System.Drawing.Point(3, 54);
            this.uiRecipeSettingPanel.Name = "uiRecipeSettingPanel";
            this.uiRecipeSettingPanel.Size = new System.Drawing.Size(412, 648);
            this.uiRecipeSettingPanel.TabIndex = 20;
            // 
            // uiBtnChangeImage
            // 
            this.uiBtnChangeImage.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtnChangeImage.Location = new System.Drawing.Point(209, 3);
            this.uiBtnChangeImage.Name = "uiBtnChangeImage";
            this.uiBtnChangeImage.Size = new System.Drawing.Size(198, 40);
            this.uiBtnChangeImage.TabIndex = 25;
            this.uiBtnChangeImage.Text = "Change image";
            this.uiBtnChangeImage.UseVisualStyleBackColor = true;
            this.uiBtnChangeImage.Click += new System.EventHandler(this.uiBtnChangeImage_Click);
            // 
            // uiPwiRange
            // 
            this.uiPwiRange.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiPwiRange.Location = new System.Drawing.Point(229, 33);
            this.uiPwiRange.Name = "uiPwiRange";
            this.uiPwiRange.Size = new System.Drawing.Size(175, 12);
            this.uiPwiRange.TabIndex = 24;
            this.uiPwiRange.Text = "PWI Range 50% ~150%";
            this.uiPwiRange.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiPwiLimitLbl
            // 
            this.uiPwiLimitLbl.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiPwiLimitLbl.Location = new System.Drawing.Point(229, 13);
            this.uiPwiLimitLbl.Name = "uiPwiLimitLbl";
            this.uiPwiLimitLbl.Size = new System.Drawing.Size(101, 12);
            this.uiPwiLimitLbl.TabIndex = 23;
            this.uiPwiLimitLbl.Text = "PWI Limit";
            // 
            // uiPwiLimitTxt
            // 
            this.uiPwiLimitTxt.Location = new System.Drawing.Point(336, 9);
            this.uiPwiLimitTxt.Maximum = new decimal(new int[] {
            150,
            0,
            0,
            0});
            this.uiPwiLimitTxt.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.uiPwiLimitTxt.Name = "uiPwiLimitTxt";
            this.uiPwiLimitTxt.Size = new System.Drawing.Size(49, 21);
            this.uiPwiLimitTxt.TabIndex = 22;
            this.uiPwiLimitTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.uiPwiLimitTxt.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // uiPwiLimitUnit
            // 
            this.uiPwiLimitUnit.AutoSize = true;
            this.uiPwiLimitUnit.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiPwiLimitUnit.Location = new System.Drawing.Point(389, 13);
            this.uiPwiLimitUnit.Name = "uiPwiLimitUnit";
            this.uiPwiLimitUnit.Size = new System.Drawing.Size(16, 12);
            this.uiPwiLimitUnit.TabIndex = 21;
            this.uiPwiLimitUnit.Text = "%";
            // 
            // uiDefaultButton
            // 
            this.uiDefaultButton.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold);
            this.uiDefaultButton.Location = new System.Drawing.Point(21, 476);
            this.uiDefaultButton.Name = "uiDefaultButton";
            this.uiDefaultButton.Size = new System.Drawing.Size(185, 40);
            this.uiDefaultButton.TabIndex = 20;
            this.uiDefaultButton.Text = "Default";
            this.uiDefaultButton.UseVisualStyleBackColor = true;
            this.uiDefaultButton.Click += new System.EventHandler(this.uiBtnDefaultName_Click);
            // 
            // uiSect6Enabled
            // 
            this.uiSect6Enabled.AutoSize = true;
            this.uiSect6Enabled.Location = new System.Drawing.Point(3, 375);
            this.uiSect6Enabled.Name = "uiSect6Enabled";
            this.uiSect6Enabled.Size = new System.Drawing.Size(15, 14);
            this.uiSect6Enabled.TabIndex = 5;
            this.uiSect6Enabled.UseVisualStyleBackColor = true;
            this.uiSect6Enabled.CheckedChanged += new System.EventHandler(this.uiRecipeZoneEnableds_CheckedChanged);
            // 
            // uiConveyorSpeedUnit
            // 
            this.uiConveyorSpeedUnit.AutoSize = true;
            this.uiConveyorSpeedUnit.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiConveyorSpeedUnit.Location = new System.Drawing.Point(162, 23);
            this.uiConveyorSpeedUnit.Name = "uiConveyorSpeedUnit";
            this.uiConveyorSpeedUnit.Size = new System.Drawing.Size(58, 12);
            this.uiConveyorSpeedUnit.TabIndex = 19;
            this.uiConveyorSpeedUnit.Text = "Cm/min";
            // 
            // uiSaveButton
            // 
            this.uiSaveButton.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold);
            this.uiSaveButton.Location = new System.Drawing.Point(206, 476);
            this.uiSaveButton.Name = "uiSaveButton";
            this.uiSaveButton.Size = new System.Drawing.Size(198, 40);
            this.uiSaveButton.TabIndex = 10;
            this.uiSaveButton.Text = "Save";
            this.uiSaveButton.UseVisualStyleBackColor = true;
            this.uiSaveButton.Click += new System.EventHandler(this.uiSaveButton_Click);
            // 
            // uiCvsLbl
            // 
            this.uiCvsLbl.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiCvsLbl.Location = new System.Drawing.Point(3, 23);
            this.uiCvsLbl.Name = "uiCvsLbl";
            this.uiCvsLbl.Size = new System.Drawing.Size(93, 12);
            this.uiCvsLbl.TabIndex = 0;
            this.uiCvsLbl.Text = "C/V Speed";
            // 
            // uiCoolZonePanel
            // 
            this.uiCoolZonePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiCoolZonePanel.Controls.Add(this.chkUseMaxSlope_spec6);
            this.uiCoolZonePanel.Controls.Add(this.lblCool_TimeUnit);
            this.uiCoolZonePanel.Controls.Add(this.checkBox6);
            this.uiCoolZonePanel.Controls.Add(this.lblCool_TimeUcl);
            this.uiCoolZonePanel.Controls.Add(this.lblCool_SlopeName);
            this.uiCoolZonePanel.Controls.Add(this.lblCool_TimeTilde);
            this.uiCoolZonePanel.Controls.Add(this.lblCool_TempName);
            this.uiCoolZonePanel.Controls.Add(this.lblCool_TimeLcl);
            this.uiCoolZonePanel.Controls.Add(this.nNumberUpDown11);
            this.uiCoolZonePanel.Controls.Add(this.nNumberUpDown12);
            this.uiCoolZonePanel.Controls.Add(this.lblCool_SlopeTilde);
            this.uiCoolZonePanel.Controls.Add(this.lblCool_TempTilde);
            this.uiCoolZonePanel.Controls.Add(this.nbxCool_SlopeUcl);
            this.uiCoolZonePanel.Controls.Add(this.nbxCool_SlopeLcl);
            this.uiCoolZonePanel.Controls.Add(this.nbxCool_TempUcl);
            this.uiCoolZonePanel.Controls.Add(this.nbxCool_TempLcl);
            this.uiCoolZonePanel.Controls.Add(this.lblCool_SlopeUnit);
            this.uiCoolZonePanel.Controls.Add(this.lblCool_TempUnit);
            this.uiCoolZonePanel.Controls.Add(this.chkUsePeakTemp_spec6);
            this.uiCoolZonePanel.Enabled = false;
            this.uiCoolZonePanel.Location = new System.Drawing.Point(21, 375);
            this.uiCoolZonePanel.Name = "uiCoolZonePanel";
            this.uiCoolZonePanel.Size = new System.Drawing.Size(383, 96);
            this.uiCoolZonePanel.TabIndex = 6;
            // 
            // chkUseMaxSlope_spec6
            // 
            this.chkUseMaxSlope_spec6.AutoSize = true;
            this.chkUseMaxSlope_spec6.Location = new System.Drawing.Point(224, 3);
            this.chkUseMaxSlope_spec6.Name = "chkUseMaxSlope_spec6";
            this.chkUseMaxSlope_spec6.Size = new System.Drawing.Size(132, 16);
            this.chkUseMaxSlope_spec6.TabIndex = 21;
            this.chkUseMaxSlope_spec6.Text = "범위 내 최대 기울기";
            this.chkUseMaxSlope_spec6.UseVisualStyleBackColor = true;
            this.chkUseMaxSlope_spec6.Visible = false;
            // 
            // lblCool_TimeUnit
            // 
            this.lblCool_TimeUnit.AutoSize = true;
            this.lblCool_TimeUnit.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCool_TimeUnit.Location = new System.Drawing.Point(286, 74);
            this.lblCool_TimeUnit.Name = "lblCool_TimeUnit";
            this.lblCool_TimeUnit.Size = new System.Drawing.Size(34, 13);
            this.lblCool_TimeUnit.TabIndex = 20;
            this.lblCool_TimeUnit.Text = "sec";
            // 
            // checkBox6
            // 
            this.checkBox6.AutoSize = true;
            this.checkBox6.Location = new System.Drawing.Point(471, 31);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(15, 14);
            this.checkBox6.TabIndex = 8;
            this.checkBox6.UseVisualStyleBackColor = true;
            this.checkBox6.Visible = false;
            // 
            // lblCool_TimeUcl
            // 
            this.lblCool_TimeUcl.Location = new System.Drawing.Point(222, 72);
            this.lblCool_TimeUcl.Name = "lblCool_TimeUcl";
            this.lblCool_TimeUcl.Size = new System.Drawing.Size(60, 18);
            this.lblCool_TimeUcl.TabIndex = 19;
            this.lblCool_TimeUcl.Text = "max";
            this.lblCool_TimeUcl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCool_SlopeName
            // 
            this.lblCool_SlopeName.Location = new System.Drawing.Point(3, 48);
            this.lblCool_SlopeName.Name = "lblCool_SlopeName";
            this.lblCool_SlopeName.Size = new System.Drawing.Size(132, 21);
            this.lblCool_SlopeName.TabIndex = 7;
            // 
            // lblCool_TimeTilde
            // 
            this.lblCool_TimeTilde.AutoSize = true;
            this.lblCool_TimeTilde.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblCool_TimeTilde.Location = new System.Drawing.Point(202, 75);
            this.lblCool_TimeTilde.Name = "lblCool_TimeTilde";
            this.lblCool_TimeTilde.Size = new System.Drawing.Size(15, 12);
            this.lblCool_TimeTilde.TabIndex = 18;
            this.lblCool_TimeTilde.Text = "~";
            // 
            // lblCool_TempName
            // 
            this.lblCool_TempName.Location = new System.Drawing.Point(3, 26);
            this.lblCool_TempName.Name = "lblCool_TempName";
            this.lblCool_TempName.Size = new System.Drawing.Size(132, 21);
            this.lblCool_TempName.TabIndex = 7;
            // 
            // lblCool_TimeLcl
            // 
            this.lblCool_TimeLcl.Location = new System.Drawing.Point(137, 72);
            this.lblCool_TimeLcl.Name = "lblCool_TimeLcl";
            this.lblCool_TimeLcl.Size = new System.Drawing.Size(60, 18);
            this.lblCool_TimeLcl.TabIndex = 17;
            this.lblCool_TimeLcl.Text = "min";
            this.lblCool_TimeLcl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nNumberUpDown11
            // 
            this.nNumberUpDown11.Location = new System.Drawing.Point(425, 48);
            this.nNumberUpDown11.Name = "nNumberUpDown11";
            this.nNumberUpDown11.Size = new System.Drawing.Size(40, 21);
            this.nNumberUpDown11.TabIndex = 14;
            this.nNumberUpDown11.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nNumberUpDown11.Visible = false;
            // 
            // nNumberUpDown12
            // 
            this.nNumberUpDown12.Location = new System.Drawing.Point(425, 26);
            this.nNumberUpDown12.Name = "nNumberUpDown12";
            this.nNumberUpDown12.Size = new System.Drawing.Size(40, 21);
            this.nNumberUpDown12.TabIndex = 13;
            this.nNumberUpDown12.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nNumberUpDown12.Visible = false;
            // 
            // lblCool_SlopeTilde
            // 
            this.lblCool_SlopeTilde.AutoSize = true;
            this.lblCool_SlopeTilde.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblCool_SlopeTilde.Location = new System.Drawing.Point(202, 52);
            this.lblCool_SlopeTilde.Name = "lblCool_SlopeTilde";
            this.lblCool_SlopeTilde.Size = new System.Drawing.Size(15, 12);
            this.lblCool_SlopeTilde.TabIndex = 2;
            this.lblCool_SlopeTilde.Text = "~";
            // 
            // lblCool_TempTilde
            // 
            this.lblCool_TempTilde.AutoSize = true;
            this.lblCool_TempTilde.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblCool_TempTilde.Location = new System.Drawing.Point(202, 30);
            this.lblCool_TempTilde.Name = "lblCool_TempTilde";
            this.lblCool_TempTilde.Size = new System.Drawing.Size(15, 12);
            this.lblCool_TempTilde.TabIndex = 2;
            this.lblCool_TempTilde.Text = "~";
            // 
            // nbxCool_SlopeUcl
            // 
            this.nbxCool_SlopeUcl.DecimalPlaces = 1;
            this.nbxCool_SlopeUcl.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nbxCool_SlopeUcl.Location = new System.Drawing.Point(220, 48);
            this.nbxCool_SlopeUcl.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nbxCool_SlopeUcl.Minimum = new decimal(new int[] {
            99999,
            0,
            0,
            -2147483648});
            this.nbxCool_SlopeUcl.Name = "nbxCool_SlopeUcl";
            this.nbxCool_SlopeUcl.Size = new System.Drawing.Size(60, 21);
            this.nbxCool_SlopeUcl.TabIndex = 1;
            this.nbxCool_SlopeUcl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nbxCool_SlopeUcl.ValueChanged += new System.EventHandler(this.uiSect6_ValueChanged);
            // 
            // nbxCool_SlopeLcl
            // 
            this.nbxCool_SlopeLcl.DecimalPlaces = 1;
            this.nbxCool_SlopeLcl.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nbxCool_SlopeLcl.Location = new System.Drawing.Point(137, 48);
            this.nbxCool_SlopeLcl.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nbxCool_SlopeLcl.Minimum = new decimal(new int[] {
            99999,
            0,
            0,
            -2147483648});
            this.nbxCool_SlopeLcl.Name = "nbxCool_SlopeLcl";
            this.nbxCool_SlopeLcl.Size = new System.Drawing.Size(60, 21);
            this.nbxCool_SlopeLcl.TabIndex = 1;
            this.nbxCool_SlopeLcl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nbxCool_SlopeLcl.ValueChanged += new System.EventHandler(this.uiSect6_ValueChanged);
            // 
            // nbxCool_TempUcl
            // 
            this.nbxCool_TempUcl.Location = new System.Drawing.Point(220, 26);
            this.nbxCool_TempUcl.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.nbxCool_TempUcl.Name = "nbxCool_TempUcl";
            this.nbxCool_TempUcl.Size = new System.Drawing.Size(60, 21);
            this.nbxCool_TempUcl.TabIndex = 1;
            this.nbxCool_TempUcl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nbxCool_TempUcl.ValueChanged += new System.EventHandler(this.uiSect6_ValueChanged);
            // 
            // nbxCool_TempLcl
            // 
            this.nbxCool_TempLcl.Location = new System.Drawing.Point(137, 26);
            this.nbxCool_TempLcl.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.nbxCool_TempLcl.Name = "nbxCool_TempLcl";
            this.nbxCool_TempLcl.Size = new System.Drawing.Size(60, 21);
            this.nbxCool_TempLcl.TabIndex = 1;
            this.nbxCool_TempLcl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nbxCool_TempLcl.ValueChanged += new System.EventHandler(this.uiSect6_ValueChanged);
            // 
            // lblCool_SlopeUnit
            // 
            this.lblCool_SlopeUnit.AutoSize = true;
            this.lblCool_SlopeUnit.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCool_SlopeUnit.Location = new System.Drawing.Point(286, 52);
            this.lblCool_SlopeUnit.Name = "lblCool_SlopeUnit";
            this.lblCool_SlopeUnit.Size = new System.Drawing.Size(36, 13);
            this.lblCool_SlopeUnit.TabIndex = 0;
            this.lblCool_SlopeUnit.Text = "℃/s";
            // 
            // lblCool_TempUnit
            // 
            this.lblCool_TempUnit.AutoSize = true;
            this.lblCool_TempUnit.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCool_TempUnit.Location = new System.Drawing.Point(286, 30);
            this.lblCool_TempUnit.Name = "lblCool_TempUnit";
            this.lblCool_TempUnit.Size = new System.Drawing.Size(20, 13);
            this.lblCool_TempUnit.TabIndex = 0;
            this.lblCool_TempUnit.Text = "℃";
            // 
            // chkUsePeakTemp_spec6
            // 
            this.chkUsePeakTemp_spec6.AutoSize = true;
            this.chkUsePeakTemp_spec6.Location = new System.Drawing.Point(6, 3);
            this.chkUsePeakTemp_spec6.Name = "chkUsePeakTemp_spec6";
            this.chkUsePeakTemp_spec6.Size = new System.Drawing.Size(115, 16);
            this.chkUsePeakTemp_spec6.TabIndex = 5;
            this.chkUsePeakTemp_spec6.Text = "Use Peak Temp";
            this.chkUsePeakTemp_spec6.UseVisualStyleBackColor = true;
            this.chkUsePeakTemp_spec6.CheckedChanged += new System.EventHandler(this.uiPeakTempEnabled_CheckedChanged);
            // 
            // panel9
            // 
            this.panel9.BackColor = System.Drawing.Color.Silver;
            this.panel9.Location = new System.Drawing.Point(22, 47);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(380, 1);
            this.panel9.TabIndex = 7;
            // 
            // uiSect5Enabled
            // 
            this.uiSect5Enabled.AutoSize = true;
            this.uiSect5Enabled.Location = new System.Drawing.Point(3, 321);
            this.uiSect5Enabled.Name = "uiSect5Enabled";
            this.uiSect5Enabled.Size = new System.Drawing.Size(15, 14);
            this.uiSect5Enabled.TabIndex = 4;
            this.uiSect5Enabled.UseVisualStyleBackColor = true;
            this.uiSect5Enabled.CheckedChanged += new System.EventHandler(this.uiRecipeZoneEnableds_CheckedChanged);
            // 
            // uiRamp1ZonePanel
            // 
            this.uiRamp1ZonePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiRamp1ZonePanel.Controls.Add(this.uiRamp1ZoneUnit3);
            this.uiRamp1ZonePanel.Controls.Add(this.uiSect1Ucl3);
            this.uiRamp1ZonePanel.Controls.Add(this.label12);
            this.uiRamp1ZonePanel.Controls.Add(this.uiSect1Lcl3);
            this.uiRamp1ZonePanel.Controls.Add(this.checkBox1);
            this.uiRamp1ZonePanel.Controls.Add(this.uiSect1Lbl2);
            this.uiRamp1ZonePanel.Controls.Add(this.uiSect1Lbl1);
            this.uiRamp1ZonePanel.Controls.Add(this.nNumberUpDown2);
            this.uiRamp1ZonePanel.Controls.Add(this.nNumberUpDown1);
            this.uiRamp1ZonePanel.Controls.Add(this.label4);
            this.uiRamp1ZonePanel.Controls.Add(this.label3);
            this.uiRamp1ZonePanel.Controls.Add(this.uiSect1Ucl2);
            this.uiRamp1ZonePanel.Controls.Add(this.uiSect1Lcl2);
            this.uiRamp1ZonePanel.Controls.Add(this.uiSect1Ucl1);
            this.uiRamp1ZonePanel.Controls.Add(this.uiSect1Lcl1);
            this.uiRamp1ZonePanel.Controls.Add(this.uiRamp1ZoneUnit2);
            this.uiRamp1ZonePanel.Controls.Add(this.uiRamp1ZoneUnit1);
            this.uiRamp1ZonePanel.Enabled = false;
            this.uiRamp1ZonePanel.Location = new System.Drawing.Point(21, 51);
            this.uiRamp1ZonePanel.Name = "uiRamp1ZonePanel";
            this.uiRamp1ZonePanel.Size = new System.Drawing.Size(383, 67);
            this.uiRamp1ZonePanel.TabIndex = 6;
            // 
            // uiRamp1ZoneUnit3
            // 
            this.uiRamp1ZoneUnit3.AutoSize = true;
            this.uiRamp1ZoneUnit3.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiRamp1ZoneUnit3.Location = new System.Drawing.Point(286, 50);
            this.uiRamp1ZoneUnit3.Name = "uiRamp1ZoneUnit3";
            this.uiRamp1ZoneUnit3.Size = new System.Drawing.Size(34, 13);
            this.uiRamp1ZoneUnit3.TabIndex = 12;
            this.uiRamp1ZoneUnit3.Text = "sec";
            // 
            // uiSect1Ucl3
            // 
            this.uiSect1Ucl3.Location = new System.Drawing.Point(222, 48);
            this.uiSect1Ucl3.Name = "uiSect1Ucl3";
            this.uiSect1Ucl3.Size = new System.Drawing.Size(60, 18);
            this.uiSect1Ucl3.TabIndex = 11;
            this.uiSect1Ucl3.Text = "max";
            this.uiSect1Ucl3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label12.Location = new System.Drawing.Point(202, 51);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(15, 12);
            this.label12.TabIndex = 10;
            this.label12.Text = "~";
            // 
            // uiSect1Lcl3
            // 
            this.uiSect1Lcl3.Location = new System.Drawing.Point(137, 48);
            this.uiSect1Lcl3.Name = "uiSect1Lcl3";
            this.uiSect1Lcl3.Size = new System.Drawing.Size(60, 18);
            this.uiSect1Lcl3.TabIndex = 9;
            this.uiSect1Lcl3.Text = "min";
            this.uiSect1Lcl3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(471, 2);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(15, 14);
            this.checkBox1.TabIndex = 8;
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.Visible = false;
            // 
            // uiSect1Lbl2
            // 
            this.uiSect1Lbl2.Location = new System.Drawing.Point(3, 24);
            this.uiSect1Lbl2.Name = "uiSect1Lbl2";
            this.uiSect1Lbl2.Size = new System.Drawing.Size(132, 21);
            this.uiSect1Lbl2.TabIndex = 7;
            // 
            // uiSect1Lbl1
            // 
            this.uiSect1Lbl1.Location = new System.Drawing.Point(3, 2);
            this.uiSect1Lbl1.Name = "uiSect1Lbl1";
            this.uiSect1Lbl1.Size = new System.Drawing.Size(132, 21);
            this.uiSect1Lbl1.TabIndex = 7;
            // 
            // nNumberUpDown2
            // 
            this.nNumberUpDown2.Location = new System.Drawing.Point(425, 24);
            this.nNumberUpDown2.Name = "nNumberUpDown2";
            this.nNumberUpDown2.Size = new System.Drawing.Size(40, 21);
            this.nNumberUpDown2.TabIndex = 6;
            this.nNumberUpDown2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nNumberUpDown2.Visible = false;
            // 
            // nNumberUpDown1
            // 
            this.nNumberUpDown1.Location = new System.Drawing.Point(425, 2);
            this.nNumberUpDown1.Name = "nNumberUpDown1";
            this.nNumberUpDown1.Size = new System.Drawing.Size(40, 21);
            this.nNumberUpDown1.TabIndex = 5;
            this.nNumberUpDown1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nNumberUpDown1.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(202, 28);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(15, 12);
            this.label4.TabIndex = 2;
            this.label4.Text = "~";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(202, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(15, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "~";
            // 
            // uiSect1Ucl2
            // 
            this.uiSect1Ucl2.DecimalPlaces = 1;
            this.uiSect1Ucl2.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.uiSect1Ucl2.Location = new System.Drawing.Point(222, 24);
            this.uiSect1Ucl2.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.uiSect1Ucl2.Name = "uiSect1Ucl2";
            this.uiSect1Ucl2.Size = new System.Drawing.Size(60, 21);
            this.uiSect1Ucl2.TabIndex = 1;
            this.uiSect1Ucl2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.uiSect1Ucl2.ValueChanged += new System.EventHandler(this.uiSect1_ValueChanged);
            // 
            // uiSect1Lcl2
            // 
            this.uiSect1Lcl2.DecimalPlaces = 1;
            this.uiSect1Lcl2.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.uiSect1Lcl2.Location = new System.Drawing.Point(137, 24);
            this.uiSect1Lcl2.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.uiSect1Lcl2.Name = "uiSect1Lcl2";
            this.uiSect1Lcl2.Size = new System.Drawing.Size(60, 21);
            this.uiSect1Lcl2.TabIndex = 1;
            this.uiSect1Lcl2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.uiSect1Lcl2.ValueChanged += new System.EventHandler(this.uiSect1_ValueChanged);
            // 
            // uiSect1Ucl1
            // 
            this.uiSect1Ucl1.Location = new System.Drawing.Point(222, 2);
            this.uiSect1Ucl1.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.uiSect1Ucl1.Name = "uiSect1Ucl1";
            this.uiSect1Ucl1.Size = new System.Drawing.Size(60, 21);
            this.uiSect1Ucl1.TabIndex = 1;
            this.uiSect1Ucl1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.uiSect1Ucl1.ValueChanged += new System.EventHandler(this.uiSect1_ValueChanged);
            // 
            // uiSect1Lcl1
            // 
            this.uiSect1Lcl1.Location = new System.Drawing.Point(137, 2);
            this.uiSect1Lcl1.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.uiSect1Lcl1.Name = "uiSect1Lcl1";
            this.uiSect1Lcl1.Size = new System.Drawing.Size(60, 21);
            this.uiSect1Lcl1.TabIndex = 1;
            this.uiSect1Lcl1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.uiSect1Lcl1.ValueChanged += new System.EventHandler(this.uiSect1_ValueChanged);
            // 
            // uiRamp1ZoneUnit2
            // 
            this.uiRamp1ZoneUnit2.AutoSize = true;
            this.uiRamp1ZoneUnit2.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiRamp1ZoneUnit2.Location = new System.Drawing.Point(286, 28);
            this.uiRamp1ZoneUnit2.Name = "uiRamp1ZoneUnit2";
            this.uiRamp1ZoneUnit2.Size = new System.Drawing.Size(36, 13);
            this.uiRamp1ZoneUnit2.TabIndex = 0;
            this.uiRamp1ZoneUnit2.Text = "℃/s";
            // 
            // uiRamp1ZoneUnit1
            // 
            this.uiRamp1ZoneUnit1.AutoSize = true;
            this.uiRamp1ZoneUnit1.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiRamp1ZoneUnit1.Location = new System.Drawing.Point(286, 6);
            this.uiRamp1ZoneUnit1.Name = "uiRamp1ZoneUnit1";
            this.uiRamp1ZoneUnit1.Size = new System.Drawing.Size(20, 13);
            this.uiRamp1ZoneUnit1.TabIndex = 0;
            this.uiRamp1ZoneUnit1.Text = "℃";
            // 
            // uiPeakZonePanel
            // 
            this.uiPeakZonePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiPeakZonePanel.Controls.Add(this.checkBox5);
            this.uiPeakZonePanel.Controls.Add(this.uiSect5Lbl1);
            this.uiPeakZonePanel.Controls.Add(this.nNumberUpDown9);
            this.uiPeakZonePanel.Controls.Add(this.nNumberUpDown10);
            this.uiPeakZonePanel.Controls.Add(this.label26);
            this.uiPeakZonePanel.Controls.Add(this.uiSect5Ucl1);
            this.uiPeakZonePanel.Controls.Add(this.uiSect5Lcl1);
            this.uiPeakZonePanel.Controls.Add(this.uiSect5Unit1);
            this.uiPeakZonePanel.Enabled = false;
            this.uiPeakZonePanel.Location = new System.Drawing.Point(21, 321);
            this.uiPeakZonePanel.Name = "uiPeakZonePanel";
            this.uiPeakZonePanel.Size = new System.Drawing.Size(383, 51);
            this.uiPeakZonePanel.TabIndex = 6;
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.Location = new System.Drawing.Point(471, 5);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(15, 14);
            this.checkBox5.TabIndex = 8;
            this.checkBox5.UseVisualStyleBackColor = true;
            this.checkBox5.Visible = false;
            // 
            // uiSect5Lbl1
            // 
            this.uiSect5Lbl1.Location = new System.Drawing.Point(3, 3);
            this.uiSect5Lbl1.Name = "uiSect5Lbl1";
            this.uiSect5Lbl1.Size = new System.Drawing.Size(132, 21);
            this.uiSect5Lbl1.TabIndex = 7;
            this.uiSect5Lbl1.TextChanged += new System.EventHandler(this.uiPeakZoneTitle_TextChanged);
            // 
            // nNumberUpDown9
            // 
            this.nNumberUpDown9.Location = new System.Drawing.Point(425, 24);
            this.nNumberUpDown9.Name = "nNumberUpDown9";
            this.nNumberUpDown9.Size = new System.Drawing.Size(40, 21);
            this.nNumberUpDown9.TabIndex = 10;
            this.nNumberUpDown9.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nNumberUpDown9.Visible = false;
            // 
            // nNumberUpDown10
            // 
            this.nNumberUpDown10.Location = new System.Drawing.Point(425, 2);
            this.nNumberUpDown10.Name = "nNumberUpDown10";
            this.nNumberUpDown10.Size = new System.Drawing.Size(40, 21);
            this.nNumberUpDown10.TabIndex = 9;
            this.nNumberUpDown10.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nNumberUpDown10.Visible = false;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label26.Location = new System.Drawing.Point(202, 4);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(15, 12);
            this.label26.TabIndex = 2;
            this.label26.Text = "~";
            // 
            // uiSect5Ucl1
            // 
            this.uiSect5Ucl1.Location = new System.Drawing.Point(222, 2);
            this.uiSect5Ucl1.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.uiSect5Ucl1.Name = "uiSect5Ucl1";
            this.uiSect5Ucl1.Size = new System.Drawing.Size(60, 21);
            this.uiSect5Ucl1.TabIndex = 1;
            this.uiSect5Ucl1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.uiSect5Ucl1.Validated += new System.EventHandler(this.uiSect5_Validated);
            // 
            // uiSect5Lcl1
            // 
            this.uiSect5Lcl1.Location = new System.Drawing.Point(137, 2);
            this.uiSect5Lcl1.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.uiSect5Lcl1.Name = "uiSect5Lcl1";
            this.uiSect5Lcl1.Size = new System.Drawing.Size(60, 21);
            this.uiSect5Lcl1.TabIndex = 1;
            this.uiSect5Lcl1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // uiSect5Unit1
            // 
            this.uiSect5Unit1.AutoSize = true;
            this.uiSect5Unit1.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold);
            this.uiSect5Unit1.Location = new System.Drawing.Point(286, 5);
            this.uiSect5Unit1.Name = "uiSect5Unit1";
            this.uiSect5Unit1.Size = new System.Drawing.Size(20, 13);
            this.uiSect5Unit1.TabIndex = 0;
            this.uiSect5Unit1.Text = "℃";
            // 
            // label41
            // 
            this.label41.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label41.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label41.Location = new System.Drawing.Point(403, 18);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(105, 18);
            this.label41.TabIndex = 4;
            this.label41.Text = "2nd Warning +/-";
            this.label41.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label41.Visible = false;
            // 
            // uiSect1Enabled
            // 
            this.uiSect1Enabled.AutoSize = true;
            this.uiSect1Enabled.Location = new System.Drawing.Point(3, 51);
            this.uiSect1Enabled.Name = "uiSect1Enabled";
            this.uiSect1Enabled.Size = new System.Drawing.Size(15, 14);
            this.uiSect1Enabled.TabIndex = 0;
            this.uiSect1Enabled.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.uiSect1Enabled.UseVisualStyleBackColor = true;
            this.uiSect1Enabled.CheckedChanged += new System.EventHandler(this.uiRecipeZoneEnableds_CheckedChanged);
            // 
            // label27
            // 
            this.label27.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label27.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label27.Location = new System.Drawing.Point(403, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(105, 18);
            this.label27.TabIndex = 3;
            this.label27.Text = "1st Warning +/-";
            this.label27.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label27.Visible = false;
            // 
            // uiConveyorSpeedLimitLabel
            // 
            this.uiConveyorSpeedLimitLabel.AutoSize = true;
            this.uiConveyorSpeedLimitLabel.Location = new System.Drawing.Point(-46, 24);
            this.uiConveyorSpeedLimitLabel.Name = "uiConveyorSpeedLimitLabel";
            this.uiConveyorSpeedLimitLabel.Size = new System.Drawing.Size(81, 12);
            this.uiConveyorSpeedLimitLabel.TabIndex = 0;
            this.uiConveyorSpeedLimitLabel.Text = "C/V Limit +/-";
            this.uiConveyorSpeedLimitLabel.Visible = false;
            // 
            // uiSoakZonePanel
            // 
            this.uiSoakZonePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiSoakZonePanel.Controls.Add(this.checkBox2);
            this.uiSoakZonePanel.Controls.Add(this.uiSect2Lbl2);
            this.uiSoakZonePanel.Controls.Add(this.uiSect2Lbl1);
            this.uiSoakZonePanel.Controls.Add(this.nNumberUpDown3);
            this.uiSoakZonePanel.Controls.Add(this.nNumberUpDown4);
            this.uiSoakZonePanel.Controls.Add(this.label7);
            this.uiSoakZonePanel.Controls.Add(this.label8);
            this.uiSoakZonePanel.Controls.Add(this.uiSect2Ucl2);
            this.uiSoakZonePanel.Controls.Add(this.uiSect2Lcl2);
            this.uiSoakZonePanel.Controls.Add(this.uiSect2Ucl1);
            this.uiSoakZonePanel.Controls.Add(this.uiSect2Lcl1);
            this.uiSoakZonePanel.Controls.Add(this.uiSoakZoneUnit2);
            this.uiSoakZonePanel.Controls.Add(this.uiSoakZoneUnit1);
            this.uiSoakZonePanel.Enabled = false;
            this.uiSoakZonePanel.Location = new System.Drawing.Point(21, 121);
            this.uiSoakZonePanel.Name = "uiSoakZonePanel";
            this.uiSoakZonePanel.Size = new System.Drawing.Size(383, 51);
            this.uiSoakZonePanel.TabIndex = 6;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(471, 4);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(15, 14);
            this.checkBox2.TabIndex = 8;
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.Visible = false;
            // 
            // uiSect2Lbl2
            // 
            this.uiSect2Lbl2.Location = new System.Drawing.Point(3, 25);
            this.uiSect2Lbl2.Name = "uiSect2Lbl2";
            this.uiSect2Lbl2.Size = new System.Drawing.Size(132, 21);
            this.uiSect2Lbl2.TabIndex = 7;
            // 
            // uiSect2Lbl1
            // 
            this.uiSect2Lbl1.Location = new System.Drawing.Point(3, 2);
            this.uiSect2Lbl1.Name = "uiSect2Lbl1";
            this.uiSect2Lbl1.Size = new System.Drawing.Size(132, 21);
            this.uiSect2Lbl1.TabIndex = 7;
            // 
            // nNumberUpDown3
            // 
            this.nNumberUpDown3.Location = new System.Drawing.Point(425, 24);
            this.nNumberUpDown3.Name = "nNumberUpDown3";
            this.nNumberUpDown3.Size = new System.Drawing.Size(40, 21);
            this.nNumberUpDown3.TabIndex = 10;
            this.nNumberUpDown3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nNumberUpDown3.Visible = false;
            // 
            // nNumberUpDown4
            // 
            this.nNumberUpDown4.Location = new System.Drawing.Point(425, 1);
            this.nNumberUpDown4.Name = "nNumberUpDown4";
            this.nNumberUpDown4.Size = new System.Drawing.Size(40, 21);
            this.nNumberUpDown4.TabIndex = 9;
            this.nNumberUpDown4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nNumberUpDown4.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.Location = new System.Drawing.Point(202, 29);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(15, 12);
            this.label7.TabIndex = 2;
            this.label7.Text = "~";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.Location = new System.Drawing.Point(202, 5);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(15, 12);
            this.label8.TabIndex = 2;
            this.label8.Text = "~";
            // 
            // uiSect2Ucl2
            // 
            this.uiSect2Ucl2.Location = new System.Drawing.Point(222, 24);
            this.uiSect2Ucl2.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.uiSect2Ucl2.Name = "uiSect2Ucl2";
            this.uiSect2Ucl2.Size = new System.Drawing.Size(60, 21);
            this.uiSect2Ucl2.TabIndex = 1;
            this.uiSect2Ucl2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // uiSect2Lcl2
            // 
            this.uiSect2Lcl2.Location = new System.Drawing.Point(137, 24);
            this.uiSect2Lcl2.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.uiSect2Lcl2.Name = "uiSect2Lcl2";
            this.uiSect2Lcl2.Size = new System.Drawing.Size(60, 21);
            this.uiSect2Lcl2.TabIndex = 1;
            this.uiSect2Lcl2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // uiSect2Ucl1
            // 
            this.uiSect2Ucl1.Location = new System.Drawing.Point(222, 1);
            this.uiSect2Ucl1.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.uiSect2Ucl1.Name = "uiSect2Ucl1";
            this.uiSect2Ucl1.Size = new System.Drawing.Size(60, 21);
            this.uiSect2Ucl1.TabIndex = 1;
            this.uiSect2Ucl1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // uiSect2Lcl1
            // 
            this.uiSect2Lcl1.Location = new System.Drawing.Point(137, 1);
            this.uiSect2Lcl1.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.uiSect2Lcl1.Name = "uiSect2Lcl1";
            this.uiSect2Lcl1.Size = new System.Drawing.Size(60, 21);
            this.uiSect2Lcl1.TabIndex = 1;
            this.uiSect2Lcl1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // uiSoakZoneUnit2
            // 
            this.uiSoakZoneUnit2.AutoSize = true;
            this.uiSoakZoneUnit2.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiSoakZoneUnit2.Location = new System.Drawing.Point(286, 27);
            this.uiSoakZoneUnit2.Name = "uiSoakZoneUnit2";
            this.uiSoakZoneUnit2.Size = new System.Drawing.Size(34, 13);
            this.uiSoakZoneUnit2.TabIndex = 0;
            this.uiSoakZoneUnit2.Text = "sec";
            // 
            // uiSoakZoneUnit1
            // 
            this.uiSoakZoneUnit1.AutoSize = true;
            this.uiSoakZoneUnit1.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiSoakZoneUnit1.Location = new System.Drawing.Point(286, 5);
            this.uiSoakZoneUnit1.Name = "uiSoakZoneUnit1";
            this.uiSoakZoneUnit1.Size = new System.Drawing.Size(20, 13);
            this.uiSoakZoneUnit1.TabIndex = 0;
            this.uiSoakZoneUnit1.Text = "℃";
            // 
            // uiCvsTxt
            // 
            this.uiCvsTxt.DecimalPlaces = 2;
            this.uiCvsTxt.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiCvsTxt.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.uiCvsTxt.Location = new System.Drawing.Point(98, 17);
            this.uiCvsTxt.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.uiCvsTxt.Name = "uiCvsTxt";
            this.uiCvsTxt.Size = new System.Drawing.Size(60, 21);
            this.uiCvsTxt.TabIndex = 1;
            this.uiCvsTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // uiSect4Enabled
            // 
            this.uiSect4Enabled.AutoSize = true;
            this.uiSect4Enabled.Location = new System.Drawing.Point(3, 267);
            this.uiSect4Enabled.Name = "uiSect4Enabled";
            this.uiSect4Enabled.Size = new System.Drawing.Size(15, 14);
            this.uiSect4Enabled.TabIndex = 3;
            this.uiSect4Enabled.UseVisualStyleBackColor = true;
            this.uiSect4Enabled.CheckedChanged += new System.EventHandler(this.uiRecipeZoneEnableds_CheckedChanged);
            // 
            // uiConveyorSpeedLimit
            // 
            this.uiConveyorSpeedLimit.Location = new System.Drawing.Point(43, 20);
            this.uiConveyorSpeedLimit.Name = "uiConveyorSpeedLimit";
            this.uiConveyorSpeedLimit.Size = new System.Drawing.Size(80, 21);
            this.uiConveyorSpeedLimit.TabIndex = 1;
            this.uiConveyorSpeedLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.uiConveyorSpeedLimit.Visible = false;
            // 
            // uiReflowZonePanel
            // 
            this.uiReflowZonePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiReflowZonePanel.Controls.Add(this.checkBox4);
            this.uiReflowZonePanel.Controls.Add(this.uiSect4Lbl2);
            this.uiReflowZonePanel.Controls.Add(this.uiSect4Lbl1);
            this.uiReflowZonePanel.Controls.Add(this.nNumberUpDown7);
            this.uiReflowZonePanel.Controls.Add(this.nNumberUpDown8);
            this.uiReflowZonePanel.Controls.Add(this.label19);
            this.uiReflowZonePanel.Controls.Add(this.uiSect4Ucl2);
            this.uiReflowZonePanel.Controls.Add(this.uiSect4Lcl2);
            this.uiReflowZonePanel.Controls.Add(this.uiSect4Lcl1);
            this.uiReflowZonePanel.Controls.Add(this.uiSect4Unit2);
            this.uiReflowZonePanel.Controls.Add(this.uiSect4Unit1);
            this.uiReflowZonePanel.Enabled = false;
            this.uiReflowZonePanel.Location = new System.Drawing.Point(21, 267);
            this.uiReflowZonePanel.Name = "uiReflowZonePanel";
            this.uiReflowZonePanel.Size = new System.Drawing.Size(383, 51);
            this.uiReflowZonePanel.TabIndex = 6;
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new System.Drawing.Point(471, 6);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(15, 14);
            this.checkBox4.TabIndex = 8;
            this.checkBox4.UseVisualStyleBackColor = true;
            this.checkBox4.Visible = false;
            // 
            // uiSect4Lbl2
            // 
            this.uiSect4Lbl2.Location = new System.Drawing.Point(3, 25);
            this.uiSect4Lbl2.Name = "uiSect4Lbl2";
            this.uiSect4Lbl2.Size = new System.Drawing.Size(132, 21);
            this.uiSect4Lbl2.TabIndex = 7;
            // 
            // uiSect4Lbl1
            // 
            this.uiSect4Lbl1.Location = new System.Drawing.Point(3, 3);
            this.uiSect4Lbl1.Name = "uiSect4Lbl1";
            this.uiSect4Lbl1.Size = new System.Drawing.Size(132, 21);
            this.uiSect4Lbl1.TabIndex = 7;
            // 
            // nNumberUpDown7
            // 
            this.nNumberUpDown7.Location = new System.Drawing.Point(425, 25);
            this.nNumberUpDown7.Name = "nNumberUpDown7";
            this.nNumberUpDown7.Size = new System.Drawing.Size(40, 21);
            this.nNumberUpDown7.TabIndex = 10;
            this.nNumberUpDown7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nNumberUpDown7.Visible = false;
            // 
            // nNumberUpDown8
            // 
            this.nNumberUpDown8.Location = new System.Drawing.Point(425, 3);
            this.nNumberUpDown8.Name = "nNumberUpDown8";
            this.nNumberUpDown8.Size = new System.Drawing.Size(40, 21);
            this.nNumberUpDown8.TabIndex = 9;
            this.nNumberUpDown8.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nNumberUpDown8.Visible = false;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label19.Location = new System.Drawing.Point(202, 29);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(15, 12);
            this.label19.TabIndex = 2;
            this.label19.Text = "~";
            // 
            // uiSect4Ucl2
            // 
            this.uiSect4Ucl2.Location = new System.Drawing.Point(222, 25);
            this.uiSect4Ucl2.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.uiSect4Ucl2.Name = "uiSect4Ucl2";
            this.uiSect4Ucl2.Size = new System.Drawing.Size(60, 21);
            this.uiSect4Ucl2.TabIndex = 1;
            this.uiSect4Ucl2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // uiSect4Lcl2
            // 
            this.uiSect4Lcl2.Location = new System.Drawing.Point(137, 25);
            this.uiSect4Lcl2.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.uiSect4Lcl2.Name = "uiSect4Lcl2";
            this.uiSect4Lcl2.Size = new System.Drawing.Size(60, 21);
            this.uiSect4Lcl2.TabIndex = 1;
            this.uiSect4Lcl2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // uiSect4Lcl1
            // 
            this.uiSect4Lcl1.Location = new System.Drawing.Point(137, 3);
            this.uiSect4Lcl1.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.uiSect4Lcl1.Name = "uiSect4Lcl1";
            this.uiSect4Lcl1.Size = new System.Drawing.Size(60, 21);
            this.uiSect4Lcl1.TabIndex = 1;
            this.uiSect4Lcl1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // uiSect4Unit2
            // 
            this.uiSect4Unit2.AutoSize = true;
            this.uiSect4Unit2.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold);
            this.uiSect4Unit2.Location = new System.Drawing.Point(286, 29);
            this.uiSect4Unit2.Name = "uiSect4Unit2";
            this.uiSect4Unit2.Size = new System.Drawing.Size(34, 13);
            this.uiSect4Unit2.TabIndex = 0;
            this.uiSect4Unit2.Text = "sec";
            // 
            // uiSect4Unit1
            // 
            this.uiSect4Unit1.AutoSize = true;
            this.uiSect4Unit1.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold);
            this.uiSect4Unit1.Location = new System.Drawing.Point(202, 5);
            this.uiSect4Unit1.Name = "uiSect4Unit1";
            this.uiSect4Unit1.Size = new System.Drawing.Size(20, 13);
            this.uiSect4Unit1.TabIndex = 0;
            this.uiSect4Unit1.Text = "℃";
            // 
            // uiSect3Enabled
            // 
            this.uiSect3Enabled.AutoSize = true;
            this.uiSect3Enabled.Location = new System.Drawing.Point(3, 175);
            this.uiSect3Enabled.Name = "uiSect3Enabled";
            this.uiSect3Enabled.Size = new System.Drawing.Size(15, 14);
            this.uiSect3Enabled.TabIndex = 2;
            this.uiSect3Enabled.UseVisualStyleBackColor = true;
            this.uiSect3Enabled.CheckedChanged += new System.EventHandler(this.uiRecipeZoneEnableds_CheckedChanged);
            // 
            // uiRamp2ZonePanel
            // 
            this.uiRamp2ZonePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiRamp2ZonePanel.Controls.Add(this.chkRamp2_UsePeak);
            this.uiRamp2ZonePanel.Controls.Add(this.chkRamp2_UseSoak2Temp);
            this.uiRamp2ZonePanel.Controls.Add(this.lblRamp2_TimeUnit);
            this.uiRamp2ZonePanel.Controls.Add(this.lblRamp2_TimeUcl);
            this.uiRamp2ZonePanel.Controls.Add(this.lblRamp2_TimeTilde);
            this.uiRamp2ZonePanel.Controls.Add(this.lblRamp2_TimeLcl);
            this.uiRamp2ZonePanel.Controls.Add(this.checkBox3);
            this.uiRamp2ZonePanel.Controls.Add(this.txtRamp2_Name2);
            this.uiRamp2ZonePanel.Controls.Add(this.txtRamp2_Name1);
            this.uiRamp2ZonePanel.Controls.Add(this.nNumberUpDown5);
            this.uiRamp2ZonePanel.Controls.Add(this.nNumberUpDown6);
            this.uiRamp2ZonePanel.Controls.Add(this.uiRamp2ZoneTilde2);
            this.uiRamp2ZonePanel.Controls.Add(this.lblRamp2_TempTilde);
            this.uiRamp2ZonePanel.Controls.Add(this.nbxRamp2_SlopeUcl);
            this.uiRamp2ZonePanel.Controls.Add(this.nbxRamp2_SlopeLcl);
            this.uiRamp2ZonePanel.Controls.Add(this.nbxRamp2_TempUcl);
            this.uiRamp2ZonePanel.Controls.Add(this.nbxRamp2_TempLcl);
            this.uiRamp2ZonePanel.Controls.Add(this.uiRamp2_SlopeUnit);
            this.uiRamp2ZonePanel.Controls.Add(this.lblRamp2_TempUnit);
            this.uiRamp2ZonePanel.Enabled = false;
            this.uiRamp2ZonePanel.Location = new System.Drawing.Point(21, 175);
            this.uiRamp2ZonePanel.Name = "uiRamp2ZonePanel";
            this.uiRamp2ZonePanel.Size = new System.Drawing.Size(383, 89);
            this.uiRamp2ZonePanel.TabIndex = 6;
            // 
            // chkRamp2_UsePeak
            // 
            this.chkRamp2_UsePeak.AutoSize = true;
            this.chkRamp2_UsePeak.Location = new System.Drawing.Point(224, 2);
            this.chkRamp2_UsePeak.Name = "chkRamp2_UsePeak";
            this.chkRamp2_UsePeak.Size = new System.Drawing.Size(115, 16);
            this.chkRamp2_UsePeak.TabIndex = 18;
            this.chkRamp2_UsePeak.Text = "Use Peak Temp";
            this.chkRamp2_UsePeak.UseVisualStyleBackColor = true;
            this.chkRamp2_UsePeak.CheckedChanged += new System.EventHandler(this.chkRamp2UsePeak_CheckedChanged);
            // 
            // chkRamp2_UseSoak2Temp
            // 
            this.chkRamp2_UseSoak2Temp.AutoSize = true;
            this.chkRamp2_UseSoak2Temp.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chkRamp2_UseSoak2Temp.Location = new System.Drawing.Point(4, 2);
            this.chkRamp2_UseSoak2Temp.Name = "chkRamp2_UseSoak2Temp";
            this.chkRamp2_UseSoak2Temp.Size = new System.Drawing.Size(125, 16);
            this.chkRamp2_UseSoak2Temp.TabIndex = 17;
            this.chkRamp2_UseSoak2Temp.Text = "Use Reflow Temp";
            this.chkRamp2_UseSoak2Temp.UseVisualStyleBackColor = true;
            this.chkRamp2_UseSoak2Temp.CheckedChanged += new System.EventHandler(this.uiReflowTempEnabled_CheckedChanged);
            // 
            // lblRamp2_TimeUnit
            // 
            this.lblRamp2_TimeUnit.AutoSize = true;
            this.lblRamp2_TimeUnit.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRamp2_TimeUnit.Location = new System.Drawing.Point(286, 68);
            this.lblRamp2_TimeUnit.Name = "lblRamp2_TimeUnit";
            this.lblRamp2_TimeUnit.Size = new System.Drawing.Size(34, 13);
            this.lblRamp2_TimeUnit.TabIndex = 16;
            this.lblRamp2_TimeUnit.Text = "sec";
            // 
            // lblRamp2_TimeUcl
            // 
            this.lblRamp2_TimeUcl.Location = new System.Drawing.Point(222, 66);
            this.lblRamp2_TimeUcl.Name = "lblRamp2_TimeUcl";
            this.lblRamp2_TimeUcl.Size = new System.Drawing.Size(60, 18);
            this.lblRamp2_TimeUcl.TabIndex = 15;
            this.lblRamp2_TimeUcl.Text = "max";
            this.lblRamp2_TimeUcl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRamp2_TimeTilde
            // 
            this.lblRamp2_TimeTilde.AutoSize = true;
            this.lblRamp2_TimeTilde.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRamp2_TimeTilde.Location = new System.Drawing.Point(202, 69);
            this.lblRamp2_TimeTilde.Name = "lblRamp2_TimeTilde";
            this.lblRamp2_TimeTilde.Size = new System.Drawing.Size(15, 12);
            this.lblRamp2_TimeTilde.TabIndex = 14;
            this.lblRamp2_TimeTilde.Text = "~";
            // 
            // lblRamp2_TimeLcl
            // 
            this.lblRamp2_TimeLcl.Location = new System.Drawing.Point(137, 66);
            this.lblRamp2_TimeLcl.Name = "lblRamp2_TimeLcl";
            this.lblRamp2_TimeLcl.Size = new System.Drawing.Size(60, 18);
            this.lblRamp2_TimeLcl.TabIndex = 13;
            this.lblRamp2_TimeLcl.Text = "min";
            this.lblRamp2_TimeLcl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(471, 5);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(15, 14);
            this.checkBox3.TabIndex = 8;
            this.checkBox3.UseVisualStyleBackColor = true;
            this.checkBox3.Visible = false;
            // 
            // txtRamp2_Name2
            // 
            this.txtRamp2_Name2.Location = new System.Drawing.Point(3, 43);
            this.txtRamp2_Name2.Name = "txtRamp2_Name2";
            this.txtRamp2_Name2.Size = new System.Drawing.Size(132, 21);
            this.txtRamp2_Name2.TabIndex = 7;
            // 
            // txtRamp2_Name1
            // 
            this.txtRamp2_Name1.Location = new System.Drawing.Point(3, 21);
            this.txtRamp2_Name1.Name = "txtRamp2_Name1";
            this.txtRamp2_Name1.Size = new System.Drawing.Size(132, 21);
            this.txtRamp2_Name1.TabIndex = 7;
            // 
            // nNumberUpDown5
            // 
            this.nNumberUpDown5.Location = new System.Drawing.Point(425, 24);
            this.nNumberUpDown5.Name = "nNumberUpDown5";
            this.nNumberUpDown5.Size = new System.Drawing.Size(40, 21);
            this.nNumberUpDown5.TabIndex = 10;
            this.nNumberUpDown5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nNumberUpDown5.Visible = false;
            // 
            // nNumberUpDown6
            // 
            this.nNumberUpDown6.Location = new System.Drawing.Point(425, 2);
            this.nNumberUpDown6.Name = "nNumberUpDown6";
            this.nNumberUpDown6.Size = new System.Drawing.Size(40, 21);
            this.nNumberUpDown6.TabIndex = 9;
            this.nNumberUpDown6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nNumberUpDown6.Visible = false;
            // 
            // uiRamp2ZoneTilde2
            // 
            this.uiRamp2ZoneTilde2.AutoSize = true;
            this.uiRamp2ZoneTilde2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRamp2ZoneTilde2.Location = new System.Drawing.Point(202, 47);
            this.uiRamp2ZoneTilde2.Name = "uiRamp2ZoneTilde2";
            this.uiRamp2ZoneTilde2.Size = new System.Drawing.Size(15, 12);
            this.uiRamp2ZoneTilde2.TabIndex = 2;
            this.uiRamp2ZoneTilde2.Text = "~";
            // 
            // lblRamp2_TempTilde
            // 
            this.lblRamp2_TempTilde.AutoSize = true;
            this.lblRamp2_TempTilde.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRamp2_TempTilde.Location = new System.Drawing.Point(202, 25);
            this.lblRamp2_TempTilde.Name = "lblRamp2_TempTilde";
            this.lblRamp2_TempTilde.Size = new System.Drawing.Size(15, 12);
            this.lblRamp2_TempTilde.TabIndex = 2;
            this.lblRamp2_TempTilde.Text = "~";
            // 
            // nbxRamp2_SlopeUcl
            // 
            this.nbxRamp2_SlopeUcl.DecimalPlaces = 1;
            this.nbxRamp2_SlopeUcl.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nbxRamp2_SlopeUcl.Location = new System.Drawing.Point(222, 43);
            this.nbxRamp2_SlopeUcl.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.nbxRamp2_SlopeUcl.Name = "nbxRamp2_SlopeUcl";
            this.nbxRamp2_SlopeUcl.Size = new System.Drawing.Size(60, 21);
            this.nbxRamp2_SlopeUcl.TabIndex = 1;
            this.nbxRamp2_SlopeUcl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nbxRamp2_SlopeUcl.ValueChanged += new System.EventHandler(this.uiSect3_VisibleChanged);
            // 
            // nbxRamp2_SlopeLcl
            // 
            this.nbxRamp2_SlopeLcl.DecimalPlaces = 1;
            this.nbxRamp2_SlopeLcl.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nbxRamp2_SlopeLcl.Location = new System.Drawing.Point(137, 43);
            this.nbxRamp2_SlopeLcl.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.nbxRamp2_SlopeLcl.Name = "nbxRamp2_SlopeLcl";
            this.nbxRamp2_SlopeLcl.Size = new System.Drawing.Size(60, 21);
            this.nbxRamp2_SlopeLcl.TabIndex = 1;
            this.nbxRamp2_SlopeLcl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nbxRamp2_SlopeLcl.ValueChanged += new System.EventHandler(this.uiSect3_VisibleChanged);
            // 
            // nbxRamp2_TempUcl
            // 
            this.nbxRamp2_TempUcl.Location = new System.Drawing.Point(222, 21);
            this.nbxRamp2_TempUcl.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.nbxRamp2_TempUcl.Name = "nbxRamp2_TempUcl";
            this.nbxRamp2_TempUcl.Size = new System.Drawing.Size(60, 21);
            this.nbxRamp2_TempUcl.TabIndex = 1;
            this.nbxRamp2_TempUcl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nbxRamp2_TempUcl.ValueChanged += new System.EventHandler(this.uiSect3_VisibleChanged);
            // 
            // nbxRamp2_TempLcl
            // 
            this.nbxRamp2_TempLcl.Location = new System.Drawing.Point(137, 21);
            this.nbxRamp2_TempLcl.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.nbxRamp2_TempLcl.Name = "nbxRamp2_TempLcl";
            this.nbxRamp2_TempLcl.Size = new System.Drawing.Size(60, 21);
            this.nbxRamp2_TempLcl.TabIndex = 1;
            this.nbxRamp2_TempLcl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nbxRamp2_TempLcl.ValueChanged += new System.EventHandler(this.uiSect3_VisibleChanged);
            // 
            // uiRamp2_SlopeUnit
            // 
            this.uiRamp2_SlopeUnit.AutoSize = true;
            this.uiRamp2_SlopeUnit.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold);
            this.uiRamp2_SlopeUnit.Location = new System.Drawing.Point(286, 47);
            this.uiRamp2_SlopeUnit.Name = "uiRamp2_SlopeUnit";
            this.uiRamp2_SlopeUnit.Size = new System.Drawing.Size(36, 13);
            this.uiRamp2_SlopeUnit.TabIndex = 0;
            this.uiRamp2_SlopeUnit.Text = "℃/s";
            // 
            // lblRamp2_TempUnit
            // 
            this.lblRamp2_TempUnit.AutoSize = true;
            this.lblRamp2_TempUnit.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblRamp2_TempUnit.Location = new System.Drawing.Point(286, 25);
            this.lblRamp2_TempUnit.Name = "lblRamp2_TempUnit";
            this.lblRamp2_TempUnit.Size = new System.Drawing.Size(20, 13);
            this.lblRamp2_TempUnit.TabIndex = 0;
            this.lblRamp2_TempUnit.Text = "℃";
            // 
            // uiSect2Enabled
            // 
            this.uiSect2Enabled.AutoSize = true;
            this.uiSect2Enabled.Location = new System.Drawing.Point(3, 121);
            this.uiSect2Enabled.Name = "uiSect2Enabled";
            this.uiSect2Enabled.Size = new System.Drawing.Size(15, 14);
            this.uiSect2Enabled.TabIndex = 1;
            this.uiSect2Enabled.UseVisualStyleBackColor = true;
            this.uiSect2Enabled.CheckedChanged += new System.EventHandler(this.uiRecipeZoneEnableds_CheckedChanged);
            // 
            // uiPbxReferencePicture
            // 
            this.uiPbxReferencePicture.BackColor = System.Drawing.Color.Transparent;
            this.uiPbxReferencePicture.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.uiPbxReferencePicture.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uiPbxReferencePicture.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPbxReferencePicture.Image = global::RTPM.Properties.Resources.recipe;
            this.uiPbxReferencePicture.Location = new System.Drawing.Point(0, 0);
            this.uiPbxReferencePicture.Name = "uiPbxReferencePicture";
            this.uiPbxReferencePicture.Size = new System.Drawing.Size(908, 721);
            this.uiPbxReferencePicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.uiPbxReferencePicture.TabIndex = 0;
            this.uiPbxReferencePicture.TabStop = false;
            // 
            // RecipeSettingView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.panel1);
            this.Name = "RecipeSettingView";
            this.Size = new System.Drawing.Size(1346, 744);
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel10.ResumeLayout(false);
            this.uiRecipeSettingPanel.ResumeLayout(false);
            this.uiRecipeSettingPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiPwiLimitTxt)).EndInit();
            this.uiCoolZonePanel.ResumeLayout(false);
            this.uiCoolZonePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxCool_SlopeUcl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxCool_SlopeLcl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxCool_TempUcl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxCool_TempLcl)).EndInit();
            this.uiRamp1ZonePanel.ResumeLayout(false);
            this.uiRamp1ZonePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect1Ucl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect1Lcl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect1Ucl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect1Lcl1)).EndInit();
            this.uiPeakZonePanel.ResumeLayout(false);
            this.uiPeakZonePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect5Ucl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect5Lcl1)).EndInit();
            this.uiSoakZonePanel.ResumeLayout(false);
            this.uiSoakZonePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect2Ucl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect2Lcl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect2Ucl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect2Lcl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiCvsTxt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiConveyorSpeedLimit)).EndInit();
            this.uiReflowZonePanel.ResumeLayout(false);
            this.uiReflowZonePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect4Ucl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect4Lcl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiSect4Lcl1)).EndInit();
            this.uiRamp2ZonePanel.ResumeLayout(false);
            this.uiRamp2ZonePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxRamp2_SlopeUcl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxRamp2_SlopeLcl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxRamp2_TempUcl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbxRamp2_TempLcl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiPbxReferencePicture)).EndInit();
            this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel panel1;
    private System.Windows.Forms.CheckBox uiSect6Enabled;
    private System.Windows.Forms.CheckBox uiSect5Enabled;
    private System.Windows.Forms.CheckBox uiSect4Enabled;
    private System.Windows.Forms.CheckBox uiSect3Enabled;
    private System.Windows.Forms.CheckBox uiSect2Enabled;
    private System.Windows.Forms.CheckBox uiSect1Enabled;
    private System.Windows.Forms.Panel uiRamp1ZonePanel;
    private NamkangControls.NNumberUpDown uiSect1Lcl2;
    private NamkangControls.NNumberUpDown uiSect1Lcl1;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label uiRamp1ZoneUnit2;
    private System.Windows.Forms.Label uiRamp1ZoneUnit1;
    private System.Windows.Forms.Panel uiCoolZonePanel;
    private System.Windows.Forms.Label lblCool_SlopeTilde;
    private System.Windows.Forms.Label lblCool_TempTilde;
    private NamkangControls.NNumberUpDown nbxCool_SlopeLcl;
    private NamkangControls.NNumberUpDown nbxCool_TempLcl;
    private System.Windows.Forms.Label lblCool_SlopeUnit;
    private System.Windows.Forms.Label lblCool_TempUnit;
    private System.Windows.Forms.Panel uiPeakZonePanel;
    private System.Windows.Forms.Label label26;
    private NamkangControls.NNumberUpDown uiSect5Lcl1;
    private System.Windows.Forms.Label uiSect5Unit1;
    private System.Windows.Forms.Panel uiReflowZonePanel;
    private System.Windows.Forms.Label label19;
    private NamkangControls.NNumberUpDown uiSect4Lcl2;
    private NamkangControls.NNumberUpDown uiSect4Lcl1;
    private System.Windows.Forms.Label uiSect4Unit2;
    private System.Windows.Forms.Label uiSect4Unit1;
    private System.Windows.Forms.Panel uiRamp2ZonePanel;
    private System.Windows.Forms.Label uiRamp2ZoneTilde2;
    private System.Windows.Forms.Label lblRamp2_TempTilde;
    private NamkangControls.NNumberUpDown nbxRamp2_SlopeLcl;
    private NamkangControls.NNumberUpDown nbxRamp2_TempLcl;
    private System.Windows.Forms.Label uiRamp2_SlopeUnit;
    private System.Windows.Forms.Label lblRamp2_TempUnit;
    private System.Windows.Forms.Panel uiSoakZonePanel;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.Label label8;
    private NamkangControls.NNumberUpDown uiSect2Lcl2;
    private NamkangControls.NNumberUpDown uiSect2Lcl1;
    private System.Windows.Forms.Label uiSoakZoneUnit2;
    private System.Windows.Forms.Label uiSoakZoneUnit1;
    private System.Windows.Forms.Panel panel9;
    private System.Windows.Forms.Label uiConveyorSpeedLimitLabel;
    private System.Windows.Forms.Label uiCvsLbl;
    private NamkangControls.NNumberUpDown uiSect1Ucl2;
    private NamkangControls.NNumberUpDown uiSect1Ucl1;
    private NamkangControls.NNumberUpDown nbxCool_SlopeUcl;
    private NamkangControls.NNumberUpDown nbxCool_TempUcl;
    private NamkangControls.NNumberUpDown uiSect5Ucl1;
    private NamkangControls.NNumberUpDown uiSect4Ucl2;
    private NamkangControls.NNumberUpDown nbxRamp2_SlopeUcl;
    private NamkangControls.NNumberUpDown nbxRamp2_TempUcl;
    private NamkangControls.NNumberUpDown uiSect2Ucl2;
    private NamkangControls.NNumberUpDown uiSect2Ucl1;
    private NamkangControls.NNumberUpDown uiCvsTxt;
    private NamkangControls.NNumberUpDown uiConveyorSpeedLimit;
    private NamkangControls.NNumberUpDown nNumberUpDown2;
    private NamkangControls.NNumberUpDown nNumberUpDown1;
    private Label label41;
    private Label label27;
    private NamkangControls.NNumberUpDown nNumberUpDown11;
    private NamkangControls.NNumberUpDown nNumberUpDown12;
    private NamkangControls.NNumberUpDown nNumberUpDown9;
    private NamkangControls.NNumberUpDown nNumberUpDown10;
    private NamkangControls.NNumberUpDown nNumberUpDown7;
    private NamkangControls.NNumberUpDown nNumberUpDown8;
    private NamkangControls.NNumberUpDown nNumberUpDown5;
    private NamkangControls.NNumberUpDown nNumberUpDown6;
    private NamkangControls.NNumberUpDown nNumberUpDown3;
    private NamkangControls.NNumberUpDown nNumberUpDown4;
    public TextBox uiSect1Lbl2;
    public TextBox uiSect1Lbl1;
    public TextBox lblCool_SlopeName;
    public TextBox lblCool_TempName;
    public TextBox uiSect5Lbl1;
    public TextBox uiSect4Lbl2;
    public TextBox uiSect4Lbl1;
    public TextBox txtRamp2_Name2;
    public TextBox txtRamp2_Name1;
    public TextBox uiSect2Lbl2;
    public TextBox uiSect2Lbl1;
    private CheckBox checkBox1;
    private CheckBox checkBox6;
    private CheckBox checkBox5;
    private CheckBox checkBox4;
    private CheckBox checkBox3;
    private CheckBox checkBox2;
    private CheckBox chkUsePeakTemp_spec6;
    private Label uiConveyorSpeedUnit;
    private SplitContainer splitContainer1;
    private Button uiSaveButton;
    private Panel uiRecipeSettingPanel;
    private PictureBox uiPbxReferencePicture;
    private Label uiSect1Lcl3;
    private Label uiRamp1ZoneUnit3;
    private Label uiSect1Ucl3;
    private Label label12;
    private Label lblCool_TimeUnit;
    private Label lblCool_TimeUcl;
    private Label lblCool_TimeTilde;
    private Label lblCool_TimeLcl;
    private Label lblRamp2_TimeUnit;
    private Label lblRamp2_TimeUcl;
    private Label lblRamp2_TimeTilde;
    private Label lblRamp2_TimeLcl;
    private CheckBox chkUseMaxSlope_spec6;
    private Panel panel10;
    private Button uiDefaultButton;
    private Label uiPwiLimitLbl;
    private NamkangControls.NNumberUpDown uiPwiLimitTxt;
    private Label uiPwiLimitUnit;
    private Label uiPwiRange;
    private CheckBox chkRamp2_UseSoak2Temp;
        private CheckBox chkRamp2_UsePeak;
        private Button uiBtnChangeImage;
    }
}
