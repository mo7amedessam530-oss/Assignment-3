using System;

namespace Assignment_3
{
    internal class Program
    {
        class Person
        {
            public string Name;
        }

        static void Main(string[] args)
        {
            // ---------------- Question 1 ----------------
            {
                Console.Write("Enter a number: ");
                int num = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("You entered: " + num);
            }

            // ---------------- Question 2 ----------------
            {
                string str = "123abc";
                try
                {
                    int num = Convert.ToInt32(str);
                    Console.WriteLine("Converted number: " + num);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Cannot convert string with non-numeric characters.");
                }
            }

            // ---------------- Question 3 ----------------
            {
                float x = 5.5f;
                float y = 2.2f;
                float result = x / y;
                Console.WriteLine("Result = " + result);
            }

            // ---------------- Question 4 ----------------
            {
                string text = "Hello World";
                string sub = text.Substring(0, 5);
                Console.WriteLine("Substring: " + sub);
            }

            // ---------------- Question 5 ----------------
            {
                int a = 10;
                int b = a; // copy
                b = 20;
                Console.WriteLine("a = " + a); 
                Console.WriteLine("b = " + b); 
            }

            // ---------------- Question 6 ----------------
            {
                Person p1 = new Person();
                p1.Name = "Mohamed";

                Person p2 = p1; 
                p2.Name = "Essam";

                Console.WriteLine("p1.Name = " + p1.Name); 
                Console.WriteLine("p2.Name = " + p2.Name); 
            }

            // ---------------- Question 7 ----------------
            {
                string first = "Hello";
                string second = "World";
                string combined = first + " " + second;
                Console.WriteLine(combined);
            }

            // ---------------- Question 8 ----------------
            {
                Console.Write("Enter Principal: ");
                double principal = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Rate (%): ");
                double rate = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Time (years): ");
                double time = Convert.ToDouble(Console.ReadLine());

                double interest = (principal * rate * time) / 100;
                Console.WriteLine("Simple Interest = " + interest);
            }

            // ---------------- Question 9 ----------------
            {
                Console.Write("Enter weight (kg): ");
                double weight = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter height (m): ");
                double height = Convert.ToDouble(Console.ReadLine());

                double bmi = weight / (height * height);
                Console.WriteLine("BMI = " + bmi);
            }

            // ---------------- Question 10 ----------------
            {
                Console.Write("Enter temperature: ");
                int temp = Convert.ToInt32(Console.ReadLine());

                string result = temp < 10 ? "Just Cold"
                               : temp > 30 ? "Just Hot"
                               : "Just Good";

                Console.WriteLine(result);
            }

            // ---------------- Question 11 ----------------
            {
                Console.Write("Enter Day: ");
                int day = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Month: ");
                int month = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Year: ");
                int year = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine($"Today's date : {day} , {month} , {year}");
                Console.WriteLine($"Today's date : {day}/{month}/{year}");
                Console.WriteLine($"Today's date : {day}-{month}-{year}");
            }
        }
    }
}
