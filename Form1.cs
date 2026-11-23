namespace Distribution_electrostatic_potential
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            trackBar_depth_Scroll(null, null);
        }

        //обработчик сработает при первом запуске формы - нужен дл€ отображени€ примечани€
        private void Form1_Shown(object sender, EventArgs e)
        {
            MessageBox.Show("—истема будет автоматически измен€тс€ при изменении любого еЄ параметра!\n" +
                "»значально используютс€ параметры по умолчанию.", "ѕримечание!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Focus();

        }

        private void trackBar_depth_Scroll(object sender, EventArgs e)
        {
            label_persantage.Text = trackBar_depth.Value.ToString() + "%";
            pictureBox_system.Invalidate();
        }

        private void pictureBox_system_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Silver);
            DrawRepository.DrawSystem(g,trackBar_depth.Value/100f,pictureBox_system.Width, pictureBox_system.Height);
        }

        private void pictureBox_equipotential_lines_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.Silver);
        }
    }
}
