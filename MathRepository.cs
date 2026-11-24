using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Distribution_electrostatic_potential
{
    public static class MathRepository
    {
        static double Eps_0 = 0;
        static int countStep_z = 100;
        static int countStep_r=100;
        static double[,] potentialsOfLayer;//распределение потенциалов по слоям стакана
        public static void Culculation(double H, double R, double Q,double fractionKernelInCup)
        {
            // 1. этап -  поиск матрицы кф-тов и вектора правой части
            
            Search_Coefficients_SLAE(H,R,Q,fractionKernelInCup, out double[,]A,out double[] b);

            // 2. решение СЛАУ

            var solution = Search_potentials(A, b); 

            // 3. распределение потенциалов по слоям из solution
            potentialsOfLayer = new double[countStep_z, countStep_r];
            for (int k = 0, i = 0, j = 0; k <solution.Length; k++)
            {
                potentialsOfLayer[i,j]=solution[k];
                j++;
                if (j == countStep_r)
                {
                    j = 0;
                    i++;
                }
            }
        }
        static void Search_Coefficients_SLAE(double H, double R, double Q, double fractionKernelInCup, out double[,] A, out double[] b)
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
            double Eps = 1e-6;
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
            
            // 2. запускаем итерационный процесс
            while (true)
            {
                //вычисляем невязки
                double[]r=new double[b.Length];
                for (int i = 0; i < r.Length; i++)
                {
                    double err = b[i];
                    double val = A[i, i] * potentials[i];
                    for (int k = i + 1; k < r.Length; k++)
                    {
                        val += A[k, k] * potentials[k];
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
                if (norm_r / norm_b < Eps)//если достигли определенного значения ошибки - прерываем процесс
                {
                    break;
                }

                //делаем приближение
                for (int i = 0; i < potentials.Length; i++)
                {
                    potentials[i] = potentials[i] + r[i] / A[i, i];
                }
            }
            return potentials;
        }
    }
}
