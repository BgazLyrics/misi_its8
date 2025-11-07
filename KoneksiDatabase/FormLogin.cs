using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KoneksiDatabase.GlobalVariable;


namespace KoneksiDatabase
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();

                // Query untuk mencari user berdasarkan username
                SqlCommand cmd = new SqlCommand(
                    "SELECT Id, Username, Password FROM [User] WHERE Username = @user", conn);

                cmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim());

                SqlDataReader reader = cmd.ExecuteReader();

                // Cek apakah username-nya ada di database
                if (reader.Read())
                {
                    // Username ditemukan, lanjut cek password
                    string passwordDariDB = reader["Password"].ToString();
                    string passwordDariInput = txtPassword.Text.Trim();

                    // Bandingkan password
                    if (passwordDariDB == passwordDariInput)
                    {
                        // Password cocok! Login berhasil
                        LoggedInUserId = Convert.ToInt32(reader["Id"]);
                        LoggedInUsername = reader["Username"].ToString();
                        GlobalVariable.WaktuLogin = DateTime.Now;

                        FormMenuUtama formMenu = new FormMenuUtama();
                        this.Hide();
                        formMenu.ShowDialog();
                        this.Show();
                    }
                    else
                    {
                        // Username ada, tapi password salah
                        MessageBox.Show("Password salah.");
                    }
                }
                else
                {
                    // Username tidak ditemukan
                    MessageBox.Show("Akun tidak ditemukan.");
                }
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
