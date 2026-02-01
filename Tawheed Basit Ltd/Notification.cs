using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tawheed_Basit_Ltd
{
    public partial class Notification : Form
    {
        MyConnection my_con;
       
        public Notification()
        {
            InitializeComponent();
        }

        private void Notification_Load(object sender, EventArgs e)
        {
            fill_Note_LV();
        }

        public  void fill_Note_LV()
        {
            Main_Form frm = new Main_Form();
            NoteLV.Items.Clear();
            my_con = new MyConnection("Tawheed_Basit");
            DataTable dt = my_con.select_data("select Sale.Sale_ID as sale_id,Sale.Name as nm,Stock.Product_Name as pro_name,Sale.Currency,Unpaid,Sale.[Date] as date from Sale left join Stock on Sale.Product_ID=Stock.Product_ID where Sale.Cus_ID is null and Total>Paid order by sale_id Desc");
           
                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem lvi = new ListViewItem(row["sale_id"].ToString());

                    lvi.SubItems.Add(row["nm"].ToString());
                    lvi.SubItems.Add(row["pro_name"].ToString());
                    lvi.SubItems.Add(row["Currency"].ToString());
                    lvi.SubItems.Add(frm.farmat_value(row["Unpaid"].ToString()));
                    string a = row["Date"].ToString().Remove(row["Date"].ToString().IndexOf(" "));
                    lvi.SubItems.Add(a);
                    NoteLV.Items.Add(lvi);

                }
            
            
        }
       
        private void Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void NoteLV_DoubleClick(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            DialogResult dr = MessageBox.Show("Are you sure the customer paid all lend?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                int saleID;
                decimal unpaid;
                string cur;
                ListViewItem lvi = NoteLV.SelectedItems[0];
                int.TryParse(lvi.SubItems[0].Text,out saleID);
                decimal.TryParse(lvi.SubItems[4].Text, out unpaid);
                cur = lvi.SubItems[3].Text;
                my_con.update_data($"update Sale set Paid+='{unpaid}',Unpaid-='{unpaid}' where Sale_ID='{saleID}'");
                if(cur=="Afg")
                  my_con.update_data($"update Safe set AfgAmount+='{unpaid}'");
                else if(cur=="Pak")
                    my_con.update_data($"update Safe set PakAmount+='{unpaid}'");
                else if(cur=="Dol")
                    my_con.update_data($"update Safe set DolAmount+='{unpaid}'");
                fill_Note_LV();
            }
        }
    }

}
