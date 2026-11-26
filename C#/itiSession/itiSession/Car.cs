using Second;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Second
{
    internal class Car
    {
        private string _color;
        public string Color
        {
            get
            {
                return _color;

            }
            set
            {
                if (value.ToLower() == "yesllo")
                {
                    Console.WriteLine("Coloer is not allowed");
                }
                else
                {
                    _color = value;
                }
            }

        }

        public string Model { get; set; }
        public double Width { get; set; }
        public double Length { get; set; }
        public double Height { get; set; }

        public void ShowSpecifications()
        {
            Console.WriteLine("Model: " + Model + "\nColor: " + Color +
                              "\nLength: " + Length + "\nWidth: " + Width +
                              "\nHeight: " + Height);
        }

        public void ShowSpecifications(string type)
        {
            if (type == "full")
            {
                Console.WriteLine("Model: " + Model + "\nColor: " + Color +
                                  "\nLength: " + Length + "\nWidth: " + Width +
                                  "\nHeight: " + Height);
            }
            else if (type == "brief")
            {
                Console.WriteLine("Model: " + Model + "\nColor: " + Color);
            }
        }

        public Car()
        {
        }

        public Car(string model, string color, double length, double height, double width)
        {
            Model = model;
            Color = color;
            Length = length;
            Width = width;
            Height = height;
        }
    }

  

}






