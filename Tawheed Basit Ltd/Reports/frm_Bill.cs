using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tawheed_Basit_Ltd.Reports
{
    public partial class frm_Bill : Form
    {
        Reports.Bill_Report rpt;
        MyConnection con;
        public frm_Bill()
        {
            InitializeComponent();
        }

        private void Frm_Bill_Load(object sender, EventArgs e)
        {
            con = new MyConnection("Tawheed_Basit");
            int BID = con.get_last_id("select max(Bill_ID) from Bill_Table");
            rpt = new Bill_Report();
            rpt.RecordSelectionFormula = "{MYBill.BID}=" + BID;
            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.RefreshReport();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            con = new MyConnection("Tawheed_Basit");

            int BID = con.get_last_id($"select max(Bill_ID) from Bill_Table");
            if (int.TryParse(idbox.Text,out int bid) && BID>= bid)
            {
                rpt = new Bill_Report();
                rpt.RecordSelectionFormula = "{MYBill.BID}=" + bid;
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.RefreshReport();
            }
            else
            {
                MessageBox.Show("Bill Nomber is incorrect or no bill with that nomber", "Value Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
            }
        }
    }
}
