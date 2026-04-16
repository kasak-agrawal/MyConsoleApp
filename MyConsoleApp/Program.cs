using MyConsoleApp.Models;
using MyConsoleApp.Services;
using MyConsoleApp.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyConsoleApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            var service = new MedicineService();
            var choice = Console.ReadLine();

            Console.WriteLine("\n1. Add Medicine");
            Console.WriteLine("2. View Medicines");
            Console.WriteLine("3. Search Medicine");
            Console.WriteLine("4. Exit");

            switch (choice)
            {
                case "1":
                    AddMedicine(service);
                    break;

                case "2":
                    ViewAllMedicines(service);
                    break;

                case "3":
                    SearchMedicine(service);
                    break;

                case "4":
                    return;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }

        }


        static void AddMedicine(MedicineService service)
        {
            var med = new Medicines();

            Console.Write("Enter Medicine Name: ");
            med.MedicineName = Console.ReadLine();

            Console.Write("Enter Medicine Brand: ");
            med.Brand = Console.ReadLine();

            Console.Write("Enter Notes: ");
            med.Notes = Console.ReadLine();

            Console.Write("Enter Quantity: ");
            med.Quantity = int.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            med.Price = decimal.Parse(Console.ReadLine());

            Console.Write("Enter Expiry Date (yyyy-mm-dd): ");
            med.ExpiryDate = DateTime.Parse(Console.ReadLine());

            service.AddMedicine(med);

            Console.WriteLine("Medicine added successfully!");
        }

        static void ViewAllMedicines(MedicineService service)
        {
            var medicines = service.GetAllMedicines();

            if (medicines.Count == 0)
            {
                Console.WriteLine("No medicines found.");
                return;
            }

            DisplayMedicines.DisplayData(medicines);
        }

        static void SearchMedicine(MedicineService service)
        {
            Console.Write("Enter medicine name to search: ");
            var name = Console.ReadLine();

            var results = service.SearchMedicine(name);

            if (results.Count == 0)
            {
                Console.WriteLine("No matching medicines found.");
                return;
            }

            DisplayMedicines.DisplayData(results);
        }
    }
}