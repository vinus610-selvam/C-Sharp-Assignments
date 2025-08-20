using System.Collections;
using System.Collections.Generic;

namespace Assignment_4
{

    class Ride
    {
        public int RideId { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public decimal Fare { get; set; }

        public bool exist { get; set; }

        public Ride(int rideId, string from, string to, decimal fare)
        {
            RideId = rideId;
            From = from;
            To = to;
            Fare = fare;
            exist = false;
        }

        public void Display()
        {
            Console.WriteLine($"RideId:{RideId} From :{From} To:{To} Fare:{Fare}");
        }

        // add constructor and display methods 
    }

    class OLADriver
    {
        public int DriverId { get; set; }
        public string Name { get; set; }
        public string VehicleNumber { get; set; }
        public List<Ride> Rides { get; set; }

     
       
        public OLADriver(int driverId, string name, string vehicleNumber)
        {
           DriverId= driverId;
            Name = name;
            VehicleNumber = vehicleNumber;
            Rides =new List<Ride>();
        }


        // add constructor and AddRide methods

        public void AddRide(Ride ride)
        {
            Rides.Add(ride);
            ride.exist = true;
        }

        public decimal calculateTotalFare()
        {
           decimal totalAmount = 0;
            foreach(Ride ride in Rides)
            {
                totalAmount += ride.Fare;
            }

            return totalAmount;

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Ride ride1 = new Ride(1, "Koramangala", "Indiranagar", 250);
            Ride ride2 = new Ride(2, "Indiranagar", "MG Road", 180);
            Ride ride3 = new Ride(3, "Karur", "Velur", 200);
            Ride ride4 = new Ride(4, "Namakkal", "Nehru Road", 150);
            Ride ride5 = new Ride(5, "salem", "Trichy", 100);
            Ride ride6 = new Ride(6, "Airport", "City Center", 400);



            OLADriver driver1 = new OLADriver(101, "John Doe", "KA01AB1234");
            OLADriver driver2 = new OLADriver(102, "Jane Smith", "DL05CD5678");
            //OLADriver driver3 = new OLADriver(103, "Ram", "ST94EF1826");

            driver1.AddRide(ride1);
            driver1.AddRide(ride2);
            driver2.AddRide(ride3);
            driver2.AddRide(ride4);
            driver2.AddRide(ride5);
            //driver3.AddRide(ride6);

            List<Ride> rides = new List<Ride>();
            rides.Add(ride1);
            rides.Add(ride2);
            rides.Add(ride3);
            rides.Add(ride4);
            rides.Add(ride5);
            rides.Add(ride6);




            Dictionary<int, OLADriver> drivers = new Dictionary<int, OLADriver>();
            drivers.Add(driver1.DriverId, driver1);
            drivers.Add(driver2.DriverId, driver2);
            //drivers.Add(driver3.DriverId, driver3);
            // ... add more drivers to the dictionary 

            


            foreach(OLADriver driver in drivers.Values)
            {
                Console.WriteLine($"Driver Information: DriverId: {driver.DriverId}, Name:{driver.Name}, VehicleNumber:{driver.VehicleNumber}");
                Console.WriteLine("Rides");
                

                foreach (Ride ride in driver.Rides)
                {
                  
                    Console.WriteLine($"RideId: {ride.RideId}, From:{ride.From}, To:{ride.To}, Far:{ride.Fare}");
                }
                Console.WriteLine();
                Console.WriteLine($"Total Fare:{driver.calculateTotalFare()}");
                Console.WriteLine("---------------------------------------------");

            }


            Console.WriteLine("Unassigned rides");
            foreach (Ride ride in rides)
            {
                if (!ride.exist)
                {
                    ride.Display();
                }
            }





        }
    }
}
