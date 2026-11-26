using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Distribution_electrostatic_potential
{
    public static class DrawRepositoryForSystem
    {
        public static void DrawSystem(Graphics graphics,float fractionKernelInCup, int widthControll, int heightControll)
        {
            //размеры стакана
            float widthCup = widthControll * 0.7f;
            float heightCup = heightControll * 0.7f;
            //рисуем стакан
            //СК в левый верхний край станака
            graphics.TranslateTransform(widthControll * 0.15f, heightControll * 0.2f);
            DrawCup(graphics, widthCup, heightCup);

            //рисуем стержень относительно центра верха стакана
            graphics.TranslateTransform(widthCup*0.5f, 0);
            DrawKernel(graphics,heightCup, fractionKernelInCup);

            //рисуем элемент "Земля"
            //СК вниз посередине основания стакана
            graphics.ResetTransform();
            graphics.TranslateTransform(widthControll * 0.15f, heightControll * 0.2f);
            graphics.TranslateTransform(widthCup * 0.5f, heightCup);
            DrawGND(graphics, widthControll * 0.1f);
            graphics.ResetTransform();
        }
        private static void DrawCup(Graphics graphics, float widthCup, float heightCup)
        {
            //отрисовка относительно левого угла
            using (Pen penForCup = new Pen(Color.DarkBlue, 3.0f))
            {
                //отрисовка стакана
                //левая стенка
                graphics.DrawLine(penForCup, 0, 0, 0, heightCup);
                //правая стенка
                graphics.DrawLine(penForCup, widthCup, 0, widthCup, heightCup);
                //основаниеё
                graphics.DrawLine(penForCup, 0, heightCup, widthCup, heightCup);
            }
        }
        private static void DrawGND(Graphics graphics, float sizeElements)
        {
            //отрисовка относительно провода элемента
            using (Pen penForGND = new Pen(Color.Brown, 2.0f))
            {
                //отрисовка земли
                // 1. отрисовка провода
                //здесь СК уже находится там, откуда надо рисовать элемент
                graphics.DrawLine(penForGND, 0, 0, 0, sizeElements*0.5f);
                // 2. отрисовка линии 1
                graphics.TranslateTransform(-sizeElements * 0.5f, sizeElements * 0.5f);
                graphics.DrawLine(penForGND, 0, 0, sizeElements,0);
                // 3. отрисовка линии 2
                graphics.TranslateTransform(sizeElements*0.1f, sizeElements * 0.25f);
                graphics.DrawLine(penForGND, 0, 0, sizeElements*0.8f, 0);
                // 4. отрисовка линии 3
                graphics.TranslateTransform(sizeElements * 0.1f, sizeElements * 0.25f);
                graphics.DrawLine(penForGND, 0, 0, sizeElements*0.6f, 0);
            }
        }
        private static void DrawKernel(Graphics graphics, float lenKernel, float fractionKernelInCup)
        {
            //стержень будет рисоваться из двух половин - одна над стаканом, другая в стакане
            using (Pen penForKernel = new Pen(Color.Red, 3.0f))
            {
                // 1. рисуем половинку над стержнем
                graphics.DrawLine(penForKernel, 0, 0, 0, -lenKernel * (1 - fractionKernelInCup));
                // 2. рисуем половинку в стакане
                graphics.DrawLine(penForKernel, 0, 0, 0, lenKernel * fractionKernelInCup);
            }
           
        }
        //получаем массив координат точек(x->r,y->z) одной изолинии в реальных координатах
        // каждую точку надо перевести в мировую координату в со стаканом и отрисовать
        // здесь СК уже находится в верхней точки стакана
        public static void DrawIsoLine(Graphics graphics, List<KeyValuePair<PointF,PointF>> points_isoline,float r_real,float r_world, float h_real, float h_world)
        {
            Func<PointF, PointF> RealToWorld = delegate (PointF pointInReal)
            {
                return  new PointF(pointInReal.X/r_real*r_world, pointInReal.Y / h_real * h_world);
            };
            using (Pen penForIsoLine = new Pen(Color.DarkOrange, 1.0f))
            {
                //соединяем точки изолинии
                for (int i = 0; i < points_isoline.Count; i++)
                {
                    PointF last = RealToWorld(points_isoline[i].Key);
                    PointF current= RealToWorld(points_isoline[i].Value);
                    graphics.DrawLine(penForIsoLine, last, current);
                }
            }
        }
        public static void DrawPoweLine(Graphics graphics, List<PointF> power_line, float r_real, float r_world, float h_real, float h_world)
        {
            Func<PointF, PointF> RealToWorld = delegate (PointF pointInReal)
            {
                return new PointF(pointInReal.X / r_real * r_world, pointInReal.Y / h_real * h_world);
            };
            using (Pen penForPowerLine = new Pen(Color.DarkGreen, 2.0f))
            {
                //соединяем точки силовой линии
                PointF last = RealToWorld(power_line[0]);
                for (int i = 1; i < power_line.Count; i++)
                {
                    PointF current = RealToWorld(power_line[i]);
                    graphics.DrawLine(penForPowerLine, last, current);
                    last= current;
                }
            }
        }
    }
}
