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
    public partial class FRMStatistics : Form
    {
        MyConnection mycon;
        Reports.StatisticsRpt rpt;
        public FRMStatistics()
        {
            InitializeComponent();
        }

        private void FRMStatistics_Load(object sender, EventArgs e)
        {
           mycon = new MyConnection("Tawheed_Basit");
            DataTable dt=mycon.select_data($"select top 20 * from Stock where Calculation=1 order by Product_ID desc");
            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "Product_Name";
            comboBox1.ValueMember = "Product_ID";

            // =======================================================================
         

        }
        int z = 0;
        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
         if (z > 1)
            {
                rpt = new Reports.StatisticsRpt();
                rpt.RecordSelectionFormula = "{ProfitView.Product_ID}=" + comboBox1.SelectedValue;
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.RefreshReport();
            }
            z++;
           

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            MYProfites frm = new MYProfites(comboBox1);
            frm.Show();
        }
    }
}
