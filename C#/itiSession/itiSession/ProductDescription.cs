using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace itiSession
{
    public struct ProductDescription
    {
        public string Name { get; set; }
        public byte Size { get; set; }
        public string Color { get; set; }

        public ProductDescription(string name, string color, byte size)
        {
            Name = name;
            Size = size;
            Color = color;
        }

        public void showProductDescription()
        {
            Console.WriteLine($"Name: {Name}\nColor: {Color}\nSize: {Size}");
        }
    }


}

