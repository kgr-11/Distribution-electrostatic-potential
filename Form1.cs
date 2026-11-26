using System.Drawing;

namespace Distribution_electrostatic_potential
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //параметры по умолчанию
            textBox_h.Text = "2,0";
            textBox_r.Text = "1,0";
            textBox_q.Text = "1,0";
            textBox_n_z.Text = "100";
            textBox_n_r.Text = "25";
            trackBar_depth.Value = 50;
            trackBar_depth_Scroll(null, null);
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
            g.Clear(Color.White);
            //отрисовка системы= стакан+земля+стержень
            DrawRepositoryForSystem.DrawSystem(g, trackBar_depth.Value / 100f, pictureBox_system.Width, pictureBox_system.Height);
            g.ResetTransform();//сброс настроек для системы координат
            //если включена отрисовка изолиний -рисуем
            if (checkBox_isoLinnes.Checked)
            {
                //тут не сразу рисуем, а сначала проверка - есть ли что рисовать
                var isolines=MathRepository.GetListIsoLines(
                    out bool IsReady,
                    Convert.ToDouble(textBox_h.Text),
                Convert.ToDouble(textBox_r.Text),
                Convert.ToInt32(textBox_n_z.Text),
                Convert.ToInt32(textBox_n_r.Text));
                if (IsReady)
                {
                    //сдвигаем систему координат наверх стакана по середине
                    g.TranslateTransform(pictureBox_system.Width * 0.5f, pictureBox_system.Height * 0.2f);
                    //перебираем изолинии
                    foreach (var isoline in isolines)
                    {
                        if (isoline.Count == 0)
                            continue;
                        //рисуем изолинию
                        DrawRepositoryForSystem.DrawIsoLine(
                            g,
                            isoline,
                            Convert.ToSingle(textBox_r.Text),
                            pictureBox_system.Width * 0.7f/2,
                            Convert.ToSingle(textBox_h.Text),
                            pictureBox_system.Height * 0.7f);
                    }
                    g.ResetTransform();
                }
            }
            //если включена отрисовка силовых линий -рисуем
            if (checkBox_power_lines.Checked)
            {
                //тут не сразу рисуем, а сначала проверка - есть ли что рисовать
                var power_lines = MathRepository.GetListPowerLines(
                    out bool IsReady,
                    Convert.ToDouble(textBox_h.Text),
                Convert.ToDouble(textBox_r.Text),
                Convert.ToInt32(textBox_n_z.Text),
                Convert.ToInt32(textBox_n_r.Text));
                if (IsReady)
                {
                    //сдвигаем систему координат наверх стакана по середине
                    g.TranslateTransform(pictureBox_system.Width * 0.5f, pictureBox_system.Height * 0.2f);
                    //перебираем изолинии
                    foreach (var power_line in power_lines)
                    {
                        if (power_line.Count == 0)
                            continue;
                        //рисуем изолинию
                        DrawRepositoryForSystem.DrawPoweLine(
                            g,
                            power_line,
                            Convert.ToSingle(textBox_r.Text),
                            pictureBox_system.Width * 0.7f / 2,
                            Convert.ToSingle(textBox_h.Text),
                            pictureBox_system.Height * 0.7f);
                    }
                    g.ResetTransform();
                }
            }
        }

        /*private void pictureBox_equipotential_lines_Paint(object sender, PaintEventArgs e)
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
        }*/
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

        private void button_culc_Click(object sender, EventArgs e)
        {
            //замораживаем чек-боксы
            checkBox_isoLinnes.Enabled = false;
            checkBox_power_lines.Enabled = false;
            Recalculate();
            //размораживаем чек-боксы
            checkBox_isoLinnes.Enabled = true;
            checkBox_power_lines.Enabled = true;
            pictureBox_system.Invalidate();
        }

        private void checkBox_isoLinnes_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox_system.Invalidate();
        }

        private void checkBox_power_lines_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox_system.Invalidate();
        }
    }
}
