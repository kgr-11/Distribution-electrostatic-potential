using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Authentication.ExtendedProtection;
using System.Text;
using System.Threading.Tasks;

namespace Distribution_electrostatic_potential
{
    public static class MathRepository
    {
        static double[,] potentialsOfLayer;//распределение потенциалов по слоям стакана
        static HashSet<double> lvls;
        public static void Culculation(double H, double R, double Q,double fractionKernelInCup,int countStep_z, int countStep_r)
        {
            // 1. этап -  поиск матрицы кф-тов и вектора правой части
            Console.WriteLine("Начали считать матрицу кф-тов");
            Search_Coefficients_SLAE(H, R, Q, fractionKernelInCup, out double[,] A, out double[] b,countStep_z,countStep_r);
            Console.WriteLine("Закончили считать матрицу кф-тов");
            // 2. решение СЛАУ
            Console.WriteLine("Решаем слау");
            var solution = Search_potentials(A, b);
            Console.WriteLine("закончили слау");
            // 3. распределение потенциалов по слоям из solution + нормировка потенциалов
            double max_pot = solution.Max();
            potentialsOfLayer = new double[countStep_z, countStep_r * 2-1];
            for (int k = 0, i = 0, j = 0; k < solution.Length; k++)
            {
                potentialsOfLayer[i,j] = solution[k]/max_pot;
                j++;
                if (j == countStep_r*2-1)
                {
                    j = 0;
                    i++;
                }
            }
            //записываем уровни изолиний, которые потом будем искать
            lvls = new HashSet<double>();
            for (int j = 0; j < potentialsOfLayer.GetLength(1) / 2; j++)
            {
                lvls.Add((potentialsOfLayer[1, j] + potentialsOfLayer[1, j + 1]) / 2);
                
            }
            /*for (int j = 0; j < potentialsOfLayer.GetLength(1) / 2; j++)
            {
                lvls.Add((potentialsOfLayer[potentialsOfLayer.GetLength(0)-2, j] + potentialsOfLayer[potentialsOfLayer.GetLength(0) - 2, j + 1]) / 2);

            }*/
            Console.WriteLine("Сделали распределение по слоям");
        }
        static void Search_Coefficients_SLAE(double H, double R, double Q, double fractionKernelInCup, out double[,] A, out double[] b, int countStep_z, int countStep_r)
        {
            int countNodeInLayer = 2 * countStep_r - 1;//число узлов в слое
            int countUnknown = countNodeInLayer * countStep_z;//кол-во неизвестных = кол-ву всех узлов
            A = new double[countUnknown, countUnknown];//матрица кф-тов
            b=new double [countUnknown];//вектор правой части
            double dr = R/ (countStep_r - 1);
            double dz = H / (countStep_z-1);

            //линейная плотность заряда
            double lambda = Q /H;
            for (int i = 0; i < countStep_z; i++)
            {
                for (int j = -countStep_r+1, jj=0; j < countStep_r; j++,jj++)
                {
                    int k = i * countNodeInLayer+jj;
                    //если на границе
                    if (j == -countStep_r + 1 || j == countStep_r - 1 || i == countStep_z - 1)
                    {
                        A[k, k] = 1;
                        b[k] = 0;
                    }
                    else if (i == 0 && j == 0)//если на стержне сверху
                    {
                        A[k, k] = 2 / (dr * dr) + 2 / (dz * dz);
                        A[k, k + 1] = -1 / (dr * dr);//правый
                        A[k, k - 1] = -1 / (dr * dr);//левый
                        A[k, k + countNodeInLayer] = -2 / (dz * dz);//нижний
                        b[k] = 0 ;
                        if (i * dz <= H * fractionKernelInCup)
                        {
                            b[k] = lambda / (8.85e-12 * dr * dz);
                        }
                    }
                    else if (i == 0)//чисто сверху
                    {
                        A[k, k] = 2 / (dr * dr) + 2 / (dz * dz);
                        A[k, k - 1] = -1 / (dr * dr);//левый
                        A[k, k + 1] = -1 / (dr * dr);//правый
                        A[k, k + countNodeInLayer] = -2 / (dz * dz);//нижний
                        b[k] = 0;
                    }
                    else if (j == 0)//находимся на стержне
                    {
                        A[k, k] = 2 / (dr * dr) + 2 / (dz * dz);
                        A[k, k + 1] = -1 / (dr * dr);//правый
                        A[k, k - 1] = -1 / (dr * dr);//левый
                        A[k, k - countNodeInLayer] = -1 / (dz * dz);//верхний
                        A[k, k + countNodeInLayer] = -1 / (dz * dz);//нижний
                        b[k] = 0;
                        if (i * dz <= H * fractionKernelInCup)
                        {
                            b[k] = lambda / (8.85e-12* dr * dz);
                        }
                    }
                    else//внутренние узлы
                    {
                        
                        A[k, k] = 2 / (dr * dr) + 2 / (dz * dz);

                        if (j > -countStep_r + 1)
                            A[k, k - 1] = -1 / (dr * dr);
                        else
                            A[k, k] += -1 / (dr * dr);

                        // правый
                        if (j < countStep_r - 1)
                            A[k, k + 1] = -1 / (dr * dr);
                        else
                            A[k, k] += -1 / (dr * dr);

                        // верхний
                        if (i > 0)
                            A[k, k - countNodeInLayer] = -1 / (dz * dz);
                        else
                            A[k, k] += -1 / (dz * dz);

                        // нижний
                        if (i < countStep_z - 1)
                            A[k, k + countNodeInLayer] = -1 / (dz * dz);
                        else
                            A[k, k] += -1 / (dz * dz);
                        b[k] = 0;
                    }
                }
            }
            
        }
        static double[] Search_potentials(double[,] A, double[] b)
        {
            // ошибка точности
            double Eps = 1e-2;
            // Метод сеточной релаксации - метод Якоби

            // 1. Задаем начальное приближение потенциалов на нулевом шаге
            double[]potentials=new double[b.Length];// пусть все эл-ты будут нулевые при начальном приближении

            // считаем норму правых частей
            double norm_b = 0;
            for (int i = 0; i < b.Length; i++)
            {
                norm_b += b[i] * b[i];
            }
            norm_b = Math.Sqrt(norm_b);

            int count = 0;
            // 2. запускаем итерационный процесс
            while (true)
            {
                //вычисляем невязки
                //вычисляем норму невязки
                double norm_r = 0;
                double[] r = new double[b.Length];
                for (int i = 0; i < r.Length; i++)
                {
                    double err = b[i];
                    double val = 0;
                    for (int k = 0; k < r.Length; k++)
                    {
                        val += A[i, k] * potentials[k];
                    }
                    err -= val;
                    r[i] = err;
                    norm_r += r[i] * r[i];
                }

                norm_r = Math.Sqrt(norm_r);
                if (count % 10 == 0)
                    Console.WriteLine($"Итерация {count}: {norm_r / norm_b}");
                //проверяем приближение на ошибку
                if (norm_r / norm_b < Eps||count>=50)//если достигли определенного значения ошибки - прерываем процесс
                {
                    break;
                }
                for (int i = 0; i < potentials.Length; i++)
                {
                    potentials[i] += r[i] / A[i, i];
                }
                count++;
            }
            return potentials;
        }

        public static List<List<KeyValuePair<PointF, PointF>>>? GetListIsoLines(out bool IsReady, double H, double R, int countStep_z, int countStep_r)
        {
            if (potentialsOfLayer is null)
            {
                IsReady = false;
                return null;
            }
            else
            {
                IsReady = true;
                List<List<KeyValuePair<PointF,PointF>>>Isolines= new List<List<KeyValuePair<PointF, PointF>>>();
                double dz = H / (countStep_z - 1);
                double dr = R / (countStep_r - 1);
                foreach(var lvl in lvls)
                {
                    List<KeyValuePair<PointF, PointF>> line_Isoline = new List<KeyValuePair<PointF, PointF>>();
                    //обходим сетку
                    for (int i = 0; i < potentialsOfLayer.GetLength(0); i++)
                    {
                        double current_z = dz * i;
                        for (int j = 0; j < potentialsOfLayer.GetLength(1); j++)
                        {
                            //два соседа
                            // проверяем есть ли соседи
                            if (i + 1 >= potentialsOfLayer.GetLength(0) || j + 1 >= potentialsOfLayer.GetLength(1))
                            {
                                continue;//если его нет, идем дальше
                            }
                            double current_r = (j - (countStep_r - 1)) * dr;
                            //берем все в блок
                            {
                                //нижний треугольник
                                //массив узлов и их координат
                                KeyValuePair<double, PointF>[] mas =
                                    { new KeyValuePair<double, PointF>(potentialsOfLayer[i, j],new PointF((float)current_r,(float)current_z)),
                              new KeyValuePair<double, PointF>(potentialsOfLayer[i+1, j],new PointF((float)current_r,(float)(current_z+dz))),
                              new KeyValuePair<double, PointF>(potentialsOfLayer[i, j+1],new PointF((float)(current_r+dr),(float)current_z))
                            };
                                mas = mas.OrderBy(ma => ma.Key).ToArray();  // упорядочиваем точки в порядке возрастания увеличения потенциала
                                                                            //определяем: принадлежит ли изолиния треугольнику
                                if (mas[0].Key <= lvl && lvl <= mas[2].Key)
                                {
                                    PointF p1 = new PointF();
                                    PointF p2 = new PointF();
                                    bool found1 = false;
                                    // Проверяем сторону 1: mas[0] - mas[1]
                                    if (mas[0].Key <= lvl && lvl <= mas[1].Key)
                                    {
                                        // считаем точку на стороне 0-1
                                        float x = (float)(mas[1].Value.X - (mas[1].Key - lvl) / (mas[1].Key - mas[0].Key) * (mas[1].Value.X - mas[0].Value.X));
                                        if ((mas[1].Key - mas[0].Key) == 0)
                                            x = mas[1].Value.X;
                                        float y = (float)(mas[1].Value.Y - (mas[1].Key - lvl) / (mas[1].Key - mas[0].Key) * (mas[1].Value.Y - mas[0].Value.Y));
                                        if ((mas[1].Key - mas[0].Key) == 0)
                                            y = mas[1].Value.Y;
                                        PointF point = new PointF
                                        (x
                                        , y
                                        );
                                        found1 = true;
                                        p1 = point;
                                    }
                                    // Проверяем сторону 2: mas[1] - mas[2]
                                    if (mas[1].Key <= lvl && lvl <= mas[2].Key)
                                    {
                                        // считаем точку на стороне 1-2
                                        float x = (float)(mas[2].Value.X - (mas[2].Key - lvl) / (mas[2].Key - mas[1].Key) * (mas[2].Value.X - mas[1].Value.X));
                                        if ((mas[2].Key - mas[1].Key) == 0)
                                            x = mas[2].Value.X;
                                        float y = (float)(mas[2].Value.Y - (mas[2].Key - lvl) / (mas[2].Key - mas[1].Key) * (mas[2].Value.Y - mas[1].Value.Y));
                                        if ((mas[2].Key - mas[1].Key) == 0)
                                            y = mas[2].Value.Y;
                                        PointF point = new PointF
                                        (
                                        x,
                                       y
                                        );
                                        if (!found1)
                                        {
                                            p1 = point;
                                            found1 = true;
                                        }
                                        else
                                        {
                                            p2 = point;
                                        }
                                    }
                                    // Проверяем сторону 3: mas[0] - mas[2]
                                    if (mas[0].Key <= lvl && lvl <= mas[2].Key)
                                    {
                                        // считаем точку на стороне 0-2
                                        float x = (float)(mas[2].Value.X - (mas[2].Key - lvl) / (mas[2].Key - mas[0].Key) * (mas[2].Value.X - mas[0].Value.X));
                                        if ((mas[2].Key - mas[0].Key) == 0)
                                            x = mas[2].Value.X;
                                        float y = (float)(mas[2].Value.Y - (mas[2].Key - lvl) / (mas[2].Key - mas[0].Key) * (mas[2].Value.Y - mas[0].Value.Y));
                                        if ((mas[2].Key - mas[0].Key) == 0)
                                            y = mas[2].Value.Y;
                                        PointF point = new PointF
                                        (
                                        x,
                                        y
                                        );
                                        p2 = point;
                                    }
                                    line_Isoline.Add(new KeyValuePair<PointF, PointF>(p1, p2));
                                }
                            }
                            //верхний треугольник
                            //массив узлов и их координат
                            {
                                KeyValuePair<double, PointF>[] mas =
                                   { new KeyValuePair<double, PointF>(potentialsOfLayer[i+1, j+1],new PointF((float)(current_r+dr),(float)(current_z+dz))),
                              new KeyValuePair<double, PointF>(potentialsOfLayer[i, j+1],new PointF((float)(current_r+dr),(float)(current_z))),
                              new KeyValuePair<double, PointF>(potentialsOfLayer[i+1, j],new PointF((float)(current_r),(float)(current_z+dz)))
                            };
                                mas = mas.OrderBy(ma => ma.Key).ToArray();  // упорядочиваем точки в порядке возрастания увеличения потенциала
                                                                              //определяем: принадлежит ли изолиния треугольнику
                                if (mas[0].Key <= lvl && lvl <= mas[2].Key)
                                {
                                    PointF p1 = new PointF();
                                    PointF p2 = new PointF();
                                    bool found1 = false;
                                    // Проверяем сторону 1: mas[0] - mas[1]
                                    if (mas[0].Key <= lvl && lvl <= mas[1].Key)
                                    {
                                        // считаем точку на стороне 0-1
                                        float x = (float)(mas[1].Value.X - (mas[1].Key - lvl) / (mas[1].Key - mas[0].Key) * (mas[1].Value.X - mas[0].Value.X));
                                        if ((mas[1].Key - mas[0].Key) == 0)
                                            x = mas[1].Value.X;
                                        float y = (float)(mas[1].Value.Y - (mas[1].Key - lvl) / (mas[1].Key - mas[0].Key) * (mas[1].Value.Y - mas[0].Value.Y));
                                        if ((mas[1].Key - mas[0].Key) == 0)
                                            y = mas[1].Value.Y;
                                        PointF point = new PointF
                                        (x
                                        , y
                                        );
                                        found1 = true;
                                        p1 = point;
                                    }
                                    // Проверяем сторону 2: mas[1] - mas[2]
                                    if (mas[1].Key <= lvl && lvl <= mas[2].Key)
                                    {
                                        // считаем точку на стороне 1-2
                                        float x = (float)(mas[2].Value.X - (mas[2].Key - lvl) / (mas[2].Key - mas[1].Key) * (mas[2].Value.X - mas[1].Value.X));
                                        if ((mas[2].Key - mas[1].Key) == 0)
                                            x = mas[2].Value.X;
                                        float y = (float)(mas[2].Value.Y - (mas[2].Key - lvl) / (mas[2].Key - mas[1].Key) * (mas[2].Value.Y - mas[1].Value.Y));
                                        if ((mas[2].Key - mas[1].Key) == 0)
                                            y = mas[2].Value.Y;
                                        PointF point = new PointF
                                        (
                                        x,
                                       y
                                        );
                                        if (!found1)
                                        {
                                            p1 = point;
                                            found1 = true;
                                        }
                                        else
                                        {
                                            p2 = point;
                                        }
                                    }
                                    // Проверяем сторону 3: mas[0] - mas[2]
                                    if (mas[0].Key <= lvl && lvl <= mas[2].Key)
                                    {
                                        // считаем точку на стороне 0-2
                                        float x = (float)(mas[2].Value.X - (mas[2].Key - lvl) / (mas[2].Key - mas[0].Key) * (mas[2].Value.X - mas[0].Value.X));
                                        if ((mas[2].Key - mas[0].Key) == 0)
                                            x = mas[2].Value.X;
                                        float y = (float)(mas[2].Value.Y - (mas[2].Key - lvl) / (mas[2].Key - mas[0].Key) * (mas[2].Value.Y - mas[0].Value.Y));
                                        if ((mas[2].Key - mas[0].Key) == 0)
                                            y = mas[2].Value.Y;
                                        PointF point = new PointF
                                        (
                                        x,
                                        y
                                        );
                                        p2 = point;
                                    }
                                    line_Isoline.Add(new KeyValuePair<PointF, PointF>(p1, p2));
                                }
                            }
                        }
                    }
                    Isolines.Add (line_Isoline);
                }
                return Isolines;
            }
        }
        private struct PointForTreangle
        {
            public double y;
            public double x;
            public double fi;
            public PointForTreangle(double x, double y, double fi)
            { 
                this.x = x;
                this.y = y;
                this.fi = fi;
            }
        }
        private class Treangle
        {
            public PointForTreangle p1;
            public PointForTreangle p2;
            public PointForTreangle p3;
            public Treangle(PointForTreangle p1, PointForTreangle p2, PointForTreangle p3)
            { 
                this.p1 = p1;
                this.p2 = p2;
                this.p3 = p3;
            }
            public static bool IsPointInTriangle(PointF pt, Treangle t)
            {
                double x = pt.X, y = pt.Y;
                double x1 = t.p1.x, y1 = t.p1.y;
                double x2 = t.p2.x, y2 = t.p2.y;
                double x3 = t.p3.x, y3 = t.p3.y;

                double denom = (y2 - y3) * (x1 - x3) + (x3 - x2) * (y1 - y3);
                if (Math.Abs(denom) < 1e-12) return false; // вырожденный треугольник

                double a = ((y2 - y3) * (x - x3) + (x3 - x2) * (y - y3)) / denom;
                double b = ((y3 - y1) * (x - x3) + (x1 - x3) * (y - y3)) / denom;
                double c = 1 - a - b;
                // Добавляем эпсилон, чтобы точки на ребрах считались внутри
                double eps = -1e-1;
                return a >= eps && b >= eps && c >= eps;
            }
        }
        private struct E
        {
            public double Ex;
            public double Ey;
            public E(double Ex, double Ey)
            { 
                this.Ex= Ex;
                this.Ey= Ey;
            }
        }
        public static List<List<PointF>>? GetListPowerLines(out bool IsReady, double H,double fractionKernelInCup,  double R, int countStep_z, int countStep_r)
        {
            if (potentialsOfLayer is null)
            {
                IsReady = false;
                return null;
            }
            else
            {
                double dr = R / (countStep_r - 1);
                double dz = H / (countStep_z - 1);
                List<Treangle>treangles = new List<Treangle>();
                //обходим сетку - готовим треугольники для алгоритма
                for (int i = 0; i < potentialsOfLayer.GetLength(0); i++)
                {
                    double current_z = dz * i;
                    for (int j = 0; j < potentialsOfLayer.GetLength(1); j++)
                    {
                        //два соседа
                        // проверяем есть ли соседи
                        if (i + 1 >= potentialsOfLayer.GetLength(0) || j + 1 >= potentialsOfLayer.GetLength(1))
                        {
                            continue;//если его нет, идем дальше
                        }
                        double current_r = (j - (countStep_r - 1)) * dr;

                        //массив узлов и их координат
                        KeyValuePair<double, PointF>[] mas =
                            { new KeyValuePair<double, PointF>(potentialsOfLayer[i, j],new PointF((float)current_r,(float)current_z)),
                              new KeyValuePair<double, PointF>(potentialsOfLayer[i+1, j],new PointF((float)current_r,(float)(current_z+dz))),
                              new KeyValuePair<double, PointF>(potentialsOfLayer[i, j+1],new PointF((float)(current_r+dr),(float)current_z))
                            };
                        treangles.Add(new Treangle(new PointForTreangle(current_r, current_z, potentialsOfLayer[i, j])
                            , new PointForTreangle(current_r, current_z+dz, potentialsOfLayer[i+1, j]),
                            new PointForTreangle(current_r+dr, current_z, potentialsOfLayer[i, j+1])));
                        // Верхний правый 
                        treangles.Add(new Treangle(
                            new PointForTreangle(current_r + dr, current_z + dz, potentialsOfLayer[i + 1, j + 1]),
                            new PointForTreangle(current_r + dr, current_z, potentialsOfLayer[i, j + 1]),
                            new PointForTreangle(current_r, current_z + dz, potentialsOfLayer[i + 1, j])));
                    }
                }
                //функция, которая для заданного треугольника находит компоненты вектора поля по значениям трех вершин

                Func<Treangle, E> culc_E = delegate (Treangle tr)
                {
                    double det = (tr.p2.x - tr.p1.x) * (tr.p3.y - tr.p1.y) - (tr.p3.x - tr.p1.x) * (tr.p2.y - tr.p1.y);
                    double Ex = ((tr.p2.fi - tr.p1.fi) * (tr.p3.y - tr.p1.y) - (tr.p3.fi - tr.p1.fi) * (tr.p2.y - tr.p1.y)) / det;
                    double Ey = ((tr.p3.fi - tr.p1.fi) * (tr.p2.x - tr.p1.x) - (tr.p2.fi - tr.p1.fi) * (tr.p3.x - tr.p1.x)) / det;
                    return new E(-Ex, -Ey);
                };


                IsReady = true;
                List<List<PointF>> power_lines = new List<List<PointF>>();
                //идем по силовым линиям
                int countLines = 20;
                dz = H * fractionKernelInCup / (countLines - 1);//по z шаг немного другой, идем только стержну
                for (int i = 0; i < countLines * 2+1; i++)
                {
                    List<PointF> mas_coord = new List<PointF>();
                    // 1. Задание стартовой точки
                    PointF point;
                    //если i - четное силовая линия идем вправо
                    if (i % 2 == 0)
                    {
                        point = new PointF((float)0.01, (float)dz * i / 2);
                    }
                    //если i - нечетное силовая линия идет влево
                    else
                    {
                        point = new PointF((float)-0.01, (float)dz * (i-1) / 2);
                    }
                    if (i == countLines * 2)
                    {
                        point = new PointF((float)0, (float)(H * fractionKernelInCup));
                    }
                    // добавляем стартовую точку
                    mas_coord.Add(point);

                    // Определение текущего треугольника
                    Treangle current_treangle=treangles.FirstOrDefault(t =>Treangle.IsPointInTriangle(point, t));
                    if (current_treangle is null)
                        continue;
                    // фиксированный шаг
                    double stepSize = Math.Min(dr, dz) * 0.1;

                    // Ограничения
                    int maxSteps = 5000;
                    int currentStep = 0;

                    while (currentStep < maxSteps)
                    {
                        currentStep++;

                        // Вычисляем поле в текущем треугольнике
                        E curr_E = culc_E(current_treangle);

                        // Находим длину вектора поля
                        double L = Math.Sqrt(curr_E.Ex * curr_E.Ex + curr_E.Ey * curr_E.Ey);

                        // Нормируем вектор (направление)
                        double n_x = curr_E.Ex / L;
                        double n_y = curr_E.Ey / L;

                        // Делаем шаг вперед по направлению поля
                        PointF nextPoint = new PointF(
                            (float)(point.X + n_x * stepSize),
                            (float)(point.Y + n_y * stepSize)
                        );

                        // Ищем треугольник для новой  точки.=
                        var nextTriangle = treangles.FirstOrDefault(t => Treangle.IsPointInTriangle(nextPoint, t));
                        if (nextTriangle is null)
                            break;
                        // Обновляем данные.
                        point = nextPoint;
                        current_treangle = nextTriangle;
                        mas_coord.Add(point);
                    }
                    power_lines.Add(mas_coord);
                }
                return power_lines;
            }
        }

    }
}
