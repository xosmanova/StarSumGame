using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task18
{
    public partial class Form1 : Form
    {
        int xal = 0;
        int vaxt = 30;
        Random r = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = "Xal: 0";
            label2.Text = "Vaxt: 30";
            button2.Visible = false;
        }

        void YerDeyis()
        {
            int maxX = Math.Max(1, ClientSize.Width - button2.Width);
            int maxY = Math.Max(panel1.Bottom + 1, ClientSize.Height - button2.Height);

            int x = r.Next(0, maxX);
            int y = r.Next(panel1.Bottom, maxY);
            button2.Location = new Point(x, y);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            xal = 0;
            vaxt = 30;
            label1.Text = "Xal: 0";
            label2.Text = "Vaxt: 30";

            button1.Enabled = false;
            YerDeyis();
            button2.Visible = true;

            timer1.Start();
            timer2.Start();
        }

        private void button2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                xal++;
                label1.Text = "Xal: " + xal;

                YerDeyis();
                timer2.Stop();
                timer2.Start();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            vaxt--;
            label2.Text = "Vaxt: " + vaxt;

            if (vaxt == 0)
            {
                timer1.Stop();
                timer2.Stop();
                button2.Visible = false;

                MessageBox.Show("Oyun bitdi! Yekun xal: " + xal);

                button1.Enabled = true;
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            YerDeyis();
        }
    }
}
