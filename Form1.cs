namespace Distribution_electrostatic_potential
{
    public partial class Form1 : Form
    {
        bool IsPaintPowerLines;
        public Form1()
        {
            InitializeComponent();
            //параметры по умолчанию
            textBox_h.Text = "2,0";
            textBox_r.Text = "1,0";
            textBox_q.Text = "1,0";
            textBox_n_z.Text = "300";
            textBox_n_r.Text = "50";
            trackBar_depth.Value = 50;
            trackBar_edit_depth_z.Value = 15;
            IsPaintPowerLines = false;
            trackBar_depth_Scroll(null, null);
            trackBar_edit_depth_z_Scroll(null, null);
        }
        private void trackBar_depth_Scroll(object sender, EventArgs e)
        {
            label_persantage.Text = trackBar_depth.Value.ToString() + "%";
            IsPaintPowerLines = false;
            pictureBox_system.Invalidate();
        }

        private void pictureBox_system_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            DrawRepositoryForSystem.DrawSystem(g, trackBar_depth.Value / 100f, pictureBox_system.Width, pictureBox_system.Height);
            if (IsPaintPowerLines)
            {
                //здесь отрисовка силовых линий
            }
        }

        private void pictureBox_equipotential_lines_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            float D = pictureBox_equipotential_lines.Width;
            float R = D / 2;
            g.TranslateTransform(R * 0.05f, R * 0.05f);
            var potentialsOnLayer = MathRepository.GetPotentialsLayer(trackBar_edit_depth_z.Value);
            if (potentialsOnLayer is null)//если еще расчетов не было
            {
                DrawRepositoryForEquipotentialLines.DrawGrid(g, R * 0.95f, Convert.ToSingle(textBox_r.Text));
            }
            else//иначе рисуем изолинии
                DrawRepositoryForEquipotentialLines.DrawIsoLine(g, R * 0.95f, Convert.ToSingle(textBox_r.Text), potentialsOnLayer);
            g.ResetTransform();
        }
        private void Recalculate()
        {
            //пересчитай и отрисуй новые картинки
            MathRepository.Culculation(Convert.ToDouble(textBox_h.Text),
                Convert.ToDouble(textBox_r.Text),
                Convert.ToDouble(textBox_q.Text),
                trackBar_depth.Value / 100f,
                Convert.ToInt32(textBox_n_z.Text),
                Convert.ToInt32(textBox_n_r.Text));
        }

        private void trackBar_edit_depth_z_Scroll(object sender, EventArgs e)
        {
            label_depth_z.Text = $"z: {Math.Round(Convert.ToDouble(textBox_h.Text) * trackBar_edit_depth_z.Value / trackBar_edit_depth_z.Maximum, 2)} м.";
            pictureBox_equipotential_lines.Invalidate();
        }

        private void button_culc_Click(object sender, EventArgs e)
        {
            Recalculate();
            trackBar_edit_depth_z.Maximum = Convert.ToInt32(textBox_n_z.Text);
            IsPaintPowerLines = true;
            pictureBox_system.Invalidate();
            pictureBox_equipotential_lines.Invalidate();
        }
    }
}
