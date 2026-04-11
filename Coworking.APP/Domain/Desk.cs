using CORE.APP.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coworking.APP.Domain
{
    public class Desk : Entity
    {
        public string Code { get; set; }
        public int Floor { get; set; }
        public bool IsPrivate { get; set; }

        public int BranchId { get; set; }
        public Branch Branch { get; set; }

        public List<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
