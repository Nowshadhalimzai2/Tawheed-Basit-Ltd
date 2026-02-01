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
    public partial class New_Shareholder : Form
    {
        MyConnection my_con;
        ShareH_Connection my_con1;
        int shid;
        public New_Shareholder()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            string Phone = phone.Text.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
            decimal wt, percent;
            DateTime dt;
            DateTime.TryParse(dateTimePicker1.Text, out dt);
            if (decimal.TryParse(wealth.Text, out wt) && decimal.TryParse(pro_per.Text, out percent) && percent <= 100 && percent > 0)
            {
                if (afg_cur.Checked)
                {
                    // updating safe while registering new Shareholder
                    my_con.update_data($"Update Safe set AfgAmount+='{wt}'");
                    //  inserting data to Shareholder table 
                    my_con.insert_data($"insert into Shareholder Values ('{name.Text}','{f_name.Text}','{Phone}','{wt}','0','{percent}','{dt}')");
                }
                else if (dol_cur.Checked)
                {
                    // updating safe while registering new Shareholder
                    my_con.update_data($"Update Safe set DolAmount+='{wt}'");
                    //  inserting data to Shareholder table 
                    my_con.insert_data($"insert into Shareholder Values ('{name.Text}','{f_name.Text}','{Phone}','0','{wt}','{percent}','{dt}')");
                }
                MessageBox.Show("Participant added successfully", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                fill_sh();
                shareH_undo.Enabled = true;
                name.Text = "";
                f_name.Text = String.Empty;
                phone.Text = "";
                wealth.Text = "";
                pro_per.Text = "";
                name.Focus();
            }
            else
            {
                MessageBox.Show("enter a valid Wealth or Percent, please", "Action failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                decimal a;
                if (!decimal.TryParse(wealth.Text, out a))
                    wealth.Focus();
                else if (!decimal.TryParse(pro_per.Text, out a))
                    pro_per.Focus();
            }

        }

        private void New_Shareholder_Load(object sender, EventArgs e)
        {
            fill_sh();
        }
        private void fill_sh()
        {

            Sh_LV.Items.Clear();
            Main_Form frm = new Main_Form();
            my_con1 = new ShareH_Connection();
            DataTable dt = my_con1.select_data("select * from shareholder");
            foreach (DataRow row in dt.Rows)
            {
                ListViewItem lvi = new ListViewItem(row["Name"].ToString());
                lvi.SubItems.Add(row["F_Name"].ToString());
                lvi.SubItems.Add(row["Phone_No"].ToString());
                lvi.SubItems.Add(frm.farmat_value(row["AfgAmount"].ToString()));

                lvi.SubItems.Add(frm.farmat_value(row["DolAmount"].ToString()));
                lvi.SubItems.Add(frm.farmat_value(row["Profit_per"].ToString()));
                lvi.SubItems.Add(row["ShareH_ID"].ToString());
                Sh_LV.Items.Add(lvi);

            }
        }



        private void ShareH_undo_Click(object sender, EventArgs e)
        {
            my_con1 = new ShareH_Connection();

            my_con1.delete_data($"delete from Shareholder where ShareH_ID ='{my_con.get_last_id("Select max(ShareH_ID) from Shareholder ")}'");
            MessageBox.Show("Undone Performed Sccuessfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            shareH_undo.Enabled = false;
            fill_sh();
        }

        private void Sh_LV_DoubleClick(object sender, EventArgs e)
        {
            if (checkdeletion.Checked)
            {
                ListViewItem si = Sh_LV.SelectedItems[0];
                int id;
                int.TryParse(si.SubItems[6].Text, out id);
                if (collectTotal(id) != 0)
                {
                    MessageBox.Show("Sorry! the Shareholders account is not yet zero. We can't performe deletion ", "Action not performed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    DialogResult dr = MessageBox.Show("Are you sure to delete the Teller?", "Confirmation Messagge", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dr == DialogResult.Yes)
                    {
                        string name = si.SubItems[1].Text;
                        string fname = si.SubItems[2].Text;

                        Teller_Connetion mycon = new Teller_Connetion();
                        mycon.delete_data($"delete from Shareholder where ShareH_ID='{id}'");
                        MessageBox.Show("Record deleted succesfully ");
                        fill_sh();
                    }
                }
            }
            else if (update.Checked)
            {

                ListViewItem si = Sh_LV.SelectedItems[0];
                name.Text = si.SubItems[0].Text;
                f_name.Text = si.SubItems[1].Text;
                phone.Text = si.SubItems[2].Text;
                wealth.Text = si.SubItems[3].Text;
                pro_per.Text = si.SubItems[5].Text;

                int.TryParse(si.SubItems[6].Text, out this.shid);

            }
        }

        private decimal collectTotal(int id)
        {
            MyConnection mycon = new MyConnection("Tawheed_Basit");

            decimal wealth = (decimal)mycon.insert_data1($"select isnull(DolAmount,0) from Shareholder where ShareH_ID='{id}'").ExecuteScalar();
            if (wealth == 0)
            {
               return (decimal)mycon.insert_data1($"select isnull(AfgAmount,0) from Shareholder where ShareH_ID='{id}'").ExecuteScalar();
            }
            return wealth;
        }
        private void Update_Click(object sender, EventArgs e)
        {

            if (update.Checked)
            {
                checkdeletion.Checked = false;
                btnUpdate.Visible = true;
            }
            else
            {
                btnUpdate.Visible = false;
            }
        }

        private void Checkdeletion_Click(object sender, EventArgs e)
        {
            update.Checked = false;
            btnUpdate.Visible = false;
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (decimal.TryParse(wealth.Text, out decimal wlth) && decimal.TryParse(pro_per.Text, out decimal percent) && name.Text!="" && f_name.Text!="" && phone.Text!="")
            {

                decimal checkDol = (decimal)my_con.insert_data1($"select isnull(DolAmount,0) from Shareholder where ShareH_ID='{shid}'").ExecuteScalar();
                if (checkDol == 0)
                {
                    decimal afgwealth = (decimal)my_con.insert_data1($"select isnull(AfgAmount,0) from Shareholder where ShareH_ID='{shid}'").ExecuteScalar();
                    // updating Safe while updating shareholder
                    my_con.update_data($"Update Safe set AfgAmount-='{afgwealth}'");
                    my_con.update_data($"update Shareholder set AfgAmount-='{afgwealth}' where ShareH_ID='{shid}'");
                }
                else
                {
                    // updating Safe while updating shareholder
                    my_con.update_data($"Update Safe set DolAmount-='{checkDol}'");
                    my_con.update_data($"update Shareholder set DolAmount-='{checkDol}' where ShareH_ID='{shid}'");
                }

                if (afg_cur.Checked)
                {
                    // updating Shareholder 
                    my_con.update_data($"Update Shareholder set Name='{name.Text}',F_Name='{f_name.Text}',Phone_No='{phone.Text}',AfgAmount='{wlth}',Profit_Per='{percent}' where ShareH_ID='{shid}'");
                    // updating Safe again
                    my_con.update_data($"Update Safe set AfgAmount+='{decimal.Parse(wealth.Text)}'");
                    
                }
                else if (dol_cur.Checked)
                {
                    // updating Shareholder
                    my_con.update_data($"Update Shareholder set Name='{name.Text}',F_Name='{f_name.Text}',Phone_No='{phone.Text}',DolAmount='{wlth}',Profit_Per='{percent}' where ShareH_ID='{shid}'");
                    my_con.update_data($"Update Safe set DolAmount+='{decimal.Parse(wealth.Text)}'");
                   
                }
                name.Text = "";
                f_name.Text = "";
                phone.Text = "";
                wealth.Text = "";
                pro_per.Text = "";
                fill_sh();
                MessageBox.Show("Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please enter a valid data", "Fail", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
            }
            
        }

    }
    public class ShareH_Connection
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
