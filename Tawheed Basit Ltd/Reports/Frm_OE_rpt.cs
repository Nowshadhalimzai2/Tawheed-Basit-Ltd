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
    public partial class Frm_OE_rpt : Form
    {
        Reports.OE_rpt oeRpt;
        
        public Frm_OE_rpt()
        {
            InitializeComponent();
        }

        private void Frm_OE_rpt_Load(object sender, EventArgs e)
        {
 
            Reports.OE_rpt oeRpt = new OE_rpt();
            oeRpt.RecordSelectionFormula = "{OEView.Date} >=#" + sdate.Value.ToString("yyyy-MM-dd") + "# And {OEView.Date} <=#" + edate.Value.ToString("yyyy-MM-dd")+"#";
            crystalReportViewer1.ReportSource = oeRpt;
        }

        private void Button1_Click(object sender, EventArgs e)
        {
             oeRpt = new OE_rpt();
             oeRpt.RecordSelectionFormula = "{OEView.Date} >=#" + sdate.Value.ToString("yyyy-MM-dd") + "# And {OEView.Date} <=#" + edate.Value.ToString("yyyy-MM-dd") + "#";
             crystalReportViewer1.ReportSource = oeRpt;
            crystalReportViewer1.RefreshReport();
        }
    }
}
