namespace FormGiris
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btn_PersonelGiris = new Button();
            btn_UyeGiris = new Button();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // btn_PersonelGiris
            // 
            btn_PersonelGiris.Cursor = Cursors.Hand;
            btn_PersonelGiris.Location = new Point(215, 191);
            btn_PersonelGiris.Margin = new Padding(3, 2, 3, 2);
            btn_PersonelGiris.Name = "btn_PersonelGiris";
            btn_PersonelGiris.Size = new Size(124, 22);
            btn_PersonelGiris.TabIndex = 2;
            btn_PersonelGiris.Text = "Personel Girişi";
            btn_PersonelGiris.UseVisualStyleBackColor = true;
            btn_PersonelGiris.Click += btn_PersonelGiris_Click;
            // 
            // btn_UyeGiris
            // 
            btn_UyeGiris.Cursor = Cursors.Hand;
            btn_UyeGiris.Location = new Point(360, 191);
            btn_UyeGiris.Margin = new Padding(3, 2, 3, 2);
            btn_UyeGiris.Name = "btn_UyeGiris";
            btn_UyeGiris.Size = new Size(115, 22);
            btn_UyeGiris.TabIndex = 3;
            btn_UyeGiris.Text = "Üye Girişi";
            btn_UyeGiris.UseVisualStyleBackColor = true;
            btn_UyeGiris.Click += btn_UyeGiris_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            textBox1.Location = new Point(215, 110);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(260, 29);
            textBox1.TabIndex = 4;
            textBox1.Text = "  Kütüphanemize Hoşgeldiniz";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(textBox1);
            Controls.Add(btn_UyeGiris);
            Controls.Add(btn_PersonelGiris);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Giriş";
            FormClosed += Form1_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_PersonelGiris;
        private Button btn_UyeGiris;
        private TextBox textBox1;
    }
}
