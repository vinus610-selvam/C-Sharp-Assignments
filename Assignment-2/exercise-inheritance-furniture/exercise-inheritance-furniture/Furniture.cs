
using System;
using System.Collections.Generic;
using System.Text;
namespace exercise_inheritance_furniture
{
   public class Furniture
    {
        //Add below mentioned Properties 
        //Height(int),Width(int),Color(string),Price(double),Qty(int)
        public int Height { get; set; }
        public int Width { get; set; }
        public string Color { get; set; }
        public double Price { get; set; }
        public int Qty { get; set; }

        public virtual void Accept()
        {
            //code to accept height,width ,color,price and qty
            Console.WriteLine("Enter Height:");
            Height = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Width:");
            Width = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Color:");
            Color = Console.ReadLine();

            Console.WriteLine("Enter Price:");
            Price = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter Quantity:");
            Qty = int.Parse(Console.ReadLine());
        }
        public virtual void Display()
        {
            //code to display height width ,price,qty and color
            Console.WriteLine($"Height:{Height} Width:{Width} Color:{Color} Price:{Price} Qty:{Qty}");
        }

    }
}






























/**
* @author Anilkumar.S
*
* @date - 8/24/2020 2:24:45 PM 
*/
