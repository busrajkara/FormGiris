namespace KutuphaneProje
{
    partial class FormKitapDuzenle
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tab_KitapEkle = new TabPage();
            lbl_Kategori = new Label();
            btn_Ekle = new Button();
            txt_Köken = new TextBox();
            txt_Yazar = new TextBox();
            txt_KitapAdi = new TextBox();
            cmb_Kategori = new ComboBox();
            lbl_Koken = new Label();
            lbl_Yazar = new Label();
            lbl_KitapAdi = new Label();
            tabKitapDuzenle = new TabPage();
            txt_KokenDuzenle = new TextBox();
            txt_YazarDuzenle = new TextBox();
            txt_KitapAdiDuzenle = new TextBox();
            lbl_KategoriDüzenle = new Label();
            btn_Guncelle = new Button();
            cmb_KategoriDuzenle = new ComboBox();
            lbl_KokenDuzenle = new Label();
            lbl_YazarDuzenle = new Label();
            lbl_KitapAdiDuzenle = new Label();
            dgvDuzenle = new DataGridView();
            tab_KitapSil = new TabPage();
            lbl_SilinenKitap = new Label();
            btn_Sil = new Button();
            dgvSil = new DataGridView();
            btn_KitapCikis = new Button();
            tabControl1.SuspendLayout();
            tab_KitapEkle.SuspendLayout();
            tabKitapDuzenle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDuzenle).BeginInit();
            tab_KitapSil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSil).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tab_KitapEkle);
            tabControl1.Controls.Add(tabKitapDuzenle);
            tabControl1.Controls.Add(tab_KitapSil);
            tabControl1.Location = new Point(24, 22);
            tabControl1.Margin = new Padding(3, 2, 3, 2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(666, 258);
            tabControl1.TabIndex = 0;
            // 
            // tab_KitapEkle
            // 
            tab_KitapEkle.Controls.Add(lbl_Kategori);
            tab_KitapEkle.Controls.Add(btn_Ekle);
            tab_KitapEkle.Controls.Add(txt_Köken);
            tab_KitapEkle.Controls.Add(txt_Yazar);
            tab_KitapEkle.Controls.Add(txt_KitapAdi);
            tab_KitapEkle.Controls.Add(cmb_Kategori);
            tab_KitapEkle.Controls.Add(lbl_Koken);
            tab_KitapEkle.Controls.Add(lbl_Yazar);
            tab_KitapEkle.Controls.Add(lbl_KitapAdi);
            tab_KitapEkle.Location = new Point(4, 24);
            tab_KitapEkle.Margin = new Padding(3, 2, 3, 2);
            tab_KitapEkle.Name = "tab_KitapEkle";
            tab_KitapEkle.Padding = new Padding(3, 2, 3, 2);
            tab_KitapEkle.Size = new Size(658, 230);
            tab_KitapEkle.TabIndex = 2;
            tab_KitapEkle.Text = "Kitap Ekle";
            tab_KitapEkle.UseVisualStyleBackColor = true;
            // 
            // lbl_Kategori
            // 
            lbl_Kategori.AutoSize = true;
            lbl_Kategori.BackColor = Color.LightGray;
            lbl_Kategori.Location = new Point(24, 15);
            lbl_Kategori.Name = "lbl_Kategori";
            lbl_Kategori.Size = new Size(54, 15);
            lbl_Kategori.TabIndex = 8;
            lbl_Kategori.Text = "Kategori:";
            // 
            // btn_Ekle
            // 
            btn_Ekle.BackColor = Color.LightGray;
            btn_Ekle.Cursor = Cursors.Hand;
            btn_Ekle.Location = new Point(90, 167);
            btn_Ekle.Margin = new Padding(3, 2, 3, 2);
            btn_Ekle.Name = "btn_Ekle";
            btn_Ekle.Size = new Size(82, 22);
            btn_Ekle.TabIndex = 7;
            btn_Ekle.Text = "Ekle";
            btn_Ekle.UseVisualStyleBackColor = false;
            btn_Ekle.Click += btn_Ekle_Click;
            // 
            // txt_Köken
            // 
            txt_Köken.Location = new Point(100, 112);
            txt_Köken.Margin = new Padding(3, 2, 3, 2);
            txt_Köken.Name = "txt_Köken";
            txt_Köken.Size = new Size(203, 23);
            txt_Köken.TabIndex = 6;
            // 
            // txt_Yazar
            // 
            txt_Yazar.Location = new Point(100, 83);
            txt_Yazar.Margin = new Padding(3, 2, 3, 2);
            txt_Yazar.Name = "txt_Yazar";
            txt_Yazar.Size = new Size(203, 23);
            txt_Yazar.TabIndex = 5;
            // 
            // txt_KitapAdi
            // 
            txt_KitapAdi.Location = new Point(100, 52);
            txt_KitapAdi.Margin = new Padding(3, 2, 3, 2);
            txt_KitapAdi.Name = "txt_KitapAdi";
            txt_KitapAdi.Size = new Size(203, 23);
            txt_KitapAdi.TabIndex = 4;
            // 
            // cmb_Kategori
            // 
            cmb_Kategori.Cursor = Cursors.Hand;
            cmb_Kategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_Kategori.FormattingEnabled = true;
            cmb_Kategori.Items.AddRange(new object[] { "Dünya Klasikleri", "Fantastik", "Bilim", "Korku", "Tarih" });
            cmb_Kategori.Location = new Point(100, 15);
            cmb_Kategori.Margin = new Padding(3, 2, 3, 2);
            cmb_Kategori.Name = "cmb_Kategori";
            cmb_Kategori.Size = new Size(203, 23);
            cmb_Kategori.TabIndex = 3;
            // 
            // lbl_Koken
            // 
            lbl_Koken.AutoSize = true;
            lbl_Koken.BackColor = Color.LightGray;
            lbl_Koken.Location = new Point(24, 117);
            lbl_Koken.Name = "lbl_Koken";
            lbl_Koken.Size = new Size(43, 15);
            lbl_Koken.TabIndex = 2;
            lbl_Koken.Text = "Köken:";
            // 
            // lbl_Yazar
            // 
            lbl_Yazar.AutoSize = true;
            lbl_Yazar.BackColor = Color.LightGray;
            lbl_Yazar.Location = new Point(24, 86);
            lbl_Yazar.Name = "lbl_Yazar";
            lbl_Yazar.Size = new Size(37, 15);
            lbl_Yazar.TabIndex = 1;
            lbl_Yazar.Text = "Yazar:";
            // 
            // lbl_KitapAdi
            // 
            lbl_KitapAdi.AutoSize = true;
            lbl_KitapAdi.BackColor = Color.LightGray;
            lbl_KitapAdi.Location = new Point(24, 54);
            lbl_KitapAdi.Name = "lbl_KitapAdi";
            lbl_KitapAdi.Size = new Size(58, 15);
            lbl_KitapAdi.TabIndex = 0;
            lbl_KitapAdi.Text = "Kitap Adı:";
            // 
            // tabKitapDuzenle
            // 
            tabKitapDuzenle.Controls.Add(txt_KokenDuzenle);
            tabKitapDuzenle.Controls.Add(txt_YazarDuzenle);
            tabKitapDuzenle.Controls.Add(txt_KitapAdiDuzenle);
            tabKitapDuzenle.Controls.Add(lbl_KategoriDüzenle);
            tabKitapDuzenle.Controls.Add(btn_Guncelle);
            tabKitapDuzenle.Controls.Add(cmb_KategoriDuzenle);
            tabKitapDuzenle.Controls.Add(lbl_KokenDuzenle);
            tabKitapDuzenle.Controls.Add(lbl_YazarDuzenle);
            tabKitapDuzenle.Controls.Add(lbl_KitapAdiDuzenle);
            tabKitapDuzenle.Controls.Add(dgvDuzenle);
            tabKitapDuzenle.Location = new Point(4, 24);
            tabKitapDuzenle.Margin = new Padding(3, 2, 3, 2);
            tabKitapDuzenle.Name = "tabKitapDuzenle";
            tabKitapDuzenle.Padding = new Padding(3, 2, 3, 2);
            tabKitapDuzenle.Size = new Size(658, 230);
            tabKitapDuzenle.TabIndex = 3;
            tabKitapDuzenle.Text = "Kitap Düzenle";
            tabKitapDuzenle.UseVisualStyleBackColor = true;
            // 
            // txt_KokenDuzenle
            // 
            txt_KokenDuzenle.Location = new Point(449, 58);
            txt_KokenDuzenle.Margin = new Padding(3, 2, 3, 2);
            txt_KokenDuzenle.Name = "txt_KokenDuzenle";
            txt_KokenDuzenle.Size = new Size(110, 23);
            txt_KokenDuzenle.TabIndex = 9;
            // 
            // txt_YazarDuzenle
            // 
            txt_YazarDuzenle.Location = new Point(449, 31);
            txt_YazarDuzenle.Margin = new Padding(3, 2, 3, 2);
            txt_YazarDuzenle.Name = "txt_YazarDuzenle";
            txt_YazarDuzenle.Size = new Size(110, 23);
            txt_YazarDuzenle.TabIndex = 8;
            // 
            // txt_KitapAdiDuzenle
            // 
            txt_KitapAdiDuzenle.Location = new Point(449, 4);
            txt_KitapAdiDuzenle.Margin = new Padding(3, 2, 3, 2);
            txt_KitapAdiDuzenle.Name = "txt_KitapAdiDuzenle";
            txt_KitapAdiDuzenle.Size = new Size(110, 23);
            txt_KitapAdiDuzenle.TabIndex = 7;
            // 
            // lbl_KategoriDüzenle
            // 
            lbl_KategoriDüzenle.AutoSize = true;
            lbl_KategoriDüzenle.BackColor = Color.Gainsboro;
            lbl_KategoriDüzenle.Location = new Point(360, 92);
            lbl_KategoriDüzenle.Name = "lbl_KategoriDüzenle";
            lbl_KategoriDüzenle.Size = new Size(54, 15);
            lbl_KategoriDüzenle.TabIndex = 6;
            lbl_KategoriDüzenle.Text = "Kategori:";
            // 
            // btn_Guncelle
            // 
            btn_Guncelle.BackColor = Color.LightGray;
            btn_Guncelle.Cursor = Cursors.Hand;
            btn_Guncelle.Location = new Point(458, 142);
            btn_Guncelle.Margin = new Padding(3, 2, 3, 2);
            btn_Guncelle.Name = "btn_Guncelle";
            btn_Guncelle.Size = new Size(82, 22);
            btn_Guncelle.TabIndex = 5;
            btn_Guncelle.Text = "Güncelle";
            btn_Guncelle.UseVisualStyleBackColor = false;
            btn_Guncelle.Click += btn_Guncelle_Click;
            // 
            // cmb_KategoriDuzenle
            // 
            cmb_KategoriDuzenle.Cursor = Cursors.Hand;
            cmb_KategoriDuzenle.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_KategoriDuzenle.FormattingEnabled = true;
            cmb_KategoriDuzenle.Items.AddRange(new object[] { "Dünya Klasikleri", "Fantastik", "Korku", "Bilim", "Tarih" });
            cmb_KategoriDuzenle.Location = new Point(449, 90);
            cmb_KategoriDuzenle.Margin = new Padding(3, 2, 3, 2);
            cmb_KategoriDuzenle.Name = "cmb_KategoriDuzenle";
            cmb_KategoriDuzenle.Size = new Size(133, 23);
            cmb_KategoriDuzenle.TabIndex = 4;
            cmb_KategoriDuzenle.SelectedIndexChanged += cmb_KategoriDuzenle_SelectedIndexChanged;
            // 
            // lbl_KokenDuzenle
            // 
            lbl_KokenDuzenle.AutoSize = true;
            lbl_KokenDuzenle.BackColor = Color.Gainsboro;
            lbl_KokenDuzenle.Location = new Point(360, 61);
            lbl_KokenDuzenle.Name = "lbl_KokenDuzenle";
            lbl_KokenDuzenle.Size = new Size(43, 15);
            lbl_KokenDuzenle.TabIndex = 3;
            lbl_KokenDuzenle.Text = "Köken:";
            // 
            // lbl_YazarDuzenle
            // 
            lbl_YazarDuzenle.AutoSize = true;
            lbl_YazarDuzenle.BackColor = Color.Gainsboro;
            lbl_YazarDuzenle.Location = new Point(360, 31);
            lbl_YazarDuzenle.Name = "lbl_YazarDuzenle";
            lbl_YazarDuzenle.Size = new Size(37, 15);
            lbl_YazarDuzenle.TabIndex = 2;
            lbl_YazarDuzenle.Text = "Yazar:";
            // 
            // lbl_KitapAdiDuzenle
            // 
            lbl_KitapAdiDuzenle.AutoSize = true;
            lbl_KitapAdiDuzenle.BackColor = Color.Gainsboro;
            lbl_KitapAdiDuzenle.Location = new Point(360, 4);
            lbl_KitapAdiDuzenle.Name = "lbl_KitapAdiDuzenle";
            lbl_KitapAdiDuzenle.Size = new Size(58, 15);
            lbl_KitapAdiDuzenle.TabIndex = 1;
            lbl_KitapAdiDuzenle.Text = "Kitap Adı:";
            // 
            // dgvDuzenle
            // 
            dgvDuzenle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDuzenle.Location = new Point(17, 4);
            dgvDuzenle.Margin = new Padding(3, 2, 3, 2);
            dgvDuzenle.Name = "dgvDuzenle";
            dgvDuzenle.RowHeadersWidth = 51;
            dgvDuzenle.Size = new Size(328, 216);
            dgvDuzenle.TabIndex = 0;
            dgvDuzenle.CellClick += dgvDuzenle_CellClick;
            // 
            // tab_KitapSil
            // 
            tab_KitapSil.Controls.Add(lbl_SilinenKitap);
            tab_KitapSil.Controls.Add(btn_Sil);
            tab_KitapSil.Controls.Add(dgvSil);
            tab_KitapSil.Location = new Point(4, 24);
            tab_KitapSil.Margin = new Padding(3, 2, 3, 2);
            tab_KitapSil.Name = "tab_KitapSil";
            tab_KitapSil.Padding = new Padding(3, 2, 3, 2);
            tab_KitapSil.Size = new Size(658, 230);
            tab_KitapSil.TabIndex = 4;
            tab_KitapSil.Text = "Kitap Sil";
            tab_KitapSil.UseVisualStyleBackColor = true;
            // 
            // lbl_SilinenKitap
            // 
            lbl_SilinenKitap.AutoSize = true;
            lbl_SilinenKitap.Location = new Point(465, 138);
            lbl_SilinenKitap.Name = "lbl_SilinenKitap";
            lbl_SilinenKitap.Size = new Size(75, 15);
            lbl_SilinenKitap.TabIndex = 2;
            lbl_SilinenKitap.Text = "Silinen Kitap:";
            // 
            // btn_Sil
            // 
            btn_Sil.BackColor = Color.LightGray;
            btn_Sil.Cursor = Cursors.Hand;
            btn_Sil.Location = new Point(465, 86);
            btn_Sil.Margin = new Padding(3, 2, 3, 2);
            btn_Sil.Name = "btn_Sil";
            btn_Sil.Size = new Size(82, 22);
            btn_Sil.TabIndex = 1;
            btn_Sil.Text = "Sil";
            btn_Sil.UseVisualStyleBackColor = false;
            btn_Sil.Click += btn_Sil_Click;
            // 
            // dgvSil
            // 
            dgvSil.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSil.Location = new Point(17, 4);
            dgvSil.Margin = new Padding(3, 2, 3, 2);
            dgvSil.Name = "dgvSil";
            dgvSil.RowHeadersWidth = 51;
            dgvSil.Size = new Size(368, 215);
            dgvSil.TabIndex = 0;
            // 
            // btn_KitapCikis
            // 
            btn_KitapCikis.Cursor = Cursors.Hand;
            btn_KitapCikis.Location = new Point(607, 307);
            btn_KitapCikis.Margin = new Padding(3, 2, 3, 2);
            btn_KitapCikis.Name = "btn_KitapCikis";
            btn_KitapCikis.Size = new Size(82, 22);
            btn_KitapCikis.TabIndex = 4;
            btn_KitapCikis.Text = "Çıkış";
            btn_KitapCikis.UseVisualStyleBackColor = true;
            btn_KitapCikis.Click += btn_KitapCikis_Click;
            // 
            // FormKitapDuzenle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(btn_KitapCikis);
            Controls.Add(tabControl1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormKitapDuzenle";
            Text = "Kitap Düzenle";
            FormClosed += FormKitapDuzenle_FormClosed;
            Load += FormKitapDuzenle_Load;
            tabControl1.ResumeLayout(false);
            tab_KitapEkle.ResumeLayout(false);
            tab_KitapEkle.PerformLayout();
            tabKitapDuzenle.ResumeLayout(false);
            tabKitapDuzenle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDuzenle).EndInit();
            tab_KitapSil.ResumeLayout(false);
            tab_KitapSil.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSil).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tab_KitapEkle;
        private TabPage tabKitapDuzenle;
        private TabPage tab_KitapSil;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button btn_KitapCikis;
        private Label lbl_Koken;
        private Label lbl_Yazar;
        private Label lbl_KitapAdi;
        private Button btn_Ekle;
        private TextBox txt_Köken;
        private TextBox txt_Yazar;
        private TextBox txt_KitapAdi;
        private ComboBox cmb_Kategori;
        private DataGridView dgvDuzenle;
        private Button btn_Guncelle;
        private ComboBox cmb_KategoriDuzenle;
        private Label lbl_KokenDuzenle;
        private Label lbl_YazarDuzenle;
        private Label lbl_KitapAdiDuzenle;
        private DataGridView dgvSil;
        private Label lbl_SilinenKitap;
        private Button btn_Sil;
        private Label lbl_Kategori;
        private TextBox txt_KokenDuzenle;
        private TextBox txt_YazarDuzenle;
        private TextBox txt_KitapAdiDuzenle;
        private Label lbl_KategoriDüzenle;
    }
}