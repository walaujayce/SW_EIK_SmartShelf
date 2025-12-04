using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Host
{
    public class HostCmds
    {
        public static byte[] RealTime_Command() //55 55 04 E1 0A 00 0D 27 01 01 00 00 00 0A 09 13 03 09
        {
            byte[] cmdPackage = {
                0x55,
                0x55,
                0x04,
                0xE1,
                0x0A,
                0,
                0x0D,
                0x27,
                0x01,
                0x01,
                0,
                0,
                0,
                0x0A,
                0x09,
                0x13,
                0x03,
                0x09
            };
            return addCRC16(cmdPackage);
        }
        private static byte[] addCRC16(byte[] cmdPackage)
        {
            byte[] copyArray = new byte[cmdPackage.Length - 8];
            Array.Copy(cmdPackage, 8, copyArray, 0, cmdPackage.Length - 8);
            var cksum = getCheckSum(copyArray);
            cmdPackage[7] = (byte)(cksum >> 8 & 0xFF);
            cmdPackage[6] = (byte)(cksum & 0xFF);

            return cmdPackage;
        }
        private static int getCheckSum(byte[] byteArray)
        {
            int sum = 0;
            byte[] unsignedBytes = byteArray.Select(sb => sb).ToArray();
            for (int i = 0; i < unsignedBytes.Length; i = i + 2)
            {
                var byte1 = unsignedBytes[i] & 0xFF;
                var byte2 = unsignedBytes[i + 1] & 0xFF;
                var combined = byte2 << 8 | byte1;
                sum += combined;
            }
            sum = sum & 0xFFFF;
            return sum;
        }
    }
}
