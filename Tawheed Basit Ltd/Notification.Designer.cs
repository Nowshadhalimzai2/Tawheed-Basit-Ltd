namespace Tawheed_Basit_Ltd
{
    partial class Notification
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
            this.groupBox44 = new System.Windows.Forms.GroupBox();
            this.NoteLV = new System.Windows.Forms.ListView();
            this.columnHeader36 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader38 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader53 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader59 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader60 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader55 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox44.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox44
            // 
            this.groupBox44.BackColor = System.Drawing.Color.DimGray;
            this.groupBox44.Controls.Add(this.NoteLV);
            this.groupBox44.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox44.Location = new System.Drawing.Point(19, 103);
            this.groupBox44.Name = "groupBox44";
            this.groupBox44.Size = new System.Drawing.Size(762, 239);
            this.groupBox44.TabIndex = 31;
            this.groupBox44.TabStop = false;
            this.groupBox44.Text = "NOTIFICATION";
            // 
            // NoteLV
            // 
            this.NoteLV.BackColor = System.Drawing.Color.White;
            this.NoteLV.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader36,
            this.columnHeader38,
            this.columnHeader53,
            this.columnHeader59,
            this.columnHeader60,
            this.columnHeader55});
            this.NoteLV.FullRowSelect = true;
            this.NoteLV.GridLines = true;
            this.NoteLV.HideSelection = false;
            this.NoteLV.Location = new System.Drawing.Point(57, 25);
            this.NoteLV.Name = "NoteLV";
            this.NoteLV.Size = new System.Drawing.Size(642, 192);
            this.NoteLV.TabIndex = 0;
            this.NoteLV.UseCompatibleStateImageBehavior = false;
            this.NoteLV.View = System.Windows.Forms.View.Details;
            this.NoteLV.DoubleClick += new System.EventHandler(this.NoteLV_DoubleClick);
            // 
            // columnHeader36
            // 
            this.columnHeader36.Text = "SID";
            // 
            // columnHeader38
            // 
            this.columnHeader38.Text = "Name";
            this.columnHeader38.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader38.Width = 118;
            // 
            // columnHeader53
            // 
            this.columnHeader53.Text = "Item";
            this.columnHeader53.Width = 116;
            // 
            // columnHeader59
            // 
            this.columnHeader59.Text = "Curreny";
            this.columnHeader59.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader59.Width = 91;
            // 
            // columnHeader60
            // 
            this.columnHeader60.Text = "Unpaid";
            this.columnHeader60.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader60.Width = 147;
            // 
            // columnHeader55
            // 
            this.columnHeader55.Text = "Date";
            this.columnHeader55.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader55.Width = 104;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(239, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(296, 56);
            this.label1.TabIndex = 32;
            this.label1.Text = "Notifications";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(633, 364);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(85, 29);
            this.button1.TabIndex = 33;
            this.button1.Text = "Close";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // Notification
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox44);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Notification";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Notification";
            this.Load += new System.EventHandler(this.Notification_Load);
            this.groupBox44.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox44;
        private System.Windows.Forms.ListView NoteLV;
        private System.Windows.Forms.ColumnHeader columnHeader36;
        private System.Windows.Forms.ColumnHeader columnHeader38;
        private System.Windows.Forms.ColumnHeader columnHeader53;
        private System.Windows.Forms.ColumnHeader columnHeader59;
        private System.Windows.Forms.ColumnHeader columnHeader60;
        private System.Windows.Forms.ColumnHeader columnHeader55;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
    }
}