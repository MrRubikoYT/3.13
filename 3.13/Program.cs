class Program
{
    public static void Main()
    {
        int[] money = { 5000, 1000, 500, 100, 50, 10, 5 };
        int summa = 1245, x, i, last;
        Console.WriteLine("Введите сумму  ");
        summa = int.Parse(Console.ReadLine());
        i = 0; last = money[money.Length - 1];
        while (summa >= last)
        {
            x = summa / money[i];
            Console.WriteLine(money[x] + " - " + x);
            summa %= money[i];
            i++;
        }
    }
}