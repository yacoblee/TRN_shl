using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace MODBUS.RTU
{
    public class Packet
    {
        public static string GetPacket(byte address, byte function, string data)
        {
            var packet = address.ToHex();
            packet += function.ToHex();
            packet += data;
            packet += ComputeCRC(packet);

            return packet;
        }

        private static string ComputeCRC(string packet)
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
            if (ComputeCRC(packet.Substring(0, packet.Length - 2)) != packet.Substring(packet.Length - 2, 2))
                return true;

            return false;
        }

        public static string ParsePacket(string packet)
        {
            return packet.Substring(4, packet.Length - 6);
        }
    }
}
