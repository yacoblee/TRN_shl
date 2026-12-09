
namespace LgitClient
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.uiNotice = new System.Windows.Forms.RichTextBox();
            this.defaultTableLayoutPanel1 = new TsmReference.UI.TTableLayoutPanel();
            this.btnConfig = new System.Windows.Forms.RadioButton();
            this.btnControl = new System.Windows.Forms.RadioButton();
            this.btnLog = new System.Windows.Forms.RadioButton();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnLotList = new System.Windows.Forms.RadioButton();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.sttControlState = new TsmReference.TState();
            this.lblConnected = new TsmReference.TState();
            this.lblCommunicated = new TsmReference.TState();
            this.uiReflowLink = new TsmReference.TState();
            this.sttProcessState = new TsmReference.TState();
            this.sttEquipmentOpreationMode = new TsmReference.TState();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1.SuspendLayout();
            this.defaultTableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.uiNotice, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.defaultTableLayoutPanel1, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.pnlMain, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 15);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 162F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 57F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1340, 786);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // uiNotice
            // 
            this.uiNotice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiNotice.Location = new System.Drawing.Point(3, 65);
            this.uiNotice.Name = "uiNotice";
            this.uiNotice.ReadOnly = true;
            this.uiNotice.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.uiNotice.Size = new System.Drawing.Size(1334, 156);
            this.uiNotice.TabIndex = 5;
            this.uiNotice.Text = "";
            // 
            // defaultTableLayoutPanel1
            // 
            this.defaultTableLayoutPanel1.ColumnCount = 5;
            this.defaultTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.defaultTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.defaultTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.defaultTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.defaultTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.defaultTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.defaultTableLayoutPanel1.Controls.Add(this.btnConfig, 0, 0);
            this.defaultTableLayoutPanel1.Controls.Add(this.btnControl, 2, 0);
            this.defaultTableLayoutPanel1.Controls.Add(this.btnLog, 3, 0);
            this.defaultTableLayoutPanel1.Controls.Add(this.btnExit, 4, 0);
            this.defaultTableLayoutPanel1.Controls.Add(this.btnLotList, 1, 0);
            this.defaultTableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.defaultTableLayoutPanel1.Location = new System.Drawing.Point(0, 729);
            this.defaultTableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.defaultTableLayoutPanel1.Name = "defaultTableLayoutPanel1";
            this.defaultTableLayoutPanel1.RowCount = 1;
            this.defaultTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.defaultTableLayoutPanel1.Size = new System.Drawing.Size(1340, 57);
            this.defaultTableLayoutPanel1.TabIndex = 1;
            // 
            // btnConfig
            // 
            this.btnConfig.Appearance = System.Windows.Forms.Appearance.Button;
            this.btnConfig.AutoSize = true;
            this.btnConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnConfig.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnConfig.Location = new System.Drawing.Point(3, 3);
            this.btnConfig.Name = "btnConfig";
            this.btnConfig.Size = new System.Drawing.Size(262, 51);
            this.btnConfig.TabIndex = 0;
            this.btnConfig.TabStop = true;
            this.btnConfig.Text = "환경설정";
            this.btnConfig.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnConfig.UseVisualStyleBackColor = true;
            this.btnConfig.CheckedChanged += new System.EventHandler(this.btnConfig_CheckedChanged);
            // 
            // btnControl
            // 
            this.btnControl.Appearance = System.Windows.Forms.Appearance.Button;
            this.btnControl.AutoSize = true;
            this.btnControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnControl.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnControl.Location = new System.Drawing.Point(539, 3);
            this.btnControl.Name = "btnControl";
            this.btnControl.Size = new System.Drawing.Size(262, 51);
            this.btnControl.TabIndex = 1;
            this.btnControl.TabStop = true;
            this.btnControl.Text = "제어";
            this.btnControl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnControl.UseVisualStyleBackColor = true;
            this.btnControl.CheckedChanged += new System.EventHandler(this.btnControl_CheckedChanged);
            // 
            // btnLog
            // 
            this.btnLog.Appearance = System.Windows.Forms.Appearance.Button;
            this.btnLog.AutoSize = true;
            this.btnLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLog.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnLog.Location = new System.Drawing.Point(807, 3);
            this.btnLog.Name = "btnLog";
            this.btnLog.Size = new System.Drawing.Size(262, 51);
            this.btnLog.TabIndex = 3;
            this.btnLog.TabStop = true;
            this.btnLog.Text = "로그";
            this.btnLog.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLog.UseVisualStyleBackColor = true;
            this.btnLog.CheckedChanged += new System.EventHandler(this.btnLog_CheckedChanged);
            // 
            // btnExit
            // 
            this.btnExit.AutoSize = true;
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExit.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnExit.Location = new System.Drawing.Point(1075, 3);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(262, 51);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "종료";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnLotList
            // 
            this.btnLotList.Appearance = System.Windows.Forms.Appearance.Button;
            this.btnLotList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLotList.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnLotList.Location = new System.Drawing.Point(271, 3);
            this.btnLotList.Name = "btnLotList";
            this.btnLotList.Size = new System.Drawing.Size(262, 51);
            this.btnLotList.TabIndex = 5;
            this.btnLotList.Text = "Lot Info";
            this.btnLotList.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLotList.UseVisualStyleBackColor = true;
            this.btnLotList.Click += new System.EventHandler(this.btnLotList_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 6;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Controls.Add(this.sttControlState, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblConnected, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblCommunicated, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.uiReflowLink, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.sttProcessState, 4, 0);
            this.tableLayoutPanel2.Controls.Add(this.sttEquipmentOpreationMode, 5, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1340, 62);
            this.tableLayoutPanel2.TabIndex = 2;
            // 
            // sttControlState
            // 
            this.sttControlState.AutoSize = true;
            this.sttControlState.BackColor = System.Drawing.Color.SlateGray;
            this.sttControlState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sttControlState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sttControlState.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.sttControlState.ForeColor = System.Drawing.Color.White;
            this.sttControlState.Location = new System.Drawing.Point(672, 3);
            this.sttControlState.Margin = new System.Windows.Forms.Padding(3);
            this.sttControlState.Name = "sttControlState";
            this.sttControlState.Size = new System.Drawing.Size(217, 56);
            this.sttControlState.TabIndex = 1;
            this.sttControlState.Text = "OFFLINE";
            this.sttControlState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.sttControlState.ToolTipDescription = "OFFLINE / LOCAL / REMOTE";
            this.sttControlState.ToolTipTitle = "CONTROL STATE OF SECS/GEM";
            // 
            // lblConnected
            // 
            this.lblConnected.AutoSize = true;
            this.lblConnected.BackColor = System.Drawing.Color.SlateGray;
            this.lblConnected.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblConnected.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConnected.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblConnected.ForeColor = System.Drawing.Color.White;
            this.lblConnected.Location = new System.Drawing.Point(226, 3);
            this.lblConnected.Margin = new System.Windows.Forms.Padding(3);
            this.lblConnected.Name = "lblConnected";
            this.lblConnected.Size = new System.Drawing.Size(217, 56);
            this.lblConnected.TabIndex = 0;
            this.lblConnected.Text = "SECS/GEM DISCONNECTED";
            this.lblConnected.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblConnected.ToolTipDescription = "CONNECTED / DISCONNECTED";
            this.lblConnected.ToolTipTitle = "CONNECTION STATE OF SECS/GEM";
            // 
            // lblCommunicated
            // 
            this.lblCommunicated.AutoSize = true;
            this.lblCommunicated.BackColor = System.Drawing.Color.SlateGray;
            this.lblCommunicated.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCommunicated.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCommunicated.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblCommunicated.ForeColor = System.Drawing.Color.White;
            this.lblCommunicated.Location = new System.Drawing.Point(449, 3);
            this.lblCommunicated.Margin = new System.Windows.Forms.Padding(3);
            this.lblCommunicated.Name = "lblCommunicated";
            this.lblCommunicated.Size = new System.Drawing.Size(217, 56);
            this.lblCommunicated.TabIndex = 1;
            this.lblCommunicated.Text = "NOT COMMUNICATED";
            this.lblCommunicated.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCommunicated.ToolTipDescription = "COMMUNICATED / NOT COMMUNICATED";
            this.lblCommunicated.ToolTipTitle = "COMMUNICATED OF SECS/GEM";
            // 
            // uiReflowLink
            // 
            this.uiReflowLink.AutoSize = true;
            this.uiReflowLink.BackColor = System.Drawing.Color.SlateGray;
            this.uiReflowLink.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiReflowLink.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiReflowLink.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.uiReflowLink.ForeColor = System.Drawing.Color.White;
            this.uiReflowLink.Location = new System.Drawing.Point(3, 3);
            this.uiReflowLink.Margin = new System.Windows.Forms.Padding(3);
            this.uiReflowLink.Name = "uiReflowLink";
            this.uiReflowLink.Size = new System.Drawing.Size(217, 56);
            this.uiReflowLink.TabIndex = 0;
            this.uiReflowLink.Text = "MMI COM";
            this.uiReflowLink.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiReflowLink.ToolTipDescription = "Communication state with MMI";
            this.uiReflowLink.ToolTipTitle = "MMI communication state";
            this.uiReflowLink.DoubleClick += new System.EventHandler(this.uiReflowLink_DoubleClick);
            // 
            // sttProcessState
            // 
            this.sttProcessState.AutoSize = true;
            this.sttProcessState.BackColor = System.Drawing.Color.SlateGray;
            this.sttProcessState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sttProcessState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sttProcessState.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.sttProcessState.ForeColor = System.Drawing.Color.White;
            this.sttProcessState.Location = new System.Drawing.Point(895, 3);
            this.sttProcessState.Margin = new System.Windows.Forms.Padding(3);
            this.sttProcessState.Name = "sttProcessState";
            this.sttProcessState.Size = new System.Drawing.Size(217, 56);
            this.sttProcessState.TabIndex = 3;
            this.sttProcessState.Text = "INIT";
            this.sttProcessState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.sttProcessState.ToolTipDescription = "INIT / IDLE / SETUP / EXECUTING / PAUSE";
            this.sttProcessState.ToolTipTitle = "Process State";
            // 
            // sttEquipmentOpreationMode
            // 
            this.sttEquipmentOpreationMode.AutoSize = true;
            this.sttEquipmentOpreationMode.BackColor = System.Drawing.Color.SlateGray;
            this.sttEquipmentOpreationMode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sttEquipmentOpreationMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sttEquipmentOpreationMode.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.sttEquipmentOpreationMode.ForeColor = System.Drawing.Color.White;
            this.sttEquipmentOpreationMode.Location = new System.Drawing.Point(1118, 3);
            this.sttEquipmentOpreationMode.Margin = new System.Windows.Forms.Padding(3);
            this.sttEquipmentOpreationMode.Name = "sttEquipmentOpreationMode";
            this.sttEquipmentOpreationMode.Size = new System.Drawing.Size(219, 56);
            this.sttEquipmentOpreationMode.TabIndex = 4;
            this.sttEquipmentOpreationMode.Text = "Manual Mode";
            this.sttEquipmentOpreationMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.sttEquipmentOpreationMode.ToolTipDescription = "Undefined / Full-Auto Mode / Semi-auto Mode / Dry Running Mode / Skip Mode (Bypas" +
    "s Mode) / Prototype Product Mode / Manual mode";
            this.sttEquipmentOpreationMode.ToolTipTitle = "Equipment Operation Mode";
            // 
            // pnlMain
            // 
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 224);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(15);
            this.pnlMain.Size = new System.Drawing.Size(1340, 505);
            this.pnlMain.TabIndex = 3;
            // 
            // Main
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1370, 816);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Main";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LGIT Client";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.defaultTableLayoutPanel1.ResumeLayout(false);
            this.defaultTableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TsmReference.UI.TTableLayoutPanel defaultTableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private TsmReference.TState uiReflowLink;
        private TsmReference.TState sttProcessState;
        private TsmReference.TState sttEquipmentOpreationMode;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.RadioButton btnConfig;
        private System.Windows.Forms.RadioButton btnControl;
        private System.Windows.Forms.RadioButton btnLog;
        private System.Windows.Forms.Button btnExit;
        private TsmReference.TState lblConnected;
        private TsmReference.TState sttControlState;
        private TsmReference.TState lblCommunicated;
        private System.Windows.Forms.RadioButton btnLotList;
        private System.Windows.Forms.RichTextBox uiNotice;
    }
}