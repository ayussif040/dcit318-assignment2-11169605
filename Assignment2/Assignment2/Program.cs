using System;

namespace Assignment2
{

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("Inheritance and Method Overriding");
            Console.WriteLine("=================================\n");

            Animal animal = new Animal();
            Dog dog = new Dog();
            Cat cat = new Cat();

            animal.MakeSound();
            dog.MakeSound();
            cat.MakeSound();
            Console.WriteLine("**********************************\n\n");



            Console.WriteLine("============================");
            Console.WriteLine("Abstract Classes and Methods");
            Console.WriteLine("============================\n");

            Circle circle = new Circle(5.0);
            Rectangle rectangle = new Rectangle(4.0, 6.0);

            Console.WriteLine($"Area of Circle: {circle.GetArea():F2}");
            Console.WriteLine($"Area of Rectangle: {rectangle.GetArea():F2}");
            Console.WriteLine("*****************************\n\n");

            Console.WriteLine("============================");
            Console.WriteLine("======   Interfaces   ======");
            Console.WriteLine("============================\n");

            Car car = new Car();
            Bicycle bicycle = new Bicycle();

            car.Move();
            bicycle.Move();
            Console.WriteLine("*****************************\n\n");

        }

        // ----------------------------------
        // Inheritance and Method Overriding
        // ----------------------------------
        public class Animal
        {
            public virtual void MakeSound()
            {
                Console.WriteLine("Some generic sound");
            }
        }

        public class Dog : Animal
        {
            public override void MakeSound()
            {
                Console.WriteLine("Bark");
            }
        }

        public class Cat : Animal
        {
            public override void MakeSound()
            {
                Console.WriteLine("Meow");
            }
        }


        // -------------------------------
        // Abstract Classes and Methods
        // -------------------------------
        public abstract class Shape
        {
            public abstract double GetArea();
        }

        public class Circle : Shape
        {
            public double Radius
            {
                get; set;

            }

            public Circle(double radius)
            {
                Radius = radius;
            }

            public override double GetArea()
            {
                return Math.PI * Radius * Radius;
            }
        }

        public class Rectangle : Shape
        {
            public double Length { get; set; }
            public double Width { get; set; }

            public Rectangle(double length, double width)
            {
                Length = length;
                Width = width;
            }

            public override double GetArea()
            {
                return Length * Width;
            }
        }

        // -------------------------------
        // Interfaces
        // -------------------------------
        public interface IMovable
        {
            void Move();
        }

        public class Car : IMovable
        {
            public void Move()
            {
                Console.WriteLine("Car is moving");
            }
        }

        public class Bicycle : IMovable
        {
            public void Move()
            {
                Console.WriteLine("Bicycle is moving");
            }
        }
    }
}



