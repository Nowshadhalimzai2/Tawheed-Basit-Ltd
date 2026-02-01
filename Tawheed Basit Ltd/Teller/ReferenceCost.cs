using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tawheed_Basit_Ltd.Teller
{
    public partial class ReferenceCost : Form
    {
        DateTime date;
        ComboBox cmbT;
        MyConnection mycon;
        int val = 1;
        public ReferenceCost( ComboBox cmb,DateTime date)
        {
            InitializeComponent();
            cmbT = cmb;
            this.date = date;
        }
        
        private void  BtnOk_Click(object sender, EventArgs e)
        {
            mycon = new MyConnection("Tawheed_Basit");
            DialogResult dr = MessageBox.Show("Are you sure ?", "Confirmatin", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
           
            if (decimal.TryParse(amount.Text, out decimal amo))
            {
                if (dr == DialogResult.Yes)
                {
                    Main_Form frm = new Main_Form();
                    if (frm.VC_afgcur.Checked)
                    {
                        mycon.update_data($"Update Teller set AfgAmount-='{amo}' where Teller_ID='{cmbT.SelectedValue}'");
                        mycon.insert_data($"insert into Office_Expenses Values('Cost of reference','Afg','{amo}','{date}','{cmbT.SelectedValue}',0)");
                    }
                    else if (frm.vend_pakcur.Checked)
                    {
                        mycon.update_data($"Update Teller set PakAmount-='{amo}' where Teller_ID='{cmbT.SelectedValue}'");
                        mycon.insert_data($"insert into Office_Expenses Values('Cost of reference','Pak','{amo}','{date}','{cmbT.SelectedValue}',0)");
                    }
                    else if (frm.vend_dolcur.Checked)
                    {
                        mycon.update_data($"Update Teller set DolAmount-='{amo}' where Teller_ID='{cmbT.SelectedValue}'");
                        mycon.insert_data($"insert into Office_Expenses Values('Cost of reference','Dol','{amo}','{date}','{cmbT.SelectedValue}',0)");
                    }
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Please enter cost Reference while Transferring Cash", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
        }

        private  void  Button1_Click(object sender, EventArgs e)
        {
            val = 0;
            this.Close();
        }
        public   int Message()
        {
            return val;
        }
    }
}
