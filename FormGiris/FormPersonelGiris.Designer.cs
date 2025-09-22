namespace KutuphaneProje
{
    partial class FormPersonelGiris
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
            lbl_KullanıcıAdi = new Label();
            lbl_KullaniciSifre = new Label();
            btn_Giris = new Button();
            txt_KullaniciAdi = new TextBox();
            txt_Sifre = new TextBox();
            panel_Giris = new Panel();
            txt_PersonelSifre = new TextBox();
            panel_Menu = new Panel();
            btn_Cikis = new Button();
            dataGridView1 = new DataGridView();
            btn_OduncKitaplar = new Button();
            btn_Uyeler = new Button();
            btn_Kitaplar = new Button();
            panel_Giris.SuspendLayout();
            panel_Menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lbl_KullanıcıAdi
            // 
            lbl_KullanıcıAdi.AutoSize = true;
            lbl_KullanıcıAdi.BackColor = SystemColors.ControlLight;
            lbl_KullanıcıAdi.Location = new Point(18, 41);
            lbl_KullanıcıAdi.Name = "lbl_KullanıcıAdi";
            lbl_KullanıcıAdi.Size = new Size(73, 15);
            lbl_KullanıcıAdi.TabIndex = 0;
            lbl_KullanıcıAdi.Text = "Kullanıcı Adı";
            // 
            // lbl_KullaniciSifre
            // 
            lbl_KullaniciSifre.AutoSize = true;
            lbl_KullaniciSifre.BackColor = SystemColors.ControlLight;
            lbl_KullaniciSifre.Location = new Point(18, 93);
            lbl_KullaniciSifre.Name = "lbl_KullaniciSifre";
            lbl_KullaniciSifre.Size = new Size(30, 15);
            lbl_KullaniciSifre.TabIndex = 1;
            lbl_KullaniciSifre.Text = "Şifre";
            // 
            // btn_Giris
            // 
            btn_Giris.Cursor = Cursors.Hand;
            btn_Giris.Location = new Point(80, 160);
            btn_Giris.Margin = new Padding(3, 2, 3, 2);
            btn_Giris.Name = "btn_Giris";
            btn_Giris.Size = new Size(82, 22);
            btn_Giris.TabIndex = 2;
            btn_Giris.Text = "Giriş";
            btn_Giris.UseVisualStyleBackColor = true;
            btn_Giris.Click += btn_Giris_Click;
            // 
            // txt_KullaniciAdi
            // 
            txt_KullaniciAdi.Location = new Point(129, 39);
            txt_KullaniciAdi.Margin = new Padding(3, 2, 3, 2);
            txt_KullaniciAdi.Name = "txt_KullaniciAdi";
            txt_KullaniciAdi.Size = new Size(110, 23);
            txt_KullaniciAdi.TabIndex = 3;
            // 
            // txt_Sifre
            // 
            txt_Sifre.Location = new Point(410, 110);
            txt_Sifre.Margin = new Padding(3, 2, 3, 2);
            txt_Sifre.Name = "txt_Sifre";
            txt_Sifre.Size = new Size(110, 23);
            txt_Sifre.TabIndex = 4;
            // 
            // panel_Giris
            // 
            panel_Giris.BackColor = SystemColors.ButtonHighlight;
            panel_Giris.Controls.Add(txt_PersonelSifre);
            panel_Giris.Controls.Add(lbl_KullanıcıAdi);
            panel_Giris.Controls.Add(btn_Giris);
            panel_Giris.Controls.Add(txt_Sifre);
            panel_Giris.Controls.Add(txt_KullaniciAdi);
            panel_Giris.Controls.Add(lbl_KullaniciSifre);
            panel_Giris.Location = new Point(31, 33);
            panel_Giris.Margin = new Padding(3, 2, 3, 2);
            panel_Giris.Name = "panel_Giris";
            panel_Giris.Size = new Size(270, 262);
            panel_Giris.TabIndex = 5;
            // 
            // txt_PersonelSifre
            // 
            txt_PersonelSifre.Location = new Point(129, 91);
            txt_PersonelSifre.Margin = new Padding(3, 2, 3, 2);
            txt_PersonelSifre.Name = "txt_PersonelSifre";
            txt_PersonelSifre.PasswordChar = '*';
            txt_PersonelSifre.Size = new Size(110, 23);
            txt_PersonelSifre.TabIndex = 5;
            // 
            // panel_Menu
            // 
            panel_Menu.BackColor = SystemColors.ControlLightLight;
            panel_Menu.Controls.Add(btn_Cikis);
            panel_Menu.Controls.Add(dataGridView1);
            panel_Menu.Controls.Add(btn_OduncKitaplar);
            panel_Menu.Controls.Add(btn_Uyeler);
            panel_Menu.Controls.Add(btn_Kitaplar);
            panel_Menu.Location = new Point(346, 9);
            panel_Menu.Margin = new Padding(3, 2, 3, 2);
            panel_Menu.Name = "panel_Menu";
            panel_Menu.Size = new Size(323, 320);
            panel_Menu.TabIndex = 6;
            // 
            // btn_Cikis
            // 
            btn_Cikis.Cursor = Cursors.Hand;
            btn_Cikis.Location = new Point(230, 291);
            btn_Cikis.Margin = new Padding(3, 2, 3, 2);
            btn_Cikis.Name = "btn_Cikis";
            btn_Cikis.Size = new Size(82, 22);
            btn_Cikis.TabIndex = 4;
            btn_Cikis.Text = "Çıkış";
            btn_Cikis.UseVisualStyleBackColor = true;
            btn_Cikis.Click += btn_Cikis_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(32, 106);
            dataGridView1.Margin = new Padding(3, 2, 3, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(262, 180);
            dataGridView1.TabIndex = 3;
            // 
            // btn_OduncKitaplar
            // 
            btn_OduncKitaplar.Cursor = Cursors.Hand;
            btn_OduncKitaplar.Location = new Point(108, 80);
            btn_OduncKitaplar.Margin = new Padding(3, 2, 3, 2);
            btn_OduncKitaplar.Name = "btn_OduncKitaplar";
            btn_OduncKitaplar.Size = new Size(107, 22);
            btn_OduncKitaplar.TabIndex = 2;
            btn_OduncKitaplar.Text = "Ödünç Kitaplar";
            btn_OduncKitaplar.UseVisualStyleBackColor = true;
            btn_OduncKitaplar.Click += btn_OduncKitaplar_Click;
            // 
            // btn_Uyeler
            // 
            btn_Uyeler.Cursor = Cursors.Hand;
            btn_Uyeler.Location = new Point(108, 54);
            btn_Uyeler.Margin = new Padding(3, 2, 3, 2);
            btn_Uyeler.Name = "btn_Uyeler";
            btn_Uyeler.Size = new Size(107, 22);
            btn_Uyeler.TabIndex = 1;
            btn_Uyeler.Text = "Üyeler";
            btn_Uyeler.UseVisualStyleBackColor = true;
            btn_Uyeler.Click += btn_Uyeler_Click;
            // 
            // btn_Kitaplar
            // 
            btn_Kitaplar.Cursor = Cursors.Hand;
            btn_Kitaplar.Location = new Point(108, 24);
            btn_Kitaplar.Margin = new Padding(3, 2, 3, 2);
            btn_Kitaplar.Name = "btn_Kitaplar";
            btn_Kitaplar.Size = new Size(107, 22);
            btn_Kitaplar.TabIndex = 0;
            btn_Kitaplar.Text = "Kitaplar";
            btn_Kitaplar.UseVisualStyleBackColor = true;
            btn_Kitaplar.Click += btn_Kitaplar_Click;
            // 
            // FormPersonelGiris
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(panel_Menu);
            Controls.Add(panel_Giris);
            Cursor = Cursors.Hand;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormPersonelGiris";
            Text = "Personel Giriş";
            FormClosed += FormPersonelGiris_FormClosed;
            panel_Giris.ResumeLayout(false);
            panel_Giris.PerformLayout();
            panel_Menu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lbl_KullanıcıAdi;
        private Label lbl_KullaniciSifre;
        private Button btn_Giris;
        private TextBox txt_KullaniciAdi;
        private TextBox txt_Sifre;
        private Panel panel_Giris;
        private TextBox txt_PersonelSifre;
        private Panel panel_Menu;
        private Button btn_OduncKitaplar;
        private Button btn_Uyeler;
        private Button btn_Kitaplar;
        private DataGridView dataGridView1;
        private Button btn_Cikis;
    }
}