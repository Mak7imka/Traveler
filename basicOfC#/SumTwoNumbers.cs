using System;

class SumTwoNumbers
{
  static void Main(string[] args)
  {
    string input1 = Console.ReadLine()!;
    int number1 = int.Parse(input1);
    string input2 = Console.ReadLine()!;
    int number2 = int.Parse(input2);

    Console.WriteLine(number1 + number2);

  }
}

