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
namespace Tawheed_Basit_Ltd
{
    
    public partial class frm_Cus_Report : Form
    {
        Reports.rpt_Customer rpt1;
      
        public frm_Cus_Report()
        {
            InitializeComponent();
        }

       

        private void Frm_Cus_Report_Load(object sender, EventArgs e)
        {
            // filling the combobox
            Main_Form frm = new Main_Form();
            frm.fill_combo(comboBox1, "Customer", "Name", "Cus_ID");
            MyConnection mycone = new MyConnection("Tawheed_Basit");
            int cid=mycone.get_last_id("select isnull(min(Cus_ID),0) from Customer");
            // creating References
              rpt1 = new Reports.rpt_Customer();
             // Filtering Main report
                rpt1.RecordSelectionFormula = "{CustomerView.CID}="+cid;

            // filling the report viewer

            crystalReportViewer2.ReportSource = rpt1;
            crystalReportViewer2.RefreshReport();

        }
        int z = 0;
        private void ComboBox1_TextChanged(object sender, EventArgs e)
        {
            if(z>2)
              fill_report();
            z++;
        }



        private void Button1_Click(object sender, EventArgs e)
        {
            fill_report();
        }

        private void fill_report()
        {
            rpt1 = new Reports.rpt_Customer();
            rpt1.RecordSelectionFormula = "{CustomerView.CID}=" + comboBox1.SelectedValue + " And {CustomerView.Date}>=#" + date1.Value.ToString("yyyy-MM-dd") + "#  And {CustomerView.Date}<=#" + date2.Value.ToString("yyyy-MM-dd") + "#";

            crystalReportViewer2.ReportSource = rpt1;
            crystalReportViewer2.RefreshReport();
        }
    }
}
