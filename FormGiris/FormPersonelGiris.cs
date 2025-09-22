using FormGiris;
using FormGiris.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KutuphaneProje
{
    public partial class FormPersonelGiris : Form
    {
        private bool close = true;

        public FormPersonelGiris()
        {
            InitializeComponent();
            panel_Giris.Visible = true;
            panel_Menu.Visible = false;
        }

        private void btn_Giris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txt_KullaniciAdi.Text;
            string sifre = txt_PersonelSifre.Text;

            if (kullaniciAdi == "bacılar" && sifre == "1234")
            {
                panel_Giris.Visible = false;
                panel_Menu.Visible = true;
                MessageBox.Show("Giriş başarılı,Sizi admin paneline yönlendiriyorum.");

            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Kitaplar_Click(object sender, EventArgs e)
        {
            close = false;
            FormKitapDuzenle form = new FormKitapDuzenle();
            form.Show();
            this.Close();
        }

        private void btn_Uyeler_Click(object sender, EventArgs e)
        {
            using (var context = new KutuphaneDbContext())
            {
                var uyeler = context.Uyeler.ToList();
                dataGridView1.DataSource = uyeler;
            }
            dataGridView1.Visible = true;
        }

        private void btn_OduncKitaplar_Click(object sender, EventArgs e)
        {
            using (var context = new KutuphaneDbContext())
            {
                var oduncler = context.OduncAlimlari
                    .Select(o => new
                    {
                        o.Id,
                        Uye = o.Uye.Ad + " " + o.Uye.Soyad,
                        Kitap = o.Kitap.Ad,
                        o.OduncTarihi,
                    })
                    .ToList();

                dataGridView1.DataSource = oduncler;
            }
            dataGridView1.Visible = true;
        }

        private void btn_Cikis_Click(object sender, EventArgs e)
        {
            close = false;
            Form1 form = new Form1();
            form.Show();
            this.Close();
        }

        private void FormPersonelGiris_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (close)
            {
                Application.Exit();
            }
        }
    }
}
