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
    public partial class frmVend_report : Form
    {
        public frmVend_report()
        {
            InitializeComponent();
        }

        private void FrmVend_report_Load(object sender, EventArgs e)
        {
            Main_Form frm = new Main_Form();
            frm.fill_combo(cmbVendor, "Vendor", "Name", "Vend_ID");
            MyConnection mycon = new MyConnection("Tawheed_Basit");
         
            fillReport();
           

        }
        private void fillReport()
        {
            Reports.Rpt_Vendor rpt = new Rpt_Vendor();
            rpt.RecordSelectionFormula = "{VendorView.VID}=" + cmbVendor.SelectedValue + " And {VendorView.Date}>=#" + sdate.Value.ToString("yyyy-MM-dd") + "#  And {VendorView.Date}<=#" + edate.Value.ToString("yyyy-MM-dd") + "#";     
            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.RefreshReport();
        }
        int z = 0;
        private void CmbVendor_SelectedIndexChanged(object sender, EventArgs e)
        {

           if(z>2)
                fillReport();
            z++;
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            fillReport();
        }
    }
}
