using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace Phones.Models
{
    public class Review //izveidoju klasi ar atsauksmem
    {
        public int Id { get; set; }

        public int PhoneId { get; set; }
        public Phone? Phone { get; set; } //nez kāpēc VS saka ielikt jautājuma zīmi, bet prezentācijā tāda nav
        public string Author { get; set; } = null!; //arī warningā saka, ka nevar būt NULL
        public string Text { get; set; } = null!;
    }
}
