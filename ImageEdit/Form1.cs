using System.Windows.Forms;
using System.Drawing.Drawing2D;
namespace ImageEdit
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Close();
        }
        Bitmap bmp;
        Bitmap originalBmp;
        private void selectImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string path = openFileDialog1.FileName;
                bmp = new Bitmap(path);
                originalBmp = (Bitmap)bmp.Clone();
                pictureBox1.Image = bmp;
            }
        }

        private void save_Click(object sender, EventArgs e)
        {

            if (bmp == null)
            {
                MessageBox.Show("Yadda saxlamaq üçün əvvəlcə şəkil seçin!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sv = new SaveFileDialog();
            sv.Filter = "JPEG Image|*.jpg|PNG Image|*.png";
            if (DialogResult.OK == sv.ShowDialog())
            {
                string path = sv.FileName;
                bmp.Save(path);
                MessageBox.Show("Image saved successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void demonic_Click(object sender, EventArgs e)
        {
            if (bmp == null)
            {
                MessageBox.Show("Filter tətbiq etmək üçün əvvəlcə şəkil seçin!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Graphics gr = Graphics.FromImage(bmp);
            LinearGradientBrush liner = new LinearGradientBrush(
                new Point(0, 0),
                new Point(bmp.Width, 0),
                Color.FromArgb(100, 255, 0, 0),
                Color.FromArgb(100, 0, 0, 0));

            gr.FillRectangle(liner, 0, 0, bmp.Width, bmp.Height);
            pictureBox1.Image = bmp;
        }

        private void dramatic_Click(object sender, EventArgs e)
        {
            if (bmp == null)
            {
                MessageBox.Show("Filter tətbiq etmək üçün əvvəlcə şəkil seçin!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Graphics gr = Graphics.FromImage(bmp);
            LinearGradientBrush liner = new LinearGradientBrush(
                new Point(0, 0),
                new Point(bmp.Width, 0),
                Color.FromArgb(50, 139, 0, 139),
                Color.FromArgb(50, 25, 25, 112));

            gr.FillRectangle(liner, 0, 0, bmp.Width, bmp.Height);
            pictureBox1.Image = bmp;
        }

        private void freezing_Click(object sender, EventArgs e)
        {
            if (bmp == null)
            {
                MessageBox.Show("Filter tətbiq etmək üçün əvvəlcə şəkil seçin!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Graphics gr = Graphics.FromImage(bmp);
            LinearGradientBrush liner = new LinearGradientBrush(
                new Point(0, 0),
                new Point(bmp.Width, 0),
                Color.FromArgb(50, 0, 255, 255),
                Color.FromArgb(50, 0, 0, 255));

            gr.FillRectangle(liner, 0, 0, bmp.Width, bmp.Height);
            pictureBox1.Image = bmp;
        }

        private void holy_Click(object sender, EventArgs e)
        {
            if (bmp == null)
            {
                MessageBox.Show("Filter tətbiq etmək üçün əvvəlcə şəkil seçin!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Graphics gr = Graphics.FromImage(bmp);
            LinearGradientBrush liner = new LinearGradientBrush(
                new Point(0, 0),
                new Point(bmp.Width, 0),
                Color.FromArgb(50, 255, 255, 255),
                Color.FromArgb(50, 255, 215, 0));

            gr.FillRectangle(liner, 0, 0, bmp.Width, bmp.Height);
            pictureBox1.Image = bmp;
        }

        private void natural_Click(object sender, EventArgs e)
        {
            if (bmp == null)
            {
                MessageBox.Show("Filter tətbiq etmək üçün əvvəlcə şəkil seçin!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Graphics gr = Graphics.FromImage(bmp);
            LinearGradientBrush liner = new LinearGradientBrush(
                new Point(0, 0),
                new Point(bmp.Width, 0),
                Color.FromArgb(50, 144, 238, 144),
                Color.FromArgb(50, 0, 100, 0));

            gr.FillRectangle(liner, 0, 0, bmp.Width, bmp.Height);
            pictureBox1.Image = bmp;
        }

        private void sunny_Click(object sender, EventArgs e)
        {
            if (bmp == null)
            {
                MessageBox.Show("Filter tətbiq etmək üçün əvvəlcə şəkil seçin!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Graphics gr = Graphics.FromImage(bmp);
            LinearGradientBrush liner = new LinearGradientBrush(
                new Point(0, 0),
                new Point(bmp.Width, 0),
                Color.FromArgb(50, 255, 140, 0),
                Color.FromArgb(50, 255, 255, 0));

            gr.FillRectangle(liner, 0, 0, bmp.Width, bmp.Height);
            pictureBox1.Image = bmp;
        }

        private void reset_Click(object sender, EventArgs e)
        {
            if (originalBmp == null) return;
            bmp = (Bitmap)originalBmp.Clone();
            pictureBox1.Image = bmp;
        }
    }
}
