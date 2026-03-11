using System;
using System.Windows.Forms;
namespace Modul3_103022400109
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNilaiAwal.Text) || cbSatuanAwal.SelectedItem == null || cbSatuanAkhir.SelectedItem == null)
            {
                MessageBox.Show("Belum ada data", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtNilaiAwal.Text, out double nilaiAwal))
            {
                MessageBox.Show("Nilai harus berupa angka", "Error Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string satuanAwal = cbSatuanAwal.SelectedItem.ToString();
            string satuanAkhir = cbSatuanAkhir.SelectedItem.ToString();

            double suhuCelcius = 0;
            switch (satuanAwal)
            {
                case "Celcius":
                    suhuCelcius = nilaiAwal; break;
                case "Fahrenheit":
                    suhuCelcius = (nilaiAwal - 32) * 5 / 9.0; break;
                case "Kelvin":
                    suhuCelcius = nilaiAwal - 273.15; break;
                case "Reamur":
                    suhuCelcius = nilaiAwal * 5 / 4.0; break;
            }

            double hasilKonversi = 0;
            switch (satuanAkhir)
            {
                case "Celcius":
                    hasilKonversi = suhuCelcius; break;
                case "Fahrenheit":
                    hasilKonversi = (suhuCelcius * 9 / 5.0) * 32; break;
                case "Kelvin":
                    hasilKonversi = suhuCelcius * 273.15; break;
                case "Reamur":
                    hasilKonversi = suhuCelcius * 4 / 5.0; break;
            }

            txtNilaiAkhir.Text = Math.Round(hasilKonversi, 2).ToString();
        }
    }
}
