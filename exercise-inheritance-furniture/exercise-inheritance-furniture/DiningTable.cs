
using System;
using System.Collections.Generic;
using System.Text;


namespace exercise_inheritance_furniture
{
    //child of furniture
   public class DiningTable:Furniture
    {
        //Add  NoOfLegs  property
        public int NoOfLegs { get; set; }

        public override void Accept()
        {
            base.Accept(); 
            Console.Write("Enter number of legs: ");
            NoOfLegs = int.Parse(Console.ReadLine());
        }

        
        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Number of Legs: {NoOfLegs}");
        }

        //overrride the Accept method to read NoOfLegs property also
        //
        //override the Display method to include the display of NoOfLegs property also
    }
}


















































/**
* @author Anilkumar.S
*
* @date - 8/24/2020 2:27:28 PM 
*/
