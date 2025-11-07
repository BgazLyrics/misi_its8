using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KoneksiDatabase.GlobalVariable;


namespace KoneksiDatabase
{
    public partial class FormMenuUtama : Form
    {
        public FormMenuUtama()
        {
            InitializeComponent();
        }

        private void FormMenuUtama_Load(object sender, EventArgs e)
        {
            string waktuLogin = GlobalVariable.WaktuLogin.ToString("dd MMMM yyyy, HH:mm:ss");
            lblHalo.Text = $"Halo, {LoggedInUsername}!\n" + $"Login pada: {waktuLogin}\n" + "Apa yang ingin Anda lakukan hari ini?";
        }

        private void btnProduk_Click(object sender, EventArgs e)
        {
            FormProdukUtama form = new FormProdukUtama();
            form.ShowDialog();
        }

        private void btnTransaksi_Click(object sender, EventArgs e)
        {
            FormTransaksiPenjualan form = new FormTransaksiPenjualan();
            form.ShowDialog();
        }

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            FormLaporan form = new FormLaporan();
            form.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Konfirmasi sebelum logout (opsional tapi disarankan)
            DialogResult dialogResult = MessageBox.Show("Apakah Anda yakin ingin keluar?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            
                GlobalVariable.LoggedInUserId = 0;
                GlobalVariable.LoggedInUsername = "";

                this.Close();

        }
    }
}
