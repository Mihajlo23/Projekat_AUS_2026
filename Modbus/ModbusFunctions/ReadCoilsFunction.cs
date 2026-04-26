using Common;
using Modbus.FunctionParameters;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace Modbus.ModbusFunctions
{
    /// <summary>
    /// Class containing logic for parsing and packing modbus read coil functions/requests.
    /// </summary>
    public class ReadCoilsFunction : ModbusFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReadCoilsFunction"/> class.
        /// </summary>
        /// <param name="commandParameters">The modbus command parameters.</param>
		public ReadCoilsFunction(ModbusCommandParameters commandParameters) : base(commandParameters)
        {
            CheckArguments(MethodBase.GetCurrentMethod(), typeof(ModbusReadCommandParameters));
        }

        /// <inheritdoc/>
        public override byte[] PackRequest()
        {
            ModbusWriteCommandParameters writeParameters = this.CommandParameters as ModbusWriteCommandParameters;
            byte[] temp = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)writeParameters.TransactionId));
            byte[] bytes = new byte[12];
            bytes[0] = temp[0];
            bytes[1] = temp[1];
            temp = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)writeParameters.ProtocolId));
            bytes[2] = temp[0];
            bytes[3] = temp[1];
            temp = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)writeParameters.Length));
            bytes[4] = temp[0];
            bytes[5] = temp[1];
            bytes[6] = writeParameters.UnitId;
            bytes[7] = writeParameters.FunctionCode;
            temp = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)writeParameters.OutputAddress));
            bytes[8] = temp[0];
            bytes[9] = temp[1];
            temp = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)writeParameters.Value));
            bytes[10] = temp[0];
            bytes[11] = temp[1];
            return bytes;
        }

        /// <inheritdoc />
        public override Dictionary<Tuple<PointType, ushort>, ushort> ParseResponse(byte[] response)
        {
            Dictionary<Tuple<PointType, ushort>, ushort> dictionary = new Dictionary<Tuple<PointType, ushort>, ushort>();
            ushort address = ((ModbusReadCommandParameters)CommandParameters).StartAddress;
            ushort quantity = ((ModbusReadCommandParameters)CommandParameters).Quantity;
            int byteCount = response[8];
            byte mask = 1;
            ushort count = 0;
            for (int i = 0; i < byteCount; i++)
            {
                byte temp1 = response[9 + i];
                for (int j = 0; j < 8; j++)
                {
                    ushort value = (ushort)(temp1 & mask);
                    Tuple<PointType, ushort> temp2 = new Tuple<PointType, ushort>(PointType.DIGITAL_OUTPUT, address);
                    dictionary.Add(temp2, value);
                    temp1 >>= 1;
                    address++;
                    count++;
                    if (count >= quantity)
                    {
                        break;
                    }
                }
            }
            return dictionary;
        }
    }
}