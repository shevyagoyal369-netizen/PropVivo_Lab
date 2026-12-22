﻿// using System;
// interface iflyable
// {
//     void fly();
// }

// class character
// {
//     public virtual void attack()
//     {
//         Console.WriteLine("Character attack");
//     }
// }

// class warrior : character, iflyable
// {
//     public override void attack()
//     {
//         Console.WriteLine("warrior attack");
//     }

//     public void fly()
//     {
//         Console.WriteLine("warrior can fly");
//     }
// }

// class maze : character
// {
//     public override void attack()
//     {
//         Console.WriteLine("maze attack");
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         warrior hero1 = new warrior();
//         character hero2 = new maze();
//         character hero3 = new character();

//         hero1.attack();
//         hero1.fly();
//         hero2.attack();
//         hero3.attack();
//         Console.ReadKey();
//     }
// }


int[] marks1 ={10,20,30,40};
Console.WriteLine($"{marks1[0]}");


int[] marks2 ={450,120,300,890};
marks2.Sort();
for(int i=0;i<marks2.Length;i++){
Console.WriteLine($"{marks2[i]}");
}


int[] marks3 ={450,120,300,890};
Array.Reverse(marks3);
for(int i=0;i<marks3.Length;i++){
Console.WriteLine($"{marks3[i]}");
}


int[] marks4 ={450,120,300,890};
Array.Sort(marks4);
Array.Reverse(marks4);
Console.WriteLine($"The highest price is {marks4[0]}");
Console.WriteLine($"The lowest price is {marks4[marks4.Length-1]}");

// // Dynamic array , list
// using System;
// using System.Collections.Generic;

List<string> cities = new List<string> { "jaipur", "delhi", "morena" };

foreach (string city in cities)
{
    Console.WriteLine(city);
}

cities.Add("surat");
cities.Remove("delhi");

foreach (string city in cities)
{
    Console.WriteLine(city);
}


var scores =new Dictionary<string,int>
{
    {"aarav",82},
    {"shevya",95},
    {"shreya",82}
};

foreach(var entry in scores){
    Console.WriteLine($"{entry.Key} : {entry.Value}");
}

int value=10;

value++;
Console.WriteLine(value);
void sum(int a,int b)
{
    int c=a+b;
    Console.WriteLine(c);
}

sum(2,5);
