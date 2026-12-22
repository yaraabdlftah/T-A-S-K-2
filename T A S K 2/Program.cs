using System.Reflection;
using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace T_A_S_K_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Problem 1: Sum of Numbers


            //int sum = 0;
            //Console.WriteLine("please enter your number:");
            //int number = int.Parse(Console.ReadLine());
            //for (int i = 0; i <= number; i++)
            //{

            //    sum += i;

            //}
            //Console.WriteLine(sum);

            //Problem 2: Even Number Printer

            /*
            for (int i =1; i <= 20; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }*/

            //Problem 3: Guess the Number

            /*
            int secretNumber = 7;
            while (true)
            {
                Console.WriteLine("enter a number to guess:");
                int number=int.Parse(Console.ReadLine());
                if (secretNumber==number)
                {
                    Console.WriteLine("correct!");
                    break;
                }
                else if (secretNumber > number)
                {
                    Console.WriteLine("too low!");
                }
                else
                {
                    Console.WriteLine("too high!");
                }

            }*/

            //Problem 4: Multiplication Table

            /*
            Console.WriteLine("enter a number:");
            int number = int.Parse(Console.ReadLine());
            for (int i =1; i <= 10; i++)
            {
                Console.WriteLine($"{number} x {i} = {i*number}");

            }*/

            //Problem 5: Counting Vowels

            /*
            Console.WriteLine("enter a word:");
            string word = Console.ReadLine();
            int count = 0;
            for(int i = 0; i < word.Length; i++)
            {
                if (word[i] == 'a' || word[i] == 'e' || word[i] == 'i' || word[i] == 'o' || word[i] == 'u')
                {
                    count++;
                }
            }
            Console.WriteLine($"The word '{word}' contains {count} vowels.");*/


            //Problem 6: Odd Number Sum

            /*
            int sum = 0;
            for (int i = 1; i <=50 ; i++)
            {
                if (i % 2 != 0)
                {
                    sum = sum + i;
                }
                
            }
            Console.WriteLine($"The sum of odd numbers from 1 to 50 is: {sum}");*/


            //Problem 7: Reverse Number Printer

            /*
            Console.WriteLine("please enter number n:");
            int n = int.Parse(Console.ReadLine());
            for(int i=n; i>=1; i--)
            {
                Console.WriteLine(i);
            }*/

            //Problem 8: Simple Password Checker

            /*
            string password= "yara123";
            Console.WriteLine("enter password:");
            string input = Console.ReadLine();
            while (true)
            {
                if (input == password)
                {
                    Console.WriteLine("correct password!");
                    break;
                }

                else
                {
                    Console.WriteLine("Wrong password, please try again:");
                    input = Console.ReadLine();
                }
              
            }*/

            //Problem 9: Factorial Calculator

            /*
            int factorial = 1;
            Console.WriteLine("please enter number :");
            int number = int.Parse(Console.ReadLine());
            for (int i = number; i >= 1; i--)
            {
                factorial = factorial * i;
                
            }
            Console.WriteLine($"The factorial of {number} is: {factorial}");
        }*/


            //Problem 10: Counting Down by Twos

            /*
            for (int i = 20; i >= 0; i -= 2)
            {
                Console.WriteLine(i);

            }
            */

            //Problem 11: Largest of Three

            /*
            Console.WriteLine("enter a number1 :");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("enter a number2 :");
            int num2 = int.Parse(Console.ReadLine());
            Console.WriteLine("enter a number3 :");
            int num3 = int.Parse(Console.ReadLine());

            if(num1>=num2 && num1 >= num3)
            {
                Console.WriteLine($"the largest number is : {num1}");
            }
            else if (num2 >= num1 && num2 >= num3)
            {
                Console.WriteLine($"the largest number is : {num2}");
            }
            else
            {
                Console.WriteLine($"the largest number is : {num3}");
            }*/

            //Problem 12: Number of Digits

            /*
            int count = 0;
            Console.WriteLine("enter a nmber :");
            int number = int.Parse(Console.ReadLine());
            while (number != 0)
            {
                number = number / 10;
                count++;

            }
            Console.WriteLine(count);
            {
            */

            //Problem 13: Positive or Negative Counter

            /*
            int posCount = 0;
            int negCount=0;
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("enter a number:");
                int num = int.Parse(Console.ReadLine());
                if(num > 0)
                {
                    posCount++;
                }
                else if (num < 0)
                {
                    negCount++;
                }
            }
            Console.WriteLine($"Number of negative numbers: {negCount}");
            Console.WriteLine($"Number of positive numbers: {posCount}");*/

            //Problem 14: Simple Average

            /*
            int sum = 0;
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("enter a number:");
                int num = int.Parse(Console.ReadLine());
                sum += num;
            }
            double average = (double)sum / 5;
            Console.WriteLine($"The average is: {average}");*/






















        }
    }
    }