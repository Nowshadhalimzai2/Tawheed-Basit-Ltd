using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
namespace Tawheed_Basit_Ltd
{
    public partial class Main_Form : Form
    {
        private int billID;
        Notification ntf;
        bool remember;
        private MyConnection my_con;

        public Main_Form(bool remember=false)
        {
            InitializeComponent();
            this.remember = remember;
          
            my_con = new MyConnection("Tawheed_Basit");
            // 
            if (checkSafeforRow() == 0)
            {
                my_con.insert_data("insert into Safe Values (0,0,0)");
            }
        }


        private decimal GetTeller(string cur)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (cur == "Afg")
            {
                return (decimal)my_con.insert_data1($"select isnull(sum(AfgAmount),0) from Teller").ExecuteScalar();
            }
            else if (cur == "Pak")
            {
                return (decimal)my_con.insert_data1($"select isnull(sum(PakAmount),0) from Teller").ExecuteScalar();

            }
            else
            {
                return (decimal)my_con.insert_data1($"select isnull(sum(DolAmount),0) from Teller").ExecuteScalar();

            }

        }
        private decimal GetVendor(string cur)
        {
            my_con = new MyConnection("Tawheed_Basit");

            if (cur == "Afg")
            {
                return (decimal)my_con.insert_data1($"select coalesce( sum(AfgAmount),0) from Vendor").ExecuteScalar();
            }
            else if (cur == "Pak")
            {
                return (decimal)my_con.insert_data1($"select coalesce( sum(PakAmount),0) from Vendor").ExecuteScalar();
            }
            else
            {
                return (decimal)my_con.insert_data1($"select coalesce( sum(DolAmount),0) from Vendor").ExecuteScalar();
            }

        }
        private decimal GetProductAmount(string cur)
        {
            my_con = new MyConnection("Tawheed_Basit");

            if (cur == "Afg")
            {
                return (decimal)my_con.insert_data1($"select coalesce( sum(Remain_Pro*Purchase),0) from Stock where Currency='Afg'").ExecuteScalar();
            }
            else if (cur == "Pak")
            {
                return (decimal)my_con.insert_data1($"select coalesce( sum(Remain_Pro*Purchase),0) from Stock where Currency='Pak'").ExecuteScalar();
            }
            else
            {
                return (decimal)my_con.insert_data1($"select coalesce( sum(Remain_Pro*Purchase),0) from Stock where Currency='Dol'").ExecuteScalar();
            }

        }
        public decimal GetCustomer(string Cid, string cur)
        {
            return Get_total("Sale", "unpaid", "Cus_ID", Cid, cur) - Get_total("Cus_Payment", "Amount", "Cus_ID", Cid, cur);
        }
        public decimal GetShareholder(string Shid, string cur)
        {
            return Get_total("Shareholder", "Wealth", "ShareH_ID", Shid, cur) - Get_total("Withdrawing", "Amount", "ShareH_ID", Shid, cur) + Get_total("Adding", "Amount", "ShareH_ID", Shid, cur);
        }
        private decimal GetOffice(string cur)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (cur == "Afg")
                return (decimal)my_con.insert_data1($"select isnull(AfgAmount,0) from Safe where ID=1").ExecuteScalar();
            else if (cur == "Pak")
                return (decimal)my_con.insert_data1($"select isnull(PakAmount,0) from Safe where ID=1").ExecuteScalar();
            else
                return (decimal)my_con.insert_data1($"select isnull(DolAmount,0) from Safe where ID=1").ExecuteScalar();

        }

        private decimal GetProfited()
        {
            // is used for calculating all the profited amount
            my_con = new MyConnection("Tawheed_Basit");
            return (decimal)my_con.insert_data1($"select coalesce(sum(Profited),0) from Profit_Analys").ExecuteScalar();
        }
        private void ShowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DateTime datenow = DateTime.Now;
            int day = datenow.Day;
            int month = datenow.Month;
            int year = datenow.Year;
            DateTime nd = new DateTime(year, month, day);

        }


        // the following function is used to get total of the whole table of specified currecy type not for a single person
        private decimal Get_direct_total(string table, string sumOf, string cur = "")
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (cur.Length == 3)
            {
                //MessageBox.Show("Office");
                return (decimal)my_con.insert_data1($"select Coalesce(sum({sumOf}),0) from {table} where Currency='{cur}'").ExecuteScalar();
            }
            else
            {
                return (decimal)my_con.insert_data1($"select Coalesce(sum({sumOf}),0) from {table}").ExecuteScalar();
            }
        }
        private decimal Get_total(string table, string sumOf, string id_col, string id, string cur = "", string from = "", string to = "")
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (cur.Length == 3)
            {
                //MessageBox.Show("Office");
                return (decimal)my_con.insert_data1($"select Coalesce(sum({sumOf}),0) from {table} where {id_col} ='{id}' and Currency='{cur}'").ExecuteScalar();
            }
            else if (from.Length == 3)
            {
                // MessageBox.Show("Exchnage from");
                return (decimal)my_con.insert_data1($"select Coalesce(sum({sumOf}),0) from Exchange where Teller_ID ='{id}' and [From]='{from}'").ExecuteScalar();
            }
            else if (to.Length == 3)
            {
                //MessageBox.Show("exchange to");
                return (decimal)my_con.insert_data1($"select Coalesce(sum(Total),0) from Exchange where Teller_ID ='{id}' and [To]='{to}'").ExecuteScalar();
            }
            else
            {
                //MessageBox.Show("teller or vendor");

                return (decimal)my_con.insert_data1($"select Coalesce(sum({sumOf}),0) from {table} where {id_col} ='{id}'").ExecuteScalar();
            }
        }

        // this is used to get the total amount which is added to teller
        private decimal Get_total_from_cusPay(string table, string sumOf, string id_col, string id, string cur = "")
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (cur.Length == 3)
            {
                //MessageBox.Show("Office");
                return (decimal)my_con.insert_data1($"select Coalesce(sum({sumOf}),0) from {table} where {id_col} ='{id}' and Currency='{cur}' and distination ='Teller'").ExecuteScalar();
            }
            else
            {
                //MessageBox.Show("teller or vendor");

                return (decimal)my_con.insert_data1($"select Coalesce(sum({sumOf}),0) from {table} where {id_col} ='{id}' and distination ='Teller'").ExecuteScalar();
            }
        }
        private void Button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"{Name_txt.Text}");
        }
    
        private void UpdateStockToolStripMenuItem_Click(object sender, EventArgs e)
        {
           

        }



        private void NewTellerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewTeller frm = new NewTeller();
            frm.ShowDialog();
        }

        private void NewCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewCustomer frm = new NewCustomer();
            frm.ShowDialog();

        }

        private void NewVendorToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            New_Vendor frm = new New_Vendor();
            frm.ShowDialog();
        }





        private void NewShareholderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            New_Shareholder frm = new New_Shareholder();
            frm.ShowDialog();

        }


        private void Button5_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");

            DateTime dtvalue = DateTime.Parse(TC_date.Text);
            if (TCAmount.Text != "" && double.TryParse(TCAmount.Text, out double a) && a!=0)
            {
                decimal FinalAmount = decimal.Parse(TCAmount.Text);
                
                if (afg_cur.Checked)
                {
                    if (getDec("Safe", "AfgAmount", "ID", 1) >= FinalAmount)
                    {
                        try
                        {
                            // updating safe while get Charging amount to Teller 
                            my_con.update_data($"Update Safe set AfgAmount-='{a}'");
                            // Updating teller 
                            my_con.update_data($"update Teller set AfgAmount+='{a}' where Teller_ID='{teller_cmb.SelectedValue}'");
                            my_con.insert_data($"insert into teller_afg_charging Values('{teller_cmb.SelectedValue}','{FinalAmount}','{dtvalue}','Afg')");
                            MessageBox.Show("Action Performed", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            my_con.con.Close();
                            TCAmount.Text = "";
                            teller_recent_record();
                            Financial_Info();

                            TC_undo.Enabled = true;
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("There is no Teller selected!", "No Teller", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                        }
                    }
                    else
                        MessageBox.Show("There is no enougn Afg amount in Safe", "NO Cash", MessageBoxButtons.RetryCancel, MessageBoxIcon.Hand);
                 
                } 
                  
                else if (pak_cur.Checked)
                {
                    if (getDec("Safe", "PakAmount", "ID", 1) >= FinalAmount)
                    {

                        try
                        {
                            // updating safe while get Charging amount to Teller 
                            my_con.update_data($"Update Safe set PakAmount-='{a}'");
                            // Updating teller 
                            my_con.update_data($"update Teller set PakAmount+='{a}' where Teller_ID='{teller_cmb.SelectedValue}'");
                            my_con.insert_data($"insert into teller_afg_charging Values('{teller_cmb.SelectedValue}','{FinalAmount}','{dtvalue}','Pak')");
                            MessageBox.Show("Action Performed", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            my_con.con.Close();
                            TCAmount.Text = "";
                            teller_recent_record();
                            Financial_Info();

                            TC_undo.Enabled = true;
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("There is no Teller selected!", "No Teller", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                        }
                    }
                    else
                        MessageBox.Show("There is no enougn Pak amount in Safe", "NO Cash", MessageBoxButtons.RetryCancel, MessageBoxIcon.Hand);
                }
                else if (dol_cur.Checked)
                {
                    if (getDec("Safe", "DolAmount", "ID", 1) >= FinalAmount)
                    {
                        try
                        {
                            // updating safe while get Charging amount to Teller 
                            my_con.update_data($"Update Safe set DolAmount-='{a}'");
                            // Updating teller 
                            my_con.update_data($"update Teller set DolAmount+='{a}' where Teller_ID='{teller_cmb.SelectedValue}'");
                            my_con.insert_data($"insert into teller_afg_charging Values('{teller_cmb.SelectedValue}','{FinalAmount}','{dtvalue}','Dol')");
                            MessageBox.Show("Action Performed", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            my_con.con.Close();
                            TCAmount.Text = "";
                            teller_recent_record();
                            Financial_Info();

                            TC_undo.Enabled = true;
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("There is no Teller selected!", "No Teller", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                        }
                    }
                    else
                        MessageBox.Show("There is no enougn Dol amount in Safe", "NO Cash", MessageBoxButtons.RetryCancel, MessageBoxIcon.Hand);
                }

            }
            else
                MessageBox.Show("Please enter a valid value to Amount Box", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }


      
        // ==============================================================================================================================================================
        // ===========================================================   Dark Theme Secations   =========================================================================
        // ==============================================================================================================================================================
      
      
        // ==============================================================================================================================================================
        // ==============================================================================================================================================================
        // ==============================================================================================================================================================

        private void fill_sale_combo()
        {
            my_con = new MyConnection("Tawheed_Basit");
            // the aviPro is used to check whether we have Product in stock that hasn't soldt totaly
            int aviPro = my_con.get_last_id($"select isnull(min(Product_ID),0) from Stock where Remain_Pro!=0");
            if (aviPro != 0)
            {
                DataTable dt = my_con.select_data($"select * from Stock where Remain_Pro!=0");
                cmb_pro1.DataSource = dt;
                cmb_pro1.DisplayMember = "Product_Name";
                cmb_pro1.ValueMember = "Product_ID";

            }
        }
        private void Main_Form_Load(object sender, EventArgs e)
        {
            ntf = new Notification();
            my_con = new MyConnection("Tawheed_Basit");
            fill_cash_of_Products();
            Fill_CusPayLV();
            ntf.fill_Note_LV();
            fill_combo(teller_cmb, "Teller", "Name", "Teller_Id");
            fill_combo(cmb_vendor, "Vendor", "Name", "Vend_ID");
            teller_recent_record();
            fill_combo(cmb_teller, "Teller", "Name", "teller_ID");
            fill_combo(cmb_ExTeller, "Teller", "Name", "teller_ID");
            fill_vendor_R_LV();
            fill_combo(cmb_pvendor, "Vendor", "Name", "Vend_ID");
            fill_Stock();
            fill_combo(ProName_txt, "Stock", "Product_Name", "Product_ID");
            fill_combo(cmb_customer, "Customer", "Name", "Cus_ID");
             billID = my_con.get_last_id($"select isnull(max(Bill_ID),0)+1 from Bill_Table");
            sale_Id.Text = billID.ToString();
            fill_combo(cmb_cus, "Customer", "Name", "Cus_ID");
            fill_sale_combo();
           
            int id = my_con.get_last_id($"Select isnull(min(Product_ID),0) from stock where Remain_pro is not null and Remain_pro!='0'");

            if (id == 0)
            {
                stock_qty.Text = " Stock is empty!";
            }
            else
            {


                stock_qty.Text = my_con.get_last_id($"Select Remain_Pro from stock where Product_ID='{id}'").ToString();
            }

            Name_txt.Text = cmb_cus.Text;
            fill_sale_LV();
            fill_stock_Boxes();

            fill_combo(cmb_Office, "Teller", "Name", "Teller_ID");

            fill_HE_LV();
            fill_OE_LV();
            OE_month.Text = get_month_name();
            HE_month.Text = get_month_name();
            OE_month_expenses.Text = farmat_value(get_month_expenses("Office_Expenses", "Afg", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
            HE_month_expenses.Text = farmat_value(get_month_expenses("Home_Expenses", "Afg", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
            fill_combo(cmb_share, "Shareholder", "Name", "ShareH_ID");
            my_con.con.Close();
            fill_shareH_LV();
            Financial_Info();
            GetDateDif();

        }

        private void Get_Total_Investment()
        {

            my_con = new MyConnection("Tawheed_Basit");
            decimal afg = (decimal)my_con.insert_data1("select coalesce(sum(AfgAmount),0) from Shareholder ").ExecuteScalar();
            decimal dol = (decimal)my_con.insert_data1("select coalesce(sum(DolAmount),0) from Shareholder ").ExecuteScalar();
            afg_TI.Text = farmat_value(afg.ToString());
            dol_TI.Text = farmat_value(dol.ToString());
        }
        private void Cash_With_Tellers()
        {

            afg_CWT.Text = farmat_value(GetTeller("Afg").ToString());
            pak_CWT.Text = farmat_value(GetTeller("Pak").ToString());
            dol_CWT.Text = farmat_value(GetTeller("Dol").ToString());
        }
        private void Loans()
        {
            afg_loans.Text = farmat_value(GetLoans("Afg").ToString());
            pak_loans.Text = farmat_value(GetLoans("Pak").ToString());
            dol_loans.Text = farmat_value(GetLoans("Dol").ToString());
        }
        private decimal GetLoans(string cur)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (cur == "Afg")
            {
                return (decimal)my_con.insert_data1($"select coalesce(sum(AfgAmount),0) from Customer").ExecuteScalar();
            }
            else if (cur == "Pak")
            {
                return (decimal)my_con.insert_data1($"select coalesce(sum(PakAmount),0) from Customer").ExecuteScalar();
            }
            else
            {
                return (decimal)my_con.insert_data1($"select coalesce(sum(DolAmount),0) from Customer").ExecuteScalar();
            }
        }
        private void Cash_in_Safe()
        {
            afg_CIS.Text = farmat_value(GetOffice("Afg").ToString());
            pak_CIS.Text = farmat_value(GetOffice("Pak").ToString());
            dol_CIS.Text = farmat_value(GetOffice("Dol").ToString());
        }
        private void Cash_with_Vendors()
        {
            pak_CWV.Text = farmat_value(GetVendor("Pak").ToString());
            AFG_CWV.Text = farmat_value(GetVendor("Afg").ToString());
            DOL_CWV.Text = farmat_value(GetVendor("Dol").ToString());
        }
        private void Financial_Info()
        {
            Cash_with_Vendors();
            Get_Total_Investment();
            Cash_With_Tellers();
            Cash_in_Safe();
            Loans();
            fill_cash_of_Products();
        }

     
        private string get_month_name()
        {
            my_con = new MyConnection("Tawheed_Basit");
            return (string)my_con.insert_data1("select Datename(MM,GetDate())").ExecuteScalar();
        }
        private decimal get_month_expenses(string table, string cur, int year, int month, int day)
        {
            my_con = new MyConnection("Tawheed_Basit");
            return (decimal)my_con.insert_data1($"select coalesce(sum(Amount),0) from {table} where currency='{cur}' and date between '{year}-{month}-01' and '{year}-{month}-{day}'").ExecuteScalar();
        }
        private int get_exact_date(string date_type)
        {
            my_con = new MyConnection("Tawheed_Basit");
            return (int)my_con.insert_data1($"select {date_type}(getDate())").ExecuteScalar();
        }


        private decimal get_total_payment(string cus_id, string cur)
        {
            my_con = new MyConnection("Tawheed_Basit");
            SqlCommand com = my_con.insert_data1($"select Coalesce(sum(Amount),0) from Cus_Payment where Cus_ID='{cus_id}' and Currency='{cur}'");
            return (decimal)com.ExecuteScalar();
        }

        //=====================================================

        private decimal get_balance_byName(string table, string name, string cur)
        {
            my_con = new MyConnection("Tawheed_Basit");
            SqlCommand com = my_con.insert_data1($"select coalesce(sum(Unpaid),0) from {table} where Cus_ID='{name}' and Currency='{cur}'");
            decimal total = (Decimal)com.ExecuteScalar();
            return total;
        }
        private void fill_Stock()
        {
            Stock_LV.Items.Clear();
            my_con = new MyConnection("Tawheed_Basit");
            DataTable dt = my_con.select_data("select * from Stock where Remain_Pro !=0");
            foreach (DataRow row in dt.Rows)
            {
                ListViewItem lvi = new ListViewItem(row["Product_Name"].ToString());
                lvi.SubItems.Add(row["Quantity"].ToString());
                lvi.SubItems.Add(farmat_value(row["Purchase"].ToString()));

                lvi.SubItems.Add(row["Stock"].ToString());
                lvi.SubItems.Add(row["Remain_Pro"].ToString());
                lvi.SubItems.Add(row["Pro_Reg_No"].ToString());
              
                lvi.SubItems.Add(row["Currency"].ToString());
                Stock_LV.Items.Add(lvi);
            }
            // the sale_ID is a field in Sale Tab that shows the next Bill no
            try
            {
                int qty = my_con.get_last_id($"select Quantity from Stock where Product_ID='{cmb_pro1.SelectedValue}'");
                int rmp = my_con.get_last_id($"select Remain_Pro from Stock where Product_ID='{cmb_pro1.SelectedValue}'");
                int percent = (100 * rmp) / qty;
                stock_qty.Text = rmp.ToString();
                progressBar1.Value = percent;
            }
            catch (Exception)
            {
                int min_pid = my_con.get_last_id($"select isnull(Min(Product_ID),0) from Stock where Calculation='0'");
                if (min_pid != 0)
                {
                    int qty = my_con.get_last_id($"select Quantity from Stock where Product_ID='{min_pid}'");
                    int rmp = my_con.get_last_id($"select Remain_Pro from Stock where Product_ID='{min_pid}'");
                    int percent = (100 * rmp) / qty;
                    stock_qty.Text = rmp.ToString();
                    progressBar1.Value = percent;
                }
                else
                    progressBar1.Value = 0;
            }
        }
        private void fill_vendor_R_LV()
        {
            Vendor_R_LV.Items.Clear();
            my_con = new MyConnection("Tawheed_Basit");
            DataTable dt = my_con.select_data("select*from Vendor");
            foreach (DataRow row in dt.Rows)
            {
                ListViewItem lvi = new ListViewItem(row["Name"].ToString());
                lvi.SubItems.Add(row["Company"].ToString());
                lvi.SubItems.Add(farmat_value(row["AfgAmount"].ToString()).ToString());
                lvi.SubItems.Add(farmat_value(row["PakAmount"].ToString()).ToString());
                lvi.SubItems.Add(farmat_value(row["DolAmount"].ToString()).ToString());

                Vendor_R_LV.Items.Add(lvi);
            }
            my_con.con.Close();
        }

        public void teller_recent_record()
        {
            Teller_Recent_LV.Items.Clear();
            my_con = new MyConnection("Tawheed_Basit");
            DataTable dt = my_con.select_data("select* from Teller");

            foreach (DataRow row in dt.Rows)
            {
                ListViewItem lvi = new ListViewItem(row["Name"].ToString());

                lvi.SubItems.Add(row["Last_Name"].ToString());

                lvi.SubItems.Add(farmat_value(row["AfgAmount"].ToString()));
                lvi.SubItems.Add(farmat_value(row["PakAmount"].ToString()));
                lvi.SubItems.Add(farmat_value(row["DolAmount"].ToString()));
                Teller_Recent_LV.Items.Add(lvi);

            }
            my_con.con.Close();
        }



        public void fill_combo(ComboBox cmb, string table, string dMember, string vMember)
        {
            my_con = new MyConnection("Tawheed_Basit");
            DataTable dt = my_con.select_data($"select * from {table}");

            cmb.DataSource = dt;
            cmb.DisplayMember = dMember;
            cmb.ValueMember = vMember;


        }

        public string farmat_value(string value)
        {
            double.TryParse(value, out double x);
            string y = $"{x:0.0}";
            return y;
        }
        public int update_stock_for_sale(string pro_id, string quantity)
        {
            my_con = new MyConnection("Tawheed_Basit");
            int rem = my_con.get_last_id($"select Remain_Pro from Stock where Product_ID={pro_id}");
            // this if is used  to check wether there is enough remain product i stock or not. if not then it return Zero
            if (rem < Convert.ToInt32(quantity))
            {
                return 0;
            }


            return 1;
        }

       

        private void Button1_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (sale_price.Text != "" && sale_quantity.Text != "")
            {
                // the following if statement is for confirming the values of textboxes if it is valid or not;
                if (int.TryParse(sale_quantity.Text, out int a) && decimal.TryParse(sale_price.Text, out decimal c) && decimal.TryParse(advance.Text, out decimal b)&& a!=0 && c!=0)
                {

                    //-------------------------------------in case the customer name has changed, the bill should be also changed accordingly --------------------------------------------------------------
                    int sid1 = my_con.get_last_id($"select isnull(max(Sale_ID),0) from Sale");
                    if (sid1 != 0 && btnPrint.Visible)
                    {
                        int cid = my_con.get_last_id($"select isnull(Cus_ID,0) from Sale where Sale_ID='{sid1}'");
                        if (cid == 0)
                        {
                           string name= getStr("Sale", "Name", "Sale_ID", sid1);
                            if (name != Name_txt.Text.Trim())
                            {
                                billID = my_con.get_last_id($"select isnull(max(Bill_ID),0)+1 from Bill_Table");
                                sale_Id.Text = billID.ToString();
                                MessageBox.Show("New bill of Random");
                            }
                        }
                        else if (cid != Convert.ToInt32(cmb_cus.SelectedValue))
                        {
                            billID = my_con.get_last_id($"select isnull(max(Bill_ID),0)+1 from Bill_Table");
                            sale_Id.Text = billID.ToString();
                            MessageBox.Show("New bill of customer");
                        }
                    }
                       
                    
                    //---------------------------------------------------------------------------------------------------
                    decimal total = a * c;
                    decimal unpaid = total - decimal.Parse(advance.Text);
                    int checkStock;
                    try
                    {
                        checkStock = update_stock_for_sale(cmb_pro1.SelectedValue.ToString(), sale_quantity.Text);
                    }
                    catch (Exception)
                    {
                        checkStock = 0;
                    }
                    // if check stock retrun zero value it means there is no more product availible in stock;
                    if (checkStock == 0)
                    {
                        MessageBox.Show("There is no enough Product in stock");
                        sale_total.Text = "";
                    }
                    else
                    {     
                        stock_qty.Text = my_con.get_last_id($"Select Remain_Pro from stock where Product_ID={cmb_pro1.SelectedValue}").ToString();
                        // the following if block taken for whether the customer is registered or not. if so, the block is working for
                        if (checkBox1.Checked)
                        {
                            my_con.update_data($"update Stock set Remain_Pro-='{sale_quantity.Text}' where Product_ID='{cmb_pro1.SelectedValue}'");
                            my_con.con.Close();
                            DialogResult dr = MessageBox.Show("Do you want to print Slip?", "Choices", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                            // this dialog Result is taken for confirming if slip printed or not or cancel
                            if (dr == DialogResult.No || dr == DialogResult.Yes)
                            {
                                if (sale_afg_cur.Checked)
                                {
                                    my_con.update_data($"Update Safe set AfgAmount+='{decimal.Parse(advance.Text)}'");
                                    my_con.update_data($"update Customer set AfgAmount+='{unpaid}' where Cus_ID='{cmb_cus.SelectedValue}'");
                                    my_con.insert_data($"insert into Sale (Cus_ID,Product_ID,Quantity,Currency,Price,Paid,Unpaid,Total,[Date]) Values('{cmb_cus.SelectedValue}','{cmb_pro1.SelectedValue}','{sale_quantity.Text}','Afg','{decimal.Parse(sale_price.Text)}','{decimal.Parse(advance.Text)}','{unpaid}','{total}','{DateTime.Parse(sale_date.Text)}')");
                                    
                                }
                                else if (sale_pak_cur.Checked)
                                {
                                    my_con.update_data($"Update Safe set PakAmount+='{decimal.Parse(advance.Text)}'");
                                    my_con.update_data($"update Customer set PakAmount+='{unpaid}' where Cus_ID='{cmb_cus.SelectedValue}'");
                                    my_con.insert_data($"insert into Sale  (Cus_ID,Product_ID,Quantity,Currency,Price,Paid,Unpaid,Total,[Date]) Values('{cmb_cus.SelectedValue}','{cmb_pro1.SelectedValue}','{sale_quantity.Text}','Pak','{decimal.Parse(sale_price.Text)}','{decimal.Parse(advance.Text)}','{unpaid}','{total}','{DateTime.Parse(sale_date.Text)}')");

                                }
                                else if (sale_dol_cur.Checked)
                                {
                                    my_con.update_data($"Update Safe set DolAmount+='{decimal.Parse(advance.Text)}'");
                                    my_con.update_data($"update Customer set DolAmount+='{unpaid}' where Cus_ID='{cmb_cus.SelectedValue}'");
                                    my_con.insert_data($"insert into Sale  (Cus_ID,Product_ID,Quantity,Currency,Price,Paid,Unpaid,Total,[Date]) Values('{cmb_cus.SelectedValue}','{cmb_pro1.SelectedValue}','{sale_quantity.Text}','Dol','{decimal.Parse(sale_price.Text)}','{decimal.Parse(advance.Text)}','{unpaid}','{total}','{DateTime.Parse(sale_date.Text)}')");

                                }
                                //==================================== Code for inserting data into Bill Table ====================================================================================
                               int sid= my_con.get_last_id($"select isnull(max(Sale_ID),0) from Sale");
                                my_con.insert_data($"insert into Bill_Table Values('{sid}','{billID}')");
                                //======================================================================================================================================================
                                btnPrint.Visible = true;
                                sale_price.Text = "";
                                Fill_CusPayLV();
                                sale_quantity.Text = "";
                                sale_total.Text = "";
                                sale_balance.Text = "";
                                advance.Text = "";
                                fill_cash_of_Products();
                                if (dr == DialogResult.Yes)
                                {

                                    frm_slip_rpt frm = new frm_slip_rpt();
                                    frm.ShowDialog();

                                }
                            }



                        }
                        // the following else block is uesd to insert data into sale about the  customer is not registered
                        else
                        {

                            // the current if block is used to when an unregistered customer want to laon some product, not to alowed them
                            if (total == decimal.Parse(advance.Text))
                            {
                                // this dialog Result is taken for confirming if slip printed or not or cancel
                                DialogResult dr = MessageBox.Show("Do you want to print Slip?", "Choices", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                                if (dr == DialogResult.No || dr == DialogResult.Yes)
                                {
                                    my_con.update_data($"update Stock set Remain_Pro-='{sale_quantity.Text}' where Product_ID='{cmb_pro1.SelectedValue}'");
                                    my_con.con.Close();
                                    if (sale_afg_cur.Checked)
                                    {
                                        my_con.update_data($"Update Safe set AfgAmount+='{decimal.Parse(advance.Text)}'");
                                        my_con.insert_data($"insert into Sale (Name,Product_ID,Quantity,Currency,Price,Paid,Unpaid,Total,[Date]) Values('{Name_txt.Text}','{cmb_pro1.SelectedValue}','{sale_quantity.Text}','Afg','{decimal.Parse(sale_price.Text)}','{decimal.Parse(advance.Text)}','{unpaid}','{total}','{DateTime.Parse(sale_date.Text)}')");

                                    }
                                    else if (sale_pak_cur.Checked)
                                    {
                                        my_con.update_data($"Update Safe set PakAmount+='{decimal.Parse(advance.Text)}'");
                                        my_con.insert_data($"insert into Sale  (Name,Product_ID,Quantity,Currency,Price,Paid,Unpaid,Total,[Date]) Values('{Name_txt.Text}','{cmb_pro1.SelectedValue}','{sale_quantity.Text}','Pak','{decimal.Parse(sale_price.Text)}','{decimal.Parse(advance.Text)}','{unpaid}','{total}','{DateTime.Parse(sale_date.Text)}')");

                                    }
                                    else if (sale_dol_cur.Checked)
                                    {
                                        my_con.update_data($"Update Safe set DolAmount+='{decimal.Parse(advance.Text)}'");
                                        my_con.insert_data($"insert into Sale  (Name,Product_ID,Quantity,Currency,Price,Paid,Unpaid,Total,[Date]) Values('{Name_txt.Text}','{cmb_pro1.SelectedValue}','{sale_quantity.Text}','Dol','{decimal.Parse(sale_price.Text)}','{decimal.Parse(advance.Text)}','{unpaid}','{total}','{DateTime.Parse(sale_date.Text)}')");

                                    }
                                    //==================================== Code for inserting data into Bill Table ====================================================================================
                                    int sid=my_con.get_last_id($"select max(Sale_ID) from Sale");
                                    my_con.insert_data($"insert into Bill_Table Values('{sid}','{billID}')");
                                    //======================================================================================================================================================
                                    btnPrint.Visible = true;
                                    sale_price.Text = "";
                                    advance.Text = "";
                                    sale_quantity.Text = "";
                                    sale_total.Text = "";
                                    sale_balance.Text = "";
                                    fill_cash_of_Products();
                                    if (dr == DialogResult.Yes)
                                    {

                                        frm_slip_rpt frm = new frm_slip_rpt();
                                        frm.ShowDialog();

                                    }
                                }
                            }
                            else
                            {//======================== the current if block is used to when an unregistered customer want to laon some product, alert them your are not eligable

                                DialogResult dr= MessageBox.Show("This customer has not yet been registered. \n Do you want to lend him?", "Payment error", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                                if (dr == DialogResult.Yes)
                                {
                                       ntf = new Notification();
                                       // this dialog Result is taken for confirming if slip printed or not or cancel
                                        DialogResult dr2 = MessageBox.Show("Do you want to print Slip?", "Choices", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                                        if (dr2 == DialogResult.No || dr2 == DialogResult.Yes)
                                        {
                                            my_con.update_data($"update Stock set Remain_Pro-='{sale_quantity.Text}' where Product_ID='{cmb_pro1.SelectedValue}'");
                                            my_con.con.Close();
                                            if (sale_afg_cur.Checked)
                                            {
                                                my_con.update_data($"Update Safe set AfgAmount+='{decimal.Parse(advance.Text)}'");
                                                my_con.insert_data($"insert into Sale (Name,Product_ID,Quantity,Currency,Price,Paid,Unpaid,Total,[Date]) Values('{Name_txt.Text}','{cmb_pro1.SelectedValue}','{sale_quantity.Text}','Afg','{decimal.Parse(sale_price.Text)}','{decimal.Parse(advance.Text)}','{unpaid}','{total}','{DateTime.Parse(sale_date.Text)}')");

                                            }
                                            else if (sale_pak_cur.Checked)
                                            {
                                                my_con.update_data($"Update Safe set PakAmount+='{decimal.Parse(advance.Text)}'");
                                                my_con.insert_data($"insert into Sale  (Name,Product_ID,Quantity,Currency,Price,Paid,Unpaid,Total,[Date]) Values('{Name_txt.Text}','{cmb_pro1.SelectedValue}','{sale_quantity.Text}','Pak','{decimal.Parse(sale_price.Text)}','{decimal.Parse(advance.Text)}','{unpaid}','{total}','{DateTime.Parse(sale_date.Text)}')");

                                            }
                                            else if (sale_dol_cur.Checked)
                                            {
                                                my_con.update_data($"Update Safe set DolAmount+='{decimal.Parse(advance.Text)}'");
                                                my_con.insert_data($"insert into Sale  (Name,Product_ID,Quantity,Currency,Price,Paid,Unpaid,Total,[Date]) Values('{Name_txt.Text}','{cmb_pro1.SelectedValue}','{sale_quantity.Text}','Dol','{decimal.Parse(sale_price.Text)}','{decimal.Parse(advance.Text)}','{unpaid}','{total}','{DateTime.Parse(sale_date.Text)}')");

                                            }
                                            //==================================== Code for inserting data into Bill Table ====================================================================================
                                            int sid = my_con.get_last_id($"select max(Sale_ID) from Sale");
                                            my_con.insert_data($"insert into Bill_Table Values('{sid}','{billID}')");
                                            //======================================================================================================================================================
                                            btnPrint.Visible = true;
                                            sale_price.Text = "";
                                            advance.Text = "";
                                            sale_quantity.Text = "";
                                            sale_total.Text = "";
                                            sale_balance.Text = "";
                                        fill_cash_of_Products();
                                        if (dr2 == DialogResult.Yes)
                                            {

                                                frm_slip_rpt frm = new frm_slip_rpt();
                                                frm.ShowDialog();

                                            }
                                        }
                                    fill_sale_LV();
                                    fill_Stock();
                                    Financial_Info();
                                    ntf.fill_Note_LV();
                                }            
                            }
                        }

                        my_con.con.Close();
                        sale_undo.Enabled = true;
                        fill_sale_LV();
                        fill_Stock();

                       
                    }
                }
                else
                {
                    MessageBox.Show("Enter a valid amount, please!", "Wrong Input", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }



            }
            else
                MessageBox.Show("Please first enter data ", "Alert!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        private void fill_sale_LV()
        {
            sale_LV.Items.Clear();
            my_con = new MyConnection("Tawheed_Basit");
            DataTable dt = my_con.select_data("select top 10 Sale.Sale_ID as sale_id,Sale.Cus_ID as C_ID,Sale.Name as nm,Customer.Name as name,Stock.Product_Name as pro_name, Sale.Quantity as quantity,Sale.Currency,Price,Paid,Unpaid,Total,Sale.[Date] as date from Sale left join Customer on Sale.Cus_ID=Customer.Cus_ID left join Stock on Sale.Product_ID=Stock.Product_ID order by sale_id Desc");
            foreach (DataRow row in dt.Rows)
            {
                ListViewItem lvi = new ListViewItem(row["sale_id"].ToString());
                if (row["C_ID"].ToString() == "")
                {// if Customer be unregistered
                    lvi.SubItems.Add(row["nm"].ToString());
                }
                else
                {// if Customer be registered
                    lvi.SubItems.Add(row["name"].ToString());
                }

                lvi.SubItems.Add(row["pro_name"].ToString());
                lvi.SubItems.Add(row["quantity"].ToString());
                lvi.SubItems.Add(row["Currency"].ToString());
                lvi.SubItems.Add(farmat_value(row["price"].ToString()));
                lvi.SubItems.Add(farmat_value(row["Paid"].ToString()));
                lvi.SubItems.Add(farmat_value(row["Unpaid"].ToString()));
                lvi.SubItems.Add(farmat_value(row["Total"].ToString()));
                string a = row["Date"].ToString().Remove(row["Date"].ToString().IndexOf(" "));
                lvi.SubItems.Add(a);
                sale_LV.Items.Add(lvi);

            }
            //my_con.con.Close();
            
        }
        
      
        private int checkSafeforRow()
        {
            my_con = new MyConnection("Tawheed_Basit");
            DataTable dt = my_con.select_data("Select *from Safe");
            return dt.Rows.Count;
        }
        private void RefreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            Financial_Info();
            fill_sale_LV();
            fill_Stock();
            Fill_CusPayLV();
            fill_combo(ProName_txt, "Stock", "Product_Name", "Product_ID");
            fill_combo(cmb_cus, "Customer", "Name", "Cus_ID");
            fill_sale_combo();
           
          
            int id = my_con.get_last_id($"Select isnull(min(Product_ID),0) from stock where Remain_pro is not null and Remain_pro!='0'");

            if (id == 0)
            {
                stock_qty.Text = " Stock is empty!";
            }
            else
            {
                stock_qty.Text = my_con.get_last_id($"Select Remain_Pro from stock where Product_ID='{id}'").ToString();
            }

            sale_delete.Checked = false;
            saleupdate.Checked = false;
            btnsaleUpdate.Visible = false;
            Name_txt.Text ="";
            sale_quantity.Text = "";
            sale_price.Text = "";
            sale_balance.Text = "";
            sale_total.Text = "";
            advance.Text = "";

            // OE_month_expenses.Text = farmat_value(get_month_expenses("Office_Expenses", "Afg", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
            // HE_month_expenses.Text = farmat_value(get_month_expenses("Home_Expenses", "Afg", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
            fill_sale_LV();
        }

        private void Button7_Click(object sender, EventArgs e)
        {

            my_con = new MyConnection("Tawheed_Basit");
            DateTime vc_date = DateTime.Parse(vcDate.Text);
            if (rdTeller.Checked) // when the source of vendor is Teller so current if block is being used
            {  
                if (cmb_vendor.DataSource == null || ((DataTable)cmb_vendor.DataSource).Rows.Count == 0 || cmb_teller.DataSource == null || ((DataTable)cmb_teller.DataSource).Rows.Count == 0)
                {
                    MessageBox.Show("please register Vendor or Teller first", "No Vendor found");
                }
                else
                {
                    if (double.TryParse(VC_amount.Text, out double a) && a!=0)
                    {
                        if (VC_amount.Text != "" && Hawalah_No.Text != "")
                        {
                            // ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ Reference Cost insertion Form ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
                            Teller.ReferenceCost RefForm = new Teller.ReferenceCost(cmb_teller,vc_date);
                            RefForm.ShowDialog();
                            if (RefForm.Message() == 0)
                            {
                                MessageBox.Show("Canceled");


                            }
                            else
                            {
                                // ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
                                if (VC_afgcur.Checked)
                                {
                                    // =============================================== Updating Teller ======================================
                                    my_con.update_data($"Update Teller set AfgAmount-='{a}' where Teller_ID='{cmb_teller.SelectedValue}'");
                                    // =======================================================================================================

                                    // =============================================== Updating Vendor ======================================
                                    my_con.update_data($"Update Vendor set AfgAmount+='{a}' where Vend_ID='{cmb_vendor.SelectedValue}'");
                                    // =======================================================================================================
                                    my_con.insert_data($"insert into Vendor_pak_Charging Values('{cmb_vendor.SelectedValue}','{cmb_teller.SelectedValue}','{Hawalah_No.Text}','Afg','{a}','{vc_date}','Teller')");
                                    my_con.con.Close();
                                }
                                else if (vend_pakcur.Checked)
                                {
                                    // =============================================== Updating Teller ======================================
                                    my_con.update_data($"Update Teller set PakAmount-='{a}' where Teller_ID='{cmb_teller.SelectedValue}'");
                                    // =======================================================================================================

                                    // =============================================== Updating Vendor ======================================
                                    my_con.update_data($"Update Vendor set PakAmount+='{a}' where Vend_ID='{cmb_vendor.SelectedValue}'");
                                    // =======================================================================================================
                                    my_con.insert_data($"insert into Vendor_pak_Charging Values('{cmb_vendor.SelectedValue}','{cmb_teller.SelectedValue}','{Hawalah_No.Text}','Pak','{a}','{vc_date}','Teller')");
                                    my_con.con.Close();

                                }
                                else if (vend_dolcur.Checked)
                                {
                                    // =============================================== Updating Teller ======================================
                                    my_con.update_data($"Update Teller set DolAmount-='{a}' where Teller_ID='{cmb_teller.SelectedValue}'");
                                    // =======================================================================================================

                                    // =============================================== Updating Vendor ======================================
                                    my_con.update_data($"Update Vendor set DolPakAmount+='{a}' where Vend_ID='{cmb_vendor.SelectedValue}'");
                                    // =======================================================================================================
                                    my_con.insert_data($"insert into Vendor_pak_Charging Values('{cmb_vendor.SelectedValue}','{cmb_teller.SelectedValue}','{Hawalah_No.Text}','Dol','{a}','{vc_date}','Teller')");
                                    my_con.con.Close();

                                }
                                fill_vendor_R_LV();
                                teller_recent_record();
                                fill_OE_LV();
                                VC_undo.Enabled = true;
                                Hawalah_No.Text = "";
                                VC_amount.Text = "";
                                MessageBox.Show("Money Transrformed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            }
                        }
                        else
                            MessageBox.Show("please fill the boxes first", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("You entered invalid amount !", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        VC_amount.Text = "";
                        VC_amount.Focus();
                    }
                }
            }
            else
            {   // When source is OFfice this else bloxk is being executed

                if (decimal.TryParse(VC_amount.Text, out decimal a))
                {
                    if (VC_amount.Text != "")
                    {
                        if (VC_afgcur.Checked)
                        {
                            if (getDec("Safe", "AfgAmount", "ID", 1) >= a)
                            {
                                // =============================================== Updating Safe ======================================
                                my_con.update_data($"Update Safe set AfgAmount-='{a}'");
                                // =======================================================================================================
                                // =============================================== Updating Vendor ======================================
                                my_con.update_data($"Update Vendor set AfgAmount+='{a}' where Vend_ID='{cmb_vendor.SelectedValue}'");
                                // =======================================================================================================
                                my_con.insert_data($"insert into Vendor_pak_Charging (Vend_ID,Currency,Amount,Date,Source) Values('{cmb_vendor.SelectedValue}','Afg','{a}','{vc_date}','Office')");
                                my_con.con.Close();
                                MessageBox.Show("Money Transrformed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            }
                            else
                            {
                                MessageBox.Show("Sorry! there is no enough Cash in Safe");
                            }
                          
                        }
                        else if (vend_pakcur.Checked)
                        {
                            if (getDec("Safe", "PakAmount", "ID", 1) >= a)
                            {
                                // =============================================== Updating Safe ======================================
                                my_con.update_data($"Update Safe set PakAmount-='{a}'");
                                // =======================================================================================================
                                // =============================================== Updating Vendor ======================================
                                my_con.update_data($"Update Vendor set PakAmount+='{a}' where Vend_ID='{cmb_vendor.SelectedValue}'");
                                // =======================================================================================================
                                my_con.insert_data($"insert into Vendor_pak_Charging (Vend_ID,Currency,Amount,Date,Source) Values('{cmb_vendor.SelectedValue}','Pak','{a}','{vc_date}','Office')");
                                my_con.con.Close();
                                MessageBox.Show("Money Transrformed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            }
                            else
                            {
                                MessageBox.Show("Sorry! there is no enough Cash in Safe");
                            }
                          

                        }
                        else if (vend_dolcur.Checked)
                        {
                            if (getDec("Safe", "DolAmount", "ID", 1) >= a)
                            {
                                // =============================================== Updating Safe ======================================
                                my_con.update_data($"Update Safe set DolAmount-='{a}'");
                                // =======================================================================================================
                                // =============================================== Updating Vendor ======================================
                                my_con.update_data($"Update Vendor set DolAmount+='{a}' where Vend_ID='{cmb_vendor.SelectedValue}'");
                                // =======================================================================================================
                                my_con.insert_data($"insert into Vendor_pak_Charging (Vend_ID,Currency,Amount,Date,Source) Values('{cmb_vendor.SelectedValue}','Dol','{a}','{vc_date}','Office')");
                                MessageBox.Show("Money Transrformed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                                my_con.con.Close();
                            }
                            else
                            {
                                MessageBox.Show("Sorry! there is no enough Cash in Safe","Empty Safe",MessageBoxButtons.RetryCancel,MessageBoxIcon.Stop);
                            }
                         
                        }



                        Financial_Info();
                        fill_vendor_R_LV();
                        teller_recent_record();
                        VC_undo.Enabled = true;
                        Hawalah_No.Text = "";
                        VC_amount.Text = "";
                        
                    }
                    else
                        MessageBox.Show("please fill the boxes first", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("You entered invalid amount !", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    VC_amount.Text = "";
                    VC_amount.Focus();
                }
            }
           
        }
        private void fill_stock_Boxes()
        {
            my_con = new MyConnection("Tawheed_Basit");
            // int purchaseID = my_con.get_last_id("select isnull(max(Purchase_ID),0) from Purchase");
            //  my_con.con.Close();
            int productID = my_con.get_last_id("select isnull(min(Product_ID),0) from Stock where pro_reg_no is null");

            my_con.con.Close();
            if (productID != 0)
            {

                DataTable dt = my_con.select_data($"select Vendor.Name as name,Stock.Product_Name as product, Stock.Purchase as purchase,Stock.Quantity as quantity from Vendor left join Stock on Vendor.Vend_ID=Stock.Vend_ID where Stock.Product_ID='{productID}'");
                stock_vendor.Text = dt.Rows[0]["name"].ToString();
                stock_product.Text = dt.Rows[0]["product"].ToString();
                stock_purchase.Text = farmat_value(dt.Rows[0]["purchase"].ToString());
                stock_quantity.Text = dt.Rows[0]["quantity"].ToString();
                my_con.con.Close();
            }
            else
            {
                stock_vendor.Text = "";
                stock_product.Text = "";
                stock_purchase.Text = "";
                stock_quantity.Text = "";
            }


            my_con.con.Close();

        }
        private void Button6_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");

            if (int.TryParse(P_Quantity.Text, out int a) && double.TryParse(PPurchase.Text, out double b) && a!=0 && b!=0)
            {
                if (ProName_txt.Text != "" && PPurchase.Text != "" && P_Quantity.Text != "")
                {
                    DialogResult dr = MessageBox.Show("Are you sure?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr == DialogResult.Yes)
                    {
                        if (pafg_cur.Checked)
                        {
                            my_con.update_data($"Update Vendor set AfgAmount-='{a * b}' where Vend_ID='{cmb_pvendor.SelectedValue}'");
                            my_con.insert_data($"insert into Stock (Vend_ID,PurDate,Product_Name,Quantity,Purchase,Currency) Values('{cmb_pvendor.SelectedValue}','{DateTime.Parse(vcDate.Text)}',N'{ProName_txt.Text}','{a}','{b}','Afg')");

                        }
                        else if (ppak_cur.Checked)
                        {
                            my_con.update_data($"Update Vendor set PakAmount-='{a * b}' where Vend_ID='{cmb_pvendor.SelectedValue}'");
                            my_con.insert_data($"insert into Stock (Vend_ID,PurDate,Product_Name,Quantity,Purchase,Currency) Values('{cmb_pvendor.SelectedValue}','{DateTime.Parse(vcDate.Text)}',N'{ProName_txt.Text}','{a}','{b}','Pak')");

                        }
                        else if (pdol_cur.Checked)
                        {
                            my_con.update_data($"Update Vendor set DolAmount-='{a * b}' where Vend_ID='{cmb_pvendor.SelectedValue}'");
                            my_con.insert_data($"insert into Stock (Vend_ID,PurDate,Product_Name,Quantity,Purchase,Currency) Values('{cmb_pvendor.SelectedValue}','{DateTime.Parse(vcDate.Text)}',N'{ProName_txt.Text}','{a}','{b}','Dol')");

                        }

                        fill_stock_Boxes();
                        stock_vendor.Text = cmb_pvendor.Text;
                        stock_product.Text = ProName_txt.Text;
                        stock_purchase.Text = PPurchase.Text;
                        stock_quantity.Text = P_Quantity.Text;
                        fill_Stock();
                        ProName_txt.Text = "";
                        PPurchase.Text = "";

                        P_Quantity.Text = "";
                        fill_combo(ProName_txt, "Stock", "Product_Name", "Product_ID");
                        fill_vendor_R_LV();
                        fill_sale_combo();
                        Purchase_undo.Enabled = true;
                        MessageBox.Show("Product Purchased!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                    }
                }
                else
                {
                    MessageBox.Show("The boxes are not filled!", "Alert!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("You entered invalid values!", "Alert!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                PPurchase.Text = "";
                P_Quantity.Text = "";


            }
        }

        private void Button8_Click(object sender, EventArgs e)
        {

            my_con = new MyConnection("Tawheed_Basit");
            if (decimal.TryParse(Ex_Rate.Text, out decimal a) && decimal.TryParse(Ex_Amount.Text, out decimal b) && a!=0 && b!=0)
            {
                if (Ex_Amount.Text != "" && Ex_Rate.Text != "")
                {


                    if (from_afg.Checked && to_pak.Checked)
                    {
                        try
                        {
                            my_con.insert_data($"insert into Exchange Values('{cmb_ExTeller.SelectedValue}','Afg','Pak','{b}','{a}','{Decimal.Parse(Ex_Total.Text)}','{DateTime.Parse(TC_date.Text)}')");
                            my_con.update_data($"update Teller set AfgAmount-='{Decimal.Parse(Ex_Amount.Text)}' where Teller_ID='{cmb_ExTeller.SelectedValue}'");
                            my_con.update_data($"update Teller set PakAmount+='{Decimal.Parse(Ex_Total.Text)}' where Teller_ID='{cmb_ExTeller.SelectedValue}'");
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("No Teller found. Please select first a teller.", "Empty Teller", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        }
                        
                    }
                    else if (from_afg.Checked && to_dol.Checked)
                    {
                        try
                        {
                            my_con.insert_data($"insert into Exchange Values('{cmb_ExTeller.SelectedValue}','Afg','Dol','{Decimal.Parse(Ex_Amount.Text)}','{Decimal.Parse(Ex_Rate.Text)}','{Decimal.Parse(Ex_Total.Text)}','{DateTime.Parse(TC_date.Text)}')");
                            my_con.update_data($"update Teller set AfgAmount-='{Decimal.Parse(Ex_Amount.Text)}' where Teller_ID='{cmb_ExTeller.SelectedValue}'");
                            my_con.update_data($"update Teller set DolAmount+='{Decimal.Parse(Ex_Total.Text)}' where Teller_ID='{cmb_ExTeller.SelectedValue}'");
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("No Teller found. Please select first a teller.", "Empty Teller", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        }

                    }
                    else if (from_pak.Checked && to_afg.Checked)
                    {
                        try
                        {
                            my_con.insert_data($"insert into Exchange Values('{cmb_ExTeller.SelectedValue}','Pak','Afg','{Decimal.Parse(Ex_Amount.Text)}','{Decimal.Parse(Ex_Rate.Text)}','{Decimal.Parse(Ex_Total.Text)}','{DateTime.Parse(TC_date.Text)}')");
                            my_con.update_data($"update Teller set PakAmount-='{Decimal.Parse(Ex_Amount.Text)}' where Teller_ID='{cmb_ExTeller.SelectedValue}'");
                            my_con.update_data($"update Teller set AfgAmount+='{Decimal.Parse(Ex_Total.Text)}' where Teller_ID='{cmb_ExTeller.SelectedValue}'");
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("No Teller found. Please select first a teller.", "Empty Teller", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        }

                    }
                    else if (from_pak.Checked && to_dol.Checked)
                    {
                        try
                        {
                            my_con.insert_data($"insert into Exchange Values('{cmb_ExTeller.SelectedValue}','Pak','Dol','{Decimal.Parse(Ex_Amount.Text)}','{Decimal.Parse(Ex_Rate.Text)}','{Decimal.Parse(Ex_Total.Text)}','{DateTime.Parse(TC_date.Text)}')");
                            my_con.update_data($"update Teller set PakAmount-='{Decimal.Parse(Ex_Amount.Text)}' where Teller_ID='{cmb_ExTeller.SelectedValue}'");
                            my_con.update_data($"update Teller set DolAmount+='{Decimal.Parse(Ex_Total.Text)}' where Teller_ID='{cmb_ExTeller.SelectedValue}'");

                        }
                        catch (Exception)
                        {
                            MessageBox.Show("No Teller found. Please select first a teller.", "Empty Teller", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        }
                       
                        

                    }
                    else if (from_dol.Checked && to_afg.Checked)
                    {
                        try
                        {
                            my_con.insert_data($"insert into Exchange Values('{cmb_ExTeller.SelectedValue}','Dol','Afg','{Decimal.Parse(Ex_Amount.Text)}','{Decimal.Parse(Ex_Rate.Text)}','{Decimal.Parse(Ex_Total.Text)}','{DateTime.Parse(TC_date.Text)}')");
                            my_con.update_data($"update Teller set DolAmount-='{Decimal.Parse(Ex_Amount.Text)}' where Teller_ID='{cmb_ExTeller.SelectedValue}'");
                            my_con.update_data($"update Teller set AfgAmount+='{Decimal.Parse(Ex_Total.Text)}' where Teller_ID='{cmb_ExTeller.SelectedValue}'");
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("No Teller found. Please select first a teller.", "Empty Teller", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                        }


                    }
                    else if (from_dol.Checked && to_pak.Checked)
                    {
                        try
                        {
                            my_con.insert_data($"insert into Exchange Values('{cmb_ExTeller.SelectedValue}','Dol','Pak','{Decimal.Parse(Ex_Amount.Text)}','{Decimal.Parse(Ex_Rate.Text)}','{Decimal.Parse(Ex_Total.Text)}','{DateTime.Parse(TC_date.Text)}')");
                            my_con.update_data($"update Teller set DolAmount-='{Decimal.Parse(Ex_Amount.Text)}' where Teller_ID='{cmb_ExTeller.SelectedValue}'");
                            my_con.update_data($"update Teller set PakAmount+='{Decimal.Parse(Ex_Total.Text)}' where Teller_ID='{cmb_ExTeller.SelectedValue}'");

                        }
                        catch (Exception)
                        {
                            MessageBox.Show("No Teller found. Please select first a teller.", "Empty Teller", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                        }
                    }

                    my_con.con.Close();
                    teller_recent_record();
                    Ex_undo.Enabled = true;
                    Ex_Amount.Text = "";
                    Ex_Rate.Text = "";
                    Ex_Total.Text = "";
                }
                else
                    MessageBox.Show("Please enter values to boxes", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Please enter a valid number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void From_afg_CheckedChanged(object sender, EventArgs e)
        {
            if (from_afg.Checked)
            {
                to_afg.Enabled = false;
                to_afg.Checked = false;
                to_pak.Enabled = true;
                to_pak.Checked = true;
                to_dol.Enabled = true;
                exchange_money();
            }
        }

        private void From_pak_CheckedChanged(object sender, EventArgs e)
        {
            if (from_pak.Checked)
            {
                to_pak.Enabled = false;
                to_pak.Checked = false;

                to_afg.Enabled = true;
                to_afg.Checked = true;
                to_dol.Enabled = true;
                exchange_money();
            }
        }

        private void From_dol_CheckedChanged(object sender, EventArgs e)
        {
            if (from_dol.Checked)
            {
                to_dol.Enabled = false;
                to_dol.Checked = false;
                to_afg.Enabled = true;
                to_afg.Checked = true;
                to_pak.Enabled = true;
                exchange_money();
            }
        }
        private decimal GetLastPay(string cid)
        {
            my_con = new MyConnection("Tawheed_Basit");
            int id = my_con.get_last_id($"select isnull(max(ID),0) from Cus_Payment where Cus_ID='{cid}'");
            if (id == 0)
                return 0;
            return (decimal)my_con.insert_data1($"select Amount from Cus_Payment where ID='{id}'").ExecuteScalar();
        }
        private DateTime GetLastPayDate(string cid)
        {
            my_con = new MyConnection("Tawheed_Basit");
            int id = my_con.get_last_id($"select isnull(max(ID),0) from Cus_Payment where Cus_ID='{cid}'");
            return (DateTime)my_con.insert_data1($"select Date from Cus_Payment where ID='{id}'").ExecuteScalar();
        }
        private void Fill_CusPayLV()
        {
            Cus_Pay_LV.Items.Clear();
            my_con = new MyConnection("Tawheed_Basit");

            DataTable dt = my_con.select_data($"Select *from Customer");
            foreach (DataRow row in dt.Rows)
            {
                ListViewItem lvi = new ListViewItem(row["Name"].ToString());
                lvi.SubItems.Add(row["Last_Name"].ToString());
                if (GetLastPay(row["Cus_ID"].ToString()) == 0)
                {
                    lvi.SubItems.Add("No Pyament");
                    lvi.SubItems.Add("00-00-0000");
                }
                else
                {
                    lvi.SubItems.Add(farmat_value((GetLastPay(row["Cus_ID"].ToString())).ToString()));
                    //string a = row["Date"].ToString().Remove(row["Date"].ToString().IndexOf(" "));
                    DateTime dateT = GetLastPayDate(row["Cus_ID"].ToString());
                    string date = dateT.ToString().Remove(dateT.ToString().IndexOf(" "));
                    lvi.SubItems.Add(date);
                }
                lvi.SubItems.Add(farmat_value(row["AfgAmount"].ToString()));
                lvi.SubItems.Add(farmat_value(row["PakAmount"].ToString()));
                lvi.SubItems.Add(farmat_value(row["DolAmount"].ToString()));
                Cus_Pay_LV.Items.Add(lvi);
            }
        }
        private void Button4_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (cmb_customer.DataSource == null || ((DataTable)cmb_customer.DataSource).Rows.Count == 0)
            {
                MessageBox.Show("There is no customer registered", "No Customer found", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            else
            {
                if (pay_Amount.Text != "")
                {
                    if (double.TryParse(pay_Amount.Text, out double a) && a!=0)
                    {
                        DialogResult dr = MessageBox.Show("Are you sure", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dr == DialogResult.Yes)
                        {
                            if (rdboffice.Checked)
                            {
                                // if the Distination is Office
                                if (cus_afg_cur.Checked)
                                {
                                    // updating safe while get payment from any custmer
                                    my_con.update_data($"Update Safe set AfgAmount+='{a}'");
                                    // updating Customer account 

                                    my_con.update_data($"update Customer set AfgAmount-='{a}' where Cus_ID='{cmb_customer.SelectedValue}'");
                                    // inserting data into Cus_payment table
                                    my_con.insert_data($"insert into Cus_Payment (Cus_ID,Currency,Amount,Date,Distination) values('{cmb_customer.SelectedValue}','Afg','{decimal.Parse(pay_Amount.Text)}','{DateTime.Parse(pay_date.Text)}','Office')");
                                    my_con.con.Close();
                                }
                                else if (cus_pak_cur.Checked)
                                {
                                    // updating safe while get payment from any custmer
                                    my_con.update_data($"Update Safe set PakAmount+='{a}'");
                                    // updating Customer account 
                                    my_con.update_data($"update Customer set PakAmount-='{a}' where Cus_ID='{cmb_customer.SelectedValue}'");
                                    my_con.insert_data($"insert into Cus_Payment (Cus_ID,Currency,Amount,Date,Distination) values('{cmb_customer.SelectedValue}','Pak','{decimal.Parse(pay_Amount.Text)}','{DateTime.Parse(pay_date.Text)}','Office')");
                                    my_con.con.Close();
                                }
                                else if (cus_dol_cur.Checked)
                                {
                                    // updating safe while get payment from any custmer
                                    my_con.update_data($"Update Safe set DolAmount+='{a}'");
                                    // updating Customer account 
                                    my_con.update_data($"update Customer set DolAmount-='{a}' where Cus_ID='{cmb_customer.SelectedValue}'");
                                    my_con.insert_data($"insert into Cus_Payment (Cus_ID,Currency,Amount,Date,Distination) values('{cmb_customer.SelectedValue}','Dol','{decimal.Parse(pay_Amount.Text)}','{DateTime.Parse(pay_date.Text)}'),'Office'");
                                    my_con.con.Close();
                                }
                                // if you wanna print receipt report, the code goes here when no teller info need
                                Reports.frm_receipt_rpt frm = new Reports.frm_receipt_rpt();
                                frm.ShowDialog();
                                CPUndo.Enabled = true;
                            }
                            else
                            {  // if the Distination is Teller
                                if (cus_afg_cur.Checked)
                                {
                                    try
                                    {
                                        my_con.insert_data($"insert into Cus_Payment values('{cmb_customer.SelectedValue}','Afg','{decimal.Parse(pay_Amount.Text)}','{DateTime.Parse(pay_date.Text)}','Teller','{cmb_CT.SelectedValue}')");

                                        //  ===========updating Teller =========================
                                        my_con.update_data($"Update Teller set AfgAmount+='{a}' where Teller_ID='{cmb_CT.SelectedValue}'");
                                        //  ===========updating Customer ======================
                                        my_con.update_data($"update Customer set AfgAmount-='{a}' where Cus_ID='{cmb_customer.SelectedValue}'");
                                        my_con.con.Close();
                                        Reports.frm_receipt_rpt frm = new Reports.frm_receipt_rpt();
                                        frm.ShowDialog();
                                        CPUndo.Enabled = true;
                                    }
                                    catch (Exception)
                                    {
                                        MessageBox.Show("There is no Teller Registered!", "No Teller found");
                                    }
                                  
                                }
                                else if (cus_pak_cur.Checked)
                                {
                                    try
                                    {
                                        my_con.insert_data($"insert into Cus_Payment values('{cmb_customer.SelectedValue}','Pak','{decimal.Parse(pay_Amount.Text)}','{DateTime.Parse(pay_date.Text)}','Teller','{cmb_CT.SelectedValue}')");

                                        //  ===========updating Teller =========================
                                        my_con.update_data($"Update Teller set PakAmount+='{a}' where Teller_ID='{cmb_CT.SelectedValue}'");
                                        //  ===========updating Customer ==================================
                                        my_con.update_data($"update Customer set PakAmount-='{a}' where Cus_ID='{cmb_customer.SelectedValue}'");
                                        my_con.con.Close();
                                        Reports.frm_receipt_rpt frm = new Reports.frm_receipt_rpt();
                                        frm.ShowDialog();
                                        CPUndo.Enabled = true;
                                    }
                                    catch (Exception)
                                    {
                                        MessageBox.Show("There is no Teller Registered!", "No Teller found");
                                    }
                                   
                                }
                                else if (cus_dol_cur.Checked)
                                {
                                    try
                                    {
                                        my_con.insert_data($"insert into Cus_Payment values('{cmb_customer.SelectedValue}','Dol','{decimal.Parse(pay_Amount.Text)}','{DateTime.Parse(pay_date.Text)}','Teller','{cmb_CT.SelectedValue}')");

                                        //  ===========updating Teller =========================
                                        my_con.update_data($"Update Teller set DolAmount+='{a}' where Teller_ID='{cmb_CT.SelectedValue}'");
                                        //  ===========updating Customer ===========================
                                        my_con.update_data($"update Customer set DolAmount-='{a}' where Cus_ID='{cmb_customer.SelectedValue}'");
                                        my_con.con.Close();
                                        Reports.frm_receipt_rpt frm = new Reports.frm_receipt_rpt();
                                        frm.ShowDialog();
                                        CPUndo.Enabled = true;
                                    }
                                    catch (Exception)
                                    {
                                        MessageBox.Show("There is no Teller Registered!", "No Teller found");
                                    }
                                    
                                }

                                // if you wanna print receipt report, the code goes here when teller info need
                            }
                        }

                        pay_Amount.Text = "";
                        Fill_CusPayLV();
                        Financial_Info();
                        teller_recent_record();
                        // if you wanna print receipt report, the code goes here. If you wanna Teller info or not in both cases the Teller properties would be written
                       
                    }
                    else
                    {
                        MessageBox.Show("Entered Invalid Number!", "Wrong Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        pay_Amount.Text = "";
                        pay_Amount.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Please enter the amount of money!", "No input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    pay_Amount.Focus();
                }
            }

        }
          
        private void Sale_price_TextChanged(object sender, EventArgs e)
        {
            if (sale_quantity.Text != "")
            {
                if (double.TryParse(sale_price.Text, out double n))
                {
                    double.TryParse(sale_quantity.Text, out double a);
                    double.TryParse(sale_price.Text, out double b);

                    double total = a * b;
                    sale_total.Text = total.ToString();
                    //MessageBox.Show(total.ToString());
                    advance.Text = total.ToString();
                    double.TryParse(advance.Text, out double c);
                    double unpaid = total - c;
                    sale_balance.Text = unpaid.ToString();
                }
            }
        }



        private void Cmb_cus_SelectedIndexChanged(object sender, EventArgs e)
        {
            Name_txt.Text = cmb_cus.Text;
        }

      
        private void Sale_quantity_TextChanged(object sender, EventArgs e)
        {
            if (sale_price.Text != "")
            {
                int.TryParse(sale_quantity.Text, out int a);
                int.TryParse(sale_price.Text, out int b);

                int total = a * b;
                sale_total.Text = total.ToString();
                advance.Text = total.ToString();
                int.TryParse(advance.Text, out int c);
                int unpaid = total - c;
                sale_balance.Text = unpaid.ToString();
            }
           
        }

        private void Cmb_pro1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int a;
            my_con = new MyConnection("Tawheed_Basit");
            try
            {
                int.TryParse(cmb_pro1.SelectedValue.ToString(), out a);
                stock_qty.Text = my_con.get_last_id($"Select Remain_Pro from stock where Product_ID='{a}' and Remain_Pro!=0").ToString();
                fill_Stock();
            }
            catch (Exception)
            {
                a = 0;
            }
            
        }

        private void Advance_TextChanged_1(object sender, EventArgs e)
        {
            double.TryParse(sale_quantity.Text, out double a);
            double.TryParse(sale_price.Text, out double b);
            double total = a * b;
            double.TryParse(advance.Text, out double c);
            double unpaid = total - c;

            if (total < c)
            {
                MessageBox.Show("Invalid advance amount!", "Warning", MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning);
                advance.Text = "";
            }

            else
                sale_balance.Text = farmat_value(unpaid.ToString());
        }



        private void Ex_Amount_TextChanged(object sender, EventArgs e)
        {
            exchange_money();

        }
        private void exchange_money()
        {
            if (Ex_Rate.Text != "")
            {
                double c = 0;
                double.TryParse(Ex_Amount.Text, out double a);
                double.TryParse(Ex_Rate.Text, out double r);

                if (from_afg.Checked && to_pak.Checked)
                {
                    c = a * r;
                }
                else if (from_afg.Checked && to_dol.Checked)
                {
                    c = a / r;
                }
                else if (from_pak.Checked && to_afg.Checked)
                {
                    c = a / r;
                }
                else if (from_pak.Checked && to_dol.Checked)
                {
                    c = a / r;
                }
                else if (from_dol.Checked && to_afg.Checked)
                {
                    c = a * r;
                }
                else if (from_dol.Checked && to_pak.Checked)
                {
                    c = a * r;
                }
                Ex_Total.Text = farmat_value(c.ToString());

            }
        }

        private void Ex_Rate_TextChanged(object sender, EventArgs e)
        {
            exchange_money();
        }


        private void MenuStrip1_MouseEnter(object sender, EventArgs e)
        {
            fill_sale_LV();
        }
        private void TextBox6_TextChanged(object sender, EventArgs e)
        {
                fill_sale_by_search("Sale.sale_ID");
        }
        private void fill_sale_by_search(string where)
        {
            sale_LV.Items.Clear();
            my_con = new MyConnection("Tawheed_Basit");
            DataTable dt;
            dt = my_con.select_data($"select Sale.Sale_ID as sale_id,Sale.Cus_ID as C_id , Sale.Name as nm,Customer.Name as name,Stock.Product_Name as pro_name, Sale.Quantity as quantity,Sale.Currency,Price,Paid,Unpaid,Total,Sale.[Date] as date from Sale left join Customer on Sale.Cus_ID=Customer.Cus_ID left join Stock on Sale.Product_ID=Stock.Product_ID where {where} like '%{search_box.Text}%' or Sale.Name like '%{search_box.Text}%' order by sale_id Desc");

            foreach (DataRow row in dt.Rows)
            {
                ListViewItem lvi = new ListViewItem(row["sale_id"].ToString());
                if (row["C_id"].ToString() == "")
                {
                    // for Unregistered Customers
                    lvi.SubItems.Add(row["nm"].ToString());
                    
                }
                else
                {
                    // for Registered Customers
                    lvi.SubItems.Add(row["name"].ToString());
                }
                
                lvi.SubItems.Add(row["pro_name"].ToString());
                lvi.SubItems.Add(row["quantity"].ToString());
                lvi.SubItems.Add(row["Currency"].ToString());
                lvi.SubItems.Add(farmat_value(row["price"].ToString()));
                lvi.SubItems.Add(farmat_value(row["Paid"].ToString()));
                lvi.SubItems.Add(farmat_value(row["Unpaid"].ToString()));
                lvi.SubItems.Add(farmat_value(row["Total"].ToString()));
                string a = row["Date"].ToString().Remove(row["Date"].ToString().IndexOf(" "));
                lvi.SubItems.Add(a);
                sale_LV.Items.Add(lvi);

            }
            my_con.con.Close();
        }

        private void Button10_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (pro_reg_no.Text != ""&& decimal.TryParse(pro_reg_no.Text,out decimal a) && cache.Text!="" )
            {
                if (stock_product.Text != "")
                {
                  
                    int ProID = my_con.get_last_id($"select min(Product_ID) from Stock where pro_reg_no is null");
                    my_con.update_data($"update Stock set Remain_Pro='{stock_quantity.Text}',pro_reg_no='{pro_reg_no.Text}',Stock=N'{cache.Text}',Calculation='0',Date='{DateTime.Parse(stockdate.Text)}' where Product_ID='{ProID}'");

                    my_con.con.Close();
                    fill_stock_Boxes();
                    fill_cash_of_Products();
                    fill_Stock();
                    fill_sale_combo();
                    pro_reg_no.Text = "";
                    cache.Text = "";
                   
                }
                else
                {
                    MessageBox.Show("Please first buy Product!", "Empty Box", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }

            else
            {
                MessageBox.Show("Please enter required data", "Empty Box", MessageBoxButtons.OK, MessageBoxIcon.Error);
                pro_reg_no.Focus();
            }
        }
        private void fill_OE_LV()
        {
            OE_LV.Items.Clear();
            my_con = new MyConnection("Tawheed_Basit");
            DataTable dt = my_con.select_data("Select *from Office_Expenses order by ID desc");
            foreach (DataRow row in dt.Rows)
            {
                ListViewItem lvi = new ListViewItem(row["ID"].ToString());
                lvi.SubItems.Add(row["Description"].ToString());
                lvi.SubItems.Add(row["Currency"].ToString());
                lvi.SubItems.Add(farmat_value(row["Amount"].ToString()));
                string a = row["Date"].ToString().Remove(row["Date"].ToString().IndexOf(" "));
                lvi.SubItems.Add(a);
                OE_LV.Items.Add(lvi);
            }
            my_con.con.Close();
        }
        private void fill_HE_LV()
        {
            HE_LV.Items.Clear();
            my_con = new MyConnection("Tawheed_Basit");
            DataTable dt = my_con.select_data("Select *from Home_Expenses order by ID desc");
            foreach (DataRow row in dt.Rows)
            {
                ListViewItem lvi = new ListViewItem(row["ID"].ToString());
                lvi.SubItems.Add(row["Description"].ToString());
                lvi.SubItems.Add(row["Currency"].ToString());
                lvi.SubItems.Add(farmat_value(row["Amount"].ToString()));
                string a = row["Date"].ToString().Remove(row["Date"].ToString().IndexOf(" "));
                lvi.SubItems.Add(a);
                HE_LV.Items.Add(lvi);
            }
            my_con.con.Close();
        }

        private void Button2_Click_1(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (OE_des.Text != "" && OE_amount.Text != "")
            {
                if (decimal.TryParse(OE_amount.Text, out decimal a)&& a!=0)
                {
                    if (OE_afg_cur.Checked)
                    {
                        // the folwwing if block is for checking the cash in Safe 
                        if (getDec("Safe", "AfgAmount", "ID", 1) >= a)
                        {
                            // updating safe while get payment from any custmer
                            my_con.update_data($"Update Safe set AfgAmount-='{a}'");
                            // inserting data into Expenses table 
                            my_con.insert_data($"insert into Office_Expenses (Description,Currency,Amount,Date,Calculation) Values(N'{OE_des.Text}','Afg','{a}','{DateTime.Parse(OE_date.Text)}',0)");
                            my_con.con.Close();
                        }
                        else
                        {
                            MessageBox.Show("Sorry! there no enough Cash in Safe", "No Cash", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                       
                    }
                    else if (OE_pak_cur.Checked)
                    {
                        // the folwwing if block is for checking the cash in Safe 
                        if (getDec("Safe", "PakAmount", "ID", 1) >= a)
                        {
                            // updating safe while get payment from any custmer
                            my_con.update_data($"Update Safe set PakAmount-='{a}'");
                            // inserting data into Expenses table 
                            my_con.insert_data($"insert into Office_Expenses (Description,Currency,Amount,Date,Calculation) Values(N'{OE_des.Text}','Pak','{a}','{DateTime.Parse(OE_date.Text)}',0)");
                            my_con.con.Close();
                        }
                        else
                        {
                            MessageBox.Show("Sorry! there no enough Cash in Safe", "No Cash", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else if (OE_dol_cur.Checked)
                    {
                        // the folwwing if block is for checking the cash in Safe 
                        if (getDec("Safe", "DolAmount", "ID", 1) >= a)
                        {
                            // updating safe while get payment from any custmer
                            my_con.update_data($"Update Safe set DolAmount-='{a}'");
                            // inserting data into Expenses table 
                            my_con.insert_data($"insert into Office_Expenses (Description,Currency,Amount,Date,Calculation) Values(N'{OE_des.Text}','Dol','{a}','{DateTime.Parse(OE_date.Text)}',0)");
                            my_con.con.Close();
                        }
                        else
                        {
                            MessageBox.Show("Sorry! there no enough Cash in Safe", "No Cash", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    
                    OE_amount.Text = "";
                    OE_des.Text = "";
                    
                    get_expenses();
                    fill_OE_LV();
                    Financial_Info();
                    OE_undo.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Please enter a valid number", "Wrong input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please fill the boxes", "Empty Boxes", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void Btn_HomeEx_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(HE_amount.Text, out decimal amount) && HE_des.Text != "" && amount!=0)
            {
                string cur = getStr("Home_Expenses", "Currency", "ID", ExpensesID);
                decimal amo = getDec("Home_Expenses", "Amount", "ID", ExpensesID);
                // 33333333333333333333333333333333333333  Updating Safe while updating the Expernses 333333333333333333333333333333333333333333333333333333333333333333333
                 PosUpdate(cur, amo);
                // 33333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333
                DialogResult dr = MessageBox.Show("Are you sure?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    if (HE_afg_cur.Checked)
                    {
                        my_con.update_data($"update Home_Expenses set Description=N'{HE_des.Text}',Currency='Afg',Amount='{amount}',Date='{DateTime.Parse(HE_date.Text)}' where ID='{ExpensesID}'");
                        NegUpdate("Afg", amount);
                    }
                    else if (HE_pak_cur.Checked)
                    {
                        my_con.update_data($"update Home_Expenses set Description=N'{HE_des.Text}',Currency='Pak',Amount='{amount}', Date='{DateTime.Parse(HE_date.Text)}' where ID='{ExpensesID}'");
                        NegUpdate("Pak", amount);
                    }
                    else if (HE_dol_cur.Checked)
                    {
                        my_con.update_data($"update Home_Expenses set Description=N'{HE_des.Text}',Currency='Dol',Amount='{amount}', Date='{DateTime.Parse(HE_date.Text)}' where ID='{ExpensesID}'");
                        NegUpdate("Dol", amount);
                    }
                    HE_des.Text = "";
                    HE_amount.Text = "";
                    updateHomeEx.Checked = false;
                    btn_HomeUpdate.Visible = false;
                    button3.Visible = true;
                    Financial_Info();
                    fill_HE_LV();
                    get_expenses();
                }
            } 
            else
            {
                MessageBox.Show("Please enter a valid amount!", "Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
            }
        }
        private void NegUpdate(string cur, decimal value)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (cur == "Afg")
            {
                my_con.update_data($"Update Safe set AfgAmount-='{value}'");

            }
            else if (cur == "Pak")
            {
                my_con.update_data($"Update Safe set PakAmount-='{value}'");
            }
            else if (cur == "Dol")
            {
                my_con.update_data($"Update Safe set DolAmount-='{value}'");
            }

        }
        private void PosUpdate(string cur, decimal value)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (cur == "Afg")
            {
                my_con.update_data($"Update Safe set AfgAmount+='{value}'");

            }
            else if (cur == "Pak")
            {
                my_con.update_data($"Update Safe set PakAmount+='{value}'");
            }
            else if (cur == "Dol")
            {
                my_con.update_data($"Update Safe set DolAmount+='{value}'");
            }

        }
        private void Btn_OfficeUpadate_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(OE_amount.Text, out decimal amount) && OE_des.Text!="" && amount!=0)
            {
                DialogResult dr = MessageBox.Show("Are you sure?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    
                    string cur = getStr("Office_Expenses", "Currency", "ID", ExpensesID);
                    decimal amo = getDec("Office_Expenses", "Amount", "ID", ExpensesID);
                    // 33333333333333333333333333333333333333  Updating Safe while updating the Expernses 333333333333333333333333333333333333333333333333333333333333333333333
                    PosUpdate(cur, amo);
                    // 33333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333333
                    if (OE_afg_cur.Checked)
                    {
                        if (getDec("Safe", "AfgAmount", "ID", 1) >= amount)
                        {
                            my_con.update_data($"update Office_Expenses set Description=N'{OE_des.Text}',Currency='Afg',Amount='{amount}', Date='{DateTime.Parse(OE_date.Text)}' where ID='{ExpensesID}'");
                            NegUpdate("Afg", amount);
                        }
                        else
                        {
                            MessageBox.Show("Sorry! there is no enough Cash in Safe", "No Cash", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                      
                    }
                    else if (OE_pak_cur.Checked)
                    {
                        if (getDec("Safe", "PakAmount", "ID", 1) >= amount)
                        {
                            my_con.update_data($"update Office_Expenses set Description=N'{OE_des.Text}',Currency='Pak',Amount='{amount}', Date='{DateTime.Parse(OE_date.Text)}' where ID='{ExpensesID}'");
                            NegUpdate("Pak", amount);
                        }
                        else
                        {
                            MessageBox.Show("Sorry! there is no enough Cash in Safe", "No Cash", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else if (OE_dol_cur.Checked)
                    {
                        if (getDec("Safe", "DolAmount", "ID", 1) >= amount)
                        {
                            my_con.update_data($"update Office_Expenses set Description=N'{OE_des.Text}',Currency='Dol',Amount='{amount}', Date='{DateTime.Parse(OE_date.Text)}' where ID='{ExpensesID}'");
                            NegUpdate("Dol", amount);
                        }
                        else
                        {
                            MessageBox.Show("Sorry! there is no enough Cash in Safe", "No Cash", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    OE_des.Text = "";
                    OE_amount.Text = "";
                    updateOfficeEx.Checked = false;
                    btn_OfficeUpadate.Visible = false;
                    button2.Visible = true; 
                    fill_OE_LV();
                    Financial_Info();
                    get_expenses();
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid amount!", "Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
            }
            //===========


        }
        int ExpensesID;
        private void OE_LV_DoubleClick(object sender, EventArgs e)
        {
           
            if (updateOfficeEx.Checked)
            {
                updateHomeEx.Checked = false;
                my_con = new MyConnection("Tawheed_Basit");
                ListViewItem si = OE_LV.SelectedItems[0];
                int.TryParse(si.SubItems[0].Text, out ExpensesID);
                bool cal =(bool) my_con.insert_data1($"select Calculation from Office_Expenses where ID='{ExpensesID}'").ExecuteScalar();
                int tid = my_con.get_last_id($"select isnull(Teller_ID,0)from Office_Expenses where ID='{ExpensesID}'");
                if (cal == false && tid==0)
                {
                    OE_des.Text = si.SubItems[1].Text;
                    OE_amount.Text = si.SubItems[3].Text;
                }
               else
                {
                    MessageBox.Show("We cant' update bcz the expense is either expired or not changeable", "Wrong Selection", MessageBoxButtons.RetryCancel, MessageBoxIcon.Stop);
                }
               
            }
        }
        int HomeID = 0;
        private void HE_LV_DoubleClick(object sender, EventArgs e)
        {

            if (updateHomeEx.Checked)
            {
                my_con = new MyConnection("Tawheed_Basit");
                ListViewItem si = OE_LV.SelectedItems[0];
                int.TryParse(si.SubItems[0].Text, out HomeID);
                bool cal = (bool)my_con.insert_data1($"select Calculation from Office_Expenses where ID='{HomeID}'").ExecuteScalar();
                if (cal == false)
                {
                    updateOfficeEx.Checked = false;
                    HE_des.Text = si.SubItems[1].Text;
                    HE_amount.Text = si.SubItems[3].Text;
                }
                else
                {
                    MessageBox.Show("Sorry! we can't update the expense is expired", "Wrong selecton", MessageBoxButtons.RetryCancel, MessageBoxIcon.Stop);
                }

            }
        }
 
        private void Button3_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (HE_des.Text != "" && HE_amount.Text != "")
            {
                if (decimal.TryParse(HE_amount.Text, out decimal a) && a!=0)
                {
                   
                    if (HE_afg_cur.Checked)
                    {
                        // the folwwing if block is for checking the cash in Safe 
                        if (getDec("Safe", "AfgAmount", "ID", 1) >= a)
                        {
                            // updating safe while get payment from any custmer
                            my_con.update_data($"Update Safe set AfgAmount-='{a}'");
                            // inserting data into Expenses table 
                            my_con.insert_data($"insert into Home_Expenses Values(N'{HE_des.Text}','Afg','{a}','{DateTime.Parse(HE_date.Text)}',0)");
                            my_con.con.Close();
                        }
                        else
                        {
                            MessageBox.Show("Sorry! there no enough Cash in Safe", "No Cash", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                       
                    }
                    else if (HE_pak_cur.Checked)
                    {
                        // the folwwing if block is for checking the cash in Safe 
                        if (getDec("Safe", "PakAmount", "ID", 1) >= a)
                        {
                            // updating safe while get payment from any custmer
                            my_con.update_data($"Update Safe set PakAmount-='{a}'");
                            // inserting data into Expenses table 
                            my_con.insert_data($"insert into Home_Expenses Values(N'{HE_des.Text}','Pak','{a}','{DateTime.Parse(HE_date.Text)}',0)");
                            my_con.con.Close();
                        }
                        else
                        {
                            MessageBox.Show("Sorry! there no enough Cash in Safe", "No Cash", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else if (HE_dol_cur.Checked)
                    {
                        // the folwwing if block is for checking the cash in Safe 
                        if (getDec("Safe", "DolAmount", "ID", 1) >= a)
                        {
                            // updating safe while get payment from any custmer
                            my_con.update_data($"Update Safe set DolAmount-='{a}'");
                            // inserting data into Expenses table 
                            my_con.insert_data($"insert into Home_Expenses Values(N'{HE_des.Text}','Dol','{a}','{DateTime.Parse(HE_date.Text)}',0)");
                            my_con.con.Close();
                        }
                        else
                        {
                            MessageBox.Show("Sorry! there no enough Cash in Safe", "No Cash", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                   
                    HE_amount.Text = "";
                    HE_des.Text = "";
                    Financial_Info();
                    fill_HE_LV();
                    get_expenses();
                    my_con.con.Close();
                    HE_undo.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Please enter a valid number", "Wrong input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please fill the boxes", "Empty Boxes", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShareSave_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (Adding.Checked)
            {
                MessageBox.Show("Added");
                if (decimal.TryParse(sharetxtBox.Text, out decimal amount) && description.Text != "" && amount!=0)
                {
                        if (sh_afg_cur.Checked)
                        {
                            // Updating Shareholde while adding amount to their account
                            my_con.update_data($"Update Shareholder set AfgAmount+='{amount}' where ShareH_ID='{cmb_share.SelectedValue}'");
                            // updating safe while Adding amount 
                            my_con.update_data($"Update Safe set AfgAmount+='{amount}'");
                            // inserting data to Adding table 
                            my_con.update_data($"insert into Adding Values('{cmb_share.SelectedValue}',N'{description.Text}','{amount}','Afg','{DateTime.Parse(Share_date.Text)}')");
                            my_con.con.Close();
                        }

                        else if (sh_dol_cur.Checked)
                        {
                            // Updating Shareholde while adding amount to their account
                            my_con.update_data($"Update Shareholder set DolAmount+='{amount}' where ShareH_ID='{cmb_share.SelectedValue}'");
                            // updating safe while Adding amount 
                            my_con.update_data($"Update Safe set DolAmount+='{amount}'");
                            //  inserting data to Adding table 
                            my_con.update_data($"insert into Adding Values('{cmb_share.SelectedValue}',N'{description.Text}','{amount}','Dol','{DateTime.Parse(Share_date.Text)}')");
                            my_con.con.Close();
                        }
                        sharetxtBox.Text = "";
                        description.Text = "";
                        sh_afg_cur.Checked = true;
                        fill_shareH_LV();
                }
                else
                {
                    MessageBox.Show("Please enter a valid data!", "Action failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    sharetxtBox.Text = "";
                    sharetxtBox.Focus();

                }
                UAdding.Enabled = true;
            }
            else if (withdrawing.Checked)
            {
                

                if (decimal.TryParse(sharetxtBox.Text, out decimal amount) && description.Text != "")
                {
                   
                    
                    if (sh_afg_cur.Checked)
                    {
                        decimal shareAmount = (decimal)my_con.insert_data1($"select AfgAmount from Shareholder where ShareH_ID='{cmb_share.SelectedValue}'").ExecuteScalar();
                        if (amount <= getDec("Safe", "AfgAmount", "ID", 1) && shareAmount>=amount && amount!=0)
                        {
                            // Updating Shareholde while withdrawing amount to their account
                            my_con.update_data($"Update Shareholder set AfgAmount-='{amount}' where ShareH_ID='{cmb_share.SelectedValue}'");
                            // updating safe while Adding amount 
                            my_con.update_data($"Update Safe set AfgAmount-='{amount}'");
                            //  inserting data to withdrawing table 
                            my_con.insert_data($"insert into Withdrawing Values('{cmb_share.SelectedValue}',N'{description.Text}','{amount}','Afg','{DateTime.Parse(Share_date.Text)}')");
                            my_con.con.Close();
                        }
                        else
                            MessageBox.Show("Sorry! there is no enough Cash in Safe or shareholder account is less than amount", "Lack of Amount", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    }

                    else if (sh_dol_cur.Checked)
                    {
                        
                        decimal shareAmount =(decimal) my_con.insert_data1($"select isnull(DolAmount,0) from Shareholder where ShareH_ID='{cmb_share.SelectedValue}'").ExecuteScalar();

                        if (amount <= getDec("Safe", "DolAmount", "ID", 1) && shareAmount >= amount && amount!=0)
                        {
                            // Updating Shareholde while withdrawing amount to their account
                            my_con.update_data($"Update Shareholder set DolAmount-='{amount}' where ShareH_ID='{cmb_share.SelectedValue}'");
                            // updating safe while Adding amount 
                            my_con.update_data($"Update Safe set DolAmount-='{amount}'");
                            //  inserting data to withdrawing table 
                            my_con.insert_data($"insert into Withdrawing Values('{cmb_share.SelectedValue}',N'{description.Text}','{amount}','Dol','{DateTime.Parse(Share_date.Text)}')");
                            my_con.con.Close();
                        }
                        else
                            MessageBox.Show("Sorry! there is no enough Cash in Safe or shareholder account is less than amount", "Lack of Amount", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);

                    }

                    sh_afg_cur.Checked = true;
                    sharetxtBox.Text = "";
                    description.Text = "";
                    UWithdrawing.Enabled = true;
                    get_expenses();
                    fill_OE_LV();
                    my_con.con.Close();
                }
                else
                {
                    MessageBox.Show("Please enter a valid Data!", "Action failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    shareAmount.Focus();
                }

                fill_shareH_LV();
            }
            // Add_Office();
        }
       private void fill_shareH_LV()
       {

            shareH_result_LV.Items.Clear();
              my_con = new MyConnection("Tawheed_Basit");
              DataTable dt=my_con.select_data($"select* from Shareholder");
              foreach (DataRow row in dt.Rows)
              {
                  ListViewItem lvi = new ListViewItem(row["Name"].ToString());
                  lvi.SubItems.Add(row["F_Name"].ToString());
                  lvi.SubItems.Add(row["Phone_No"].ToString());
                  lvi.SubItems.Add(farmat_value(row["AfgAmount"].ToString()));
                  lvi.SubItems.Add(farmat_value(row["DolAmount"].ToString()));
                  lvi.SubItems.Add(farmat_value(row["Profit_per"].ToString()));     
                  shareH_result_LV.Items.Add(lvi);
              }
              my_con.con.Close(); 
        }

        private void Button9_Click(object sender, EventArgs e)
        {
            


        }

        private void OE_afg_cur_CheckedChanged(object sender, EventArgs e)
        {
            if (OE_afg_cur.Checked)
            {
                OE_month_expenses.Text = farmat_value(get_month_expenses("Office_Expenses", "Afg", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
                my_con.con.Close();
            }
        }

        private void OE_pak_cur_CheckedChanged(object sender, EventArgs e)
        {
            if (OE_pak_cur.Checked)
            {
                OE_month_expenses.Text = farmat_value(get_month_expenses("Office_Expenses", "Pak", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
                my_con.con.Close();
            }
        }

        private void OE_dol_cur_CheckedChanged(object sender, EventArgs e)
        {
            if (OE_dol_cur.Checked)
            {
                OE_month_expenses.Text = farmat_value(get_month_expenses("Office_Expenses", "Dol", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
            }
            my_con.con.Close();
        }

        private void HE_afg_cur_CheckedChanged(object sender, EventArgs e)
        {
            if (HE_afg_cur.Checked)
                HE_month_expenses.Text = farmat_value(get_month_expenses("Home_Expenses", "Afg", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
            my_con.con.Close();
        }

        private void HE_pak_cur_CheckedChanged(object sender, EventArgs e)
        {
            if (HE_pak_cur.Checked)
                HE_month_expenses.Text = farmat_value(get_month_expenses("Home_Expenses", "Pak", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
            my_con.con.Close();
        }

        private void HE_dol_cur_CheckedChanged(object sender, EventArgs e)
        {
            if (HE_dol_cur.Checked)
                HE_month_expenses.Text = farmat_value(get_month_expenses("Home_Expenses", "Dol", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
        }
        private void get_expenses()
        {
            if (OE_dol_cur.Checked)
            {
                OE_month_expenses.Text = farmat_value(get_month_expenses("Office_Expenses", "Dol", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
            }
            else if (OE_pak_cur.Checked)
            {
                OE_month_expenses.Text = farmat_value(get_month_expenses("Office_Expenses", "Pak", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
            }
            else if (OE_afg_cur.Checked)
            {
                OE_month_expenses.Text = farmat_value(get_month_expenses("Office_Expenses", "Afg", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
            }
            if (HE_afg_cur.Checked)
                HE_month_expenses.Text = farmat_value(get_month_expenses("Home_Expenses", "Afg", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
            else if (HE_pak_cur.Checked)
                HE_month_expenses.Text = farmat_value(get_month_expenses("Home_Expenses", "Pak", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
            else if (HE_dol_cur.Checked)
                HE_month_expenses.Text = farmat_value(get_month_expenses("Home_Expenses", "Dol", get_exact_date("Year"), get_exact_date("Month"), get_exact_date("Day")).ToString());
            my_con.con.Close();
        }

        private void UndoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if(dr== DialogResult.Yes)
            {
                my_con = new MyConnection("Tawheed_Basit");
                my_con = new MyConnection("Tawheed_Basit");
                my_con = new MyConnection("Tawheed_Basit");
                int id = my_con.get_last_id("select isnull(max(Sale_ID),0) from sale");
                int qunatity = my_con.get_last_id($"select Quantity from Sale where Sale_ID='{id}'");
                int product_ID = my_con.get_last_id($"select Product_ID from Sale where Sale_ID='{id}'");
                string cur = (string)my_con.insert_data1($"select Currency from Sale where Sale_ID='{id}'").ExecuteScalar();
                decimal Total = (decimal)my_con.insert_data1($"select Total from Sale where Sale_ID='{id}'").ExecuteScalar();
                
                // Updating Safe back to old amount 
                if (cur == "Afg")
                {
                    // Updating Safe while get money from any teller
                    my_con.update_data($"Update Safe set AfgAmount-='{Total}'");
                    // updating Teller 
                }
                else if (cur == "Pak")
                {
                    // Updating Safe while get money from any teller
                    my_con.update_data($"Update Safe set PakAmount-='{Total}'");
                    // updating Teller 
                }
                else if (cur == "Dol")
                {
                    // Updating Safe while get money from any teller
                    my_con.update_data($"Update Safe set DolAmount-='{Total}'");
                    // updating Teller 
                }
                //  updating stock back and adding the privous sold quantity
                my_con.update_data($"update stock set Remain_pro+='{qunatity}' where Product_ID='{product_ID}'");
                my_con.delete_data($"delete Sale where Sale_ID='{id}'");
                MessageBox.Show("Operation was undone", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                my_con.con.Close();
                my_con.con.Close();
                my_con.con.Close();
                fill_sale_LV();
                fill_Stock();
                
                
                sale_undo.Enabled = false;
            }
        }

       

        private void Ex_undo_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            int id = my_con.get_last_id("Select isnull(max(ID),0) from Exchange");
            DialogResult dr = MessageBox.Show("Are you sure", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dr == DialogResult.Yes)
            {
                // ==================================================== The follwing code is to update Teller Table back ======================================||
                string fromcur = (string)my_con.insert_data1($"select [From] from Exchange where ID='{id}'").ExecuteScalar();
                string tocur = (string)my_con.insert_data1($"select [To] from Exchange where ID='{id}'").ExecuteScalar();
                decimal amount = (decimal)my_con.insert_data1($"select Amount from Exchange where ID='{id}'").ExecuteScalar();
                decimal total = (decimal)my_con.insert_data1($"select Total from Exchange where ID='{id}'").ExecuteScalar();
                int tid = my_con.get_last_id($"select Teller_ID from Exchange where ID='{id}'");
                if(fromcur=="Afg" && tocur == "Pak")
                {
                    my_con.update_data($"Update Teller set AfgAmount+='{amount}',PakAmount-='{total}' where Teller_ID='{tid}'");
                }
                else if(fromcur=="Afg" && tocur == "Dol")
                {
                    my_con.update_data($"Update Teller set AfgAmount+='{amount}',DolAmount-='{total}' where Teller_ID='{tid}'");

                }
                else if (fromcur == "Pak" && tocur == "Afg")
                {
                    my_con.update_data($"Update Teller set PakAmount+='{amount}',AfgAmount-='{total}' where Teller_ID='{tid}'");

                }
                else if (fromcur == "Pak" && tocur == "Dol")
                {
                    my_con.update_data($"Update Teller set PakAmount+='{amount}',DolAmount-='{total}' where Teller_ID='{tid}'");

                }
                else if (fromcur == "Dol" && tocur == "Pak")
                {
                    my_con.update_data($"Update Teller set DolAmount+='{amount}',PakAmount-='{total}' where Teller_ID='{tid}'");

                }
                else if (fromcur == "Dol" && tocur == "Afg")
                {
                    my_con.update_data($"Update Teller set DolAmount+='{amount}',AfgAmount-='{total}' where Teller_ID='{tid}'");

                }
                //=========================================================================================================================||
                my_con.delete_data($"delete from Exchange where ID='{id}'");
                my_con.con.Close();
                MessageBox.Show("Action perfrmed!");
                Ex_undo.Enabled = false;
                teller_recent_record();
            }

          
           
            
        }

        private void UndoChargingToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            int id = my_con.get_last_id("Select isnull(max(ID),0) from Vendor_pak_Charging");

            DialogResult dr = MessageBox.Show("Are you sure", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dr == DialogResult.Yes)
            {
                decimal amount = (decimal)my_con.insert_data1($"Select Amount from Vendor_pak_Charging where ID='{id}'").ExecuteScalar();
                int tid = my_con.get_last_id($"select isnull(Teller_ID,0) from Vendor_pak_Charging where ID='{id}'");
                int vid = my_con.get_last_id($"select Vend_ID from Vendor_pak_Charging where ID='{id}'");
                // the follwing if bolck is used to detect when vendor is filled from Teller 
                if (tid != 0)
                {
                    int expID = my_con.get_last_id($"select max(ID) from Office_Expenses where Teller_ID is not null");
                    decimal Ref_cost = getDec("Office_Expenses", "Amount", "ID", expID);
                    if (getStr("Vendor_pak_Charging", "Currency", "ID", id) == "Afg")
                    {
                        
                        // updating teller for get the cost of Reference
                        my_con.update_data($"Update Teller set AfgAmount+='{Ref_cost}' where Teller_ID='{tid}'");
                        // updating teller for transforming the Cash to Vendor
                        my_con.update_data($"Update Teller set AfgAmount+='{amount}' where Teller_ID='{tid}'");
                        my_con.update_data($"Update Vendor set AfgAmount-='{amount}' where Vend_ID='{vid}'");
                    }
                    else if (getStr("Vendor_pak_Charging", "Currency", "ID", id) == "Pak")
                    {
                        // updating teller for get the cost of Reference
                        my_con.update_data($"Update Teller set PakAmount+='{Ref_cost}' where Teller_ID='{tid}'");
                        // updating teller for transforming the Cash to Vendor
                        my_con.update_data($"Update Teller set PakAmount+='{amount}' where Teller_ID='{tid}'");
                        my_con.update_data($"Update Vendor set PakAmount-='{amount}' where Vend_ID='{vid}'");
                    }
                    else if (getStr("Vendor_pak_Charging", "Currency", "ID", id) == "Dol")
                    {
                        // updating teller for get the cost of Reference
                        my_con.update_data($"Update Teller set DolAmount+='{Ref_cost}' where Teller_ID='{tid}'");
                        // updating teller for transforming the Cash to Vendor
                        my_con.update_data($"Update Teller set DolAmount+='{amount}' where Teller_ID='{tid}'");
                        my_con.update_data($"Update Vendor set DolAmount-='{amount}' where Vend_ID='{vid}'");
                    }
                    my_con.delete_data($"delete from Office_Expenses where ID='{expID}'");
                    fill_OE_LV();
                    
                }
                // the follwing else bolck is used to detect when vendor is filled from Office 
                else
                {
                    if (getStr("Vendor_pak_Charging", "Currency", "ID", id) == "Afg")
                    {
                        my_con.update_data($"Update Safe set AfgAmount+='{amount}'");
                        my_con.update_data($"Update Vendor set AfgAmount-='{amount}' where Vend_ID='{vid}'");
                    }
                    else if (getStr("Vendor_pak_Charging", "Currency", "ID", id) == "Pak")
                    {
                        my_con.update_data($"Update Safe set PakAmount+='{amount}' ");
                        my_con.update_data($"Update Vendor set PakAmount-='{amount}' where Vend_ID='{vid}'");
                    }
                    else if (getStr("Vendor_pak_Charging", "Currency", "ID", id) == "Dol")
                    {
                        my_con.update_data($"Update Safe set DolAmount+='{amount}'");
                        my_con.update_data($"Update Vendor set DolAmount-='{amount}' where Vend_ID='{vid}'");
                    }
                    Financial_Info();
                    
                }
               
               
               
                my_con.delete_data($"delete from Vendor_pak_Charging where ID='{id}'");
                my_con.con.Close();
                MessageBox.Show("Action Performed!","Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
                V_undo.Enabled = false;
                fill_vendor_R_LV();
            }
        }

        private void UndoPurchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            
            //in next tow lines, I just  add data to stock and then delete from stock for avoiding problems
            DialogResult dr = MessageBox.Show("Are you sure", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dr == DialogResult.Yes)
            {
                //decimal exp;
                //decimal.TryParse(Pro_Expenses.Text, out exp);
               // my_con.insert_data($"insert into Stock Values('{stock_product.Text}','{stock_quantity.Text}','{decimal.Parse(stock_purchase.Text)}','{DateTime.Parse(office_date.Text)}','{stock_quantity.Text}','00001','Afghani','{exp}')");
               
                int id = my_con.get_last_id("Select isnull(max(Product_ID),0) from Stock");
                int vid = my_con.get_last_id($"Select isnull(Vend_ID,0) from Stock where Product_ID='{id}'");
                int qty = my_con.get_last_id($"select Quantity from Stock where Product_ID='{id}'");
                decimal price = (decimal)my_con.insert_data1($"select Purchase from Stock where Product_ID='{id}'").ExecuteScalar();

                if (getStr("Stock", "Currency", "Product_ID", id) == "Afg")
                {
                    my_con.update_data($"Update Vendor set AfgAmount+='{qty * price}' where Vend_ID='{vid}'");
                }
                else if (getStr("Stock", "Currency", "Product_ID", id) == "Pak")
                {
                    my_con.update_data($"Update Vendor set PakAmount+='{qty * price}' where Vend_ID='{vid}'");
                }
                else if (getStr("Stock", "Currency", "Product_ID", id) == "Dol")
                {
                    my_con.update_data($"Update Vendor set DolAmount+='{qty * price}' where Vend_ID='{vid}'");
                }
               
                my_con.delete_data($"delete from Stock where Product_ID='{id}'");
                //my_con.delete_data($"delete from Purchase where Purchase_ID='{id}'");
                // my_con.con.Close();
                MessageBox.Show("Action Performed!");
                Purchase_undo.Enabled = false;
                my_con.con.Close();
                fill_vendor_R_LV();
                fill_stock_Boxes();
                
            }
        }

     
        private string  getStr(string tbl,string col,string idname,int id)
        {
            my_con = new MyConnection("Tawheed_Basit");
            return (string)my_con.insert_data1($"select [{col}] from {tbl} where {idname}='{id}'").ExecuteScalar();
        }
        private decimal getDec(string tbl, string col, string idname, int id)
        {
            my_con = new MyConnection("Tawheed_Basit");
            return (decimal)my_con.insert_data1($"select [{col}] from {tbl} where {idname}='{id}'").ExecuteScalar();
        }
        private void OfficeExpensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dr == DialogResult.Yes)
            {
                my_con = new MyConnection("Tawheed_Basit");

                int id = my_con.get_last_id("select isnull(max(ID),0) from Office_Expenses");
                if (getStr("Office_Expenses","Currency","ID",id) == "Afg")
                {
                    // Updating Safe while get money from any teller
                    my_con.update_data($"Update Safe set AfgAmount+='{getDec("Office_Expenses","Amount","ID",id)}'");
                   
                }
                else if (getStr("Office_Expenses", "Currency", "ID", id) == "Pak")
                {
                    // Updating Safe while get money from any teller
                    my_con.update_data($"Update Safe set PakAmount+='{getDec("Office_Expenses", "Amount", "ID", id)}'");
                    
                }
                else if (getStr("Office_Expenses", "Currency", "ID", id) == "Dol")
                {
                    // Updating Safe while get money from any teller
                    my_con.update_data($"Update Safe set DolAmount+='{getDec("Office_Expenses", "Amount", "ID", id)}'");
                   
                }
                my_con.delete_data($"delete from Office_Expenses where ID='{id}'");
                my_con.con.Close();
                OE_undo.Enabled = false;
                fill_OE_LV();
                
                get_expenses();
                MessageBox.Show("Action Performed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void HE_undo_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dr == DialogResult.Yes)
            {
                my_con = new MyConnection("Tawheed_Basit");
                int id = my_con.get_last_id("select isnull(max(ID),0) from Home_Expenses");
                if (getStr("Home_Expenses", "Currency", "ID", id) == "Afg")
                {
                    // Updating Safe while get money from any teller
                    my_con.update_data($"Update Safe set AfgAmount+='{getDec("Home_Expenses", "Amount", "ID", id)}'");

                }
                else if (getStr("Home_Expenses", "Currency", "ID", id) == "Pak")
                {
                    // Updating Safe while get money from any teller
                    my_con.update_data($"Update Safe set PakAmount+='{getDec("Home_Expenses", "Amount", "ID", id)}'");

                }
                else if (getStr("Home_Expenses", "Currency", "ID", id) == "Dol")
                {
                    // Updating Safe while get money from any teller
                    my_con.update_data($"Update Safe set DolAmount+='{getDec("Home_Expenses", "Amount", "ID", id)}'");

                }
                my_con.delete_data($"delete from Home_Expenses where ID='{id}'");
                my_con.con.Close();
                HE_undo.Enabled = false;
                fill_HE_LV();
                
                get_expenses();
                MessageBox.Show("Action Performed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        private void P_Quantity_TextChanged(object sender, EventArgs e)
        {
            if (PPurchase.Text != "")
            {
                if (decimal.TryParse(PPurchase.Text, out decimal pur) && int.TryParse(P_Quantity.Text, out int quan))
                {
                    pTotal.Text = (pur * quan).ToString();
                }
            }
        }

        private void PPurchase_TextChanged(object sender, EventArgs e)
        {
            if (P_Quantity.Text != "")
            {
                if (decimal.TryParse(PPurchase.Text, out decimal pur) && int.TryParse(P_Quantity.Text, out int quan))
                {
                    pTotal.Text = (pur * quan).ToString();
                }
            }
        }

        private void Button11_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (old_pass.Text != "" && user_name1.Text!="")
            {
                old_pass_error.Visible = false;
                DataTable dt= my_con.select_data($"select isnull(User_ID,0) from User_Login where Password='{old_pass.Text}' and User_Name='{user_name1.Text}'");
                if (dt.Rows.Count> 0)
                {

                    old_pass_error.Visible = false;
                    if (new_pass.Text != "")
                    {
                        if(new_pass.TextLength>7 && new_pass.TextLength < 17)
                        {
                            strong_pass.Visible = false;
                            if (new_pass.Text != confirm_pass.Text)
                            {
                                confirm_pass_error.Visible = true;
                                confirm_pass.Focus();
                            }
                            else
                            {
                                confirm_pass_error.Visible = false;
                                DialogResult dr = MessageBox.Show("Are you sure?", "Action need confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                                if (dr == DialogResult.Yes)
                                {
                                    my_con.update_data($"update User_Login set Password='{new_pass.Text}' where Password='{old_pass.Text}'");
                                    my_con.con.Close();
                                    MessageBox.Show("Password was changed successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    old_pass.Text = "";
                                    new_pass.Text = "";
                                    confirm_pass.Text = "";
                                }
                            }
                        }
                        else
                        {
                            strong_pass.Visible = true;
                        }
                    }
                    else
                    {
                        new_pass_error.Visible = true;
                    }
                  
                }
                else
                {
                       old_pass_error.Visible = true;
                       old_pass.Focus();
                }

            }
            else
            {
                old_pass_error.Visible = true;
                
            }

        }

        private void Show_pass1_CheckedChanged(object sender, EventArgs e)
        {
            if (show_pass1.Checked)
            {
                old_pass.UseSystemPasswordChar = false;
                new_pass.UseSystemPasswordChar = false;
            }
            else
            {
                old_pass.UseSystemPasswordChar = true;
                new_pass.UseSystemPasswordChar = true;
            }
        }

        private void Log_out_Click(object sender, EventArgs e)
        {
           
            Form1 frm = new Form1();
            frm.Show();
            this.Close();
        }
        private void fill_cash_of_Products()
        {
            afgCoP.Text = farmat_value(GetProductAmount("Afg").ToString());
            pakCoP.Text = farmat_value(GetProductAmount("Pak").ToString());
            dolCoP.Text = farmat_value(GetProductAmount("Dol").ToString());
        }
        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(rdboffice.Checked)
            {
                this.button4.Location = new System.Drawing.Point(258, 474);
                cmb_CT.Visible = false;
                teller_label.Visible = false;
            }
            else
            {
                this.button4.Location = new System.Drawing.Point(258, 531);
                cmb_CT.Visible = true;
                teller_label.Visible = true;
                fill_combo(cmb_CT, "Teller", "Name", "Teller_ID");
            }
        }

        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                Name_txt.Enabled = false;
                cmb_cus.Enabled = true;
                Name_txt.Text = "";
            }
            else{
                Name_txt.Enabled = true;
                cmb_cus.Enabled = false;
                Name_txt.Text = "";
            }
        }

        private void Adding_CheckedChanged(object sender, EventArgs e)
        {
            if (Adding.Checked)
            {
                shareGBox.Text = "ADDING WEALTH";

            }
        }

        private void Withdrawing_CheckedChanged(object sender, EventArgs e)
        {
            if (withdrawing.Checked)
            {
                shareGBox.Text= "WITHDRAWING WEALTH";

            }
        }
        private void CustomerReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Cus_Report frm = new frm_Cus_Report();
            frm.ShowDialog();
        }

        private void OfficeExpensesRepToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reports.Frm_OE_rpt frm = new Reports.Frm_OE_rpt();
            frm.ShowDialog();
        }

        private void HomeExpensesRepToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reports.Frm_HE_rpt frm = new Reports.Frm_HE_rpt();
            frm.ShowDialog();
        }

        private void ShareholderRepToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
           Reports.frmShareHRpt frm = new Reports.frmShareHRpt();
            frm.ShowDialog();
        }

        private void PrintBillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reports.frm_Bill frm = new Reports.frm_Bill();
            frm.ShowDialog();
        }

        private void CheckProfitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Statistics.frm_statistics frm = new Statistics.frm_statistics();
            frm.ShowDialog();
        }
        private void VendorReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reports.frmVend_report frm = new Reports.frmVend_report();
            frm.ShowDialog();
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            Cus_Pay_LV.Items.Clear();
          

            DataTable dt = my_con.select_data($"Select Cus_ID,Name,Last_Name from Customer where Name like '%{cusSearch.Text}%'");
            foreach (DataRow row in dt.Rows)
            {
                ListViewItem lvi = new ListViewItem(row["Name"].ToString());
                lvi.SubItems.Add(row["Last_Name"].ToString());
                if (GetLastPay(row["Cus_ID"].ToString()) == 0)
                {
                    lvi.SubItems.Add("No Pyament");
                    lvi.SubItems.Add("00-00-0000");
                }
                else
                {
                    lvi.SubItems.Add(farmat_value((GetLastPay(row["Cus_ID"].ToString())).ToString()));
                    //string a = row["Date"].ToString().Remove(row["Date"].ToString().IndexOf(" "));
                    DateTime dateT = GetLastPayDate(row["Cus_ID"].ToString());
                    string date = dateT.ToString().Remove(dateT.ToString().IndexOf(" "));
                    lvi.SubItems.Add(date);
                }
                decimal afg = GetCustomer(row["Cus_ID"].ToString(), "Afg");
                lvi.SubItems.Add(farmat_value(afg.ToString()));
                decimal pak = GetCustomer(row["Cus_ID"].ToString(), "Pak");
                lvi.SubItems.Add(farmat_value(pak.ToString()));
                decimal dol = GetCustomer(row["Cus_ID"].ToString(), "Dol");
                lvi.SubItems.Add(farmat_value(dol.ToString()));
                Cus_Pay_LV.Items.Add(lvi);
            }
        }

        private void UpdateOfficeEx_Click(object sender, EventArgs e)
        {
            if (updateOfficeEx.Checked)
            {
                btn_OfficeUpadate.Visible = true;
                button2.Visible = false;
                updateHomeEx.Checked = false;
                btn_HomeUpdate.Visible = false;
                button3.Visible = true;
            }
            else
            {
                btn_OfficeUpadate.Visible = false;
                button2.Visible = true;
               
            }
        }

        private void UpdateHomeEx_Click(object sender, EventArgs e)
        {
            if (updateHomeEx.Checked)
            {
                button3.Visible = false;
                btn_HomeUpdate.Visible = true;
                updateOfficeEx.Checked = false;
                btn_OfficeUpadate.Visible = false;
                button2.Visible = true;
            }
            else
            {
                button3.Visible = true ;
                btn_HomeUpdate.Visible = false;
            }
        }

        private void CPUndo_Click(object sender, EventArgs e)
        {
            CPUndo.Enabled = false;
            my_con = new MyConnection("Tawheed_Basit");
            int ID = my_con.get_last_id($"select max(ID) from Cus_Payment");
            int tid = my_con.get_last_id($"select isnull(Teller_ID,0) from Cus_Payment where ID='{ID}'");
            // ================================== updaing Safe while doing undone operation ========================================
            if (getStr("Cus_Payment", "Distination", "ID", ID) == "Office")
            {
                if (getStr("Cus_Payment", "Currency", "ID", ID) == "Afg")
                {
                    // Updating Safe while get money from any teller
                    my_con.update_data($"Update Safe set AfgAmount-='{getDec("Cus_Payment", "Amount", "ID", ID)}'");

                }
                else if (getStr("Cus_Payment", "Currency", "ID", ID) == "Pak")
                {
                    // Updating Safe while get money from any teller
                    my_con.update_data($"Update Safe set PakAmount-='{getDec("Cus_Payment", "Amount", "ID", ID)}'");

                }
                else if (getStr("Cus_Payment", "Currency", "ID", ID) == "Dol")
                {
                    // Updating Safe while get money from any teller
                    my_con.update_data($"Update Safe set DolAmount-='{getDec("Cus_Payment", "Amount", "ID", ID)}'");

                }
            }
            // =====================================================================================================================


            if (tid != 0)
            {
                // =========================   This code is used to update the Teller Records when it distinition is Teller
                string cur1 = (string)my_con.insert_data1($"select Currency from Cus_Payment where ID='{ID}'").ExecuteScalar();
                decimal amount1 = (decimal)my_con.insert_data1($"select Amount from Cus_Payment where ID='{ID}'").ExecuteScalar();
                if(cur1=="Afg")
                my_con.update_data($"update Teller set AfgAmount-='{amount1}' where Teller_ID='{tid}'");
                else if (cur1 == "Pak")
                    my_con.update_data($"update Teller set PakAmount-='{amount1}' where Teller_ID='{tid}'");
                else if (cur1 == "Dol")
                    my_con.update_data($"update Teller set DolAmount-='{amount1}' where Teller_ID='{tid}'");
            }
           

                decimal amount = (decimal)my_con.insert_data1($"select Amount from Cus_Payment where ID='{ID}'").ExecuteScalar();
                string cur = (string)my_con.insert_data1($"select Currency from Cus_Payment where ID='{ID}'").ExecuteScalar();
                int cid = my_con.get_last_id($"select Cus_ID from Cus_Payment where ID='{ID}'");
                if (cur == "Afg")
                {
                    my_con.update_data($"update customer set AfgAmount+='{amount}' where Cus_ID='{cid}'");
                }
                else if (cur == "Pak")
                {
                    my_con.update_data($"update customer set PakAmount+='{amount}' where Cus_ID='{cid}'");
                }
                else if (cur == "Dol")
                {
                    my_con.update_data($"update customer set DolAmount+='{amount}' where Cus_ID='{cid}'");
                }
                my_con.delete_data($"delete from Cus_Payment where ID='{ID}'");
            MessageBox.Show("Action performed","Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void TC_undo_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            int id = my_con.get_last_id($"select isnull(max(ID),0) from Teller_afg_Charging");
          DialogResult dr=MessageBox.Show("Are you sure?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr==DialogResult.Yes)
            {
                

                // ====================================== the follwing code is for udpating Teller while clicking undo button ========================================
                string cur = (string)my_con.insert_data1($"select Currency from Teller_afg_Charging where ID='{id}'").ExecuteScalar();
                decimal amount = (decimal)my_con.insert_data1($"select Amount from Teller_afg_Charging where ID='{id}'").ExecuteScalar();
                int tid = my_con.get_last_id($"select Teller_ID from Teller_afg_Charging where ID='{id}'");
                if (cur == "Afg")
                {
                    my_con.update_data($"update Teller set AfgAmount-='{amount}' where Teller_ID='{tid}'");
                }
                else if (cur == "Pak")
                {
                    my_con.update_data($"update Teller set PakAmount-='{amount}' where Teller_ID='{tid}'");
                }
                else if (cur == "Dol")
                {
                    my_con.update_data($"update Teller set DolAmount-='{amount}' where Teller_ID='{tid}'");
                }
                // ========================================================================================================================||

                // 00000000000000000000000000000000000000000000000 the follwing code is for udpating Safe while clicking undo button 000000000000000000000000000000000
                if (cur == "Afg")
                {
                    my_con.update_data($"update Safe set AfgAmount+='{amount}'");
                }
                else if (cur == "Pak")
                {
                    my_con.update_data($"update Safe set PakAmount+='{amount}'");
                }
                else if (cur == "Dol")
                {
                    my_con.update_data($"update Safe set DolAmount+='{amount}'");
                }
                // 000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000
                my_con.delete_data($"delete from Teller_afg_Charging where ID='{id}'");
                MessageBox.Show("Action Performed Successfully1", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            TC_undo.Enabled = false;
        }

        private void TellerReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reports.frmTeller frm = new Reports.frmTeller();
            frm.ShowDialog();
        }

        private void DeleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saleupdate.Checked)
            {
                btnsaleUpdate.Visible = true;

            }
            else
            {
                btnsaleUpdate.Visible = false;
            }
        }
        int saleID;
        private void Sale_LV_DoubleClick(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (saleupdate.Checked)
            { // this if block is taken to sure whick action is going to be peformed
                
                ListViewItem lv = sale_LV.SelectedItems[0];
                int.TryParse(lv.SubItems[0].Text, out saleID);
                int pid = my_con.get_last_id($"select Product_ID from Sale where Sale_ID='{saleID}'");
                
                int rmp = my_con.get_last_id($"select Remain_Pro from Stock where Product_ID='{pid}'");
                if (rmp != 0)
                {
                    int checkCus = (int)my_con.insert_data1($"select isnull(Cus_ID,0) from Sale where Sale_ID='{saleID}'").ExecuteScalar();
                    if (checkCus != 0)
                    {
                        checkBox1.Checked = true;
                    }
                    
                    sale_quantity.Text = lv.SubItems[3].Text;
                    sale_price.Text = lv.SubItems[5].Text;
                    advance.Text = lv.SubItems[6].Text;
                    sale_balance.Text = lv.SubItems[7].Text;
                    sale_total.Text = lv.SubItems[8].Text;
                }
                else
                {
                    MessageBox.Show("Sorry! We can't update the record. It is expired. \n Try to use Undo button", "The whole Product sold", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
               
                
            }
            // Deleting any row in Sale Table 
            else if (sale_delete.Checked)
            {
                ListViewItem lv = sale_LV.SelectedItems[0];
                int.TryParse(lv.SubItems[0].Text, out saleID);
                DialogResult dr= MessageBox.Show("Do you realy want to delete?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    string cur = lv.SubItems[4].Text;
                    decimal paid = getDec("Sale", "Paid", "Sale_ID", saleID);
                    decimal.TryParse(lv.SubItems[7].Text, out decimal unpaid);
                    int PID = my_con.get_last_id($"select Product_ID from Sale Where Sale_ID='{saleID}'");
                    int.TryParse(lv.SubItems[3].Text, out int qty);
                    int checkCus = (int)my_con.insert_data1($"select isnull(Cus_ID,0) from Sale where Sale_ID='{saleID}'").ExecuteScalar();
                    if (checkCus != 0)
                    {  // the if blcok is taken to check the customer whether he is registered or not to update his account accordingly
                        if (cur == "Afg")
                        {
                            my_con.update_data($"update Customer set AfgAmount-='{unpaid}' where Cus_ID='{checkCus}'");
                        }
                        else if (cur == "Pak")
                        {
                            my_con.update_data($"update Customer set PakAmount-='{unpaid}' where Cus_ID='{checkCus}'");
                        }
                        else if (cur == "Dol")
                        {
                            my_con.update_data($"update Customer set DolAmount-='{unpaid}' where Cus_ID='{checkCus}'");
                        }
                    }
                    // follwing if blocks are taken to update the safe 
                        
                    if (cur == "Afg")
                    {
                        my_con.update_data($"Update Safe set AfgAmount-='{paid}'");
                    }
                    else if (cur == "Pak")
                    {
                       
                        my_con.update_data($"Update Safe set PakAmount-='{paid}'");
                    }
                    else
                    {
                        my_con.update_data($"Update Safe set DolAmount-='{paid}'");
                    }
                    my_con.update_data($"update Stock set Remain_Pro+='{qty}' where Product_ID='{PID}'");
                    my_con.delete_data($"delete from Sale where Sale_ID='{saleID}'");
                    fill_sale_LV();
                    Financial_Info();
                    Fill_CusPayLV();
                    fill_Stock();
                    sale_delete.Checked = false;
                    MessageBox.Show("Data Deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
       
        private void BtnsaleUpdate_Click(object sender, EventArgs e)
        {
            DialogResult dr1 = MessageBox.Show("Are you realy sure to update?", "Confirmatin", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            my_con = new MyConnection("Tawheed_Basit");
            

            if (dr1 == DialogResult.Yes)
            {
                
                //  =================================================================  Reupdate the customer safe and stock  ============================================================

                // the following if statement is for confirming the values of textboxes if it is valid or not;
                if (int.TryParse(sale_quantity.Text, out int a) && decimal.TryParse(sale_price.Text, out decimal c) && decimal.TryParse(advance.Text, out decimal b) && a!=0 && c!=0)
                {
                    decimal total = a * c;
                    decimal unpaid = total -b;
                    int qty1 = my_con.get_last_id($"select Quantity from Sale where Sale_ID='{saleID}'");
                    int PID1 = my_con.get_last_id($"select Product_ID from Sale where Sale_ID='{saleID}'");
                    int checkStock;
                    my_con.update_data($"update Stock set Remain_Pro+='{qty1}' where Product_ID='{PID1}'");
                    int p=my_con.get_last_id($"select Remain_Pro from Stock where Product_ID='{PID1}'");
                   
                    try
                    {
                     
                        checkStock = update_stock_for_sale(cmb_pro1.SelectedValue.ToString(), sale_quantity.Text);
                        
                    }
                    catch (Exception)
                    {
                        checkStock = 0;
                    }
                    // if check stock retrun zero value it means there is no more product availible in stock;
                    if (checkStock == 0)
                    {
                        MessageBox.Show("There is no enough Product in stock");
                        my_con.update_data($"update Stock set Remain_Pro-='{qty1}' where Product_ID='{PID1}'");
                        sale_total.Text = "";
                    }
                    else
                    {
                        //000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000
                        int checkCus = (int)my_con.insert_data1($"select isnull(Cus_ID,0) from Sale where Sale_ID='{saleID}'").ExecuteScalar();
                        decimal unpaid1 = getDec("Sale", "Unpaid", "Sale_ID", saleID);
                        decimal paid1 = getDec("Sale", "Paid", "Sale_ID", saleID);
                        
                        string cur1 = getStr("Sale", "Currency", "Sale_ID", saleID);
                        
                        if (checkCus != 0)
                        {
                            if (cur1 == "Afg")
                            {
                                my_con.update_data($"update Customer set AfgAmount-='{unpaid1}' where Cus_ID='{checkCus}'");
                            }
                            else if (cur1 == "Pak")
                            {
                                my_con.update_data($"update Customer set PakAmount-='{unpaid1}' where Cus_ID='{checkCus}'");
                            }
                            else if (cur1 == "Dol")
                            {
                                my_con.update_data($"update Customer set DolAmount-='{unpaid1}' where Cus_ID='{checkCus}'");
                            }
                        }
                        // follwing if blocks are taken to update the safe 

                        if (cur1 == "Afg")
                        {
                            my_con.update_data($"Update Safe set AfgAmount-='{paid1}'");
                        }
                        else if (cur1 == "Pak")
                        {

                            my_con.update_data($"Update Safe set PakAmount-='{paid1}'");
                        }
                        else
                        {
                            my_con.update_data($"Update Safe set DolAmount-='{paid1}'");
                        }
                       
                      //000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000


                       
                        // the following if block taken for whether the customer is registered or not. if so, the block is working for
                        if (checkBox1.Checked)
                        {
                            my_con.update_data($"update Stock set Remain_Pro-='{sale_quantity.Text}' where Product_ID='{cmb_pro1.SelectedValue}'");
                            stock_qty.Text = my_con.get_last_id($"Select Remain_Pro from stock where Product_ID={cmb_pro1.SelectedValue}").ToString();
                            my_con.con.Close();
                            DialogResult dr = MessageBox.Show("Do you want to print Slip?", "Choices", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            // this dialog Result is taken for confirming if slip printed or not or cancel
                            if (dr == DialogResult.No || dr == DialogResult.Yes)
                            {
                                if (sale_afg_cur.Checked)
                                {
                                    my_con.update_data($"Update Safe set AfgAmount+='{decimal.Parse(advance.Text)}'");
                                    my_con.update_data($"update Customer set AfgAmount+='{unpaid}' where Cus_ID='{cmb_cus.SelectedValue}'");
                                    my_con.insert_data($"Update Sale set Cus_ID='{cmb_cus.SelectedValue}',Product_ID='{cmb_pro1.SelectedValue}',Quantity='{sale_quantity.Text}',Currency='Afg',Price='{decimal.Parse(sale_price.Text)}',Paid='{decimal.Parse(advance.Text)}',Unpaid='{unpaid}',Total='{total}' where Sale_ID='{saleID}'");

                                }
                                else if (sale_pak_cur.Checked)
                                {
                                    my_con.update_data($"Update Safe set PakAmount+='{decimal.Parse(advance.Text)}'");
                                    my_con.update_data($"update Customer set PakAmount+='{unpaid}' where Cus_ID='{cmb_cus.SelectedValue}'");
                                    my_con.insert_data($"Update Sale set Cus_ID='{cmb_cus.SelectedValue}',Product_ID='{cmb_pro1.SelectedValue}',Quantity='{sale_quantity.Text}',Currency='Pak',Price='{decimal.Parse(sale_price.Text)}',Paid='{decimal.Parse(advance.Text)}',Unpaid='{unpaid}',Total='{total}',[Date]='{DateTime.Parse(sale_date.Text)}' where Sale_ID='{saleID}'");

                                }
                                else if (sale_dol_cur.Checked)
                                {
                                    my_con.update_data($"Update Safe set DolAmount+='{decimal.Parse(advance.Text)}'");
                                    my_con.update_data($"update Customer set DolAmount+='{unpaid}' where Cus_ID='{cmb_cus.SelectedValue}'");
                                    my_con.insert_data($"Update Sale set Cus_ID='{cmb_cus.SelectedValue}',Product_ID='{cmb_pro1.SelectedValue}',Quantity='{sale_quantity.Text}',Currency='Dol',Price='{decimal.Parse(sale_price.Text)}',Paid='{decimal.Parse(advance.Text)}',Unpaid='{unpaid}',Total='{total}',[Date]='{DateTime.Parse(sale_date.Text)}' where Sale_ID='{saleID}'");

                                }
                                saleupdate.Checked = false;
                                btnsaleUpdate.Visible = false;
                                Name_txt.Text = "";
                                sale_price.Text = "";
                                Fill_CusPayLV();
                                sale_quantity.Text = "";
                                sale_total.Text = "";
                                sale_balance.Text = "";
                                fill_cash_of_Products();
                                if (dr == DialogResult.Yes)
                                {

                                    frm_slip_rpt frm = new frm_slip_rpt(saleID.ToString());
                                    frm.ShowDialog();

                                }
                            }



                        }
                        // the following else block is uesd to insert data into sale about the  customer is not registered
                        else
                        {

                            
                                // this dialog Result is taken for confirming if slip printed or not or cancel
                                DialogResult dr = MessageBox.Show("Do you want to print Slip?", "Choices", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                                if (dr == DialogResult.No || dr == DialogResult.Yes)
                                {
                                    my_con.update_data($"update Stock set Remain_Pro-='{sale_quantity.Text}' where Product_ID='{cmb_pro1.SelectedValue}'");
                                    my_con.con.Close();
                                    if (sale_afg_cur.Checked)
                                    {
                                        my_con.update_data($"Update Safe set AfgAmount+='{decimal.Parse(advance.Text)}'");
                                        my_con.insert_data($"Update Sale set Name='{Name_txt.Text}',Product_ID='{cmb_pro1.SelectedValue}',Quantity='{sale_quantity.Text}',Currency='Afg',Price='{decimal.Parse(sale_price.Text)}',Paid='{decimal.Parse(advance.Text)}',Unpaid='{unpaid}',Total='{total}',[Date]='{DateTime.Parse(sale_date.Text)}' where Sale_ID='{saleID}'");

                                    }
                                    else if (sale_pak_cur.Checked)
                                    {
                                        my_con.update_data($"Update Safe set PakAmount+='{decimal.Parse(advance.Text)}'");
                                        my_con.insert_data($"Update Sale set Name='{Name_txt.Text}',Product_ID='{cmb_pro1.SelectedValue}',Quantity='{sale_quantity.Text}',Currency='Pak',Price='{decimal.Parse(sale_price.Text)}',Paid='{decimal.Parse(advance.Text)}',Unpaid='{unpaid}',Total='{total}',[Date]='{DateTime.Parse(sale_date.Text)}' where Sale_ID='{saleID}'");

                                    }
                                    else if (sale_dol_cur.Checked)
                                    {
                                        my_con.update_data($"Update Safe set DolAmount+='{decimal.Parse(advance.Text)}'");
                                        my_con.insert_data($"Update Sale set Name='{Name_txt.Text}',Product_ID='{cmb_pro1.SelectedValue}',Quantity='{sale_quantity.Text}',Currency='Dol',Price='{decimal.Parse(sale_price.Text)}',Paid='{decimal.Parse(advance.Text)}',Unpaid='{unpaid}',Total='{total}',[Date]='{DateTime.Parse(sale_date.Text)}' where Sale_ID='{saleID}'");

                                    }
                                    saleupdate.Checked = false;
                                btnsaleUpdate.Visible = false;
                                Name_txt.Text = "";
                                    sale_price.Text = "";
                                    advance.Text = "";
                                    sale_quantity.Text = "";
                                    sale_total.Text = "";
                                    sale_balance.Text = "";
                                fill_cash_of_Products();
                                if (dr == DialogResult.Yes)
                                    {

                                        frm_slip_rpt frm = new frm_slip_rpt(saleID.ToString());
                                        frm.ShowDialog();

                                    }
                                }

                        }

                        my_con.con.Close();
                        
                        fill_sale_LV();
                        fill_Stock();

                       
                    }
                }
                else
                {
                    MessageBox.Show("Enter a valid amount, please!", "Wrong Input", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }



            }
            else
                MessageBox.Show("Please first enter data ", "Alert!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
        

            // ============================================================================================================================

        
    }

        string PRN;

        private void Stock_LV_DoubleClick(object sender, EventArgs e)
        {
            if (OCupdate.Checked)
            {
                my_con = new MyConnection("Tawheed_Basit");

               
                ListViewItem lv = Stock_LV.SelectedItems[0];
                PRN = lv.SubItems[5].Text;
               
                stock_product.Text = lv.SubItems[0].Text;
                stock_quantity.Text = lv.SubItems[1].Text;
                stock_purchase.Text = lv.SubItems[2].Text;
                stock_vendor.Text = (string)my_con.insert_data1($"select Name from stock left join Vendor on stock.Vend_ID=Vendor.Vend_ID where pro_reg_no='{PRN}'").ExecuteScalar();
                pro_reg_no.Text = lv.SubItems[5].Text;
                cache.Text = lv.SubItems[3].Text;
            }
        }

        private void OCupdate_Click(object sender, EventArgs e)
        {
            if (OCupdate.Checked)
            {
                btnstockupdate.Visible = true;

            }
            else
                btnstockupdate.Visible = false;
        }

        private void Btnstockupdate_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (pro_reg_no.Text != "" && decimal.TryParse(pro_reg_no.Text, out decimal a) && cache.Text != "" )
            {
                if (stock_product.Text != "")
                {
                    int pid = my_con.get_last_id($"select Product_ID from Stock where pro_reg_no='{PRN}'");
                    // updating Stock Table
                    my_con.update_data($"update Stock set pro_reg_no='{pro_reg_no.Text}',Stock=N'{cache.Text}',where pro_reg_no='{PRN}'");
                    // reupdate safe table
                  
                    MessageBox.Show("Updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    btnstockupdate.Visible = false;
                    OCupdate.Checked = false;
                    my_con.con.Close();
                    fill_stock_Boxes();
                    fill_Stock();
                    fill_sale_combo();
                    fill_cash_of_Products();
                    pro_reg_no.Text = "";
                    cache.Text = "";
                  
                }
                else
                {
                    MessageBox.Show("Please first buy Product!", "Empty Box", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            else
            {
                MessageBox.Show("Invalid Data", "Empty Box", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void Refresh1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fill_OE_LV();
            fill_HE_LV();
            Financial_Info();
            OE_amount.Text = "";
            OE_des.Text = "";
            HE_amount.Text = "";
            HE_des.Text = "";
            get_expenses();



        }

        private void RefreshToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Financial_Info();
            Fill_CusPayLV();
            pay_Amount.Text = "";
            teller_recent_record();
            fill_combo(cmb_customer, "Customer", "Name", "Cus_ID");
           
            fill_combo(cmb_CT, "Teller", "Name", "Teller_ID");
        }

        private void RefreshToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            teller_recent_record();
            Financial_Info();
            TCAmount.Text = "";
            Ex_Amount.Text = "";
            Ex_Rate.Text = "";
            Ex_Total.Text = "";
            fill_combo(teller_cmb, "Teller", "Name", "Teller_ID");
            fill_combo(cmb_ExTeller, "Teller", "Name", "Teller_ID");
        }

        private void RefreshToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            fill_vendor_R_LV();
            Hawalah_No.Text = "";
            teller_recent_record();
            VC_amount.Text = "";
            PPurchase.Text = "";
            P_Quantity.Text = "";
            pTotal.Text = "";
            fill_stock_Boxes();
            fill_combo(cmb_teller, "Teller", "Name", "Teller_ID");
            fill_combo(cmb_vendor, "Vendor", "Name", "Vend_ID");
            fill_combo(cmb_pvendor, "Vendor", "Name", "Vend_ID");
        }

        private void RefreshToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            fill_shareH_LV();
            Financial_Info();
            description.Text = "";
            sharetxtBox.Text = "";
            fill_combo(cmb_share, "Shareholder", "Name", "shareH_ID");
        }

        private void RefreshToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            fill_Stock();
            Financial_Info();
            pro_reg_no.Text = "";

            cache.Text = "";
            teller_recent_record();
            fill_combo(cmb_Office, "Teller", "Name", "Teller_ID");
            office_amount.Text = "";
        }

        private void Rdboffice_CheckedChanged(object sender, EventArgs e)
        {
            if (rdboffice.Checked)
            {
                this.button4.Location = new System.Drawing.Point(258, 474);
                cmb_CT.Visible = false;
                teller_label.Visible = false;
            }
            else
            {
                this.button4.Location = new System.Drawing.Point(258, 531);
                cmb_CT.Visible = true;
                teller_label.Visible = true;
                fill_combo(cmb_CT, "Teller", "Name", "Teller_ID");
            }
        }

        private void Rdbteller_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbteller.Checked)
            {
                this.button4.Location = new System.Drawing.Point(258, 531);
                cmb_CT.Visible = true;
                teller_label.Visible = true;
                fill_combo(cmb_CT, "Teller", "Name", "Teller_ID");

             
            }
            else
            {
                this.button4.Location = new System.Drawing.Point(258, 474);
                cmb_CT.Visible = false;
                teller_label.Visible = false;
            }
        }

        private void RefreshToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            Financial_Info();
            
            
        }

        private void Button12_Click(object sender, EventArgs e)
        {
            Reports.frm_Bill frm = new Reports.frm_Bill();
            frm.ShowDialog();
            billID++;
            sale_Id.Text=billID.ToString();
            Name_txt.Text = "";
            btnPrint.Visible = false;
        }

        private void Sale_afg_cur_CheckedChanged(object sender, EventArgs e)
        {
            if (sale_afg_cur.Checked)
            {
                my_con = new MyConnection("Tawheed_Basit");
                int sid = my_con.get_last_id("select isnull(max(Sale_ID),0) from Sale");
                string cur = "";
                if (sid != 0)
                    cur = getStr("Sale", "Currency", "Sale_ID", sid);
                if (btnPrint.Visible && cur != "Afg")
                {
                    MessageBox.Show("while changing the currency type, please first print the bill", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void Sale_pak_cur_CheckedChanged(object sender, EventArgs e)
        {
            

            if (sale_pak_cur.Checked)
            {
                my_con = new MyConnection("Tawheed_Basit");
                int sid = my_con.get_last_id("select isnull(max(Sale_ID),0) from Sale");
                string cur = "";
                if (sid != 0)
                    cur = getStr("Sale", "Currency", "Sale_ID", sid);
                if (btnPrint.Visible && cur != "Pak")
                {
                    MessageBox.Show("while changing the currency type, please first print the bill", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void Sale_dol_cur_CheckedChanged(object sender, EventArgs e)
        {
           
            if (sale_dol_cur.Checked)
            {
                my_con = new MyConnection("Tawheed_Basit");
                int sid = my_con.get_last_id("select isnull(max(Sale_ID),0) from Sale");
                string cur="";
                if (sid!=0)
                      cur = getStr("Sale", "Currency", "Sale_ID", sid);
                if (btnPrint.Visible && cur != "Dol")
                {
                    MessageBox.Show("while changing the currency type, please first print the bill", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            billID = my_con.get_last_id($"select isnull(max(Bill_ID),0)+1 from Bill_Table");
            sale_Id.Text = billID.ToString();
            btnPrint.Visible = false;
            MessageBox.Show("New Bill started", "New Bill", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            cmb_teller.Enabled = false;
            Hawalah_No.Enabled = false;
        }

        private void RdTeller_CheckedChanged(object sender, EventArgs e)
        {
            cmb_teller.Enabled = true;
            Hawalah_No.Enabled = true;
        }

        private void NotificationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ntf = new Notification();
            ntf.ShowDialog();
        }

        private void Button9_Click_1(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            if (decimal.TryParse(office_amount.Text, out decimal amo) && amo!=0)
            {
                if (rdOfficeteller.Checked)
                {

                    if (office_afg_cur.Checked)
                    {
                        try
                        {
                            my_con.insert_data($"insert into Office_Charging(Teller_ID,Amount,Currency,Date) Values ('{cmb_Office.SelectedValue}','{amo}','Afg','{DateTime.Parse(office_date.Text)}')");
                            // Updating Safe while get money from any teller
                            my_con.update_data($"Update Safe set AfgAmount+='{amo}'");
                            // updating Teller 
                            my_con.update_data($"update Teller set AfgAmount-='{amo}' where Teller_ID='{cmb_Office.SelectedValue}'");

                            office_amount.Text = "";
                            my_con.con.Close();
                            UTO.Enabled = true;
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("No Teller found", "Empty", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                        }
                      
                    }
                    else if (office_pak_cur.Checked)
                    {
                        try
                        {
                            my_con.insert_data($"insert into Office_Charging(Teller_ID,Amount,Currency,Date) Values ('{cmb_Office.SelectedValue}','{amo}','Pak','{DateTime.Parse(office_date.Text)}')");

                            // Updating Safe while get money from any teller
                            my_con.update_data($"Update Safe set PakAmount+='{amo}'");
                            // updating Teller 
                            my_con.update_data($"update Teller set PakAmount-='{amo}' where Teller_ID='{cmb_Office.SelectedValue}'");
                            office_amount.Text = "";
                            my_con.con.Close();
                            UTO.Enabled = true;
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("No Teller found", "Empty", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                        }
                       
                    }
                    else if (office_dol_cur.Checked)
                    {
                        try
                        {
                            my_con.insert_data($"insert into Office_Charging(Teller_ID,Amount,Currency,Date) Values ('{cmb_Office.SelectedValue}','{amo}','Dol','{DateTime.Parse(office_date.Text)}')");

                            // Updating Safe while get money from any teller
                            my_con.update_data($"Update Safe set DolAmount+='{amo}'");
                            // updating Teller 
                            my_con.update_data($"update Teller set DolAmount-='{amo}' where Teller_ID='{cmb_Office.SelectedValue}'");
                            office_amount.Text = "";
                            my_con.con.Close();
                            UTO.Enabled = true;
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("No Teller found", "Empty", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                        }
                       
                    }
                    Financial_Info();
                }
                else
                {  // the else block is used to Return Cash from Vendor

                    if (office_afg_cur.Checked)
                    {
                        try
                        {
                            // Updating Safe while get money from any teller
                            my_con.update_data($"Update Safe set AfgAmount+='{amo}'");
                            // updating Teller 
                            my_con.update_data($"update Vendor set AfgAmount-='{amo}' where Vend_ID='{cmb_Office.SelectedValue}'");
                            my_con.insert_data($"insert into Office_Charging(Amount,Currency,Date,Vend_ID) Values ('{amo}','Afg','{DateTime.Parse(office_date.Text)}','{cmb_Office.SelectedValue}')");
                            office_amount.Text = "";
                            my_con.con.Close();
                            UVO.Enabled = true;
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("No Vendor found", "Empty", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                        }
                       
                    }
                    else if (office_pak_cur.Checked)
                    {
                        try
                        {
                            // Updating Safe while get money from any teller
                            my_con.update_data($"Update Safe set PakAmount+='{amo}'");
                            // updating Teller 
                            my_con.update_data($"update Vendor set PakAmount-='{amo}' where Vend_ID='{cmb_Office.SelectedValue}'");
                            my_con.insert_data($"insert into Office_Charging(Amount,Currency,Date,Vend_ID) Values ('{amo}','Pak','{DateTime.Parse(office_date.Text)}','{cmb_Office.SelectedValue}')");
                            office_amount.Text = "";
                            my_con.con.Close();
                            UVO.Enabled = true;
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("No Vendor found", "Empty", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                        }
                       
                    }
                    else if (office_dol_cur.Checked)
                    {
                        try
                        {
                            // Updating Safe while get money from any teller
                            my_con.update_data($"Update Safe set DolAmount+='{amo}'");
                            // updating Teller 
                            my_con.update_data($"update Vendor set DolAmount-='{amo}' where Vend_ID='{cmb_Office.SelectedValue}'");
                            my_con.insert_data($"insert into Office_Charging(Amount,Currency,Date,Vend_ID) Values ('{amo}','Dol','{DateTime.Parse(office_date.Text)}','{cmb_Office.SelectedValue}')");
                            office_amount.Text = "";
                            UVO.Enabled = true;
                            my_con.con.Close();
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("No Vendor found", "Empty", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                        }
                       
                    }
                    Financial_Info();
                }
            }
            else
            {
                MessageBox.Show("Invalid Value", "Value Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                office_amount.Text = "";
            }
        }

        private void Main_Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (remember)
            {
                DateTime now = DateTime.Now;
                File.WriteAllText("log.txt", now.ToString());
            }
           
        }

        private void RdOfficeteller_CheckedChanged(object sender, EventArgs e)
        {
            lblSender.Text = "Select Teller";
            fill_combo(cmb_Office, "Teller", "Name", "Teller_ID");
        }

        private void RdOfficevendor_CheckedChanged(object sender, EventArgs e)
        {
            lblSender.Text = "Select Vendor";
            fill_combo(cmb_Office, "Vendor", "Name", "Vend_ID");
        }

        private void UndoToolStripMenuItem2_Click(object sender, EventArgs e)
        {
          
        }

        private void GetDateDif()
        {
            string saleDate;
            DateTime currentDate;
            
            my_con = new MyConnection("Tawheed_Basit");
            //DateTime date = (DateTime)my_con.insert_data1($"select Date from Sale where Cus_ID is null and Total>Paid").ExecuteScalar();
            DataTable dt = my_con.select_data($"select Sale_ID as SID,Name,Currency as cur,Unpaid,Date from Sale where Cus_ID is null and Total>Paid");
            foreach(DataRow row in dt.Rows)
            {
                saleDate = row["Date"].ToString();
                currentDate = DateTime.Now;
                int dif = my_con.get_last_id($"select DateDiff(DD,'{saleDate}','{currentDate}')");
                if (dif > 0)
                {
                    Notification note = new Notification();
                    note.ShowDialog();
                }
            }
        }

       
        private void TellerChargingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //   Update_Teller frm = new Update_Teller();
            // frm.ShowDialog();
            MessageBox.Show("deleted");
        }

        private void UTO_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            int ID = my_con.get_last_id($"select max(ID) from Office_Charging");
            int tid = my_con.get_last_id($"select Teller_ID from Office_Charging where ID='{ID}'");
            string cur = getStr("Office_Charging", "Currency", "ID", ID);
            decimal amo = getDec("Office_Charging", "Amount", "ID", ID);
            DialogResult dr = MessageBox.Show("Do you want to undo the action?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                // UPdating Teller and Safe
                if (cur == "Afg")
                {
                    my_con.update_data($"Update Teller set AfgAmount+='{amo}' where Teller_ID='{tid}'");
                    my_con.update_data($"update Safe set AfgAmount-='{amo}'");
                }

                else if (cur == "Pak")
                {
                    my_con.update_data($"Update Teller set PakAmount+='{amo}' where Teller_ID='{tid}'");
                    my_con.update_data($"update Safe set PakAmount-='{amo}'");
                }

                else if (cur == "Dol")
                {
                    my_con.update_data($"Update Teller set DolAmount+='{amo}' where Teller_ID='{tid}'");
                    my_con.update_data($"update Safe set DolAmount-='{amo}'");
                }
                UTO.Enabled = false;
                // deteting records from Office Charging
                my_con.delete_data($"delete from Office_Charging where ID='{ID}'");
                MessageBox.Show("action undone", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UVO_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            int ID = my_con.get_last_id($"select max(ID) from Office_Charging");
            int vid = my_con.get_last_id($"select Vend_ID from Office_Charging where ID='{ID}'");
            string cur = getStr("Office_Charging", "Currency", "ID", ID);
            decimal amo = getDec("Office_Charging", "Amount", "ID", ID);
            DialogResult dr = MessageBox.Show("Do you want to undo the action?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                // UPdating Teller and Safe
                if (cur == "Afg")
                {
                    my_con.update_data($"Update Vendor set AfgAmount+='{amo}' where Teller_ID='{vid}'");
                    my_con.update_data($"update Safe set AfgAmount-='{amo}'");
                }

                else if (cur == "Pak")
                {
                    my_con.update_data($"Update Vendor set PakAmount+='{amo}' where Teller_ID='{vid}'");
                    my_con.update_data($"update Safe set PakAmount-='{amo}'");
                }

                else if (cur == "Dol")
                {
                    my_con.update_data($"Update Vendor set DolAmount+='{amo}' where Teller_ID='{vid}'");
                    my_con.update_data($"update Safe set DolAmount-='{amo}'");
                }
                UVO.Enabled = false;
                // deteting records from Office Charging
                my_con.delete_data($"delete from Office_Charging where ID='{ID}'");
                MessageBox.Show("action undone", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UAdding_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            int ID = my_con.get_last_id($"select max(ID) from Adding");
            int Shid = my_con.get_last_id($"select ShareH_ID from Adding where ID='{ID}'");
            string cur = getStr("Adding", "Currency", "ID", ID);
            decimal amo = getDec("Adding", "Amount", "ID", ID);
            DialogResult dr = MessageBox.Show("Do you want to undo the action?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                // UPdating Teller and Safe
                if (cur == "Afg")
                {
                    my_con.update_data($"Update Shareholder set AfgAmount-='{amo}' where ShareH_ID='{Shid}'");
                    my_con.update_data($"update Safe set AfgAmount-='{amo}'");
                }

                else if (cur == "Pak")
                {
                    my_con.update_data($"Update Shareholder set PakAmount-='{amo}' where ShareH_ID='{Shid}'");
                    my_con.update_data($"update Safe set PakAmount-='{amo}'");
                }

                else if (cur == "Dol")
                {
                    my_con.update_data($"Update Shareholder set DolAmount-='{amo}' where ShareH_ID='{Shid}'");
                    my_con.update_data($"update Safe set DolAmount-='{amo}'");
                }
                UAdding.Enabled = false;
                // deteting records from Office Charging
                my_con.delete_data($"delete from Adding where ID='{ID}'");
                MessageBox.Show("action undone Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UWithdrawing_Click(object sender, EventArgs e)
        {
            my_con = new MyConnection("Tawheed_Basit");
            int ID = my_con.get_last_id($"select max(ID) from Withdrawing");
            int Shid = my_con.get_last_id($"select ShareH_ID from Adding where ID='{ID}'");
            string cur = getStr("Withdrawing", "Currency", "ID", ID);
            decimal amo = getDec("Withdrawing", "Amount", "ID", ID);
            DialogResult dr = MessageBox.Show("Do you want to undo the action?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                // UPdating Teller and Safe
                if (cur == "Afg")
                {
                    my_con.update_data($"Update Shareholder set AfgAmount+='{amo}' where ShareH_ID='{Shid}'");
                    my_con.update_data($"update Safe set AfgAmount+='{amo}'");
                }

                else if (cur == "Pak")
                {
                    my_con.update_data($"Update Shareholder set PakAmount+='{amo}' where ShareH_ID='{Shid}'");
                    my_con.update_data($"update Safe set PakAmount+='{amo}'");
                }

                else if (cur == "Dol")
                {
                    my_con.update_data($"Update Shareholder set DolAmount+='{amo}' where ShareH_ID='{Shid}'");
                    my_con.update_data($"update Safe set DolAmount+='{amo}'");
                }
                UAdding.Enabled = false;
                // deteting records from Office Charging
                my_con.delete_data($"delete from Withdrawing where ID='{ID}'");
                MessageBox.Show("action undone Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OldRecordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
        Reports.FRMStatistics frm = new Reports.FRMStatistics();
            frm.ShowDialog();
        }


    }
}
    
    public class MyConnection
    {
   
        public SqlConnection con;
        private  SqlCommand com;
  
        public MyConnection(string db)
        {
            SqlConnection con = new SqlConnection();
            this.con = con;
           
            con.ConnectionString = $"Integrated Security=SSPI;Persist Security Info=False;Initial Catalog={db};Data Source=DESKTOP-IGE0O3F\\MYSERVER; Max Pool Size=200";
            this.con.Open();
        }
        private void create_connection()
        {


            com = new SqlCommand
            {
                Connection = con
            };


        }
        // the follwoing function is used to operate as actual operation as Inserting
        public void insert_data(string command)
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
        // the follwoing function is used to select rows from DB
        public SqlCommand insert_data1(string command)
        {


            create_connection();
               com.CommandText = command;

               com.ExecuteNonQuery();

               return com;
                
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

            using (SqlConnection con1 = new SqlConnection("Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=Tawheed_Basit;Data Source=DESKTOP-IGE0O3F\\MYSERVER; Max Pool Size=100;"))
            {
                con1.Open();
                using (SqlCommand com = new SqlCommand(command, con1))
                {
                    com.ExecuteNonQuery();
                }
            }
                    
                  
                
            }
        public DataTable select_data(string query)
        {
            //  create_connection();
            SqlConnection con1 = new SqlConnection("Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=Tawheed_Basit;Data Source=DESKTOP-IGE0O3F\\MYSERVER; Max Pool Size=100;");
            try
            {
                con1.Open();
                using (SqlCommand com = new SqlCommand(query, con1))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(com))
                    {
                        DataTable datatable = new DataTable();
                        adapter.Fill(datatable);
                        return datatable;
                    }
                }
            }
            finally
            {
                if (con1.State != ConnectionState.Closed)
                {
                    con1.Close();
                }
            }
          
          /*  con.Open();
            da = new SqlDataAdapter(command, con);
            dt = new DataTable();
            da.Fill(dt);
            return dt;*/
        }
        public int get_last_id(string command)
        {
           /* create_connection();
            com.CommandText = command;
            con.Open();
            int id = (int)com.ExecuteScalar();

            return id;*/
            using (SqlConnection con1 = new SqlConnection("Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=Tawheed_Basit;Data Source=DESKTOP-IGE0O3F\\MYSERVER; Max Pool Size=100;"))
            {
                con1.Open();
                using (SqlCommand com = new SqlCommand(command, con1))
                {
                    com.Connection = con1;

                    com.CommandText = command;
                    return (int)com.ExecuteScalar();
                }
                
               
            }
        }
    }
   

