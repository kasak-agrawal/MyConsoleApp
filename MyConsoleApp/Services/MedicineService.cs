using MyConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyConsoleApp.Services
{
    public class MedicineService
    {
        private List<Medicines> _medicines;
        public MedicineService()
        {
            _medicines = Data.JSONData.Load();
        }

        public void AddMedicine(Medicines medicine)
        {
            _medicines.Add(medicine);
            Data.JSONData.Save(_medicines);
        }

        public List<Medicines> GetAllMedicines()
        {
            return _medicines;
        }

        public List<Medicines> SearchMedicine(string name)
        {
            return _medicines.Where(m => m.MedicineName.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }
    }
}
