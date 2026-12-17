namespace WindowsFormsApp1
{
    partial class Login
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.rdo_customer = new System.Windows.Forms.RadioButton();
            this.rdo_owner = new System.Windows.Forms.RadioButton();
            this.lbl_name = new System.Windows.Forms.Label();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.lbl_number = new System.Windows.Forms.Label();
            this.txt_number = new System.Windows.Forms.TextBox();
            this.lbl_key = new System.Windows.Forms.Label();
            this.txt_key = new System.Windows.Forms.TextBox();
            this.btn_login = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // rdo_customer
            // 
            this.rdo_customer.AutoSize = true;
            this.rdo_customer.BackColor = System.Drawing.Color.Transparent;
            this.rdo_customer.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdo_customer.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.rdo_customer.Location = new System.Drawing.Point(259, 226);
            this.rdo_customer.Margin = new System.Windows.Forms.Padding(4);
            this.rdo_customer.Name = "rdo_customer";
            this.rdo_customer.Size = new System.Drawing.Size(159, 35);
            this.rdo_customer.TabIndex = 1;
            this.rdo_customer.Text = "Customer";
            this.rdo_customer.UseVisualStyleBackColor = false;
            this.rdo_customer.CheckedChanged += new System.EventHandler(this.rdo_customer_CheckedChanged);
            // 
            // rdo_owner
            // 
            this.rdo_owner.AutoSize = true;
            this.rdo_owner.BackColor = System.Drawing.Color.Transparent;
            this.rdo_owner.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdo_owner.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.rdo_owner.Location = new System.Drawing.Point(702, 226);
            this.rdo_owner.Margin = new System.Windows.Forms.Padding(4);
            this.rdo_owner.Name = "rdo_owner";
            this.rdo_owner.Size = new System.Drawing.Size(122, 35);
            this.rdo_owner.TabIndex = 2;
            this.rdo_owner.Text = "Owner";
            this.rdo_owner.UseVisualStyleBackColor = false;
            this.rdo_owner.CheckedChanged += new System.EventHandler(this.rdo_owner_CheckedChanged);
            // 
            // lbl_name
            // 
            this.lbl_name.AutoSize = true;
            this.lbl_name.BackColor = System.Drawing.Color.Transparent;
            this.lbl_name.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lbl_name.Location = new System.Drawing.Point(377, 305);
            this.lbl_name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(77, 29);
            this.lbl_name.TabIndex = 3;
            this.lbl_name.Text = "Name";
            this.lbl_name.Click += new System.EventHandler(this.lbl_name_Click);
            // 
            // txt_name
            // 
            this.txt_name.Location = new System.Drawing.Point(379, 336);
            this.txt_name.Margin = new System.Windows.Forms.Padding(4);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(349, 24);
            this.txt_name.TabIndex = 4;
            this.txt_name.TextChanged += new System.EventHandler(this.txt_name_TextChanged);
            this.txt_name.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_name_KeyDown);
            // 
            // lbl_number
            // 
            this.lbl_number.AutoSize = true;
            this.lbl_number.BackColor = System.Drawing.Color.Transparent;
            this.lbl_number.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_number.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lbl_number.Location = new System.Drawing.Point(377, 373);
            this.lbl_number.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_number.Name = "lbl_number";
            this.lbl_number.Size = new System.Drawing.Size(148, 24);
            this.lbl_number.TabIndex = 5;
            this.lbl_number.Text = "Phone number";
            this.lbl_number.Click += new System.EventHandler(this.lbl_number_Click);
            // 
            // txt_number
            // 
            this.txt_number.Location = new System.Drawing.Point(379, 400);
            this.txt_number.Margin = new System.Windows.Forms.Padding(4);
            this.txt_number.Name = "txt_number";
            this.txt_number.Size = new System.Drawing.Size(349, 24);
            this.txt_number.TabIndex = 6;
            this.txt_number.TextChanged += new System.EventHandler(this.txt_number_TextChanged);
            this.txt_number.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_number_KeyDown);
            // 
            // lbl_key
            // 
            this.lbl_key.AutoSize = true;
            this.lbl_key.BackColor = System.Drawing.Color.Transparent;
            this.lbl_key.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_key.ForeColor = System.Drawing.Color.White;
            this.lbl_key.Location = new System.Drawing.Point(377, 446);
            this.lbl_key.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_key.Name = "lbl_key";
            this.lbl_key.Size = new System.Drawing.Size(104, 24);
            this.lbl_key.TabIndex = 7;
            this.lbl_key.Text = " Pass Key";
            this.lbl_key.Click += new System.EventHandler(this.lbl_key_Click);
            // 
            // txt_key
            // 
            this.txt_key.Location = new System.Drawing.Point(380, 473);
            this.txt_key.Margin = new System.Windows.Forms.Padding(4);
            this.txt_key.Name = "txt_key";
            this.txt_key.Size = new System.Drawing.Size(349, 24);
            this.txt_key.TabIndex = 8;
            this.txt_key.TextChanged += new System.EventHandler(this.txt_key_TextChanged);
            this.txt_key.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_key_KeyDown_1);
            // 
            // btn_login
            // 
            this.btn_login.BackColor = System.Drawing.Color.Maroon;
            this.btn_login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_login.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_login.ForeColor = System.Drawing.Color.White;
            this.btn_login.Location = new System.Drawing.Point(379, 607);
            this.btn_login.Margin = new System.Windows.Forms.Padding(4);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(350, 49);
            this.btn_login.TabIndex = 9;
            this.btn_login.Text = "Login";
            this.btn_login.UseVisualStyleBackColor = false;
            this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1254, 750);
            this.Controls.Add(this.btn_login);
            this.Controls.Add(this.txt_key);
            this.Controls.Add(this.lbl_key);
            this.Controls.Add(this.txt_number);
            this.Controls.Add(this.lbl_number);
            this.Controls.Add(this.txt_name);
            this.Controls.Add(this.lbl_name);
            this.Controls.Add(this.rdo_owner);
            this.Controls.Add(this.rdo_customer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Welcome";
            this.Load += new System.EventHandler(this.Login_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private System.Windows.Forms.RadioButton rdo_customer;
        private System.Windows.Forms.RadioButton rdo_owner;
        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.Label lbl_number;
        private System.Windows.Forms.TextBox txt_number;
        private System.Windows.Forms.Label lbl_key;
        private System.Windows.Forms.TextBox txt_key;
        private System.Windows.Forms.Button btn_login;
    }
}
