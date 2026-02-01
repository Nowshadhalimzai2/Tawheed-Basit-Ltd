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
    public partial class New_Vendor : Form
    {
        Vendor_Connection my_con;
       
        public New_Vendor()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
             
              new_Vendor();
             
              
             fill_Vendor_identification();
           
        }
        private void new_Vendor()
        {
            my_con = new Vendor_Connection();
            string value = phone.Text.Replace(" ","");
            // name,company name and address validation checking!
            if (name.Text != "" && address.Text != "" && cname.Text != "")
            {

                // phone nomber validation checking 
                if (int.TryParse(value, out int ph) && value.Length >= 10)
                {
                    my_con.insert_data($"Insert into Vendor Values('{name.Text}','{cname.Text}','{"0" + ph.ToString()}',N'{address.Text}',0,0,0)");
                    name.Text = "";
                    cname.Text = "";
                    address.Text = "";
                    phone.Text = "";
                }
                else
                {
                    MessageBox.Show("Please enter a valid phone number", "Phone nomber is not correct", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please enter Vendor Info", "Vendor Info is not complete", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
            }
        }
        private void fill_Vendor_identification()
        {
            Vendor_ID_LV.Items.Clear();
           
            my_con = new Vendor_Connection();
            DataTable rows = my_con.select_data("select * from Vendor");
            my_con.con.Close();
            foreach (DataRow r in rows.Rows)
            {
                ListViewItem lvi = new ListViewItem(r["Vend_ID"].ToString());
                lvi.SubItems.Add(r["Name"].ToString());
                lvi.SubItems.Add(r["Company"].ToString());
                lvi.SubItems.Add(r["Phone_No"].ToString());
                lvi.SubItems.Add(r["Address"].ToString());
                Vendor_ID_LV.Items.Add(lvi);
               
            }
           
        }
        private void CheckedUpdation_Click(object sender, EventArgs e)
        {
            if (checkedUpdation.Checked)
            {
                checkdeletion.Checked = false;
                btnupdate.Visible = true;

            }
            else
            {
                btnupdate.Visible = false;
            }
           

        }

        private void Checkdeletion_Click(object sender, EventArgs e)
        {
            if (checkdeletion.Checked)
            {
                checkedUpdation.Checked = false;
                btnupdate.Visible = false;
            }
            else
            {
                checkdeletion.Checked = false;
            }
        }
    
    private void New_Vendor_Load(object sender, EventArgs e)
        {
            fill_Vendor_identification();
        }

        private void Vendor_ID_LV_DoubleClick(object sender, EventArgs e)
        {
            if (checkdeletion.Checked)
            {
                ListViewItem si = Vendor_ID_LV.SelectedItems[0];
                int id;
                int.TryParse(si.SubItems[0].Text, out id);
                if (VendorAcount("Afg",id)!=0 || VendorAcount("Pak",id)!=0 || VendorAcount("Dol",id)!=0)
                {
                    MessageBox.Show("Sorry! the Vendor account is not yet zero. We can't performe deletion ", "Action not performed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   
                }
                else
                {
                    DialogResult dr = MessageBox.Show("Are you sure to delete the Vendor?", "Confirmation Messagge", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dr == DialogResult.Yes)
                    {

                        Vendor_Connection mycon = new Vendor_Connection();
                        mycon.delete_data($"delete from Vendor where Vend_ID='{id}'");
                        MessageBox.Show("Record deleted succesfully ");
                        fill_Vendor_identification();
                    }
                }

            }
            else if (checkedUpdation.Checked)
            {
                ListViewItem si = Vendor_ID_LV.SelectedItems[0];
                name.Text = si.SubItems[1].Text;
                cname.Text = si.SubItems[2].Text;
                phone.Text = si.SubItems[3].Text;
                address.Text = si.SubItems[4].Text;
                int.TryParse(si.SubItems[0].Text, out vid);
              
            }
          


        }
        int vid = 0;
        private decimal VendorAcount(string Cur, int id)
        {
            decimal acc=0;
            my_con = new Vendor_Connection();
            if (Cur == "Afg")
            {
                acc = (decimal)my_con.insert_data1($"select isnull(AfgAmount,0) from Vendor where Vend_ID='{id}'").ExecuteScalar();
            }
            else if (Cur == "Pak")
            {
                acc = (decimal)my_con.insert_data1($"select isnull(PakAmount,0) from Vendor where Vend_ID='{id}'").ExecuteScalar();
            }
            else if (Cur == "Dol")
            {
                acc = (decimal)my_con.insert_data1($"select isnull(DolAmount,0) from Vendor where Vend_ID='{id}'").ExecuteScalar();
            }
            return acc;
        }

        private void Btnupdate_Click(object sender, EventArgs e)
        {
            my_con = new Vendor_Connection();
            string value = phone.Text.Replace(" ", "");

            if (name.Text != "" && address.Text != "" && cname.Text != "")
            {
                if (int.TryParse(value, out int ph) && value.Length >= 10)
                {
                    my_con.update_data($"update Vendor set Name='{name.Text}',Company='{cname.Text}',Phone_No='{"0" + ph}',Address=N'{address.Text}' where Vend_ID='{vid}'");
                    MessageBox.Show("Record updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    fill_Vendor_identification();
                    btnupdate.Visible = false;
                    checkedUpdation.Checked = false;
                    name.Text = "";
                    cname.Text = "";
                    phone.Text = "";
                    address.Text = "";
                }
                else
                {
                    MessageBox.Show("Please enter a valid phone number", "Phone nomber is not correct", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please enter Vendor Info", "Vendor Info is not complete", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
            }
           

         
        }
    }
    public class Vendor_Connection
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
        public void update_data(string command)
        {
            using (SqlConnection con1 = new SqlConnection("Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=Tawheed_Basit;Data Source=DESKTOP-IGE0O3F\\MYSERVER; Max Pool Size=100;"))
            {
                con1.Open();
                using (SqlCommand com = new SqlCommand(command, con1))
                {
                    com.ExecuteNonQuery();
                }
            }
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
        public SqlCommand insert_data1(string command)
        {


            create_connection();
            com.CommandText = command;
            con.Open();
            com.ExecuteNonQuery();

            return com;

        }
    }

      
    }
