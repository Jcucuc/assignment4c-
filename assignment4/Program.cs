using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Transactions;

namespace HelloWold;


#region 2

//class person { public string name; }
#endregion
public static class Program

{
    #region 1


    // 1  diffrence between passing by value and passing by reference(value type parameter )
    //static void changeValue(int x)
    //{
    //           x = 20;
    //}
    //static void changeReference(ref int x)
    //{
    //           x = 30;
    //}
    #endregion

    #region 2


    // 2 diffrence between passing by value and passing by reference(refrence  type parameter )
    //static void changeValue(person p)
    //{
    //    p.name = "Ali"; 
    //    p= new person();
    //    p.name = "Ahmed"; // this change will not be reflected outside the method
    //}

    //static void changeReference(ref person p)
    //{
    //    p.name = "Ali";
    //    p = new person();
    //    p.name = "Ahmed";
    //}
    #endregion

    #region 3
    // 3// 	Write a c# Function that accept 4 parameters from user and return result of summation and subtracting of two numbers

    //public static void  calc  (int a,int b,int c,int d){

    //    Console.WriteLine($"sum of two numbers  is {a+b}");
    //    Console.WriteLine($"sub of two numbers is {c - d} ");

    //    }

    #endregion

    #region 4
    //1-	Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.

    //public static void sumdigit(int num)
    //{

    //    int sum =0;
    //    while (num > 0)
    //    {
    //        sum += (num % 10);
    //        num/= 10;
    //    }
    //    Console.WriteLine($"Sum digit of number is :{sum}");


    //    }
    #endregion

    #region 5
    //5-	Create a function named "IsPrime", which receives an integer number and returns true if it is prime, or false if it is not:

    //public static bool isprime(int n)
    //{
    //    if (n<2)return false;
    //    for(int i = 2; i * i <= n; i++)
    //    {
    //        if (n % i == 0) return false;
    //    }
    //    return true;
    //}

    #endregion
    #region 6
    // 6-	Create a function named MinMaxArray, to return the minimum and maximum values stored in an array, using reference parameters
    //public static void minmax(int[] arr, ref int min, ref int max)
    //{
    //    min = arr[0];
    //    max = arr[0];

    //    for (int i = 1; i < arr.Length; i++)
    //    {
    //        if (arr[i] < min) min = arr[i];
    //        if(arr[i] > max) max = arr[i];
    //    }



    //   }
    #endregion

    #region 7
    //7-	Create an iterative (non-recursive) function to calculate the factorial of the number specified as parameter
    //public static void factorial(int n)
    //{
    // int  result = 1;
    //    for (int i = 1; i <= n; i++) { 

    //    result*= i;
    //    }
    //    Console.WriteLine($"factorail  of the number is : {result} ");
    //}

    #endregion

    #region 8
    // 8 8-	Create a function named "ChangeChar" to modify a letter in a certain position (0 based) of a string, replacing it with a different letter 
    //public static void changechar(string s,int position , char x)
    //{
    //    char[] chars = s.ToCharArray();
    //    chars[position]= x;
    //    string result = new string(chars);


    //    Console.WriteLine($" string after modified is : {result}");


    //}

    #endregion


    public static void Main()
    {
        #region 1


        // 1  diffrence between passing by value and passing by reference (value type parameter )
        //int a = 10;
        //Console.WriteLine("Before changeValue: " + a);
        //changeValue(a);
        //Console.WriteLine("After changeValue: " + a);
        //Console.WriteLine("Before changeReference: " + a);
        //changeReference(ref a);
        //Console.WriteLine("After changeReference: " + a);
        #endregion
        #region 2

        //2//diffrence between passing by value and passing by reference(refrence  type parameter )
        //person p1 = new person();
        //p1.name = "Mohamed";

        // changeValue(p1);
        //Console.WriteLine("After changeValue: " + p1.name); // Output: Ali

        //changeReference(ref p1);
        //Console.WriteLine("After changeReference: " + p1.name); // Output: Ahmed

        #endregion
        #region 3


        //  3 - Write a c# Function that accept 4 parameters from user and return result of summation and subtracting of two numbers
        //Console.WriteLine("enter number 1");
        //int.TryParse(Console.ReadLine(), out int num1);
        //Console.WriteLine("enter number 2");
        //int .TryParse(Console.ReadLine(), out int num2);
        //Console.WriteLine("enter number 3");
        //int .TryParse(Console.ReadLine(), out int num3);
        //Console.WriteLine("enter number 4");
        //int .TryParse(Console.ReadLine(), out int num4);
        //calc(num1, num2, num3, num4);
        #endregion

        #region 4
        //4-	Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.

        //Console.WriteLine(" enter number to get sum of its digits ");
        //int .TryParse(Console.ReadLine(), out int number);
        //sumdigit(number);

        #endregion
        #region 5

        //5-	Create a function named "IsPrime", which receives an integer number and returns true if it is prime, or false if it is not:
        //Console.WriteLine(" enter number to check if it is prime or not ");
        //int.TryParse(Console.ReadLine(), out int number);
        //bool result = isprime(number);
        //if (result) Console.WriteLine($"{number} is prime");
        //else Console.WriteLine($"{number} is not prime");

        #endregion

        #region 6
        // 6-	Create a function named MinMaxArray, to return the minimum and maximum values stored in an array, using reference parameters
        //int[] numbers ={1,2,3,4,5 };
        //int minvalue = 0;
        //int maxvalue = 0;
        //minmax(numbers, ref minvalue, ref maxvalue);
        //Console.WriteLine($" min value in array is {minvalue}");
        //Console.WriteLine($" max value in array is {maxvalue}");


        #endregion


        #region 7
        //7-	Create an iterative (non-recursive) function to calculate the factorial of the number specified as parameter
        //Console.WriteLine("enter number to calc factorial");
        //int.TryParse(Console.ReadLine(), out int num  );
        //factorial(num);

        #endregion

        #region 8
        // 8 8-	Create a function named "ChangeChar" to modify a letter in a certain position (0 based) of a string, replacing it with a different letter 
        //Console.WriteLine(" Enter string to modify :");
        //string s = Console.ReadLine();
        //Console.WriteLine("Enter the position ");
        //int.TryParse(Console.ReadLine(), out int pos);
        //Console.WriteLine(" enter the new char to modify");
        //char x=Console.ReadKey().KeyChar;

        //changechar(s, pos, x);

        #endregion

        #region 9
        // 9 Write a program in C# Sharp to find the sum of all elements of the array.
        //int[] nums = { 1, 2, 3, 4, 5 };
        //int sum = 0;
        //for (int i = 0; i < nums.Length; i++) { 
        //sum+= nums[i];
        //}
        //Console.WriteLine($"Sum of all elements on array is {sum}");


        #endregion

        #region 10
        //10 Write a program in C# Sharp to merge two arrays of the same size sorted in ascending order.
        //int [] arr = {3,1,2 };
        //int[] arr2 = {4,6,5};
        //int size = arr.Length;
        //int[] merged= new int[size*2];
        //for (int i = 0; i < size; i++) {

        //    merged[i] = arr[i];

        //}
        //for(int i=0; i < size; i++)
        //{
        //    merged[size + i] = arr2[i];

        //}
        //Array.Sort(merged);

        //Console.WriteLine(" merged sorted array is  : ");
        //foreach( int Num in merged)
        //{
        //    Console.WriteLine(Num);
        //}

        #endregion


        #region 11
        //11- Write a program in C# Sharp to count the frequency of each element of an array. Write a program in C# Sharp to count the frequency of each element of an array.

        //int[] arr = new int[5];
        //int[] freq = new int[5];
        //for(int i = 0; i < 5; i++)
        //{
        //    arr[i] = int.Parse(Console.ReadLine());
        //    freq[arr[i]]++;
        //}
        //foreach(int n in freq)
        //{
        //    Console.WriteLine(n);
        //}

        #endregion

        #region 12
        //12 Write a program in C# Sharp to find maximum and minimum element in an array
        // int[] arr = { 1, 2, 3, 4, 5 };

        //int  min = arr[0];
        //int  max = arr[0];

        // for (int i = 1; i < arr.Length; i++)
        // {
        //     if (arr[i] < min) min = arr[i];
        //     if (arr[i] > max) max = arr[i];

        //       }


        // Console.WriteLine($" min number is {min }");
        // Console.WriteLine($" max number is {max}");



        #endregion

        #region 13
        //13 Write a program in C# Sharp to find the second largest element in an array.

        //int[] arr = { 1, 5, 6, 7, 2 };
        //int size= arr.Length;

        //Array.Sort(arr);
        //Console.WriteLine(arr[size-2]);



        #endregion

        #region 14

        // idk 
        #endregion


        #region 15
        // 15- Reverse the order of words in a sentence
        //Console.WriteLine("Enter a sentence:");
        //string input = Console.ReadLine();

        //string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        //Array.Reverse(words);

        //Console.WriteLine(String.Join(" ", words));

        #endregion

        #region 17
        // 17- Print one-dimensional array in reverse order
        //Console.WriteLine("Enter size of array:");
        //int size = int.Parse(Console.ReadLine());

        //int[] array = new int[size];
        //Console.WriteLine("Enter array elements:");
        //for (int i = 0; i < size; i++)
        //{
        //    array[i] = int.Parse(Console.ReadLine());
        //}

        //Console.WriteLine("Array in reverse order:");
        //for (int i = size - 1; i >= 0; i--)
        //{
        //    Console.Write(array[i] + " ");
        //}
        //Console.WriteLine();

        #endregion



    }
}