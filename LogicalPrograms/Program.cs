using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace LogicalPrograms
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int num, temp, sum=0, rem = 0;
            //Console.WriteLine("Enter your number :");
            //num=int.Parse(Console.ReadLine());
            //temp = num;
            //while(temp> 0)
            //{
            //    rem = temp % 10;
            //    sum = (sum * 10) + rem;
            //    temp = temp / 10;
            //}
            //if (num == sum)
            //{
            //    Console.WriteLine("Palindrome");
            //}
            //else
            //{
            //    Console.WriteLine("Not Palindrome");
            //}


            //short a = 12345;
            //Console.WriteLine("size of short :" + sizeof(short));
            //Console.WriteLine("base type of short :" + a.GetType());


            //int num, temp, rem, sum = 0;
            //Console.WriteLine("Enter a number :");
            //num=int.Parse(Console.ReadLine());
            //temp = num;
            //while(temp > 0)
            //{
            //    rem = temp % 10;
            //    sum = sum + (rem * rem * rem);
            //    temp = temp / 10;
            //}
            //if(sum==num)
            //{
            //    Console.WriteLine(num + " is an Armstrong Number");
            //}
            //else 
            //{
            //    Console.WriteLine(num + " is not an armstrong number");
            //}


            //Console.WriteLine("Enter a number :");
            //int num=int.Parse(Console.ReadLine());
            //for(int i=1;i<=num;i++)
            //{
            //    Console.WriteLine("{0}*{1}={2}",num,i,(num*i));
            //    Console.WriteLine($"{num}*{i}={num*i}");
            //}

            //Console.WriteLine("Enter a number :");
            //int num=int.Parse(Console.ReadLine());
            //int sum = 0, rem;
            //while (num>0)
            //{
            //    rem = num % 10;
            //    sum = (sum * 10) + rem;
            //    num = num / 10;
            //}
            //Console.WriteLine("reverse of the number is :" + sum);


            //for(int i = 0;i<10;i++)
            //{
            //    for(int j=0;j<=i;j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}


            //for(int i = 1; i <= 10; i++)
            //{
            //    for(int j = 1; j <= 10; j++)
            //    {
            //        if(i==1||i==10||j==1||j==10||i==5||j==5)
            //        {
            //            Console.Write("*");
            //        }
            //        else
            //        {
            //            Console.Write(" ");
            //        }

            //    }
            //    Console.WriteLine();
            //}


            //for (int i = 1; i <= 10; i++)
            //{
            //    for (int j = 1; j <= 10; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            //Console.WriteLine("Enter a number :");
            //int num=int.Parse(Console.ReadLine());
            //int fact = 1;
            //int i = num;
            //while(i > fact)
            //{
            //    fact = fact * num;
            //    i--;
            //}
            //Console.WriteLine("factorial of"  + "num"+" :" +fact);
            //short a = 345;
            //Console.WriteLine("base type of short :" +a.GetType());
            //Console.WriteLine("size type of short :" + sizeof(short));

            //Console.WriteLine("Enter a number :");
            //int a=int.Parse(Console.ReadLine());
            //int temp, rem, sum = 0;
            //temp = a;
            //while(a>0)
            //{
            //    rem = temp % 10;
            //    sum = sum*10 + (rem * rem * rem);
            //    temp= temp / 10;
            //}
            //if (sum == a)
            //{
            //    Console.WriteLine(a + " is an armstrong number");
            //}
            //else
            //{
            //    Console.WriteLine(a + " is not an armstrong number");
            //}



            //for (int i = 5; i >= 1; i--)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            //Console.WriteLine("Enter  number for rows ");
            //int a=int.Parse(Console.ReadLine());
            //for(int i=1;i<=a;i++)
            //{
            //    for(int j=i;j<a;j++)
            //    {
            //        Console.Write(" ");
            //    }
            //    for(int k=1;k<=(2*i-1);k++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}


            //    Console.WriteLine("Enter a number :");
            //int a=int.Parse(Console.ReadLine());
            //for(int i=1; i<=a;i++)
            //{
            //    for(int s=i;s<a;s++)
            //    {
            //        Console.Write(" ");
            //    }
            //    for(int j=1;j<i;j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}



            //Console.WriteLine("Enter a number :");
            //int a = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= a; i++)
            //{
            //    for (int s = 1; s <= i; s++)
            //    {
            //        Console.Write("*");
            //    }
            //    for (int j = i; j < a; j++)
            //    {
            //        Console.Write(" ");
            //    }
            //    Console.WriteLine();
            //}


            //Console.WriteLine("Enter  number for rows ");
            //int a = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= a; i++)
            //{
            //    for (int j = i; j < a; j++)
            //    {
            //        Console.Write(" ");
            //    }
            //    for (int k = 1; k <= (2 * i - 1); k++)
            //    {
            //        Console.Write("*");
            //    }
            //        Console.WriteLine();
            //}
            //for (int i =a-1; i >=1; i--)
            //{
            //    for (int j = i; j<a  ; j++)
            //    {
            //        Console.Write(" ");
            //    }
            //    for (int k = 1; k<=(2*i-1); k++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}


            //Console.WriteLine("Enter a number :");
            //int num=int.Parse(Console.ReadLine());

            //for (int i = 1; i <= num; i++)
            //{

            //    for (int j = i; j < num; j++)
            //    {
            //        Console.Write(" ");
            //    }


            //    for (int k = 1; k <= (2 * i - 1); k++)
            //    {
            //        if (k == 1 || k == (2 * i - 1))
            //            Console.Write("*");
            //        else
            //            Console.Write(" ");
            //    }

            //    Console.WriteLine();
            //}


            //for (int i = num - 1; i >= 1; i--)
            //{

            //    for (int j = num; j > i; j--)
            //    {
            //        Console.Write(" ");
            //    }


            //    for (int k = 1; k <= (2 * i - 1); k++)
            //    {
            //        if (k == 1 || k == (2 * i - 1))
            //            Console.Write("*");
            //        else
            //            Console.Write(" ");
            //    }

            //    Console.WriteLine();
            //}


            //Console.WriteLine("Enter a number :");
            //int a=int.Parse(Console.ReadLine());
            //for(int i=5; i>=1;i--)
            //{
            //    for(int j=i; j<a;j++)
            //}



        }

    }
}
