using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Distribution_electrostatic_potential
{
    public static class DrawRepositoryForEquipotentialLines
    {
        private static float RealRadiusInWorld(float R_systemInWorld, float full_R_system_real, float real_r)
        {
            return real_r / full_R_system_real * R_systemInWorld;//возвращает радиус системы в пикселях
        }
        public static void DrawGrid(Graphics graphics, float R_systemInWorld, float Radius_system)
        {
            // R_systemInWorld  - Radius_system
            using (Font font = new Font("Times New Roman", 10, FontStyle.Bold))
            using (Font fontForR = new Font("Times New Roman", 6, FontStyle.Bold))
            using (SolidBrush brushForText=new SolidBrush(Color.Black))
            using (Pen penForGrid = new Pen(Color.FromArgb(150, Color.DarkBlue), 1.5f))
            {
                //настраиваем тип линии на пунктирную
                penForGrid.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                //шаги по радиусы
                int countStepR = 10;
                //отрисовка радиусов
                for (int i = 0; i < countStepR; i++)
                {
                    //нашли реальный радиус
                    float currentR_real = Radius_system / (countStepR - 1) * i;
                    //перевели в мировой
                    float currentR_world = RealRadiusInWorld(R_systemInWorld, Radius_system, currentR_real);
                    //отрисовка
                    graphics.DrawEllipse(penForGrid, R_systemInWorld - currentR_world, R_systemInWorld - currentR_world, 2 * currentR_world, 2 * currentR_world);
                }
                //переносим систему координат в центр
                graphics.TranslateTransform(R_systemInWorld, R_systemInWorld);
                //отрисовка линий
                int countStepFi = 13;
                for (int i = 0; i < countStepFi - 1; i++)
                {
                    float currentFi = 360 / (countStepFi - 1) * i; // шаг 30 градусов
                    float x_fin = R_systemInWorld * (float)Math.Cos(Math.PI / 180 * currentFi);
                    float y_fin = R_systemInWorld * (float)Math.Sin(Math.PI / 180 * currentFi);
                    graphics.DrawLine(penForGrid, 0, 0, x_fin, y_fin);
                    //добавляем подписи сетке
                    graphics.DrawString(currentFi.ToString(), font, brushForText, x_fin, -y_fin);
                }
                //подписи радиусам
                for (int i = 0; i < countStepR-1; i++)
                {
                    //нашли реальный радиус
                    float currentR_real = Radius_system / (countStepR - 1) * i;
                    //перевели в мировой
                    float currentR_world = RealRadiusInWorld(R_systemInWorld, Radius_system, currentR_real);
                    //отрисовка
                    //добавляем подписи сетке
                    graphics.DrawString(Math.Round(currentR_real,2).ToString(), fontForR, brushForText, currentR_world, 0);
                }
                //отрисовка в центре источника
                using (SolidBrush brush = new SolidBrush(Color.Red))
                {
                    float R_source = R_systemInWorld * 0.025f;
                    graphics.FillEllipse(brush, -R_source, -R_source, 2 * R_source, 2 * R_source);
                }
            }
        }
        public static void DrawIsoLine(Graphics graphics, float R_systemInWorld, float Radius_system, double[] potential)
        {
            double fi_max = potential.Max();
            double fi_min = potential.Min();
            // R_systemInWorld  - Radius_system
           
            //отрисовка радиусов
            for (int i = potential.Length-1; i>=0; i--)
            {
                //нашли реальный радиус
                float currentR_real = Radius_system / (potential.Length - 1) * i;
                //перевели в мировой
                float currentR_world = RealRadiusInWorld(R_systemInWorld, Radius_system, currentR_real);
                double t = (potential[i] - fi_min) / (fi_max - fi_min);
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(255, (int)(255 * t), 0, (int)(255 * (1 - t)))))
                {
                    //отрисовка
                    graphics.FillEllipse(brush, R_systemInWorld - currentR_world, R_systemInWorld - currentR_world, 2 * currentR_world, 2 * currentR_world);
                }
            }
        }
    }
}
