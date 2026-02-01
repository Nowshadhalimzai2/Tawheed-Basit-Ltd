using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
namespace Tawheed_Basit_Ltd.Reports
{
    public partial class frm_receipt_rpt : Form
    {
       
        public frm_receipt_rpt()
        {
            InitializeComponent();
         
        }

        private void Frm_receipt_rpt_Load(object sender, EventArgs e)
        {

            // create instance of connection;
            MyConnection con = new MyConnection("Tawheed_Basit");
            int lastPayment = con.get_last_id("select max(ID) from Cus_Payment");

            // report related
            Reports.receipt_report rpt = new receipt_report();   
            rpt.RecordSelectionFormula = "{Receipt_View.ID}="+lastPayment;
            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.RefreshReport();
        }
    }
}
