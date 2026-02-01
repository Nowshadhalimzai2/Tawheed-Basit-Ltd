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
namespace Tawheed_Basit_Ltd.Statistics
{
    public partial class frm_statistics : Form
    {
        MyConnection mycon;
        public frm_statistics()
        {
            InitializeComponent();
        }

        private void Frm_statistics_Load(object sender, EventArgs e)
        {
            mycon = new MyConnection("Tawheed_Basit");
            DataTable dt = mycon.select_data($"select *from Stock where Remain_pro=0 and Calculation=0");
            cmb_pro.DataSource = dt;
            cmb_pro.DisplayMember = "Product_Name";
            cmb_pro.ValueMember = "Product_ID";

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            mycon = new MyConnection("Tawheed_Basit");
            int sold;
            int cmbValue;
          
            // The try block is taken when the combo box is empty so it throws an exception 
            try
            {
                cmbValue = (int)cmb_pro.SelectedValue;
               

                    decimal totalAfg = (decimal)mycon.insert_data1($"Select Coalesce(sum(Total),0) from Sale where Product_ID='{cmbValue}' and Currency='Afg'").ExecuteScalar();
                    decimal totalPak = (decimal)mycon.insert_data1($"Select Coalesce(sum(Total),0) from Sale where Product_ID='{cmbValue}' and Currency='Pak'").ExecuteScalar();
                    decimal totalDol = (decimal)mycon.insert_data1($"Select Coalesce(sum(Total),0) from Sale where Product_ID='{cmbValue}' and Currency='Dol'").ExecuteScalar();
                    decimal pro_price = (decimal)mycon.insert_data1($"Select Purchase from Stock where Product_ID='{cmbValue}'").ExecuteScalar();
                    // the totalExp variable need data to be filled
                    decimal AfgExp = (decimal)mycon.insert_data1($"select coalesce(sum(Amount),0)  from Office_Expenses where Calculation=0 and currency='Afg'").ExecuteScalar();
                    decimal PakExp = (decimal)mycon.insert_data1($"select coalesce(sum(Amount),0)  from Office_Expenses where Calculation=0 and currency='Pak'").ExecuteScalar();
                    decimal DolExp = (decimal)mycon.insert_data1($"select coalesce(sum(Amount),0)  from Office_Expenses where Calculation=0 and currency='Dol'").ExecuteScalar();
                     sold = mycon.get_last_id($"select Quantity from Stock where Product_ID='{cmbValue}'");
                // calculating Profit from different currencies to Afg
                    decimal dolRate;
                    decimal pakRate;
                    decimal profited;
                    //this if satement is for validating the deciaml values from textboxes
                    if (decimal.TryParse(textBox1.Text, out pakRate) && decimal.TryParse(textBox2.Text, out dolRate))
                    {
                        
                         AfgExp += (PakExp / pakRate);
                   
                        AfgExp += (DolExp * dolRate);

                         decimal temp = (totalPak / pakRate);
                         totalAfg += temp;
                        //  MessageBox.Show("Afg with Pak" + totalAfg.ToString());

                        totalAfg += (totalDol * dolRate);
                        decimal total = 0;
                        
                        string cur = (string)mycon.insert_data1($"Select Currency from Stock where Product_ID='{cmbValue}'").ExecuteScalar();                     
                        total = (decimal)mycon.insert_data1($"Select Quantity*Purchase from Stock where Product_ID='{cmbValue}'").ExecuteScalar();
                 
                       
                       if (cur == "Pak")
                        {                        
                            total /= pakRate;
                        }
                        else if (cur == "Dol")
                        {  
                            total *= dolRate;
                        }
                   


                        profited = totalAfg - total - AfgExp;
                   
                    DialogResult dr = MessageBox.Show("Are you sure", "Confirming Box", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dr == DialogResult.Yes)
                        {
                        // ------------------------------marking the office expenses as marked  ---------------------------------------------------------------
                        mycon.update_data($"update Office_Expenses set Calculation=1");
                        // ------------------------------marking the office expenses as marked  ---------------------------------------------------------------
                        mycon.insert_data($"insert into Profit_Analys Values('{cmbValue}','{sold}','{totalAfg}','{profited}','{DateTime.Parse(dateTimePicker1.Text)}','{pakRate}','{dolRate}','{AfgExp}')");
                            printReport(cmb_pro);
                            CalculateProfit();
                            SeeDBtn.Visible = true;
                            button1.Visible = false;
                        // -------- this syntex is used to set 1 to calculation --------
                        mycon.insert_data($"update Stock set Calculation=1 where Product_ID='{cmbValue}'");
                        }
                      
                      
                    }
                    else
                    {
                        MessageBox.Show("Please enter valid data", "No action performed", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                        textBox1.Text = "";
                        textBox2.Text = "";

                    }
               
            }
            catch (Exception)
            {
                MessageBox.Show("There is no Item Selected! \n Please first select an Item!", "Unknown Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmb_pro.Focus();
            }
           
            
        }
        private void CalculateProfit()
        {
            decimal extraProfit = 0;
            mycon = new MyConnection("Tawheed_Basit");
            // Fetching Total Investment AFg Pak Dol
            decimal TotalafgInvestment = (decimal)mycon.insert_data1($"select coalesce(sum(AfgAmount),0) from Shareholder").ExecuteScalar();
           
            decimal TotaldolInvestment = (decimal)mycon.insert_data1($"select coalesce(sum(DolAmount),0) from Shareholder").ExecuteScalar();
     
            // converting total investment into Afg
            TotaldolInvestment *= decimal.Parse(textBox2.Text);
            // summing pak and dol with afg
            decimal TotalInvestment = TotalafgInvestment + TotaldolInvestment;
            //Fetching Profited Amount of a product
            decimal profited = (decimal)mycon.insert_data1($"select Profited from Profit_Analys where Product_ID='{cmb_pro.SelectedValue}'").ExecuteScalar();
            // subtracting the expenses Amount of each product from Profited Amount of that Product
            decimal homeExpenses =(decimal) mycon.insert_data1($"select coalesce(sum(Amount),0) from Home_Expenses where Calculation=0").ExecuteScalar();
            // finding percentage of total Investment
            decimal TotalPercent = (100 * profited) / TotalInvestment;
            DataTable dt = mycon.select_data($"select *from Shareholder");
            foreach(DataRow row in dt.Rows)
            {   
                //  this object is created for Fetching the Investment of each shareholder
             //   Main_Form frm = new Main_Form();
                if (row["Profit_Per"].ToString()=="100.0000")
                {
                    // fetching Each Shareholder Investment
                    decimal sh_Inv = decimal.Parse(row["AfgAmount"].ToString());
                   
                    // finding the amount of profit
                    decimal profit = (sh_Inv * TotalPercent) / 100;
                    
                    // finding Profit according to each shareholder Percentage
                    profit*= decimal.Parse(row["Profit_Per"].ToString()) / 100;
                   
                    // extraProfit is taken for calculating the profit for ourselves from shareholders 
                    decimal sharePercent = (decimal)mycon.insert_data1($"select Profit_Per from Shareholder where ShareH_ID='{row["ShareH_ID"]}'").ExecuteScalar();
                    mycon.insert_data($"insert into ShareHProfit Values('{cmb_pro.SelectedValue}' ,'{row["ShareH_ID"]}','{sh_Inv}','{sharePercent}','{profit}','{DateTime.Parse(dateTimePicker1.Text)}','{homeExpenses}')");
                    // in the follwing query we update each shareholder with their Profited Amount

                    
                    mycon.update_data($"update Shareholder set AfgAmount+='{profit}' where ShareH_ID='{row["ShareH_ID"]}'");

                }
                else
                {
                    decimal wealth =(decimal) mycon.insert_data1($"select isnull(DolAmount,0) from Shareholder where ShareH_ID='{row["ShareH_ID"].ToString()}'").ExecuteScalar();
                    if (wealth==0)
                    {
                        
                        // fetching Each Shareholder Investment
                        decimal sh_Inv =decimal.Parse(row["AfgAmount"].ToString());
                        // finding the amount of profit
                        decimal profit = (sh_Inv * TotalPercent) / 100;
                        // finding Profit according to each shareholder Percentage
                        decimal finalProfit = profit * decimal.Parse(row["Profit_Per"].ToString()) / 100;
                        // calculating profit for ourselves from Shareholders investment
                        extraProfit += profit - finalProfit;
                        decimal sharePercent = (decimal)mycon.insert_data1($"select Profit_Per from Shareholder where ShareH_ID='{row["ShareH_ID"]}'").ExecuteScalar();
                        mycon.insert_data($"insert into ShareHProfit(Product_ID,ShareH_ID,Investment,Percentage,Profit,Date) Values('{cmb_pro.SelectedValue}' ,'{row["ShareH_ID"]}','{sh_Inv}','{sharePercent}','{finalProfit}','{DateTime.Parse(dateTimePicker1.Text)}')");
                        // in the follwing query we update each shareholder with their Profited Amount
                        mycon.update_data($"update Shareholder set AfgAmount+='{finalProfit}' where ShareH_ID='{row["ShareH_ID"]}'");
                    }
                   
                    else
                    {
                        // fetching Each Shareholder Investment
                        decimal sh_Inv = decimal.Parse(row["DolAmount"].ToString());
                        // converting investment into Afghani and  finding the amount of profit 
                        decimal profit = (sh_Inv * decimal.Parse(textBox2.Text) * TotalPercent) / 100;
                        // finding Profit according to each shareholder Percentage
                        decimal finalProfit = profit * decimal.Parse(row["Profit_Per"].ToString()) / 100;
                        // calculating profit for ourselves from Shareholders investment
                        extraProfit += profit - finalProfit;
                        // fetching the Share Percent
                        decimal sharePercent = (decimal)mycon.insert_data1($"select Profit_Per from Shareholder where ShareH_ID='{row["ShareH_ID"]}'").ExecuteScalar();
                        mycon.insert_data($"insert into ShareHProfit (Product_ID,ShareH_ID,Investment,Percentage,Profit,Date)Values('{cmb_pro.SelectedValue}' ,'{row["ShareH_ID"]}','{sh_Inv}','{sharePercent}','{finalProfit}','{DateTime.Parse(dateTimePicker1.Text)}')");
                        // in the follwing query we update each shareholder with their Profited Amount
                        finalProfit /= decimal.Parse(textBox2.Text);
                        mycon.update_data($"update Shareholder set DolAmount+='{finalProfit}' where ShareH_ID='{row["ShareH_ID"]}'");
                    }
                } 
            }
            int MyId = (int)mycon.insert_data1($"select ShareH_ID from Shareholder where Profit_Per='100'").ExecuteScalar();
          
                mycon.insert_data($"update ShareHProfit set Profit+='{extraProfit}' where ShareH_ID='{MyId}'");
            // in the follwing query we update shareholder with their Profited Amount
           
          //  mycon.update_data($"Update ShareHProfit set Home_Exp='{homeExpenses}' where ShareH_ID='{MyId}'");
            extraProfit -= homeExpenses;
            mycon.update_data($"update Shareholder set AfgAmount+='{extraProfit}' where ShareH_ID='{MyId}'");
            // ------------------------------marking the Home expenses as marked  ---------------------------------------------------------------
            mycon.update_data($"update Home_Expenses set Calculation=1");
            // ------------------------------marking the office expenses as marked  ---------------------------------------------------------------
        }

        private void printReport(ComboBox cmb)
        {
            Statistics.rpt_statistics rpt = new rpt_statistics();
            rpt.RecordSelectionFormula = "{ProfitView.Product_ID}=" + cmb.SelectedValue+ " and {ProfitView.Date}=#" + dateTimePicker1.Value.ToString("yyyy-MM-dd") + "#";
            crystalReportViewer1.RefreshReport();
            crystalReportViewer1.ReportSource = rpt;
           
        }

        private void SeeDBtn_Click(object sender, EventArgs e)
        {
            frmSharehProfit frm = new frmSharehProfit(cmb_pro);
            frm.Show();
        }
    }
}
