using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_2
{
    internal struct Rectangle
    {
        private double width;
        private double height;



        public double Width
        {
            get { return width; }

            set
            {
                if(value < 0)
                    Console.WriteLine("Invalid, Width must be positive");
                else
                    width = value;
            }

        }

        public double Height
        {
            get { return height; }

            set
            {
                if (value < 0)
                    Console.WriteLine("Invalid, Height must be positive");
                else
                   height = value;
            }
        }

        public double Area
        {
            get { return width * height; }
        }


    public void DisplayInfo()
        {
            Console.WriteLine($"Width: {width}");
            Console.WriteLine($"Height: {height}");
            Console.WriteLine($"Area: {Area}");
        }
    }
}
