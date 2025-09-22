using FormGiris.Data;
using FormGiris.Model;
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
    public partial class FormUyeGiris : Form
    {
        private TC_Check check = new TC_Check();
        private bool close = true;
        public FormUyeGiris()
        {
            InitializeComponent();
            panel_UyeGiris.Visible = true;
            panel_UyeKayit.Visible = false;
        }
        private void btn_KayitOl_Click(object sender, EventArgs e)
        {
            panel_UyeKayit.Visible = true;
        }

        private void btn_UyeGiris_Click(object sender, EventArgs e)
        {
            string tc = maskedTextBox_TC.Text.Trim();
            string sifre = txt_Sifreniz.Text.Trim();

            using (var context = new KutuphaneDbContext())
            {
                var uye = context.Uyeler.FirstOrDefault(u => u.Tc == tc && u.Sifre == sifre);

                if (uye != null)
                {
                    int uyeId = uye.Id; // Üyenin ID'si
                    MessageBox.Show($"Hoş geldiniz {uye.Ad} {uye.Soyad}!");

                    close = false;
                    FormOduncAlma form = new FormOduncAlma(uyeId);
                    form.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("TC veya şifre hatalı, lütfen tekrar deneyin.");
                }
            }
        }

        private void btn_UyeKayit_Click(object sender, EventArgs e)
        {
            check.setTC(maskedTextBox1_TC.Text.ToCharArray());

            if (check.getCheck())
            {
                using (var context = new KutuphaneDbContext())
                {
                    var uye = new Uye
                    {
                        Ad = txt_UyeAdi.Text,
                        Soyad = txt_UyeSoyadi.Text,
                        Tc = maskedTextBox1_TC.Text,
                        Telefon = maskedTextBox_Telefon.Text,
                        Sifre = txt_UyeSifre.Text
                    };

                    if (!context.Uyeler.Any(u => u.Tc == uye.Tc))
                    {
                        context.Uyeler.Add(uye);
                        context.SaveChanges();
                        int uyeId = uye.Id; // Yeni üyenin ID'si

                        MessageBox.Show("Kayıt başarılı! Ödünç alma paneline yönlendiriliyorsunuz.");

                        close = false;
                        FormOduncAlma form = new FormOduncAlma(uyeId);
                        form.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("TC Sistemde kayıtlı!");
                    }
                }
            }
            else
            {
                MessageBox.Show("Geçersiz tc!");
            }
        }

        private void FormUyeGiris_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (close)
            {
                Application.Exit();
            }
        }
    }
}
