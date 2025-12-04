using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Models
{
    public class PortInfo
    {
        public string PortName { get; set; } // e.g., "COM3"
        public string FriendlyName { get; set; } // e.g., "USB Serial Port (COM3)"
        public string BusDescription { get; set; } // The value you want

    }
}
