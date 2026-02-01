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
    public partial class MYProfites : Form
    {
        ComboBox cmb;
        public MYProfites(ComboBox cmb)
        {
            InitializeComponent();
            this.cmb = cmb;
        }

        private void MYProfites_Load(object sender, EventArgs e)
        {
            Reports.Shareholderprofits rpt = new Shareholderprofits();
            rpt.RecordSelectionFormula = "{ShareProfitView.Product_ID}=" + cmb.SelectedValue;
            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.RefreshReport();
        }
    }
}
