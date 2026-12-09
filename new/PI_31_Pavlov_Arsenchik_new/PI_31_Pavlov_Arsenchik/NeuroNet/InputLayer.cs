using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace PI_31_Pavlolv_arsenchik.NeuroNet
{
    class InputLayer
    {
        // поля
        private double[,] trainset;
        private double[,] testset;

        // свойства
        public double[,] Trainset { get => trainset; }
        public double[,] Testset { get => testset; }

        // конструктор
        public InputLayer(NetworkMode nm)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;
            string[] tmpArrStr;
            string[] tmpStr;

            switch (nm)
            {
                case NetworkMode.Train:
                    // Отфильтровываем пустые строки и строки только из пробелов
                    tmpArrStr = File.ReadAllLines(Path.Combine(path, "train.txt"))
                                    .Where(line => !string.IsNullOrWhiteSpace(line))
                                    .ToArray();

                    trainset = new double[tmpArrStr.Length, 16];
                    for (int i = 0; i < tmpArrStr.Length; i++)
                    {
                        // RemoveEmptyEntries убирает пустые элементы от лишних пробелов
                        tmpStr = tmpArrStr[i].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        for (int j = 0; j < 16; j++)
                        {
                            trainset[i, j] = double.Parse(tmpStr[j].Replace(',', '.'), CultureInfo.InvariantCulture);
                        }
                    }
                    Shuffling_Array_Rows(trainset); // Перемешиваем обучающую выборку
                    break;

                case NetworkMode.Test:
                    tmpArrStr = File.ReadAllLines(Path.Combine(path, "test.txt"))
                                    .Where(line => !string.IsNullOrWhiteSpace(line))
                                    .ToArray();

                    testset = new double[tmpArrStr.Length, 16];
                    for (int i = 0; i < tmpArrStr.Length; i++)
                    {
                        tmpStr = tmpArrStr[i].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        for (int j = 0; j < 16; j++)
                        {
                            testset[i, j] = double.Parse(tmpStr[j].Replace(',', '.'), CultureInfo.InvariantCulture);
                        }
                    }
                    break;
            }
        }

        // перетасовка строк методом Фишера-Йетса
        public void Shuffling_Array_Rows(double[,] arr)
        {
            Random random = new Random();
            for (int i = arr.GetLength(0) - 1; i >= 0; i--)
            {
                int r = random.Next(0, i + 1);
                if (r == i) continue;
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    double tmp = arr[i, j];
                    arr[i, j] = arr[r, j];
                    arr[r, j] = tmp;
                }
            }
        }
    }
}
