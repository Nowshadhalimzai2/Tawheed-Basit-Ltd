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
    public partial class frmTeller : Form
    {
        public frmTeller()
        {
            InitializeComponent();
        }

        private void FrmTeller_Load(object sender, EventArgs e)
        {
            Main_Form frm = new Main_Form();
            frm.fill_combo(cmbteller, "Teller", "Name", "Teller_ID");
            fillReport();
           
        }
        int rep = 0;
        private void fillReport()
        {
            rptTeller rpt = new rptTeller();
            MyConnection mycon  = new MyConnection("Tawheed_Basit");
            int tid = mycon.get_last_id($"select isnull(min(Teller_ID),0) from Teller");
            
             if (tid != 0 && rep==3)
            {
               
                rpt.RecordSelectionFormula = "{TellerView.TID}=" + cmbteller.SelectedValue + " And {TellerView.Date}>=#" + sdate.Value.ToString("yyyy-MM-dd") + "#  And {TellerView.Date}<=#" + edate.Value.ToString("yyyy-MM-dd") + "#";
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.RefreshReport();

            }
            else if (tid != 0)
            {
                rpt.RecordSelectionFormula = "{TellerView.TID}=" +tid+ " And {TellerView.Date}>=#" + sdate.Value.ToString("yyyy-MM-dd") + "#  And {TellerView.Date}<=#" + edate.Value.ToString("yyyy-MM-dd") + "#";
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.RefreshReport();
                rep ++;
            }
          
            else
            {
                MessageBox.Show("No Teller found! Please first Register Teller", "Empty Teller", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        int z = 0;
        private void Cmbteller_SelectedIndexChanged(object sender, EventArgs e)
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
