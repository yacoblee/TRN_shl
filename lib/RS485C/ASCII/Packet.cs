using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace MODBUS.ASCII
{
    public class Packet
    {
        public static string GetPacket(byte address, byte function, string data)
        {
            var packet = address.ToHex();
            packet += function.ToHex();
            packet += data;
            packet += ComputeLRC(packet);

            return ":" + packet + "\r\n";
        }

        private static string ComputeLRC(string packet)
        {
            var lrc = 0;

            for (int i = 0; i < packet.Length; i += 2)
            {
                lrc += packet.Substring(i, 2).HexToByte();
            }

            lrc = ~lrc;
            lrc += 1;

            return lrc.ToHex(2);
        }

        public static bool IsPacketInvalid(string packet)
        {
            if (!packet.StartsWith(":"))
                return true;
            if (!packet.EndsWith("\r\n"))
                return true;
            if (ComputeLRC(packet.Substring(1, packet.Length - 5)) != packet.Substring(packet.Length - 4, 2))
                return true;

            return false;
        }

        public static string ParsePacket(string packet)
        {
            return packet.Substring(5, packet.Length - 9);
        }
    }
}
