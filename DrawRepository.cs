using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Distribution_electrostatic_potential
{
    public static class DrawRepository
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
            using (Pen penForCup = new Pen(Color.FromArgb(255, 93, 92, 91), 3.0f))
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
            using (Pen penForGND = new Pen(Color.Black, 2.0f))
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
    }
}
