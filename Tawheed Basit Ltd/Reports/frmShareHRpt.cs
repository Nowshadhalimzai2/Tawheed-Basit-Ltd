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
    public partial class frmShareHRpt : Form
    {
        Reports.rpt_Shareholder rpt1;
        public frmShareHRpt()
        {
            InitializeComponent();
        }
        int z = 0;
        private void CmbShareholder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(z>2)
            fillReport();
            z++;
        }

        private void FrmShareHRpt_Load(object sender, EventArgs e)
        {
            Main_Form frm = new Main_Form();
            frm.fill_combo(cmbShareholder, "Shareholder", "Name", "ShareH_ID");
            fillReport();
        }
        private void fillReport()
        {
            rpt1 = new rpt_Shareholder();
            rpt1.RecordSelectionFormula = "{ShareHVeiw.ShID}=" + cmbShareholder.SelectedValue + " And {ShareHVeiw.Date}>=#" + sdate.Value.ToString("yyyy-MM-dd") + "#  And {ShareHVeiw.Date}<=#" + edate.Value.ToString("yyyy-MM-dd") + "#";
            rptViewer.ReportSource = rpt1;
            rptViewer.RefreshReport();
          
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            fillReport();
        }
    }
}
