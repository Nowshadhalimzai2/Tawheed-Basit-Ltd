using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Tawheed_Basit_Ltd
{
    public partial class frm_slip_rpt : Form
    {
        int sale_id;
        public frm_slip_rpt(string sale_id="")
        {
            InitializeComponent();
            MyConnection mycon = new MyConnection("Tawheed_Basit");
            int lastSale = mycon.get_last_id($"select max(Sale_ID) from Sale");
            if (sale_id == "")
                this.sale_id = lastSale;
            else
               this.sale_id =Convert.ToInt32(sale_id);
        }

        private void Frm_slip_rpt_Load(object sender, EventArgs e)
        {
           
            Reports.Slip_Report rpt = new Reports.Slip_Report();
           
            rpt.RecordSelectionFormula = "{Slip_View.Sale_ID}=" + sale_id;
            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.RefreshReport();
        }
    }
}
