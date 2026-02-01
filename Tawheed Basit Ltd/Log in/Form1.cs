using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;
namespace Tawheed_Basit_Ltd
{
    public partial class Form1 : Form
    {
        MyConnection mycon;
        public Form1()
        {
            
            try
            {
                string time = File.ReadAllText("log.txt");             
                DateTime storedtime= DateTime.Parse(time);
                DateTime currentTime = DateTime.Now;
                TimeSpan dif = currentTime - storedtime;
                string val = dif.ToString();
                
                val = (string)val.Remove(val.IndexOf(":")).Remove(val.IndexOf("."));
                
                if (int.Parse(val) < 1)
                { 
                   
                    Main_Form frm = new Main_Form();
                    frm.Show();
                    
                }
            }
            finally
            {
                InitializeComponent();
                this.Hide();
                
            }
        }

        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (!showP.Checked)
                password.UseSystemPasswordChar = true;
            else
                password.UseSystemPasswordChar = false;
        }

        private void TextBox1_Click(object sender, EventArgs e)
        {
            label5.Visible = true;
            label4.Visible = false;
        }

        private void TextBox2_Click(object sender, EventArgs e)
        {
            label5.Visible = false;
            label4.Visible = true;
        }

        private void Button1_Click(object sender, EventArgs e)
        {   mycon = new MyConnection("Tawheed_Basit");
            DataTable dt = mycon.select_data($"select * from User_Login where User_Name='{userName.Text}' and Password='{password.Text}'");

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["User_Name"].ToString() == userName.Text.Trim() && dt.Rows[0]["Password"].ToString() == password.Text.Trim())
                {
                    userName.Text = "";
                    password.Text = "";
                    bool rem = false;
                    if (remember.Checked)
                    {
                        rem = true;
                       
                    }
                    this.Hide();
                    Main_Form frm = new Main_Form(rem);
                    frm.Show();
                }
                else
                {
                    userName.Text = "";
                    password.Text = "";
                    message.Visible = true;
                }
                
                
            }
            else
            {
               
                int createdID = (int)mycon.insert_data1("select isnull(max(User_ID),0) from User_Login ").ExecuteScalar();
                if (createdID == 0)
                {
                    //  Code goes here!
                    
                    DialogResult dr = MessageBox.Show("NO Account is created yet. Do you want to create?", "Empty Account", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    // Confirm user to crearte an account
                    if (dr == DialogResult.Yes)
                    {
                        Log_in.NewAccount frm = new Log_in.NewAccount();
                        frm.Show();
                       
                    }
                   
                }
                else
                {
                    userName.Text = "";
                    password.Text = "";
                    message.Visible = true;
                }
               
            }
          
        }

        private void TextBox2_Enter(object sender, EventArgs e)
        {
            label5.Visible = false;
            label4.Visible = true;
        }

        private void Button1_MouseHover(object sender, EventArgs e)
        {
            button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(28)))), ((int)(((byte)(68)))));
        }

        private void Button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = System.Drawing.Color.White;
        }
    }
}
