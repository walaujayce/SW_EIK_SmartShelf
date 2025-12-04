using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Utils
{
    public class Enums
    {
        public enum ESize
        {
            SMALL,
            MEDIUM,
            LARGE
        }
        public enum EStatus
        {
            NONE = 0x00,
            INCREASE = 0x01,
            DECREASE = 0xFF
        }
    }
}
