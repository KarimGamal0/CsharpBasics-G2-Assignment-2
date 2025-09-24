using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CsharpBasics_G2_Assignment_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //1- Write a program that takes a number from the user then print yes if that number
            //can be divided by 3 and 4 otherwise print no.

            //int.TryParse(Console.ReadLine(), out int num);

            //if(num % 3 == 0 && num % 4 == 0)
            //{
            //    Console.WriteLine("Yes");
            //}
            //else
            //{
            //    Console.WriteLine("No");
            //}

            #endregion

            #region Q2
            //Write a program that allows the user to insert an integer then print negative
            //if it is negative number otherwise print positive.

            //int.TryParse(Console.ReadLine(), out int num);
            //if(num < 0)
            //{
            //    Console.WriteLine("Negative");
            //}
            //else
            //{
            //    Console.WriteLine("Positive");
            //}
            #endregion

            #region Q3
            //Write a program that takes 3 integers from the user then prints the max element and the min element.
            //int [] num = new int[3];
            //for (int i = 0; i < num.Length; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out num[i]);
            //}

            //Console.WriteLine($"max number : {num.Max()}");
            //Console.WriteLine($"min number : {num.Min()}");
            #endregion

            #region Q4
            //Write a program that allows the user to insert an integer number then check If a number is even or odd.

            //Console.Write("Enter your number : ");
            //int.TryParse(Console.ReadLine(), out int num);

            //if(num % 2 == 0)
            //{
            //    Console.WriteLine("Even");
            //}
            //else
            //{
            //    Console.WriteLine("Odd");
            //}


            #endregion

            #region Q5
            // Write a program that takes character from the user then
            // if it is a vowel chars (a,e,I,o,u) then print (vowel) otherwise print (consonant).

            //Console.Write("Enter your character : ");
            //char.TryParse(Console.ReadLine(), out char c);

            //if (c == 'a' || c == 'e' || c == 'I' || c == 'o' || c == 'u')
            //    Console.WriteLine("Vowel");
            //else
            //    Console.WriteLine("Consonant");

            #endregion

            #region Q6
            //Write a program that allows the user to insert an integer then print all numbers between 1 to that number.

            //Console.Write("Enter your number : ");
            //int.TryParse(Console.ReadLine(), out int num);
            //for (int i = 1; i <= num; i++)
            //{
            //    Console.Write($"{i}, ");
            //}
            #endregion

            #region Q7
            //Write a program that allows the user to insert an integer then 
            //print a multiplication table up to 12.

            //Console.Write("Enter your number : ");
            //int.TryParse(Console.ReadLine(), out int num);

            //for (int i = 1; i <= 12; i++)
            //{
            //    Console.Write($"{i * num} ");
            //}
            #endregion

            #region Q8
            // Write a program that allows to user to insert number then print
            // all even numbers between 1 to this number

            //Console.Write("Enter your number : ");
            //int.TryParse(Console.ReadLine(), out int num);

            //for (int i = 1; i < num; i++)
            //{
            //    if (i % 2 == 0)
            //        Console.Write($"{i} ");
            //}

            #endregion

            #region Q9
            //9 - Write a program that takes two integers then prints the power.

            //Console.Write("Enter your number : ");
            //int.TryParse(Console.ReadLine(), out int num);
            //Console.Write("Enter power number : ");
            //int.TryParse(Console.ReadLine(), out int pow);


            //Console.WriteLine(Math.Pow(num, pow));

            #endregion

            #region Q10
            //Write a program to enter marks of five subjects and calculate total, average and percentage.

            //int[] num = new int[5];
            //int total = 0;


            //for (int i = 0; i < num.Length; i++) {
            //    int.TryParse(Console.ReadLine(), out num[i]);
            //    total += num[i];
            //}
            //int average = total / num.Length;
            //double precentage = (int) ((total / 500f) * 100);
            //Console.WriteLine($"Total : {total}");
            //Console.WriteLine($"Average : {average}" );
            //Console.WriteLine($"Precentage : {precentage} ");


            #endregion

            #region Q11
            //Write a program to input the month number and print the number of days in that month.

            //Console.Write("Enter your month : ");
            //int.TryParse(Console.ReadLine(), out int month);

            //switch (month)
            //{
            //    case 1:
            //    case 3:
            //    case 5:
            //    case 7:
            //    case 8:
            //    case 10:
            //    case 12:
            //        Console.WriteLine("31 days");
            //        break;
            //    case 2:
            //        Console.WriteLine("28 days");
            //        break;
            //    case 4:
            //    case 6:
            //    case 9:
            //    case 11:
            //        Console.WriteLine("30 days");
            //        break;
            //    default:
            //        Console.WriteLine("Invalid");
            //        break;
            //}
            #endregion

            #region Q12
            //Write a program to create a Simple Calculator.

            //Console.Write("Enter your number 1 : ");
            //int.TryParse(Console.ReadLine(), out int num1);
            //Console.Write("Enter your number 2 : ");
            //int.TryParse(Console.ReadLine(), out int num2);

            //Console.Write("Enter your Operation : ");
            //char.TryParse(Console.ReadLine(), out char operand);

            //switch (operand)
            //{
            //    case '+':
            //        Console.WriteLine(num1 + num2);
            //        break;
            //    case '-':
            //        Console.WriteLine(num1 - num2);
            //        break;
            //    case '*':
            //        Console.WriteLine(num1 * num2);
            //        break;
            //    case '/':
            //        Console.WriteLine(num1 / num2);
            //        break;
            //}

            #endregion

            #region Q13
            //Write a program to allow the user to enter a string and print the REVERSE of it.

            //Console.Write("Enter you word : ");
            //string word = Console.ReadLine();

            //Console.WriteLine(word.Reverse().ToArray());
            #endregion

            #region Q14
            //Write a program to allow the user to enter int and print the REVERSED of it.

            //Console.Write("Enter your num : ");
            //int.TryParse(Console.ReadLine(), out int num);

            //int reverse = 0;
            //int digit = 0;

            //while(num != 0)
            //{
            //    digit = num % 10;
            //    reverse = reverse * 10 + digit;
            //    num = num / 10;
            //}

            //Console.WriteLine($"reverse number {reverse}");



            #endregion

            #region Q15
            //Write a program in C# Sharp to find prime numbers within a range of numbers.

            //Console.Write("Enter your starting range : ");
            //int.TryParse(Console.ReadLine(), out int num1);

            //Console.Write("Enter your ending range : ");
            //int.TryParse(Console.ReadLine(), out int num2);


            //bool isPrime = true;
            //if (num1 < num2)
            //{
            //    for (int i = num1; i <= num2; i++)
            //    {
            //        if (i == 1)
            //            continue;

            //        if (i == 2)
            //        {
            //            Console.Write($"{i} ");
            //            continue;
            //        }

            //        for (int j = 2; j <= (i / 2); j++)
            //        {
            //            if (i % j == 0)
            //            {
            //                isPrime = false;
            //                break;
            //            }
            //        }
            //        if (isPrime == true)
            //            Console.Write($"{i} ");

            //        isPrime = true;
            //    }
            //}
            #endregion

            #region Q16
            // Write a program in C# Sharp to convert a decimal number into binary without using an array.

            //Console.Write("Enter your num : ");
            //int.TryParse(Console.ReadLine(), out int num);

            //string binary = "";

            //while(num != 0)
            //{
            //    binary += (num % 2);
            //    num = num / 2;
            //}

            //Console.WriteLine(binary.Reverse().ToArray());

            #endregion

            #region Q17
            //Create a program that asks the user to input three points (x1, y1), (x2, y2), and (x3, y3),
            //and determines whether these points lie on a single straight line.


            //Console.WriteLine("Enter point 1 :");
            //int.TryParse(Console.ReadLine(), out int x1);
            //int.TryParse(Console.ReadLine(), out int y1);
            //Console.WriteLine("Enter point 2 :");
            //int.TryParse(Console.ReadLine(), out int x2);
            //int.TryParse(Console.ReadLine(), out int y2);
            //Console.WriteLine("Enter point 3 :");
            //int.TryParse(Console.ReadLine(), out int x3);
            //int.TryParse(Console.ReadLine(), out int y3);

            //int line = x1 * (y2 - y3) + x2 * (y3 - y1) + x3 * (y1 - y2);

            //if (line == 0)
            //    Console.WriteLine("straight line");
            //else
            //    Console.WriteLine("not straight line");


            #endregion

            #region Q18
            //Within a company, the efficiency of workers is evaluated based on the duration required to complete a specific task.A worker's efficiency level is determined as follows: 
            //- If the worker completes the job within 2 to 3 hours, they are considered highly efficient.
            //- If the worker takes 3 to 4 hours, they are instructed to increase their speed.
            //- If the worker takes 4 to 5 hours, they are provided with training to enhance their speed.
            //- If the worker takes more than 5 hours, they are required to leave the company.
            //To calculate the efficiency of a worker, the time taken for the task is obtained via user input from the keyboard.

            //Console.Write("Enter your duration : ");
            //double.TryParse(Console.ReadLine(), out double num);

            //switch (num)
            //{
            //    case double value when value >= 2 &&  value <3:
            //        Console.WriteLine("highly efficient");
            //        break;
            //    case double value when value >= 3 && value <4:
            //        Console.WriteLine("Increase Speed");
            //        break;
            //    case double value when value >= 4 && value < 5:
            //        Console.WriteLine("Enchance Speed");
            //        break;
            //    case double value when value >= 5:
            //        Console.WriteLine("Leave Company");
            //        break;

            //}

            #endregion

            #region Q19
            // Write a program that prints an identity matrix using for loop,
            // in other words takes a value n from the user and shows the identity table of size n * n.

            //Console.Write("Enter your number : ");
            //int.TryParse(Console.ReadLine(), out int num);
            //if (num > 0)
            //{
            //    for (int i = 0; i < num; i++)
            //    {
            //        for (int j = 0; j < num; j++)
            //        {
            //            if (i == j)
            //            {
            //                Console.Write("1 ");
            //            }
            //            else
            //            {
            //                Console.Write("0 ");
            //            }
            //        }
            //        Console.WriteLine();
            //    }
            //}
            #endregion

            #region Q20
            //Write a program in C# Sharp to find the sum of all elements of the array.

            //int[] arr = { 1, 2, 3, 4, 5 };
            //int sum = 0;
            //for (int i = 0; i < arr.Length; i++) { 
            //    sum += arr[i];
            //}

            //Console.WriteLine($"sum : {sum}");
            #endregion

            #region Q21
            //Write a program in C# Sharp to merge two arrays of the same size sorted in ascending order.
            //int[] arr1 = { 1, 2 ,3};
            //int[] arr2 = { 4, 2 };

            //int[] arr3 = new int[arr1.Length + arr2.Length];
            //int counter = 0;

            //for (int i = 0; i < arr1.Length; i++)
            //{
            //    arr3[i] = arr1[i];
            //    counter++;
            //}

            //for (int i = 0; i < arr2.Length; i++)
            //{
            //    arr3[counter] = arr2[i];
            //    counter++;
            //}

            //// I can sort it manual but it is easier that way because there is alot of questions forgive me
            //Array.Sort(arr3);
            //for(int i = 0; i < arr3.Length; i++)
            //{
            //    Console.WriteLine(arr3[i]);
            //}
            #endregion

            #region Q22
            //Write a program in C# Sharp to count the frequency of each element of an array.

            //int[] arr = { 1, 1 ,5,3,4,5,2,4,2,1};
            //int[] arr2 = new int[arr.Length];

            //int counter = 0;

            //int freq = 1;
            //for (int i = 0; i < arr.Length; i++)
            //{

            //    if (arr2.Contains(arr[i]))
            //        continue;

            //    for (int j = i + 1; j < arr.Length; j++)
            //    {
            //        if (arr[i] == arr[j])
            //            freq++;
            //    }
            //    Console.WriteLine($"{arr[i]} frequency is {freq}");
            //    arr2[counter] = arr[i];
            //    counter++;
            //    freq = 1;
            //}
            #endregion

            #region Q23
            //Write a program in C# Sharp to find maximum and minimum element in an array

            //int[] arr = { 1, 2, 5, 3, 4, 5, 6, 7 };
            //int max = arr[0];
            //int min = arr[0];

            //for (int i = 1; i < arr.Length; i++) {
            //    if (arr[i] > max)
            //        max = arr[i];

            //    if (arr[i] < min)
            //        min = arr[i];
            //}

            //Console.WriteLine($"Max : {max} Min : {min} ");

            #endregion

            #region Q24
            //Write a program in C# Sharp to find the second largest element in an array.

            //int[] arr = { 8, 1, 2, 5, 3, 4, 5, 6, 7 };

            //Array.Sort(arr);

            //int first = arr[0];
            //int second = 0;

            //for (int i = 1; i < arr.Length; i++)
            //{

            //    if (arr[i] > first)
            //    {
            //        second = first;
            //        first = arr[i];
            //    }
            //}

            //Console.WriteLine($"Second Largest : {second}");


            #endregion

            #region Q25

            //int[] arr = { 7, 0, 0, 0, 5, 6, 7, 5, 0, 7, 5, 3, 7 };
            // you can test it with the above array

            //int max = 0;
            //int first = 0;
            //int last = 0;

            //for (int i = 0; i < arr.Length; i++)
            //{
            //    first = i;
            //    for (int j = i + 1; j < arr.Length; j++)
            //    {
            //        if (arr[i] == arr[j])
            //            last = j;
            //    }

            //    if ((last - first) > max)
            //        max = last - first - 1;

            //    first = 0;
            //    last = 0;

            //}

            //Console.WriteLine(max);
            #endregion

            #region Q26
            //Given a list of space separated words, reverse the order of the words.

            //string line = Console.ReadLine();
            //string[] lineTexts = line.Split(' ').Reverse().ToArray();
            //for (int i = 0; i< lineTexts.Length; i++)
            //{
            //    Console.Write($"{lineTexts[i]} ");
            //}
            #endregion

            #region Q27
            //Write a Program to Print One Dimensional Array in Reverse Order

            //int[] arr = { 1, 2, 3, 4, 5, 6 };

            //for (int i = arr.Length - 1; i >= 0; i--) { 
            //Console.Write($"{arr[i]} ");
            //}
            #endregion
        }
    }
}
