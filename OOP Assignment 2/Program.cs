namespace OOP_Assignment_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Person[] p1 = new Person[3];

            ////p1[0] = new Person() { Name = "Hossam",Age = 24};
            ////p1[1] = new Person() { Name = "Ahmed", Age = 23};
            ////p1[2] = new Person() { Name = "Mohamed", Age = 25 };

            ////Console.WriteLine("Data of persons");

            ////foreach (Person p in p1)
            ////    Console.WriteLine($"Name {p.Name}, Age {p.Age}");

            //Console.WriteLine("Enter Name and Age of 3 persons");

            //for(int i = 0; i < p1.Length; i++)
            //{
            //    Console.WriteLine($"Enter name of person {i+1}");
            //    string name = Console.ReadLine();

            //    Console.WriteLine($"Enter age of person {i+1}");
            //    int.TryParse(Console.ReadLine(), out int age);

            //    p1[i] = new Person() { Name = name ,Age = age };
            //}

            //Console.Clear();

            //Console.WriteLine("Data Entered is: ");
            //foreach(Person p in p1)
            //    Console.WriteLine($"Name {p.Name}, Age {p.Age}"); 
            #endregion

            #region Q2
            //Point p1 = new Point();
            //Point p2 = new Point();

            //Console.WriteLine("Enter Coordinates of first point");
            //Console.Write("X1: ");
            //p1.X = double.Parse(Console.ReadLine());

            //Console.Write("Y1: ");
            //p1.Y = double.Parse(Console.ReadLine());


            //Console.WriteLine("Enter Coordinates of second point");
            //Console.Write("X2: ");
            //p2.X = double.Parse(Console.ReadLine());

            //Console.Write("Y2: ");
            //p2.Y = double.Parse(Console.ReadLine());

            //double result = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));

            //Console.WriteLine($"The distance between ({p1.X},{p1.Y}) and ({p2.X},{p2.Y}) is {result}");

            #endregion

            #region Q3
            //Person[] p2 = new Person[3];

            //for (int i = 0; i<p2.Length; i++)
            //{
            //    Console.WriteLine($"Enter name of person {i+1}");
            //    string name = Console.ReadLine();

            //    Console.WriteLine($"Enter age of person {i+1}");
            //    int.TryParse(Console.ReadLine(), out int age);

            //    p2[i] = new Person() { Name = name, Age = age};
            //}

            //Console.Clear();

            //Person oldest = p2[0];

            //for (int i = 0; i<p2.Length; i++)
            //{
            //    if (p2[i].Age > oldest.Age) 
            //        oldest = p2[i];
            //}

            //Console.WriteLine($"The oldest person is {oldest.Name} and its age is {oldest.Age}"); 
            #endregion

            #region Q4
            //Rectangle r = new Rectangle();

            //r.Width = 10;
            //r.Height = 20.5;

            //r.Height = -15;

            //Console.WriteLine("Rectangle Information is: ");
            //r.DisplayInfo();

            #endregion
        }
    }
}
