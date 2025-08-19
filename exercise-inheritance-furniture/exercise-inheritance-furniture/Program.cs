using System;

using System.Dynamic;

namespace exercise_inheritance_furniture
{
    public class Program
    {
        static void Main(string[] args)
        {
            //create an array of objects in furniture type
            Furniture[] furnitures = new Furniture[5];
            //create program class object
            Program program = new Program();
            // call AddToStock(<furniture array>);
            program.AddToStock(furnitures);
            //call ShowStockDetails(<furniture array>);
            program.ShowStockDetails(furnitures);
            // call TotalStockValue(<furniture array>) and display output
           
            program.TotalStockValue(furnitures);
        }
        public int AddToStock(Furniture[] items)

        {
            for (int i = 0; i < items.Length; i++)
         {
           //accept the choice from user for type of furniture(BookShelf or DiningTable)
                Console.WriteLine("Enter furniture type (BookShelf or DiningTable)");

                string choice = Console.ReadLine();
                // and according to the choice create necessary sub class object and store data
                if (choice == "BookShelf")
                {
                    BookShelf bookShelf = new BookShelf();
                    bookShelf.Accept();
                    items[i] = bookShelf;
                }

                else 

                {
                    DiningTable diningTable = new DiningTable();
                    diningTable.Accept();
                    items[i] = diningTable;
                }
        //        else
        //        {
        //            Console.WriteLine("Invalid choice")
        //}

            }

            // return <size of array>;

            return items.Length;

        }

        public double TotalStockValue(Furniture[] items)

        {
            double stockValue = default;
            //calculate total stock value i.e qty * price of each item
            foreach (Furniture item in items)
            {
                stockValue += item.Qty * item.Price;

            }
            return stockValue;

        }
        public int ShowStockDetails(Furniture[] items)
        {
            //call display method from all object to display the stock
            foreach (Furniture item in items)
            {
                item.Display();
            }
            //return <size of array>;
            return items.Length;
        }
    }
}





