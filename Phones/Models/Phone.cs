using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;




namespace Phones.Models
{
    public class Phone
    {
        public int Id { get; set; }
        public string Model { get; set; } = null!;
        public decimal Price { get; set; }
        public int BrandId { get; set; }
        public Brand? Brand { get; set; } 
        public List<Review> Reviews { get; set; } = new(); 
    }
}
