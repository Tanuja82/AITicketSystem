using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AITicketingSystem.Models
{
    public class Ticket
    {
       
        
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string Issue { get; set; }
            public string Category { get; set; }
            public string Department { get; set; }
            public string Status { get; set; }
            public string Response { get; set; }
        
    }
}
