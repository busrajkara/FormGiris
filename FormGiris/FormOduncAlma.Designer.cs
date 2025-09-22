namespace KutuphaneProje
{
    partial class FormOduncAlma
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
            components = new System.ComponentModel.Container();
            lbl_Kategori = new Label();
            cmb_Kategori = new ComboBox();
            dgv_Kitaplar = new DataGridView();
            kutuphaneBindingSource = new BindingSource(components);
            btn_OduncAl = new Button();
            btn_Cikis = new Button();
            dateTimePicker1 = new DateTimePicker();
            numericUpDown1 = new NumericUpDown();
            lbl_OduncAlmaTarihi = new Label();
            lbl_Sure = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_Kitaplar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kutuphaneBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // lbl_Kategori
            // 
            lbl_Kategori.AutoSize = true;
            lbl_Kategori.Location = new Point(31, 23);
            lbl_Kategori.Name = "lbl_Kategori";
            lbl_Kategori.Size = new Size(93, 15);
            lbl_Kategori.TabIndex = 0;
            lbl_Kategori.Text = "Kategori Seçiniz:";
            // 
            // cmb_Kategori
            // 
            cmb_Kategori.Cursor = Cursors.Hand;
            cmb_Kategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_Kategori.FormattingEnabled = true;
            cmb_Kategori.Items.AddRange(new object[] { "Dünya Klasikleri", "Fantastik", "Bilim", "Korku", "Tarih" });
            cmb_Kategori.Location = new Point(150, 21);
            cmb_Kategori.Margin = new Padding(3, 2, 3, 2);
            cmb_Kategori.Name = "cmb_Kategori";
            cmb_Kategori.Size = new Size(133, 23);
            cmb_Kategori.TabIndex = 1;
            cmb_Kategori.SelectedIndexChanged += cmb_Kategori_SelectedIndexChanged;
            // 
            // dgv_Kitaplar
            // 
            dgv_Kitaplar.AllowUserToOrderColumns = true;
            dgv_Kitaplar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Kitaplar.Location = new Point(77, 56);
            dgv_Kitaplar.Margin = new Padding(3, 2, 3, 2);
            dgv_Kitaplar.Name = "dgv_Kitaplar";
            dgv_Kitaplar.ReadOnly = true;
            dgv_Kitaplar.RowHeadersWidth = 51;
            dgv_Kitaplar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_Kitaplar.Size = new Size(484, 140);
            dgv_Kitaplar.TabIndex = 2;
            // 
            // btn_OduncAl
            // 
            btn_OduncAl.Cursor = Cursors.Hand;
            btn_OduncAl.Location = new Point(234, 290);
            btn_OduncAl.Margin = new Padding(3, 2, 3, 2);
            btn_OduncAl.Name = "btn_OduncAl";
            btn_OduncAl.Size = new Size(82, 22);
            btn_OduncAl.TabIndex = 4;
            btn_OduncAl.Text = "Ödünç Al";
            btn_OduncAl.UseVisualStyleBackColor = true;
            btn_OduncAl.Click += btn_OduncAl_Click;
            // 
            // btn_Cikis
            // 
            btn_Cikis.Cursor = Cursors.Hand;
            btn_Cikis.Location = new Point(598, 290);
            btn_Cikis.Margin = new Padding(3, 2, 3, 2);
            btn_Cikis.Name = "btn_Cikis";
            btn_Cikis.Size = new Size(82, 22);
            btn_Cikis.TabIndex = 6;
            btn_Cikis.Text = "Çıkış";
            btn_Cikis.UseVisualStyleBackColor = true;
            btn_Cikis.Click += btn_Cikis_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(234, 213);
            dateTimePicker1.Margin = new Padding(3, 2, 3, 2);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(219, 23);
            dateTimePicker1.TabIndex = 7;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(234, 250);
            numericUpDown1.Margin = new Padding(3, 2, 3, 2);
            numericUpDown1.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(131, 23);
            numericUpDown1.TabIndex = 8;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lbl_OduncAlmaTarihi
            // 
            lbl_OduncAlmaTarihi.AutoSize = true;
            lbl_OduncAlmaTarihi.Location = new Point(77, 213);
            lbl_OduncAlmaTarihi.Name = "lbl_OduncAlmaTarihi";
            lbl_OduncAlmaTarihi.Size = new Size(112, 15);
            lbl_OduncAlmaTarihi.TabIndex = 9;
            lbl_OduncAlmaTarihi.Text = "Ödünç Alınan Tarih:";
            // 
            // lbl_Sure
            // 
            lbl_Sure.AutoSize = true;
            lbl_Sure.Location = new Point(78, 255);
            lbl_Sure.Name = "lbl_Sure";
            lbl_Sure.Size = new Size(63, 15);
            lbl_Sure.TabIndex = 10;
            lbl_Sure.Text = "Süre(Gün):";
            // 
            // FormOduncAlma
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(lbl_Sure);
            Controls.Add(lbl_OduncAlmaTarihi);
            Controls.Add(numericUpDown1);
            Controls.Add(dateTimePicker1);
            Controls.Add(btn_Cikis);
            Controls.Add(btn_OduncAl);
            Controls.Add(dgv_Kitaplar);
            Controls.Add(cmb_Kategori);
            Controls.Add(lbl_Kategori);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormOduncAlma";
            Text = "Ödünç Kitap Al";
            FormClosed += FormOduncAlma_FormClosed;
            ((System.ComponentModel.ISupportInitialize)dgv_Kitaplar).EndInit();
            ((System.ComponentModel.ISupportInitialize)kutuphaneBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_Kategori;
        private ComboBox cmb_Kategori;
        private DataGridView dgv_Kitaplar;
        private DataGridView dataGridView2;
        private Button btn_OduncAl;
        private Button button2;
        private Button btn_Cikis;
        private DateTimePicker dateTimePicker1;
        private NumericUpDown numericUpDown1;
        private Label lbl_OduncAlmaTarihi;
        private Label lbl_Sure;
        private Label label3;
        private BindingSource kutuphaneBindingSource;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Ad;
        private DataGridViewTextBoxColumn Yazar;
        private DataGridViewTextBoxColumn Koken;
    }
}