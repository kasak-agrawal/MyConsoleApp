using MyConsoleApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyConsoleApp.Data
{
    public static class JSONData
    {
        private static string filePath = "medicines.json";
        public static List<Medicines> Load()
        {
            if(!File.Exists(filePath))
                return new List<Medicines>();    
            var jsonVal = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<Medicines>>(jsonVal)?? new List<Medicines>();

        }

        public static void Save(List<Medicines> medicines)
        {
            var jsonVal = JsonConvert.SerializeObject(medicines );
            File.WriteAllText(filePath, jsonVal);
        }
    }
}
