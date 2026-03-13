using System;

Console.Write("Введите k: ");
int k = int.Parse(Console.ReadLine());

Func<int, int> countDigits = (num) => {
    int count = 0;
    int temp = num;
    while (temp > 0)
    {
        count++;
        temp /= 10;
    }
    return count == 0 ? 1 : count;
};

Func<int, int, int> power = (baseNum, exp) => {
    int result = 1;
    for (int i = 0; i < exp; i++)
        result *= baseNum;
    return result;
};

Func<int, bool> isArmstrong = (num) => {
    int n = countDigits(num);
    int sum = 0;
    int temp = num;

    while (temp > 0)
    {
        int digit = temp % 10;
        sum += power(digit, n);
        temp /= 10;
    }

    return sum == num;
};


Action<int> print = (num) => Console.Write($"{num} ");

Console.WriteLine($"\nЧисла Армстронга от 1 до {k}:");
for (int i = 1; i <= k; i++)
{
    if (isArmstrong(i))
        print(i);
}

