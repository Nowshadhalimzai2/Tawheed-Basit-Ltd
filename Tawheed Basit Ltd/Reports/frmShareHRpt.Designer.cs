namespace Tawheed_Basit_Ltd.Reports
{
    partial class frmShareHRpt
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
            this.label1 = new System.Windows.Forms.Label();
            this.cmbShareholder = new System.Windows.Forms.ComboBox();
            this.sdate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.edate = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.rpt_Shareholder1 = new Tawheed_Basit_Ltd.Reports.rpt_Shareholder();
            this.rpt_Shareholder2 = new Tawheed_Basit_Ltd.Reports.rpt_Shareholder();
            this.rptViewer = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.rpt_Shareholder3 = new Tawheed_Basit_Ltd.Reports.rpt_Shareholder();
            this.rpt_Shareholder4 = new Tawheed_Basit_Ltd.Reports.rpt_Shareholder();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Select Shareholder";
            // 
            // cmbShareholder
            // 
            this.cmbShareholder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShareholder.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbShareholder.FormattingEnabled = true;
            this.cmbShareholder.Location = new System.Drawing.Point(176, 8);
            this.cmbShareholder.Name = "cmbShareholder";
            this.cmbShareholder.Size = new System.Drawing.Size(191, 24);
            this.cmbShareholder.TabIndex = 2;
            this.cmbShareholder.SelectedIndexChanged += new System.EventHandler(this.CmbShareholder_SelectedIndexChanged);
            // 
            // sdate
            // 
            this.sdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.sdate.Location = new System.Drawing.Point(442, 11);
            this.sdate.Name = "sdate";
            this.sdate.Size = new System.Drawing.Size(119, 23);
            this.sdate.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(387, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "From:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(588, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 17);
            this.label3.TabIndex = 6;
            this.label3.Text = "To:";
            // 
            // edate
            // 
            this.edate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.edate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.edate.Location = new System.Drawing.Point(626, 11);
            this.edate.Name = "edate";
            this.edate.Size = new System.Drawing.Size(119, 23);
            this.edate.TabIndex = 5;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(751, 11);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(86, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "Filter";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // rptViewer
            // 
            this.rptViewer.ActiveViewIndex = 0;
            this.rptViewer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rptViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rptViewer.Cursor = System.Windows.Forms.Cursors.Default;
            this.rptViewer.Location = new System.Drawing.Point(-7, 75);
            this.rptViewer.Name = "rptViewer";
            this.rptViewer.ReportSource = this.rpt_Shareholder4;
            this.rptViewer.Size = new System.Drawing.Size(844, 372);
            this.rptViewer.TabIndex = 8;
            this.rptViewer.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // frmShareHRpt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(849, 431);
            this.Controls.Add(this.rptViewer);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.edate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.sdate);
            this.Controls.Add(this.cmbShareholder);
            this.Controls.Add(this.label1);
            this.Name = "frmShareHRpt";
            this.Text = "frmShareHRpt";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmShareHRpt_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
       
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbShareholder;
        private System.Windows.Forms.DateTimePicker sdate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker edate;
        private System.Windows.Forms.Button button1;
        private rpt_Shareholder rpt_Shareholder1;
        private rpt_Shareholder rpt_Shareholder2;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer rptViewer;
        private rpt_Shareholder rpt_Shareholder3;
        private rpt_Shareholder rpt_Shareholder4;
    }
}