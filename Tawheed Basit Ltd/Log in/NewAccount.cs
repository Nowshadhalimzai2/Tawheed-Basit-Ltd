using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tawheed_Basit_Ltd.Log_in
{
    public partial class NewAccount : Form
    {
        public NewAccount()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            MyConnection mycon = new MyConnection("Tawheed_Basit");
            // checking boxes 
            if(userNameBox.Text!="" && passwordBox.Text!="" && confirmBox.Text != "")
            {
                // checking password Length
                if(passwordBox.TextLength<6 || passwordBox.TextLength > 16)
                {
                    errorMessage.Visible = true;
                }
                else
                {
                    errorMessage.Visible = false;
                    // checking Confrimation of Password
                    if (passwordBox.Text == confirmBox.Text)
                    {
                        confirmMessage.Visible = false;
                        mycon.insert_data($"insert into User_Login Values(1,'{userNameBox.Text}','{passwordBox.Text}')");
                        MessageBox.Show("Account Created Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                        this.Close();
                    }
                    else
                    {
                        confirmMessage.Visible = true;
                    }
                }
            }
            else
            {
                MessageBox.Show("Enter username or password or Confirm password", "Empty Entry", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void ShowP_CheckedChanged(object sender, EventArgs e)
        {
            if (showP.Checked)
            {
                passwordBox.UseSystemPasswordChar = false;
            }
            else
                passwordBox.UseSystemPasswordChar = true;
        }
    }
}
