using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace itiSession
{
    public abstract class Vehicle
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
                    _color = value.ToUpper();
                }
            }

        }

        public string Model { get; set; }
        public double Width { get; set; }
        public double Length { get; set; }
        public double Height { get; set; }


        public virtual string ShowSpefication()
        {
            return ("Color: " + Color +
                              "\nModel: " + Model +
                              "\nLengh: " + Length +
                              "\nWidth: " + Width +
                              "\nHight: " + Height
                              );
        }

        public virtual string ShowSpefication(string type)
        {
            if (type == "Full")
            {
                return ("Color: " + Color + "\nModel: " + Model +
                                  "\nLengh: " + Length + "\nWidth: " + Width +
                                  "\nHight: " + Height);
            }

            return ("Model: " + Model);

        }

        public Vehicle()
        {

        }
        public Vehicle(string model, string color, double length, double width, double height)
        {
            Color = color;
            Model = model;
            Length = length;
            Width = width;
            Height = height;
        }

    }


}
