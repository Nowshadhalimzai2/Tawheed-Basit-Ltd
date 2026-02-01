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
    public partial class Frm_HE_rpt : Form
    {
        Reports.HE_rpt rpt;
        public Frm_HE_rpt()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            rpt = new HE_rpt();
            rpt.RecordSelectionFormula = "{HEView.Date} >=#" + sdate1.Value.ToString("yyyy-MM-dd") + "# And {HEView.Date} <=#" + edate1.Value.ToString("yyyy-MM-dd") + "#";
            crystalReportViewer1.ReportSource = rpt;
        }

        private void Frm_HE_rpt_Load(object sender, EventArgs e)
        {

            rpt = new Reports.HE_rpt();
            rpt.RecordSelectionFormula = "{HEView.Date} >=#" + sdate1.Value.ToString("yyyy-MM-dd") + "# And {HEView.Date} <=#" + edate1.Value.ToString("yyyy-MM-dd") + "#";
            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.RefreshReport();
        }
    }
}
