namespace KutuphaneProje
{
    partial class FormUyeGiris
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
            panel_UyeGiris = new Panel();
            maskedTextBox_TC = new MaskedTextBox();
            btn_KayitOl = new Button();
            btn_UyeGiris = new Button();
            txt_Sifreniz = new TextBox();
            lbl_KullaniciSifreniz = new Label();
            lbl_KullaniciAdiniz = new Label();
            panel_UyeKayit = new Panel();
            btn_UyeKayit = new Button();
            maskedTextBox_Telefon = new MaskedTextBox();
            maskedTextBox1_TC = new MaskedTextBox();
            txt_UyeSifre = new TextBox();
            txt_UyeSoyadi = new TextBox();
            txt_UyeAdi = new TextBox();
            lbl_UyeSifre = new Label();
            lbl_UyeTelefon = new Label();
            lbl_UyeTC = new Label();
            lbl_UyeSoyad = new Label();
            lbl_UyeAdi = new Label();
            panel_UyeGiris.SuspendLayout();
            panel_UyeKayit.SuspendLayout();
            SuspendLayout();
            // 
            // panel_UyeGiris
            // 
            panel_UyeGiris.Controls.Add(maskedTextBox_TC);
            panel_UyeGiris.Controls.Add(btn_KayitOl);
            panel_UyeGiris.Controls.Add(btn_UyeGiris);
            panel_UyeGiris.Controls.Add(txt_Sifreniz);
            panel_UyeGiris.Controls.Add(lbl_KullaniciSifreniz);
            panel_UyeGiris.Controls.Add(lbl_KullaniciAdiniz);
            panel_UyeGiris.Location = new Point(21, 18);
            panel_UyeGiris.Margin = new Padding(3, 2, 3, 2);
            panel_UyeGiris.Name = "panel_UyeGiris";
            panel_UyeGiris.Size = new Size(292, 146);
            panel_UyeGiris.TabIndex = 0;
            // 
            // maskedTextBox_TC
            // 
            maskedTextBox_TC.Location = new Point(80, 22);
            maskedTextBox_TC.Margin = new Padding(3, 2, 3, 2);
            maskedTextBox_TC.Mask = "00000000000";
            maskedTextBox_TC.Name = "maskedTextBox_TC";
            maskedTextBox_TC.Size = new Size(157, 23);
            maskedTextBox_TC.TabIndex = 6;
            maskedTextBox_TC.ValidatingType = typeof(int);
            // 
            // btn_KayitOl
            // 
            btn_KayitOl.Cursor = Cursors.Hand;
            btn_KayitOl.Location = new Point(154, 92);
            btn_KayitOl.Margin = new Padding(3, 2, 3, 2);
            btn_KayitOl.Name = "btn_KayitOl";
            btn_KayitOl.Size = new Size(82, 34);
            btn_KayitOl.TabIndex = 5;
            btn_KayitOl.Text = "Kayıt Ol";
            btn_KayitOl.UseVisualStyleBackColor = true;
            btn_KayitOl.Click += btn_KayitOl_Click;
            // 
            // btn_UyeGiris
            // 
            btn_UyeGiris.Cursor = Cursors.Hand;
            btn_UyeGiris.Location = new Point(28, 92);
            btn_UyeGiris.Margin = new Padding(3, 2, 3, 2);
            btn_UyeGiris.Name = "btn_UyeGiris";
            btn_UyeGiris.Size = new Size(96, 34);
            btn_UyeGiris.TabIndex = 4;
            btn_UyeGiris.Text = "Giriş";
            btn_UyeGiris.UseVisualStyleBackColor = true;
            btn_UyeGiris.Click += btn_UyeGiris_Click;
            // 
            // txt_Sifreniz
            // 
            txt_Sifreniz.Location = new Point(80, 52);
            txt_Sifreniz.Margin = new Padding(3, 2, 3, 2);
            txt_Sifreniz.Name = "txt_Sifreniz";
            txt_Sifreniz.PasswordChar = '*';
            txt_Sifreniz.Size = new Size(157, 23);
            txt_Sifreniz.TabIndex = 3;
            // 
            // lbl_KullaniciSifreniz
            // 
            lbl_KullaniciSifreniz.AutoSize = true;
            lbl_KullaniciSifreniz.ImageAlign = ContentAlignment.BottomLeft;
            lbl_KullaniciSifreniz.Location = new Point(12, 55);
            lbl_KullaniciSifreniz.Name = "lbl_KullaniciSifreniz";
            lbl_KullaniciSifreniz.Size = new Size(48, 15);
            lbl_KullaniciSifreniz.TabIndex = 1;
            lbl_KullaniciSifreniz.Text = "Şifreniz:";
            // 
            // lbl_KullaniciAdiniz
            // 
            lbl_KullaniciAdiniz.AutoSize = true;
            lbl_KullaniciAdiniz.Location = new Point(12, 25);
            lbl_KullaniciAdiniz.Name = "lbl_KullaniciAdiniz";
            lbl_KullaniciAdiniz.Size = new Size(24, 15);
            lbl_KullaniciAdiniz.TabIndex = 0;
            lbl_KullaniciAdiniz.Text = "TC:";
            // 
            // panel_UyeKayit
            // 
            panel_UyeKayit.Controls.Add(btn_UyeKayit);
            panel_UyeKayit.Controls.Add(maskedTextBox_Telefon);
            panel_UyeKayit.Controls.Add(maskedTextBox1_TC);
            panel_UyeKayit.Controls.Add(txt_UyeSifre);
            panel_UyeKayit.Controls.Add(txt_UyeSoyadi);
            panel_UyeKayit.Controls.Add(txt_UyeAdi);
            panel_UyeKayit.Controls.Add(lbl_UyeSifre);
            panel_UyeKayit.Controls.Add(lbl_UyeTelefon);
            panel_UyeKayit.Controls.Add(lbl_UyeTC);
            panel_UyeKayit.Controls.Add(lbl_UyeSoyad);
            panel_UyeKayit.Controls.Add(lbl_UyeAdi);
            panel_UyeKayit.Location = new Point(369, 18);
            panel_UyeKayit.Margin = new Padding(3, 2, 3, 2);
            panel_UyeKayit.Name = "panel_UyeKayit";
            panel_UyeKayit.Size = new Size(306, 286);
            panel_UyeKayit.TabIndex = 1;
            // 
            // btn_UyeKayit
            // 
            btn_UyeKayit.Cursor = Cursors.Hand;
            btn_UyeKayit.Location = new Point(106, 173);
            btn_UyeKayit.Margin = new Padding(3, 2, 3, 2);
            btn_UyeKayit.Name = "btn_UyeKayit";
            btn_UyeKayit.Size = new Size(91, 28);
            btn_UyeKayit.TabIndex = 12;
            btn_UyeKayit.Text = "Kayıt Ol";
            btn_UyeKayit.UseVisualStyleBackColor = true;
            btn_UyeKayit.Click += btn_UyeKayit_Click;
            // 
            // maskedTextBox_Telefon
            // 
            maskedTextBox_Telefon.Location = new Point(127, 100);
            maskedTextBox_Telefon.Margin = new Padding(3, 2, 3, 2);
            maskedTextBox_Telefon.Mask = "(500) 000-0000";
            maskedTextBox_Telefon.Name = "maskedTextBox_Telefon";
            maskedTextBox_Telefon.Size = new Size(147, 23);
            maskedTextBox_Telefon.TabIndex = 11;
            // 
            // maskedTextBox1_TC
            // 
            maskedTextBox1_TC.Location = new Point(127, 72);
            maskedTextBox1_TC.Margin = new Padding(3, 2, 3, 2);
            maskedTextBox1_TC.Mask = "00000000000";
            maskedTextBox1_TC.Name = "maskedTextBox1_TC";
            maskedTextBox1_TC.Size = new Size(147, 23);
            maskedTextBox1_TC.TabIndex = 10;
            maskedTextBox1_TC.ValidatingType = typeof(int);
            // 
            // txt_UyeSifre
            // 
            txt_UyeSifre.Location = new Point(127, 125);
            txt_UyeSifre.Margin = new Padding(3, 2, 3, 2);
            txt_UyeSifre.Name = "txt_UyeSifre";
            txt_UyeSifre.PasswordChar = '*';
            txt_UyeSifre.Size = new Size(147, 23);
            txt_UyeSifre.TabIndex = 9;
            // 
            // txt_UyeSoyadi
            // 
            txt_UyeSoyadi.Location = new Point(127, 45);
            txt_UyeSoyadi.Margin = new Padding(3, 2, 3, 2);
            txt_UyeSoyadi.Name = "txt_UyeSoyadi";
            txt_UyeSoyadi.Size = new Size(147, 23);
            txt_UyeSoyadi.TabIndex = 6;
            // 
            // txt_UyeAdi
            // 
            txt_UyeAdi.Location = new Point(127, 14);
            txt_UyeAdi.Margin = new Padding(3, 2, 3, 2);
            txt_UyeAdi.Name = "txt_UyeAdi";
            txt_UyeAdi.Size = new Size(147, 23);
            txt_UyeAdi.TabIndex = 5;
            // 
            // lbl_UyeSifre
            // 
            lbl_UyeSifre.AutoSize = true;
            lbl_UyeSifre.Location = new Point(12, 130);
            lbl_UyeSifre.Name = "lbl_UyeSifre";
            lbl_UyeSifre.Size = new Size(48, 15);
            lbl_UyeSifre.TabIndex = 4;
            lbl_UyeSifre.Text = "Şifreniz:";
            // 
            // lbl_UyeTelefon
            // 
            lbl_UyeTelefon.AutoSize = true;
            lbl_UyeTelefon.Location = new Point(12, 103);
            lbl_UyeTelefon.Name = "lbl_UyeTelefon";
            lbl_UyeTelefon.Size = new Size(49, 15);
            lbl_UyeTelefon.TabIndex = 3;
            lbl_UyeTelefon.Text = "Telefon:";
            // 
            // lbl_UyeTC
            // 
            lbl_UyeTC.AutoSize = true;
            lbl_UyeTC.Location = new Point(12, 74);
            lbl_UyeTC.Name = "lbl_UyeTC";
            lbl_UyeTC.Size = new Size(24, 15);
            lbl_UyeTC.TabIndex = 2;
            lbl_UyeTC.Text = "TC:";
            // 
            // lbl_UyeSoyad
            // 
            lbl_UyeSoyad.AutoSize = true;
            lbl_UyeSoyad.Location = new Point(12, 45);
            lbl_UyeSoyad.Name = "lbl_UyeSoyad";
            lbl_UyeSoyad.Size = new Size(60, 15);
            lbl_UyeSoyad.TabIndex = 1;
            lbl_UyeSoyad.Text = "Soyadınız:";
            // 
            // lbl_UyeAdi
            // 
            lbl_UyeAdi.AutoSize = true;
            lbl_UyeAdi.Location = new Point(12, 16);
            lbl_UyeAdi.Name = "lbl_UyeAdi";
            lbl_UyeAdi.Size = new Size(43, 15);
            lbl_UyeAdi.TabIndex = 0;
            lbl_UyeAdi.Text = "Adınız:";
            // 
            // FormUyeGiris
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(panel_UyeKayit);
            Controls.Add(panel_UyeGiris);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormUyeGiris";
            Text = "Üye Giris";
            FormClosed += FormUyeGiris_FormClosed;
            panel_UyeGiris.ResumeLayout(false);
            panel_UyeGiris.PerformLayout();
            panel_UyeKayit.ResumeLayout(false);
            panel_UyeKayit.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel_UyeGiris;
        private Label lbl_KullaniciSifreniz;
        private Label lbl_KullaniciAdiniz;
        private Panel panel_UyeKayit;
        private Button btn_KayitOl;
        private Button btn_UyeGiris;
        private TextBox txt_Sifreniz;
        private Label lbl_UyeTelefon;
        private Label lbl_UyeTC;
        private Label lbl_UyeSoyad;
        private Label lbl_UyeAdi;
        private Label lbl_UyeSifre;
        private TextBox txt_UyeSoyadi;
        private TextBox txt_UyeAdi;
        private MaskedTextBox maskedTextBox_TC;
        private TextBox txt_UyeSifre;
        private MaskedTextBox maskedTextBox_Telefon;
        private MaskedTextBox maskedTextBox1_TC;
        private Button btn_UyeKayit;
    }
}