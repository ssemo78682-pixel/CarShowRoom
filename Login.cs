using Project_File_Processing;
using System;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            ShowCustomer(false);
            ShowOwner(false);
            rdo_customer.CheckedChanged +=
            rdo_customer_CheckedChanged;
            rdo_owner.CheckedChanged +=
            rdo_owner_CheckedChanged;

        }
        private void txt_key_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_login_Click(sender, e);
            }
        }
        private void btn_login_Click(object sender, EventArgs e)
        {
            string usersFile = Path.Combine(Application.StartupPath, "users.txt");

            if (File.Exists(usersFile) == false)
            {
                MessageBox.Show("Users file not found");
                return;
            }
            StreamReader sr = new StreamReader(usersFile);
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                string[] field = line.Split(',');
                if (field.Length < 4) continue;

                if (rdo_owner.Checked && field[2] == "owner" && field[3] == txt_key.Text)
                {
                    MessageBox.Show("Welcome, Owner");

                    sr.Close();

                    Project_File_Processing.owner ownerForm =
                        new Project_File_Processing.owner();

                    this.Hide();
                    ownerForm.ShowDialog(); 
                    this.Close();

                    return;
                }
                if (rdo_customer.Checked && field[2] == "customer" && field[0] == txt_name.Text && field[1] == txt_number.Text)
                {
                    MessageBox.Show("Welcome, " + field[0]);
                    sr.Close();
                    Customer f = new Customer();
                    this.Hide();
                    f.ShowDialog();
                    this.Close();
                    return;
                }
            }

            sr.Close();
            MessageBox.Show("Wrong data, try again.");
        }
        
        private void ShowCustomer(bool visible)
        {
            lbl_name.Visible = visible;
            txt_name.Visible = visible;
            lbl_number.Visible = visible;
            txt_number.Visible = visible;
        }
        private void ShowOwner(bool visible)
        {
            lbl_key.Visible = visible;
            txt_key.Visible = visible;
        }
        private void rdo_customer_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_customer.Checked)
            {
                ShowCustomer(true);
                ShowOwner(false);
            }


        }

        private void rdo_owner_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_owner.Checked)
            {
                ShowOwner(true);
                ShowCustomer(false);
            }
        }

        private void Login_Load(object sender, EventArgs e) { }

        private void txt_key_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_login.PerformClick();
            }

        }

        private void txt_number_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_key_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_key_Click(object sender, EventArgs e)
        {

        }

        private void lbl_number_Click(object sender, EventArgs e)
        {

        }

        private void txt_name_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_name_Click(object sender, EventArgs e)
        {

        }

        private void txt_name_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_number.Focus();      
            }
        }

        private void txt_number_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_login.PerformClick(); 
            }
        }
    }
}