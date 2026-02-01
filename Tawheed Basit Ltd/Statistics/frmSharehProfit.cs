using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tawheed_Basit_Ltd.Statistics
{
    public partial class frmSharehProfit : Form
    {
        ComboBox cmb;
        public frmSharehProfit(ComboBox cmb)
        {
            InitializeComponent();
            this.cmb = cmb;
        }

        private void FrmSharehProfit_Load(object sender, EventArgs e)
        {
            Statistics.Sh_profits rpt = new Sh_profits();
            rpt.RecordSelectionFormula = "{ShareProfitView.Product_ID}=" + cmb.SelectedValue;
            crystalReportViewer1.ReportSource = rpt;
            rpt.Refresh();
        }
    }
}
