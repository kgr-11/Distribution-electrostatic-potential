using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Distribution_electrostatic_potential
{
    public static class MathRepository
    {
        static double Eps_0 = 1;
        static double[][] potentialsOfLayer;//распределение потенциалов по слоям стакана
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
            // 3. распределение потенциалов по слоям из solution
            potentialsOfLayer = new double[countStep_z][];
            double[] buffer = new double[countStep_r];
            for (int k = 0, i = 0, j = 0; k < solution.Length; k++)
            {
                buffer[j] = solution[k];
                j++;
                if (j == countStep_r)
                {
                    j = 0;
                    potentialsOfLayer[i] = buffer;
                    buffer=new double[countStep_r];
                    i++;
                }
            }
            Console.WriteLine("Сделали распределение по слоям");
        }
        public static double[] GetPotentialsLayer(int z_index)
        {
            if (potentialsOfLayer is null)
                return null;
            return potentialsOfLayer[z_index];
        }
        static void Search_Coefficients_SLAE(double H, double R, double Q, double fractionKernelInCup, out double[,] A, out double[] b, int countStep_z, int countStep_r)
        {
            int countUnknown = countStep_r * countStep_z;//кол-во неизвестных = кол-ву всех узлов
            A = new double[countUnknown, countUnknown];//матрица кф-тов
            b=new double [countUnknown];//вектор правой части
            double dr = R / (countStep_r-1);
            double dz = H / (countStep_z-1);

            //линейная плотность заряда
            double lambda = Q /H;

            //перебираем каждый потенциал и находим его кф-т, идем как-бы по главной диагонали матрицы кф-тов
            // k -кф-т в матрице
            // i - номер слоя
            // j - номер радиуса
            // ось z вниз
            for (int k = 0,i=0,j=0; k< countUnknown; k++)
            {
                double r = dr * j;
                double z = dz * i;
                if (j == countStep_r - 1 || i == countStep_z - 1)//находимся на стенке или на дне
                {
                    A[k, k] = 1;//кф-т не должен быть 0, иначе уравнение можно было бы выкинуть,
                                //а так просто решение тривиальное и потенциал = правой части = 0
                    b[k] = 0;
                }
                else if (j==0)//находимся на оси r=0
                {
                    //сам узел
                    A[k, k] = -2 / (dr * dr) - 2 / (dz * dz);
                    //правый узел
                    A[k, k + 1] = 2 / (dr * dr);
                    if (i - 1 >= 0)
                    {
                        //нижний
                        A[k, k - 1] = 1 / (dz * dz);
                    }
                    //верхний
                    A[k, k + 1] = 1 / (dz * dz);
                    if (z < H * fractionKernelInCup)
                    {
                        //правая часть уравнения
                        b[k] = -lambda / Eps_0;
                    }
                }
                //находимся во внутренних узлах
                else
                {
                    //центральный узел
                    A[k,k] = -2 / (dr * dr) - 2 / (dz * dz);

                    // правый сосед
                    A[k, k + 1] = 1 / (dr * dr) + 1 / (2 * r * dr);

                    // левый сосед
                    A[k, k-1] = 1 / (dr * dr) - 1 / (2 * r * dr);

                    if (i - 1 >= 0)
                    {
                        //нижний
                        A[k, k - 1] = 1 / (dz * dz);
                    }
                    //верхний
                    A[k, k + 1] = 1 / (dz * dz);

                    //правую часть - если мы не на оси, заряда нет
                    b[k] = 0;
                }
                j++;
                if (j == countStep_r)
                {
                    j = 0;
                    i++;
                }
            }
        }
        static double[] Search_potentials(double[,] A, double[] b)
        {
            // ошибка точности
            double Eps = 1e-1;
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
                Console.WriteLine($"начало итерации: {count}");
                //вычисляем невязки
                double[]r=new double[b.Length];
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
                }

                //вычисляем норму невязки
                double norm_r = 0;
                for (int i = 0; i < r.Length; i++)
                {
                    norm_r += r[i] * r[i];
                }
                norm_r = Math.Sqrt(norm_r);

                //проверяем приближение на ошибку
                if (norm_r / norm_b < Eps||count>=20)//если достигли определенного значения ошибки - прерываем процесс
                {
                    break;
                }
                Console.WriteLine(norm_r / norm_b);
                //делаем приближение
                for (int i = 0; i < potentials.Length; i++)
                {
                    potentials[i] = potentials[i] + r[i] / A[i, i];
                }
                Console.WriteLine($"конец итерации: {count}");
                count++;
            }
            return potentials;
        }


    }
}
