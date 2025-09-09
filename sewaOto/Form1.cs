using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LuckleeRental
{
    public partial class Form1 : Form
    {
        // Data mobil premium
        Dictionary<string, int> premiumCars = new Dictionary<string, int>()
        {
            { "Toyota Alphard", 1200000 },
            { "BMW X5", 2000000 },
            { "Mercedes Benz E300", 2500000 },
            { "Audi Q7", 2200000 },
            { "Lexus RX 350", 1800000 }
        };

        // Data mobil reguler
        Dictionary<string, int> regularCars = new Dictionary<string, int>()
        {
            { "Toyota Avanza", 400000 },
            { "Honda Brio", 350000 },
            { "Suzuki Ertiga", 450000 },
            { "Daihatsu Xenia", 400000 },
            { "Mitsubishi Xpander", 500000 }
        };

        public Form1()
        {
            InitializeComponent();

            // Isi jenis mobil
            comboBoxJenisMobil.Items.Add("Premium");
            comboBoxJenisMobil.Items.Add("Reguler");

            // Event handler
            comboBoxJenisMobil.SelectedIndexChanged += ComboBoxJenisMobil_SelectedIndexChanged;
            comboBoxNamaMobil.SelectedIndexChanged += ComboBoxNamaMobil_SelectedIndexChanged;
            buttonView.Click += ButtonView_Click;
        }

        private void ComboBoxJenisMobil_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxNamaMobil.Items.Clear();

            if (comboBoxJenisMobil.Text == "Premium")
            {
                foreach (var car in premiumCars.Keys)
                {
                    comboBoxNamaMobil.Items.Add(car);
                }
            }
            else if (comboBoxJenisMobil.Text == "Reguler")
            {
                foreach (var car in regularCars.Keys)
                {
                    comboBoxNamaMobil.Items.Add(car);
                }
            }
        }

        private void ComboBoxNamaMobil_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxJenisMobil.Text == "Premium" && premiumCars.ContainsKey(comboBoxNamaMobil.Text))
            {
                textBoxHargaSewa.Text = premiumCars[comboBoxNamaMobil.Text].ToString();
                comboBoxPajak.Text = "10%";
            }
            else if (comboBoxJenisMobil.Text == "Reguler" && regularCars.ContainsKey(comboBoxNamaMobil.Text))
            {
                textBoxHargaSewa.Text = regularCars[comboBoxNamaMobil.Text].ToString();
                comboBoxPajak.Text = "5%";
            }
        }

        private void ButtonView_Click(object sender, EventArgs e)
        {
            try
            {
                string namaPenyewa = textBoxNamaPenyewa.Text;
                string jenisMobil = comboBoxJenisMobil.Text;
                string namaMobil = comboBoxNamaMobil.Text;
                int lamaSewa = int.Parse(textBoxLamaSewa.Text);
                int hargaSewa = int.Parse(textBoxHargaSewa.Text);

                double pajak = jenisMobil == "Premium" ? 0.10 : 0.05;
                double total = (lamaSewa * hargaSewa) + (lamaSewa * hargaSewa * pajak);

                textBoxTotalBayar.Text = total.ToString("N0"); // format ribuan

                // Tampilkan di GroupBox Output
                lbloutput.Text =
                    "=== Lucklee Rental ===\n" +
                    $"Nama Penyewa : {namaPenyewa}\n" +
                    $"Jenis Mobil  : {jenisMobil}\n" +
                    $"Nama Mobil   : {namaMobil}\n" +
                    $"Harga Sewa   : Rp {hargaSewa:N0}\n" +
                    $"Lama Sewa    : {lamaSewa} Hari\n" +
                    $"Pajak        : {pajak * 100}%\n" +
                    $"Total Bayar  : Rp {total:N0}";
            }
            catch
            {
                MessageBox.Show("Mohon lengkapi data dengan benar!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
