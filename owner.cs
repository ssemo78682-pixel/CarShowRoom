using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Project_File_Processing
{
    public partial class owner : Form
    {
        public owner()
        {
            InitializeComponent();
        }
        int img_index = 0;
        Image[] car_images = new Image[3];
        //load cars images
        void load_car_images()
        {
            car_images[0] = Properties.Resources.car_1;
            car_images[1] = Properties.Resources.car_2;
            car_images[2] = Properties.Resources.car_3;
        }
        FileStream myFile;
        StreamReader sr;
        StreamWriter sw;
        string fileName = Path.Combine(Application.StartupPath, "cars.txt"); 
        SortedDictionary<int, string[]> cars = new SortedDictionary<int, string[]>();
        int currentIndex = 0;
        KeyValuePair<int, string[]>[] carList;//array of pair


        private void dgvCars_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void LoadCarsTable()
        {
            dgvCars.Columns.Clear();
            dgvCars.Rows.Clear();

            dgvCars.Columns.Add("id", "ID");
            dgvCars.Columns.Add("brand", "Brand");
            dgvCars.Columns.Add("model", "Model");
            dgvCars.Columns.Add("year", "Year");
            dgvCars.Columns.Add("color", "Color");
            dgvCars.Columns.Add("price", "Price");

            foreach (KeyValuePair<int, string[]> car in cars)
            {
                dgvCars.Rows.Add(car.Key, car.Value[0], car.Value[1],
                                 car.Value[2], car.Value[3], car.Value[4]);
            }
        }
        private Image GetCarImage(string imageName)
        {
            object img = Properties.Resources.ResourceManager.GetObject(imageName);

            if (img == null)
                return car_images[0];

            return (Image)img;
        }
        /// LOAD PREV DATA
        private void owner_Load(object sender, EventArgs e)
        {
            load_car_images();
            pictureBox1.Image = car_images[0];
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            cmbImage.Items.AddRange(new string[] { "car_1", "car_2", "car_3", "car_4" });
            cmbImage.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbImage.SelectedIndex = 0;

            if (File.Exists(fileName))
            {
                foreach (string line in File.ReadLines(fileName))
                {
                    string[] data = line.Split(',');
                    if (data.Length < 6) continue;
                    if (!int.TryParse(data[0], out int carId)) continue;

                    string img = data.Length >= 7 ? data[6] : "car_1";
                    cars[carId] = new string[] { data[1], data[2], data[3], data[4], data[5], img };
                }
            }
            carList = cars.ToArray();
            LoadCarsTable();
        }
        /// KEY DOWN ACTION
        /////////////////////////////////////////////////////////////////////////
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox2.Focus();
            }
        }
        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox3.Focus();
            }
        }
        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox4.Focus();
            }
        }
        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox5.Focus();
            }
        }
        private void textBox5_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox7.Focus();
            }
        }
        //////////////////////////////////////////////////////////////////////
        
        ///CHECK FOR ID
        private bool IsValidId()
        {
            if (!int.TryParse(textBox1.Text, out int id))
            {
                MessageBox.Show("Enter a valid ID");
                return false;
            }
            return true;
        }
        ///CLEAR FUNCTION
        private void ClearFields()
        {
            cmbImage.SelectedIndex = 0;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox7.Clear();
            textBox1.Focus();
        }
        ///EXIT BUTTON
        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        ///ADD BUTTON
        private void add_Click(object sender, EventArgs e)
        {
            if (!IsValidId()) return;

            int id = int.Parse(textBox1.Text);
            if (!cars.ContainsKey(id))
            {
                string[] data = {
                    textBox2.Text, // Brand
                    textBox3.Text, // Model
                    textBox4.Text, // Year
                    textBox5.Text, // Color
                    textBox7.Text, // Price
                    cmbImage.Text  // Image name
                };
                cars.Add(id, data);
                SaveFile();
                LoadCarsTable();
                carList = cars.ToArray();
                MessageBox.Show("Car Added Successfully");
                ClearFields();
            }
            else
            {
                MessageBox.Show("This ID Already Exists");
            }
        }
        private void SaveFile()
        {
            FileStream myFile = new FileStream(fileName, FileMode.Create, FileAccess.Write);
            StreamWriter sw = new StreamWriter(myFile);

            foreach (KeyValuePair<int, string[]> car in cars)
            {
                sw.Write(car.Key);

                foreach (string item in car.Value)
                {
                    sw.Write("," + item);
                }

                sw.WriteLine();
            }
            sw.Close();
            myFile.Close();
        }
        ///SEARCH BUTTON
        private void search_Click(object sender, EventArgs e)
        {
            if (!IsValidId()) return;

            int id = int.Parse(textBox1.Text);

            if (cars.ContainsKey(id))
            {
                string[] data = cars[id];

                textBox2.Text = data[0]; // Brand
                textBox3.Text = data[1]; // Model
                textBox4.Text = data[2]; // Year
                textBox5.Text = data[3]; // Color
                textBox7.Text = data[4]; // Price
                cmbImage.Text = data[5]; //image
                pictureBox1.Image = GetCarImage(data[5]);

                edit.Enabled = true;
                remove.Enabled = true;
            }
            else
            {
                MessageBox.Show("Car Not Found");
            }
        }
        ///REMOVE BUTTON
        private void remove_Click(object sender, EventArgs e)
        {
            if (!IsValidId()) return;

            int id = int.Parse(textBox1.Text);

            if (cars.Remove(id))
            {
                SaveFile();
                LoadCarsTable();
                carList = cars.ToArray();
                currentIndex--;

                edit.Enabled = false;
                remove.Enabled = false;

                MessageBox.Show("Car Deleted Successfully");
                ClearFields();
            }
            else
            {
                MessageBox.Show("Car Not Found");
            }
        }
        /// EDIT BUTTON
        private void edit_Click_1(object sender, EventArgs e)
        {
            if (!IsValidId()) return;

            int id = int.Parse(textBox1.Text);

            if (cars.ContainsKey(id))
            {
                string[] data = {
                    textBox2.Text, // Brand
                    textBox3.Text, // Model
                    textBox4.Text, // Year
                    textBox5.Text, // Color
                    textBox7.Text, // Price
                    cmbImage.Text  // Image name
                };

                cars[id] = data;

                SaveFile();
                LoadCarsTable();
                carList = cars.ToArray();

                MessageBox.Show("Car Updated Successfully");
            }
            else
            {
                MessageBox.Show("Car Not Found");
            }
        }
        /// READ BUTTON
        private void read_Click(object sender, EventArgs e)
        {
            carList = cars.ToArray();

            currentIndex = 0;
            read_nxt.Enabled = true;
            read_nxt_Click(sender, e);
        }
        /// READ NEXT BUTTON
        private void read_nxt_Click(object sender, EventArgs e)
        {
            if (currentIndex < carList.Length)
            {
                textBox1.Text = carList[currentIndex].Key.ToString();//id

                string[] data = carList[currentIndex].Value;

                textBox2.Text = data[0]; //Brand
                textBox3.Text = data[1]; //Model
                textBox4.Text = data[2]; //Year
                textBox5.Text = data[3]; //color
                textBox7.Text = data[4]; //price
                cmbImage.Text = data[5]; //image
                pictureBox1.Image = GetCarImage(data[5]);
                currentIndex++;
                edit.Enabled = true;
                remove.Enabled = true;
            }
            else
            {
                MessageBox.Show("No More Cars");
                ClearFields();
                read_nxt.Enabled = false;
                edit.Enabled = false;
                remove.Enabled = false;
            }
        }
        //////////////////////////////////////////////////////////////////////
        private void label5_Click(object sender, EventArgs e) { }
        private void brand_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void pictureBox10_Click(object sender, EventArgs e) { }
        private void pictureBox12_Click(object sender, EventArgs e){}
        private void pictureBox4_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void lbl_title_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        //read next image
        private void Read_nxt_Click(object sender, EventArgs e)
        {
            img_index = img_index + 1;
            if (img_index == car_images.Length)
            {
                img_index = 0;
            }
            pictureBox1.Image = car_images[img_index];
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Cleared");
            ClearFields();
            read_nxt.Enabled = false;
            edit.Enabled = false;
            remove.Enabled = false;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void dgvCars_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCars.Rows[e.RowIndex];

            textBox1.Text = row.Cells[0].Value.ToString();   // ID
            textBox2.Text = row.Cells[1].Value.ToString();   // Brand
            textBox3.Text = row.Cells[2].Value.ToString();   // Model
            textBox4.Text = row.Cells[3].Value.ToString();   // Year
            textBox5.Text = row.Cells[4].Value.ToString();   // Color
            textBox7.Text = row.Cells[5].Value.ToString();   // Price
            int id = int.Parse(row.Cells[0].Value.ToString());
            string img = cars[id][5];
            cmbImage.Text = img;
            pictureBox1.Image = GetCarImage(img);

            edit.Enabled = true;
            remove.Enabled = true;
        }

        private void cmbImage_SelectedIndexChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = GetCarImage(cmbImage.Text);
        }
    }
}
