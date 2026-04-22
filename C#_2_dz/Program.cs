namespace C__2_dz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] A = new int[5];
            //Console.WriteLine("Введіть 5 чисел: ");
            //for(int i = 0; i < A.Length; i++)
            //{
            //    A[i] = int.Parse(Console.ReadLine());
            //}
            //foreach (int i in A)
            //{
            //    Console.Write($"{i} ");
            //}
            //Console.WriteLine();
            //Console.WriteLine($"Максимальний елемент: {A.Max()}");
            //Console.WriteLine($"Мінімальний елемент: {A.Min()}");
            //Console.WriteLine($"Сума елементів: {A.Sum()}");
            //int factorial_A = 1;
            //foreach (int i in A)
            //{
            //    factorial_A *= i;
            //}
            //Console.WriteLine($"Добуток елементів: {factorial_A}");
            //int sum_even = 0;
            //foreach (int i in A)
            //{
            //    if (i % 2 == 0) sum_even += i;
            //}
            //Console.WriteLine($"Сума парних елементів: {sum_even}");

            //double[,] B = new double[3, 4];
            //Random random = new Random();
            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        B[i, j] = random.NextDouble();
            //    }
            //}
            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        Console.Write($"{B[i, j]} ");
            //    }
            //    Console.WriteLine();
            //}
            //double max = B[0, 0];
            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        if (B[i, j] > max) max = B[i, j];
            //    }
            //}
            //Console.WriteLine($"Максимальний елемент: {max}");
            //double min = B[0, 0];
            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        if (B[i, j] < min) min = B[i, j];
            //    }
            //}
            //Console.WriteLine($"Мінімальний елемент: {min}");
            //double sum = 0;
            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        sum += B[i, j];
            //    }
            //}
            //Console.WriteLine($"Сума елементів: {sum}");
            //double factorial_B = 1;
            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        factorial_B *= B[i, j];
            //    }
            //}
            //Console.WriteLine($"Добуток елементів: {factorial_B}");
            //double sum_odd = 0;
            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        if (B[i, j] % 2 != 0) sum_odd += B[i, j];
            //    }
            //}
            //Console.WriteLine($"Сума непарних елементів: {sum_odd}");



            //int[,] C = new int[5, 5];
            //Random random = new Random();
            //for (int i = 0; i < C.GetLength(0); i++)
            //{
            //    for (int j = 0; j < C.GetLength(1); j++)
            //    {
            //        C[i, j] = random.Next(-100, 100);
            //    }
            //}
            //for (int i = 0; i < C.GetLength(0); i++)
            //{
            //    for (int j = 0; j < C.GetLength(1); j++)
            //    {
            //        Console.Write($"{C[i, j]} ");
            //    }
            //    Console.WriteLine();
            //}
            //int max = C[0, 0];
            //for (int i = 0; i < C.GetLength(0); i++)
            //{
            //    for (int j = 0; j < C.GetLength(1); j++)
            //    {
            //        if (C[i, j] > max) max = C[i, j];
            //    }
            //}
            //int min = C[0, 0];
            //for (int i = 0; i < C.GetLength(0); i++)
            //{
            //    for (int j = 0; j < C.GetLength(1); j++)
            //    {
            //        if (C[i, j] < min) min = C[i, j];
            //    }
            //}
            //int sum = 0;
            //for (int i = 0; i < C.GetLength(0); i++)
            //{
            //    for (int j = 0; j < C.GetLength(1); j++)
            //    {
            //        if (C[i, j] > min && C[i, j] < max)
            //        {
            //            sum += C[i, j];
            //        }
            //    }
            //}
            //Console.WriteLine($"Мінімальний елемент: {min}");
            //Console.WriteLine($"Максимальний елемент: {max}");
            //Console.WriteLine($"Сума елементів: {sum}");



            //int[,] D = new int[3, 3];
            //Random random = new Random();
            //for (int i = 0; i < D.GetLength(0); i++)
            //{
            //    for (int j = 0; j < D.GetLength(1); j++)
            //    {
            //        D[i, j] = random.Next(1, 10);
            //    }
            //}
            //for (int i = 0; i < D.GetLength(0); i++)
            //{
            //    for (int j = 0; j < D.GetLength(1); j++)
            //    {
            //        Console.Write($"{D[i, j]} ");
            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine();
            //for (int i = 0; i < D.GetLength(0); i++)
            //{
            //    for (int j = 0; j < D.GetLength(1); j++)
            //    {
            //        D[i, j] *= 2;
            //    }
            //}
            //for (int i = 0; i < D.GetLength(0); i++)
            //{
            //    for (int j = 0; j < D.GetLength(1); j++)
            //    {
            //        Console.Write($"{D[i, j]} ");
            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine();
            //int[,] E = new int[3, 3];
            //for (int i = 0; i < E.GetLength(0); i++)
            //{
            //    for (int j = 0; j < E.GetLength(1); j++)
            //    {
            //        E[i, j] = random.Next(1, 10);
            //    }
            //}
            //for (int i = 0; i < E.GetLength(0); i++)
            //{
            //    for (int j = 0; j < E.GetLength(1); j++)
            //    {
            //        Console.Write($"{E[i, j]} ");
            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine("+");
            //for (int i = 0; i < D.GetLength(0); i++)
            //{
            //    for (int j = 0; j < D.GetLength(1); j++)
            //    {
            //        Console.Write($"{D[i, j]} ");
            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine("=");
            //for (int i = 0; i < D.GetLength(0); i++)
            //{
            //    for (int j = 0; j < D.GetLength(1); j++)
            //    {
            //        D[i, j] += E[i, j];
            //    }
            //}
            //for (int i = 0; i < D.GetLength(0); i++)
            //{
            //    for (int j = 0; j < D.GetLength(1); j++)
            //    {
            //        Console.Write($"{D[i, j]} ");
            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine();
            //for (int i = 0; i < E.GetLength(0); i++)
            //{
            //    for (int j = 0; j < E.GetLength(1); j++)
            //    {
            //        Console.Write($"{E[i, j]} ");
            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine("*");
            //for (int i = 0; i < D.GetLength(0); i++)
            //{
            //    for (int j = 0; j < D.GetLength(1); j++)
            //    {
            //        Console.Write($"{D[i, j]} ");
            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine("=");
            //for (int i = 0; i < D.GetLength(0); i++)
            //{
            //    for (int j = 0; j < D.GetLength(1); j++)
            //    {
            //        D[i, j] *= E[i, j];
            //    }
            //}
            //for (int i = 0; i < D.GetLength(0); i++)
            //{
            //    for (int j = 0; j < D.GetLength(1); j++)
            //    {
            //        Console.Write($"{D[i, j]} ");
            //    }
            //    Console.WriteLine();
            //}
        }
    }
}
