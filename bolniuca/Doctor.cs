using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace bolniuca
{
    class Doctor
    {
        public int Id { get; set; } = 214124;
        public string Fam { get; set; }
        public string Name { get; set; }
        public string Otch { get; set; }
        public string Spec { get; set; }
        public string Password { get; set; }
                //string jsonString = JsonSerializer.Serialize();
        public string Serial()
        {
            string jsonString = JsonSerializer.Serialize(Id);
            return jsonString;
        }






    }
}
