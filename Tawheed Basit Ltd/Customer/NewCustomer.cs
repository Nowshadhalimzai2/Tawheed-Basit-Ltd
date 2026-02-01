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
    
    public partial class NewCustomer : Form
    {
        Cus_Connection my_coni;
        Cus_Connection my_con;
       
        public NewCustomer()
        {
            InitializeComponent();
           
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            my_coni = new Cus_Connection();
            if(cus_name.Text!="" && cus_phone.Text != "")
            {
                string value = cus_phone.Text.Replace(" ", "");
                if(value[0]=='0' && int.TryParse(value,out int phone) && value.Length>=10)
                {

                    my_coni.insert_data($"insert into Customer Values(N'{cus_name.Text}',N'{cus_lastname.Text}',N'{cus_address.Text}','{"0"+phone.ToString()}',0,0,0)");
                    my_coni.con.Close();
                    MessageBox.Show("Customer Regestered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cus_name.Text = "";
                    cus_lastname.Text = "";
                    cus_address.Text = "";
                    cus_phone.Text = "";
                    fill_Cus_LV();
                }
                else
                {
                    MessageBox.Show("Please enter a valid phone nomber", "Wrong input", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    cus_phone.Text = "07";
                    cus_phone.Focus();
                }
               
                
            }

        }
        private  void fill_Cus_LV()
        {
            cus_LV.Items.Clear();
            my_con = new Cus_Connection();
            DataTable dt =my_con.select_data("select * from Customer");
            my_con.con.Close();
            foreach(DataRow row in dt.Rows)
            {
                ListViewItem lvi = new ListViewItem(row["Cus_ID"].ToString());
                lvi.SubItems.Add(row["Name"].ToString());
                lvi.SubItems.Add(row["Last_Name"].ToString());  
                lvi.SubItems.Add(row["Address"].ToString());
                lvi.SubItems.Add(row["Phone"].ToString());
                cus_LV.Items.Add(lvi);
            }
            my_con.con.Close();
        }

        private void NewCustomer_Load(object sender, EventArgs e)
        {
            fill_Cus_LV();

        }

        private void UpdateCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (update.Checked)
            {
                delete.Checked = false;
                btnupdate.Visible = true;

            }
            else
            {
                btnupdate.Visible = false;
            }
        }
        int cid;
        private void Cus_LV_DoubleClick(object sender, EventArgs e)
        {

            if (delete.Checked)
            {
                my_con = new Cus_Connection();
                ListViewItem si = cus_LV.SelectedItems[0];
                int id;
                int.TryParse(si.SubItems[0].Text,out id);
               decimal afgamo=(decimal) my_con.insert_data1($"select AfgAmount from Customer where Cus_ID='{id}'").ExecuteScalar();
                decimal pakamo = (decimal)my_con.insert_data1($"select PakAmount from Customer where Cus_ID='{id}'").ExecuteScalar();
                decimal dolamo = (decimal)my_con.insert_data1($"select DolAmount from Customer where Cus_ID='{id}'").ExecuteScalar();
                if (afgamo!=0 || pakamo!=0 || dolamo!=0)
                {
                    MessageBox.Show("Sorry! the customer's account is not zero. We can't performe deletion ", "Action not performed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    DialogResult dr = MessageBox.Show("Are you sure to delete the customer?", "Confirmation Messagge", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dr == DialogResult.Yes)
                    {
                        Cus_Connection mycon = new Cus_Connection();
                        mycon.delete_data($"delete from Customer where Cus_ID='{id}'");
                        MessageBox.Show("Record deleted succesfully ");
                        fill_Cus_LV();
                    }
                }
            }
            else if (update.Checked)
            {
                ListViewItem si = cus_LV.SelectedItems[0];
                int.TryParse(si.SubItems[0].Text, out cid);
                cus_name.Text = si.SubItems[1].Text;
                cus_lastname.Text = si.SubItems[2].Text;
                cus_address.Text = si.SubItems[3].Text;
                cus_phone.Text = si.SubItems[4].Text;
            }
        }

        private void RefreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fill_Cus_LV();
            cus_phone.Text = "07";
            cus_name.Text = "";
            cus_lastname.Text = "";
            cus_address.Text = "";
            cus_name.Focus();
        }

        private void Btnupdate_Click(object sender, EventArgs e)
        {
            my_coni = new Cus_Connection();
            if (cus_name.Text != "" && cus_phone.Text != "")
            {
                string value = cus_phone.Text.Replace(" ", "");
                if (value[0] == '0' && value.Length >= 10)
                {

                    my_coni.insert_data($"update Customer set Name='{cus_name.Text}',Last_Name='{cus_lastname.Text}',Address=N'{cus_address.Text}',Phone='{"0" + value}' where Cus_ID='{cid}'");
                    my_coni.con.Close();
                    MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cus_name.Text = "";
                    cus_lastname.Text = "";
                    cus_address.Text = "";
                    cus_phone.Text = "";
                    fill_Cus_LV();
                }
                else
                {
                    MessageBox.Show("Please enter a valid phone number", "Wrong input", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    cus_phone.Text = "07";
                    cus_phone.Focus();
                }


            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (delete.Checked)
            {
                update.Checked = false;
                btnupdate.Visible = false;
            }
            
        }
    }
}
public class Cus_Connection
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
    // the follwoing function is used to operate as actual operation as Inserting
    public void insert_data(string command)
    {
        create_connection();
        com.CommandText = command;
        con.Open();
        com.ExecuteNonQuery();
        con.Close();
    }
    public SqlCommand insert_data1(string command)
    {
        create_connection();
        com.CommandText = command;
        con.Open();
        com.ExecuteNonQuery();

        return com;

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


