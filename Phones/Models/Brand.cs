using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;



//neesmu oriģināla, tāpēc tabulas nebūs lielas un interesantas
namespace Phones.Models
{
    public class Brand
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public List<Phone> Phones { get; set; } = new();
    }
}
