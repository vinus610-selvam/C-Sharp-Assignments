
using System;
using System.Collections.Generic;
using System.Text;


namespace exercise_inheritance_furniture
{
    //child of Furniture
    public class BookShelf :Furniture
    {
        public int NoOfShelves { get; set; }

        public override void Accept()
        {
            base.Accept();
            Console.WriteLine("Enter number of shelves");
            NoOfShelves = int.Parse(Console.ReadLine());
        }

        public override void Display()
        {
            base.Display(); // Show base class data
            Console.WriteLine("Number of Shelves: " + NoOfShelves);
        }
        //Add  NoOfShelves  property
        //overrride the Accept method to read NoOfShelves property also
        //
        //override the Display method to include the display of NoOfShelves property also

    }
}

















































/**
* @author Anilkumar.S
*
* @date - 8/24/2020 2:28:32 PM 
*/
