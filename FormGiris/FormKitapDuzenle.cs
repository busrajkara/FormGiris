using FormGiris;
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
    public partial class FormKitapDuzenle : Form
    {
        private bool close = true;
        public FormKitapDuzenle()
        {
            InitializeComponent();
        }
        private void FormKitapDuzenle_Load(object sender, EventArgs e)
        {
            Listele(dgvDuzenle);
            Listele(dgvSil);
            TurleriGetir();
            ListeleSil();
        }

        private void Listele(DataGridView dgv)
        {
            using (var context = new KutuphaneDbContext())
            {
                var kitaplar = context.Kitaplar
                    .Select(k => new
                    {
                        k.Id,
                        k.Ad,
                        k.Yazar,
                        k.Koken,
                        Tur = k.Tur.Ad
                    })
                    .ToList();

                dgv.DataSource = kitaplar;
            }
        }

        private void TurleriGetir()
        {
            using (var context = new KutuphaneDbContext())
            {
                var turler = context.Turler.ToList();

                cmb_Kategori.DataSource = turler;
                cmb_Kategori.DisplayMember = "Ad";
                cmb_Kategori.ValueMember = "Id";

                cmb_KategoriDuzenle.DataSource = turler;
                cmb_KategoriDuzenle.DisplayMember = "Ad";
                cmb_KategoriDuzenle.ValueMember = "Id";
            }
        }


        private void btn_Ekle_Click(object sender, EventArgs e)
        {
            using (var context = new KutuphaneDbContext())
            {
                var kitap = new Kitap
                {
                    Ad = txt_KitapAdi.Text,
                    Yazar = txt_Yazar.Text,
                    Koken = txt_Köken.Text,
                    TurId = (int)cmb_Kategori.SelectedValue
                };

                context.Kitaplar.Add(kitap);
                context.SaveChanges();
            }

            Listele(dgvDuzenle);
            Listele(dgvSil);
            MessageBox.Show("Kitap eklendi.");

        }
        private void dgvDuzenle_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txt_KitapAdiDuzenle.Text = dgvDuzenle.Rows[e.RowIndex].Cells["Ad"].Value.ToString();
                txt_YazarDuzenle.Text = dgvDuzenle.Rows[e.RowIndex].Cells["Yazar"].Value.ToString();
                txt_KokenDuzenle.Text = dgvDuzenle.Rows[e.RowIndex].Cells["Koken"].Value.ToString();
                cmb_KategoriDuzenle.Text = dgvDuzenle.Rows[e.RowIndex].Cells["Tur"].Value.ToString();
            }
        }
        private void btn_Guncelle_Click(object sender, EventArgs e)
        {
            if (dgvDuzenle.CurrentRow == null) return;

            int id = (int)dgvDuzenle.CurrentRow.Cells["Id"].Value;

            using (var context = new KutuphaneDbContext())
            {
                var kitap = context.Kitaplar.Find(id);
                if (kitap != null)
                {
                    kitap.Ad = txt_KitapAdiDuzenle.Text;
                    kitap.Yazar = txt_YazarDuzenle.Text;
                    kitap.Koken = txt_KokenDuzenle.Text;
                    kitap.TurId = (int)cmb_KategoriDuzenle.SelectedValue;

                    context.SaveChanges();
                }
            }

            Listele(dgvDuzenle);
            Listele(dgvSil);
            MessageBox.Show("Kitap güncellendi.");
        }
        private void ListeleSil()
        {
            using (var context = new KutuphaneDbContext())
            {
                var kitaplar = context.Kitaplar
                    .Select(k => new
                    {
                        k.Id,
                        k.Ad,
                        k.Yazar,
                        k.Koken,
                        Tur = k.Tur.Ad
                    })
                    .ToList();
                dgvSil.DataSource = kitaplar;
            }
        }

        private void btn_Sil_Click(object sender, EventArgs e)
        {
            if (dgvSil.CurrentRow == null) return;

            // Grid’den Id ve Ad bilgisini çekiyoruz
            int id = (int)dgvSil.CurrentRow.Cells["Id"].Value;
            string kitapAdi = dgvSil.CurrentRow.Cells["Ad"].Value.ToString();

            using (var context = new KutuphaneDbContext())
            {
                var kitap = context.Kitaplar.Find(id);
                if (kitap != null)
                {
                    context.Kitaplar.Remove(kitap);
                    context.SaveChanges();
                }
            }

            ListeleSil(); // Grid’i yeniden doldur (senin listeleme metodun)

            // Label’a silinen kitabı yazdır
            lbl_SilinenKitap.Text = $"Silinen kitap: {kitapAdi}";

            MessageBox.Show($"{kitapAdi} kitabı başarıyla silindi.",
                            "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btn_KitapCikis_Click(object sender, EventArgs e)
        {
            close = false;
            Form1 form = new Form1();
            form.Show();
            this.Close();
        }

        private void cmb_KategoriDuzenle_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Listele(dgvDuzenle);
        }

        private void FormKitapDuzenle_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (close)
            {
                Application.Exit();
            }
        }
    }
}

