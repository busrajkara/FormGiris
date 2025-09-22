using FormGiris.Data;
using FormGiris.Model;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KutuphaneProje
{
    public partial class FormOduncAlma : Form
    {
        private int uyeId;
        private bool close = true;
        public FormOduncAlma(int uyeId)
        {
            InitializeComponent();
            this.uyeId = uyeId;

            KategorileriYukle();
        }
        private void KategorileriYukle()
        {
            using (var context = new KutuphaneDbContext())
            {
                var kategoriler = context.Turler.Select(t => t.Ad).ToList();

                if (kategoriler.Count == 0)
                {
                    MessageBox.Show("Veritabanında hiç kategori yok!");
                }

                cmb_Kategori.DataSource = kategoriler;
            }
        }

        private void cmb_Kategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_Kategori.SelectedItem == null) return;

            using (var context = new KutuphaneDbContext())
            {
                var secilenKategori = cmb_Kategori.SelectedItem.ToString();

                var kitaplar = context.Kitaplar
                    .Include(k => k.Tur)
                    .Where(k => k.Tur.Ad.ToLower() == secilenKategori.ToLower())
                    .Select(k => new KitapViewModel
                    {
                        KitapId = k.Id,
                        Ad = k.Ad,
                        Yazar = k.Yazar,
                        Koken = k.Koken
                    }).ToList();

                dgv_Kitaplar.DataSource = kitaplar;
                dgv_Kitaplar.AutoGenerateColumns = true;
            }
        }



        private void btn_OduncAl_Click(object sender, EventArgs e)
        {
            if (dgv_Kitaplar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir kitap seçiniz.");
                return;
            }

            using (var context = new KutuphaneDbContext())
            {
                // Kullanıcı bul
                var uye = context.Uyeler.FirstOrDefault(u => u.Id == uyeId);
                if (uye == null) return;

                // Kaç kitabı var?
                int mevcutOdunc = context.OduncAlimlari
                    .Count(o => o.UyeId == uye.Id && o.OduncTarihi == null);

                if (mevcutOdunc >= 2)
                {
                    MessageBox.Show("En fazla 2 kitap ödünç alabilirsiniz.");
                    return;
                }

                // Kitap Id al
                if (dgv_Kitaplar.SelectedRows[0].Cells["KitapId"].Value == null)
                {
                    MessageBox.Show("Seçilen kitap geçersiz.");
                    return;
                }
                int kitapId = Convert.ToInt32(dgv_Kitaplar.SelectedRows[0].Cells["KitapId"].Value);

                // Gün sayısı kontrolü
                int gun = (int)numericUpDown1.Value;
                if (gun > 25)
                {
                    MessageBox.Show("En fazla 25 günlüğüne ödünç alabilirsiniz.");
                    return;
                }
                DateTime baslangic = dateTimePicker1.Value;
                DateTime iadeTarihi = baslangic.AddDays(gun);

                // Ödünç kaydı ekle
                var odunc = new Odunc
                {

                    KitapId = kitapId,
                    UyeId = uye.Id,
                    OduncTarihi = baslangic,

                };

                context.OduncAlimlari.Add(odunc);
                context.SaveChanges();

                MessageBox.Show("Kitap başarıyla ödünç alındı!");
            }
        }

        private void btn_Cikis_Click(object sender, EventArgs e)
        {
            close = false;
            FormUyeGiris form = new FormUyeGiris();
            form.Show();
            this.Close();
        }

        private void dgv_Kitaplar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_Kitaplar.SelectedRows.Count > 0)
            {
                var cellValue = dgv_Kitaplar.SelectedRows[0].Cells["KitapId"].Value;
                btn_OduncAl.Enabled = cellValue != null;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (var db = new KutuphaneDbContext())
            {
                dgv_Kitaplar.DataSource = db.Kitaplar.ToList();
            }
        }

        private void FormOduncAlma_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (close)
            {
                Application.Exit();
            }
        }
    }

    public class KitapViewModel
    {
        public int KitapId { get; set; }
        public string Ad { get; set; }
        public string Yazar { get; set; }
        public string Koken { get; set; }
    }
}
