namespace Distribution_electrostatic_potential
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //отписываемс€ от обработчиков, чтобы проставить параметры,
            //иначе она сработают до того, как все параметры по умолчанию успеем выставить
            textBox_h.TextChanged-=textBox_h_TextChanged;
            textBox_r.TextChanged -= textBox_r_TextChanged;
            textBox_q.TextChanged -= textBox_q_TextChanged;
            //параметры по умолчанию
            textBox_h.Text="0,2";
            textBox_r.Text = "5";
            textBox_q.Text = "10";
            trackBar_depth.Value = 0;
            trackBar_depth_Scroll(null, null);
            //подписываемс€ на обработчики снова
            textBox_h.TextChanged += textBox_h_TextChanged;
            textBox_r.TextChanged += textBox_r_TextChanged;
            textBox_q.TextChanged += textBox_q_TextChanged;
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
            Recalculate();
        }

        private void pictureBox_system_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            DrawRepositoryForSystem.DrawSystem(g, trackBar_depth.Value / 100f, pictureBox_system.Width, pictureBox_system.Height);
        }

        private void pictureBox_equipotential_lines_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            float D = pictureBox_equipotential_lines.Width;
            float R = D / 2;
            g.TranslateTransform(R * 0.05f, R * 0.05f);
            DrawRepositoryForEquipotentialLines.DrawGrid(g,R*0.95f,Convert.ToSingle(textBox_r.Text));
            g.ResetTransform();
        }
        private void Recalculate()
        {
            //пересчитай и отрисуй новые картинки
            MathRepository.Culculation(Convert.ToDouble(textBox_h.Text),
                Convert.ToDouble(textBox_r.Text),
                Convert.ToDouble(textBox_q.Text),
                trackBar_depth.Value/100f);
            pictureBox_system.Invalidate();
            pictureBox_equipotential_lines.Invalidate();
        }

        private void textBox_h_TextChanged(object sender, EventArgs e)
        {
            Recalculate();
        }

        private void textBox_r_TextChanged(object sender, EventArgs e)
        {
            Recalculate();
        }

        private void textBox_q_TextChanged(object sender, EventArgs e)
        {
            Recalculate();
        }
    }
}
