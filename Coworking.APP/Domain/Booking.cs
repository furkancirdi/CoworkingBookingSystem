using CORE.APP.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coworking.APP.Domain
{
    public class Booking : Entity
    {
        public int UserId { get; set; }

        public int BranchId { get; set; }
        public Branch Branch { get; set; }

        public int? RoomId { get; set; }
        public Room Room { get; set; }

        public int? DeskId { get; set; }
        public Desk Desk { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string Status { get; set; }
    }
}