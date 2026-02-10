

// int fack(int number)
// {
//     if (number <= 1)
//     {
//         return 1;
//     }
//     else
//     {
//         return number*fack(number-1);
//     }
// }
// System.Console.WriteLine(fack(5));


// int fib(int number)
// {
//     if (number<=0)
//     {
//         return 0;
//     }
//     if (number==1)
//     {
//         return 1;
//     }
//     else
//     {
//         return fib(number-1)+fib(number-2);
//     }
// }
// System.Console.WriteLine(fib(4));


// int DoubleFactorial(int num)
// {
//     if (num==1)
//     {
//         return 1;
//     }else
//     {
//         return num*DoubleFactorial(num-2);
//     }
// }

// int a =DoubleFactorial(7);
// System.Console.WriteLine(a);



//home task-----------------------------------------------------------

// void chi(int num)
// {
//     if (num == 0)
//     {
//         return;
//     }
//     chi(num-1);
//     System.Console.WriteLine(num);
// }

// chi(10);


// void chi(int num)
// {
//     if (num == 0)
//     {
//         return;
//     } 
//     System.Console.WriteLine(num);
//     chi(num-1);
   
// }

// chi(10);

// int num(int a)
// {
//     if (a == 0)
//     {
//         return 0;
//     }
//     else
//     {
//         return a+num(a-1);
//     }
// }
// System.Console.WriteLine(num(10));



// int num(int a)
// {
    
//     if (a==0)
//     {
//         return 0;
//     }
//     else
//     {
//         return 1+num(a/10);
//     }
  
// }
// System.Console.WriteLine(num(1234));



void PrintEven(int start, int end)
{
    if (start > end) 
        return;

    if (start % 2 == 0)
        Console.Write(start + " ");

    PrintEven(start + 1, end); 
}
void PrintOdd(int start, int end)
{
    if (start > end) 
        return;
    if (start % 2 != 0) 
       Console.Write(start + " ");

    PrintOdd(start + 1, end); 
}



int a = 1;
int b = 20;
Console.WriteLine($"All even numbers from {a} to {b} are :");
PrintEven(a, b);
Console.WriteLine();
Console.WriteLine($"All odd numbers from {a} to {b} are :");
PrintOdd(a, b);