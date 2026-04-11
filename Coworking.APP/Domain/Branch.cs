using CORE.APP.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coworking.APP.Domain
{
    public class Branch : Entity
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }

        public List<Room> Rooms { get; set; } = new List<Room>();
        public List<Desk> Desks { get; set; } = new List<Desk>();
    }
}
