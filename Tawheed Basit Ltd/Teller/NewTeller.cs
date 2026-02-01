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
    public partial class NewTeller : Form
    {

        
        Teller_Connetion my_con;
        public NewTeller()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
    
            my_con = new Teller_Connetion();
            if (name.Text != "" && int.TryParse(phone.Text,out int ph) && phone.Text.Length>=10)
            {
                string teller_Phone = phone.Text.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
                my_con.insert_data($"insert into Teller Values('{name.Text.Trim()}','{Last_name.Text.Trim()}','{teller_Phone}',N'{address.Text.Trim()}',0,0,0)");
                MessageBox.Show("Teller Regestered Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                name.Text = "";
                Last_name.Text = "";
                
                address.Text = "";
               
                fill_Teller_Identification();
              
               

            }
            else
                MessageBox.Show("Name or phone nomber is incorret"," wrong Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        private void fill_Teller_Identification()
        {
            teller_Identification_LV.Items.Clear();
           
             my_con = new Teller_Connetion();
            DataTable rows= my_con.select_data("select * from Teller");
            foreach(DataRow r in rows.Rows)
            {
                ListViewItem lvi = new ListViewItem(r["Teller_ID"].ToString());
                lvi.SubItems.Add(r["Name"].ToString());
                lvi.SubItems.Add(r["Last_Name"].ToString());
                lvi.SubItems.Add(r["Address"].ToString());
                lvi.SubItems.Add(r["Phone"].ToString());
                teller_Identification_LV.Items.Add(lvi);
            
            }
        }

        private void NewTeller_Load(object sender, EventArgs e)
        {
            fill_Teller_Identification();
           
        }

       

       

        private void UpdateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (update.Checked)
            {
                btnUpdate.Visible = true;
                checkedteller.Checked = false;
            }
            else
            {
                btnUpdate.Visible = true;
            }
        }
        int tid;
        private void Teller_Identification_LV_DoubleClick(object sender, EventArgs e)
        {
            if (checkedteller.Checked)
            {
                ListViewItem si = teller_Identification_LV.SelectedItems[0];
             
                int.TryParse(si.SubItems[0].Text, out int id);
                if (collectTotal(id)!=0)
                {
                    MessageBox.Show("Sorry! the Teller account is not yet zero. We can't performe deletion ", "Action not performed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    DialogResult dr = MessageBox.Show("Are you sure to delete the Teller?", "Confirmation Messagge", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dr == DialogResult.Yes)
                    {
                       
                      
                        Teller_Connetion mycon = new Teller_Connetion();
                        mycon.delete_data($"delete from Teller where Teller='{id}'");
                        MessageBox.Show("Record deleted succesfully ");
                        fill_Teller_Identification();
                    }
                }
            }
            else if (update.Checked)
            {
                ListViewItem si = teller_Identification_LV.SelectedItems[0];
                int.TryParse(si.SubItems[0].Text, out tid);
                name.Text = si.SubItems[1].Text;
                Last_name.Text = si.SubItems[2].Text;
                phone.Text = si.SubItems[4].Text;
                address.Text = si.SubItems[3].Text;

            }
        }
        private decimal collectTotal(int id)
        {
            my_con = new Teller_Connetion();
            decimal totalPak = (decimal)my_con.insert_data1($"select isnull(PakAmount,0) from Teller where Teller_ID='{id}'").ExecuteScalar();
            decimal totalAfg = (decimal)my_con.insert_data1($"select isnull(AfgAmount,0) from Teller where Teller_ID='{id}'").ExecuteScalar();
            decimal totalDol = (decimal)my_con.insert_data1($"select isnull(DolAmount ,0)from Teller where Teller_ID='{id}'").ExecuteScalar();
            if (totalPak != 0 || totalAfg != 0 || totalDol != 0)
            {
                return 1;
            }
            return 0;
        }
       

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            my_con = new Teller_Connetion();
            if (name.Text != "" && int.TryParse(phone.Text, out int ph) && phone.Text.Length >= 10)
            {
                string teller_Phone = phone.Text.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
                my_con.insert_data($"update Teller set Name='{name.Text.Trim()}',Last_Name='{Last_name.Text.Trim()}',Phone='{teller_Phone}',Address=N'{address.Text.Trim()}' where Teller_ID='{tid}'");
                MessageBox.Show("Teller was updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                name.Text = "";
                Last_name.Text = "";

                address.Text = "";

                fill_Teller_Identification();



            }
            else
                MessageBox.Show("Name or phone nomber is incorret", " wrong Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Checkedteller_Click(object sender, EventArgs e)
        {
            if (checkedteller.Checked)
            {
                update.Checked = false;
            }
        }
    }
    public class Teller_Connetion
    {

        public SqlConnection con;
        private SqlCommand com;
        private SqlDataAdapter da;
        private DataTable dt;


        private void create_connection()
        {
            con = new SqlConnection();
            con.ConnectionString = $"Integrated Security=SSPI;Persist Security Info=False;Initial Catalog= Tawheed_Basit; Data Source=DESKTOP-IGE0O3F\\MYSERVER; Max Pool Size=100;";
            com = new SqlCommand();
            com.Connection = con;


        }
        public SqlCommand insert_data1(string command)
        {
            create_connection();
            com.CommandText = command;
            con.Open();
            com.ExecuteNonQuery();

            return com;

        }
        // the follwoing function is used to operate as actual operation as Inserting
        public void insert_data(string command)
        {
            create_connection();
            com.CommandText = command;
            con.Open();
            com.ExecuteNonQuery();
            con.Close();
        }



        public void delete_data(string command)
        {
            create_connection();
            com.CommandText = command;
            con.Open();
            com.ExecuteNonQuery();
            con.Close();
        }

        public int get_last_id(string command)
        {
            create_connection();
            com.CommandText = command;
            con.Open();
            int id = (int)com.ExecuteScalar();

            return id;
        }
        public DataTable select_data(string command)
        {
            create_connection();
            da = new SqlDataAdapter(command, con);
            dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
