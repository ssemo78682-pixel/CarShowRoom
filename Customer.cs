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

namespace Project_File_Processing
{
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
        }

        string carsFile = Path.Combine(Application.StartupPath, "cars.txt");
        string favFile = Path.Combine(Application.StartupPath, "favorites.txt");
        KeyValuePair<int, string[]>[] allCars = new KeyValuePair<int, string[]>[0];

        KeyValuePair<int, string[]>[] cars = new KeyValuePair<int, string[]>[0];
        int currentIndex = 0;
        bool showingFavorites = false;
        int img_index = 0;

        Image[] car_images = new Image[4];
        void load_car_images()
        {
            car_images[0] = Properties.Resources.car_1;
            car_images[1] = Properties.Resources.car_2;
            car_images[2] = Properties.Resources.car_3;
        }
        private Image GetCarImage(string imageName)
        {
            if (string.IsNullOrEmpty(imageName))
                return car_images[0];

            object img = Properties.Resources.ResourceManager.GetObject(imageName);

            return img as Image ?? car_images[0];
        }
        private void Customer_Load(object sender, EventArgs e)
        {
            load_car_images();

            pictureBox3.Image = car_images[0];
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            LoadAllCars();
        }
        private void LoadAllCars()
        {
            List<KeyValuePair<int, string[]>> temp = new List<KeyValuePair<int, string[]>>();

            if (File.Exists(carsFile))
            {
                foreach (string line in File.ReadLines(carsFile))
                {
                    string[] data = line.Split(',');

                    if (data.Length < 6) continue;
                    if (!int.TryParse(data[0], out int carId)) continue;

                    string img = data.Length >= 7 ? data[6] : "car_1";

                    string[] carData =
                    { data[1], data[2], data[3], data[4], data[5], img };

                    temp.Add(new KeyValuePair<int, string[]>(carId, carData));
                }
            }

            allCars = temp.ToArray();
        }
        ///CLEAR FUNCTION
        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox7.Clear();
            textBox1.Focus();
        }
        private void read_Click(object sender, EventArgs e)
        {
            List<KeyValuePair<int, string[]>> temp = new List<KeyValuePair<int, string[]>>();

            if (!File.Exists(carsFile))
            {
                MessageBox.Show("Cars file not found!");
                return;
            }

            LoadAllCars();
            cars = allCars;

            currentIndex = 0;
            showingFavorites = false;

            if (cars.Length == 0)
            {
                MessageBox.Show("No Cars Available!");
                return;
            }

            ShowCurrentCar();
        }
        private void ShowCurrentCar()
        {
            string[] data = cars[currentIndex].Value;

            textBox1.Text = cars[currentIndex].Key.ToString();
            textBox2.Text = data[0];
            textBox3.Text = data[1];
            textBox4.Text = data[2];
            textBox5.Text = data[3];
            textBox7.Text = data[4];

            pictureBox3.Image = GetCarImage(data[5]);
        }

        private void like_Click(object sender, EventArgs e)
        {
            if (cars.Length == 0)
            {
                MessageBox.Show("No Car Selected!");
                return;
            }

            int carId = cars[currentIndex].Key;

            if (File.Exists(favFile))
            {
                string[] favoriteIds = File.ReadAllLines(favFile);

                foreach (string id in favoriteIds)
                {
                    if (id == carId.ToString())
                    {
                        MessageBox.Show("This Car is Already in Favorites!");
                        return;
                    }
                }
            }

            File.AppendAllText(favFile, carId + Environment.NewLine);

            MessageBox.Show("Added to Favorites!");
        }
        private void favorites_Click(object sender, EventArgs e)
        {

            if (!File.Exists(favFile))
            {
                MessageBox.Show("No Favorites Found!");
                return;
            }

            string[] favoriteIds = File.ReadAllLines(favFile);

            List<KeyValuePair<int, string[]>> favoriteCars =
                new List<KeyValuePair<int, string[]>>();

            foreach (string id in favoriteIds)
            {
                if (!int.TryParse(id, out int carId))
                    continue;

                foreach (var car in cars)
                {
                    if (car.Key == carId)
                    {
                        favoriteCars.Add(car);
                        break;
                    }
                }
            }

            cars = favoriteCars.ToArray();

            currentIndex = 0;
            showingFavorites = true;

            if (cars.Length == 0)
            {
                MessageBox.Show("No Favorite Cars Found!");
                return;
            }

            ShowCurrentCar();
        }
        private void label6_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        private void nxt_Click(object sender, EventArgs e)
        {
            if (cars.Length == 0)
            {
                MessageBox.Show("No Cars Available!");
                return;
            }

            if (currentIndex < cars.Length - 1)
            {
                currentIndex++;
                ShowCurrentCar();
            }
            else
            {
                MessageBox.Show("No More Cars!");
                ClearFields();
            }
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

