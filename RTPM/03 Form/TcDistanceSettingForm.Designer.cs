namespace RTPM.Setting {
  partial class TcDistanceSettingForm {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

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

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
      System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
      System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
      System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TcDistanceSettingForm));
      this.panel9 = new System.Windows.Forms.Panel();
      this.buttonApply = new System.Windows.Forms.Button();
      this.buttonCancel = new System.Windows.Forms.Button();
      this.dataGridView1 = new System.Windows.Forms.DataGridView();
      this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
      this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
      this.statusStrip1 = new System.Windows.Forms.StatusStrip();
      this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
      this.buttonAllApply = new System.Windows.Forms.Button();
      this.label23 = new System.Windows.Forms.Label();
      this.textDistanceRange = new NamkangControls.NTextBox();
      ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
      this.statusStrip1.SuspendLayout();
      this.SuspendLayout();
      // 
      // panel9
      // 
      this.panel9.BackColor = System.Drawing.Color.Silver;
      this.panel9.Location = new System.Drawing.Point(33, -7);
      this.panel9.Name = "panel9";
      this.panel9.Size = new System.Drawing.Size(380, 1);
      this.panel9.TabIndex = 20;
      // 
      // buttonApply
      // 
      this.buttonApply.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
      this.buttonApply.Location = new System.Drawing.Point(0, 359);
      this.buttonApply.Name = "buttonApply";
      this.buttonApply.Size = new System.Drawing.Size(116, 40);
      this.buttonApply.TabIndex = 27;
      this.buttonApply.Text = "APPLY";
      this.buttonApply.UseVisualStyleBackColor = true;
      this.buttonApply.Click += new System.EventHandler(this.buttonApply_Click);
      // 
      // buttonCancel
      // 
      this.buttonCancel.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
      this.buttonCancel.Location = new System.Drawing.Point(116, 359);
      this.buttonCancel.Name = "buttonCancel";
      this.buttonCancel.Size = new System.Drawing.Size(116, 40);
      this.buttonCancel.TabIndex = 28;
      this.buttonCancel.Text = "CANCEL";
      this.buttonCancel.UseVisualStyleBackColor = true;
      this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
      // 
      // dataGridView1
      // 
      this.dataGridView1.AllowUserToAddRows = false;
      this.dataGridView1.AllowUserToDeleteRows = false;
      dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
      this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
      this.dataGridView1.BackgroundColor = System.Drawing.Color.WhiteSmoke;
      dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
      dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
      dataGridViewCellStyle2.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
      dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
      dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
      dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
      this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
      this.dataGridView1.ColumnHeadersHeight = 32;
      this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
      this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
      this.dataGridView1.Location = new System.Drawing.Point(0, 29);
      this.dataGridView1.Name = "dataGridView1";
      this.dataGridView1.RowHeadersVisible = false;
      this.dataGridView1.RowTemplate.Height = 23;
      this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
      this.dataGridView1.Size = new System.Drawing.Size(232, 330);
      this.dataGridView1.TabIndex = 29;
      this.dataGridView1.CellValidated += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellValidated);
      this.dataGridView1.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dataGridView1_CellValidating);
      this.dataGridView1.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dataGridView1_EditingControlShowing);
      // 
      // Column1
      // 
      dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
      dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
      dataGridViewCellStyle3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.Column1.DefaultCellStyle = dataGridViewCellStyle3;
      this.Column1.Frozen = true;
      this.Column1.HeaderText = "TC";
      this.Column1.MinimumWidth = 80;
      this.Column1.Name = "Column1";
      this.Column1.ReadOnly = true;
      this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
      this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
      this.Column1.Width = 80;
      // 
      // Column2
      // 
      dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
      dataGridViewCellStyle4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.Column2.DefaultCellStyle = dataGridViewCellStyle4;
      this.Column2.Frozen = true;
      this.Column2.HeaderText = "Distance(mm)";
      this.Column2.MinimumWidth = 130;
      this.Column2.Name = "Column2";
      this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
      this.Column2.Width = 130;
      // 
      // statusStrip1
      // 
      this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
      this.statusStrip1.Location = new System.Drawing.Point(0, 402);
      this.statusStrip1.Name = "statusStrip1";
      this.statusStrip1.Size = new System.Drawing.Size(232, 22);
      this.statusStrip1.TabIndex = 30;
      this.statusStrip1.Text = "statusStrip1";
      // 
      // toolStripStatusLabel1
      // 
      this.toolStripStatusLabel1.ForeColor = System.Drawing.Color.Red;
      this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
      this.toolStripStatusLabel1.Size = new System.Drawing.Size(127, 17);
      this.toolStripStatusLabel1.Text = "Max Distance 500mm";
      // 
      // buttonAllApply
      // 
      this.buttonAllApply.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
      this.buttonAllApply.Location = new System.Drawing.Point(109, 3);
      this.buttonAllApply.Name = "buttonAllApply";
      this.buttonAllApply.Size = new System.Drawing.Size(109, 24);
      this.buttonAllApply.TabIndex = 68;
      this.buttonAllApply.Text = "모두적용";
      this.buttonAllApply.UseVisualStyleBackColor = true;
      this.buttonAllApply.Click += new System.EventHandler(this.buttonAllApply_Click);
      // 
      // label23
      // 
      this.label23.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label23.ForeColor = System.Drawing.Color.Black;
      this.label23.Location = new System.Drawing.Point(78, 7);
      this.label23.Name = "label23";
      this.label23.RightToLeft = System.Windows.Forms.RightToLeft.No;
      this.label23.Size = new System.Drawing.Size(37, 20);
      this.label23.TabIndex = 71;
      this.label23.Text = "mm";
      this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // textDistanceRange
      // 
      this.textDistanceRange.BackColor = System.Drawing.Color.Pink;
      this.textDistanceRange.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.textDistanceRange.Font = new System.Drawing.Font("맑은 고딕", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.textDistanceRange.HasError = true;
      this.textDistanceRange.Location = new System.Drawing.Point(29, 4);
      this.textDistanceRange.Margin = new System.Windows.Forms.Padding(0);
      this.textDistanceRange.Name = "textDistanceRange";
      this.textDistanceRange.SetDecimalPlace = 1;
      this.textDistanceRange.SetFloat = true;
      this.textDistanceRange.SetMax = 500D;
      this.textDistanceRange.SetMin = 10D;
      this.textDistanceRange.SetMinus = false;
      this.textDistanceRange.Size = new System.Drawing.Size(49, 22);
      this.textDistanceRange.TabIndex = 69;
      this.textDistanceRange.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
      // 
      // TCAndTCDistanceSettingDialog
      // 
      //this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      this.ClientSize = new System.Drawing.Size(232, 424);
      this.Controls.Add(this.buttonAllApply);
      this.Controls.Add(this.label23);
      this.Controls.Add(this.textDistanceRange);
      this.Controls.Add(this.statusStrip1);
      this.Controls.Add(this.dataGridView1);
      this.Controls.Add(this.buttonCancel);
      this.Controls.Add(this.buttonApply);
      this.Controls.Add(this.panel9);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
      this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "TCAndTCDistanceSettingDialog";
      this.ShowInTaskbar = false;
      this.Text = "Sensor Distance Setting";
      ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
      this.statusStrip1.ResumeLayout(false);
      this.statusStrip1.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Panel panel9;
    private System.Windows.Forms.Button buttonApply;
    private System.Windows.Forms.Button buttonCancel;
    private System.Windows.Forms.DataGridView dataGridView1;
    private System.Windows.Forms.StatusStrip statusStrip1;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
    private System.Windows.Forms.Button buttonAllApply;
    private System.Windows.Forms.Label label23;
    private NamkangControls.NTextBox textDistanceRange;
    private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
    private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
  }
}