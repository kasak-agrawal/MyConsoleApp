using MyConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyConsoleApp.View
{
    public class DisplayMedicines
    {
        public static void DisplayData(List<Medicines> medicines)
        {
            foreach (var medicine in medicines)
            {
                if ((medicine.ExpiryDate - DateTime.Now).Days < 30)
                    Console.BackgroundColor = ConsoleColor.Red;
                else if (medicine.Quantity < 10)
                    Console.BackgroundColor = ConsoleColor.White;
                else
                    Console.BackgroundColor = ConsoleColor.Yellow;

                Console.WriteLine($"{medicine.MedicineName} | {medicine.Brand} | Qty: {medicine.Quantity} | Expiry: {medicine.ExpiryDate.ToShortDateString()} | Price: {medicine.Price}");
                Console.ReadLine();
            }
        }
    }
}
