using KutuphaneProje;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace FormGiris
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool close = true;

        private void btn_PersonelGiris_Click(object sender, EventArgs e)
        {
            FormPersonelGiris form = new FormPersonelGiris();
            close = false;
            form.Show();
            this.Hide();
        }

        private void btn_UyeGiris_Click(object sender, EventArgs e)
        {
            FormUyeGiris form = new FormUyeGiris();
            close = false;
            form.Show();
            this.Hide();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (close)
            {
                Application.Exit();
            }
        }
    }
}
