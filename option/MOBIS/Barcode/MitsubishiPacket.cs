using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace MOBIS.Barcode
{
    public class MitsubishiPacket
    {
        public bool IsResponse { get; set; } = false;
        public bool IsError { get; set; } = false;

        private readonly ushort sub_stx_rd = 0x5000;
        //private readonly ushort sub_stx_re = 0xD000;
        private readonly byte network_number = 0x00;
        private readonly byte plc_number = 0xFF;
        private readonly ushort io_number = 0x03FF;
        private readonly byte dial_number = 0x00;
        private readonly ushort reqired_data_length = 0x000C;
        private readonly ushort cpu_check_timer = 0x000A; // <= CPU 감시 타이머 항목.

        private readonly ushort end_code = 0x0000; // <= 정상종료코드

        private readonly ushort command1 = 0x0401;
        private readonly ushort command2 = 0x0000;
        private readonly string deviceCode = "W*";
        private readonly int address = 0x000000;
        private readonly ushort count = 0x000F;

        string msg;

        public MitsubishiPacket()
        {
            
        }

        public string Parse( string packet )
        {
            if( packet.Length < 18 )
                throw new Exception( $"[PLC] The length of the packet was wrong. : {packet}" );

            var subStx = packet.Substring(0, 4);
            var network = packet.Substring(4, 2);
            var plcNumber = packet.Substring(6, 2);
            var ioNumber = packet.Substring(8, 4);
            var dialNumber = packet.Substring(12, 2);
            var dataLength = packet.Substring(14, 2);
            var endCode =packet.Substring(16, 4);

            if( subStx.HexToUInt16() != 0xD000 )
                throw new Exception( $"[PLC] The sub STX was wrong. : {subStx}" );

            if( network.HexToByte() != network_number )
                throw new Exception( $"[PLC] The network number was wrong. : {network}" );

            if (plcNumber.HexToByte() != plc_number)
                throw new Exception( $"[PLC] The PLC number was wrong. : {plcNumber}" );

            if( ioNumber.HexToUInt16() != io_number )
                throw new Exception( $"[PLC] The I/O number was wrong : {ioNumber}" );

            if (dialNumber.HexToByte() != dial_number)
                throw new Exception( $"[PLC] The dial number was wrong. : {dialNumber}" );

            if( dataLength.HexToUInt16() != ( packet.Length - 14 ) / 2 )
                throw new Exception( $"[PLC] The length of the response data was wrong. : {dataLength}" );

            if( endCode.HexToUInt16() != 0x0000 )
            {
                IsError = true;
                throw new Exception( $"[PLC] This was the error packet. : {endCode}" );
            }
            else
            {
                IsError = false;
            }

            var data = packet.Substring(20, packet.Length - 20);
            if( data.Length % 4 != 0 )
                throw new Exception( $"[PLC] The length of the response data was wrong. : {endCode}" );

            var bytes = new byte[data.Length / 2];
            for( int i = 0, index = 0; i < data.Length; i += 4, index += 2 )
            {
                var word = data.Substring(i, 4);
                bytes = bytes.Concat( word.HexToBytes() ).ToArray();
            }

            return Encoding.ASCII.GetString( bytes ).Replace(" ", "");
        }

        public string GetAscii_ReadWords()
        {
            return $"{GetHeader()}{command1.ToHex()}{command2.ToHex()}{deviceCode}{address.ToHex( 6 )}{count.ToHex()}";
        }

        private string GetHeader()
        {
            return sub_stx_rd.ToHex()
                 + network_number.ToHex()
                 + plc_number.ToHex()
                 + io_number.ToHex()
                 + dial_number.ToHex()
                 + reqired_data_length.ToHex()
                 + cpu_check_timer.ToHex();
        }



        private bool IsMsgValid(byte[] data)
        {
            //var byteSize  = (receiveByteSize + 2).ToHex().HexToBytes();
            return data[0] == 0xD0
                && data[1] == 0x00
                && data[2] == 0x00
                && data[3] == 0xFF
                && data[4] == 0xFF
                && data[5] == 0x03
                && data[6] == 0x00
                //&& data[7] == byteSize[0]
                //&& data[8] == byteSize[1]
                && data[9] == 0x00
                && data[10] == 0x00;
        }
        private byte[] GetBinary_ReadWords(int address, int count)
        {
            int i = 0;
            byte[] buffer = new byte[11 + 10];

            // header.

            buffer[i++] = 0x50; // Sub Header
            buffer[i++] = 0x00;

            buffer[i++] = 0x00; // N/W No.

            buffer[i++] = 0xFF; // PLC No.

            buffer[i++] = 0xFF;
            buffer[i++] = 0x03;

            buffer[i++] = 0x00; // Station No.

            buffer[i++] = 0x0C;
            buffer[i++] = 0x00;

            buffer[i++] = 0x10;
            buffer[i++] = 0x00;

            // commend

            buffer[i++] = 0x01; // command
            buffer[i++] = 0x04;

            buffer[i++] = 0x00; // sub command
            buffer[i++] = 0x00;

            var addressBytes = address.ToHex(6).HexsToBytes(); // Address
            buffer[i++] = addressBytes[0];//0x00;
            buffer[i++] = addressBytes[1];//0x00;
            buffer[i++] = addressBytes[2];//0x00;

            buffer[i++] = 0xB4;//0xA8; // Device Code

            var countBytes = count.ToHex().HexToBytes();
            buffer[i++] = countBytes[0];//0x0F;
            buffer[i++] = countBytes[1];//0x00;

            return buffer;
        }
    }
}
