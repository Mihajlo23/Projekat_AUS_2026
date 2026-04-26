using Common;
using Modbus.FunctionParameters;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace Modbus.ModbusFunctions
{
    /// <summary>
    /// Class containing logic for parsing and packing modbus read holding registers functions/requests.
    /// </summary>
    public class ReadHoldingRegistersFunction : ModbusFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReadHoldingRegistersFunction"/> class.
        /// </summary>
        /// <param name="commandParameters">The modbus command parameters.</param>
        public ReadHoldingRegistersFunction(ModbusCommandParameters commandParameters) : base(commandParameters)
        {
            CheckArguments(MethodBase.GetCurrentMethod(), typeof(ModbusReadCommandParameters));
        }

        /// <inheritdoc />
        public override byte[] PackRequest()
        {
            ModbusReadCommandParameters readParameters = this.CommandParameters as ModbusReadCommandParameters;
            byte[] temp = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)readParameters.TransactionId));
            byte[] bytes = new byte[12];
            bytes[0] = temp[0];
            bytes[1] = temp[1];
            temp = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)readParameters.ProtocolId));
            bytes[2] = temp[0];
            bytes[3] = temp[1];
            temp = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)readParameters.Length));
            bytes[4] = temp[0];
            bytes[5] = temp[1];
            bytes[6] = readParameters.UnitId;
            bytes[7] = readParameters.FunctionCode;
            temp = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)readParameters.StartAddress));
            bytes[8] = temp[0];
            bytes[9] = temp[1];
            temp = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)readParameters.Quantity));
            bytes[10] = temp[0];
            bytes[11] = temp[1];
            return bytes;
        }

        /// <inheritdoc />
        public override Dictionary<Tuple<PointType, ushort>, ushort> ParseResponse(byte[] response)
        {
            Dictionary<Tuple<PointType, ushort>, ushort> dictionary = new Dictionary<Tuple<PointType, ushort>, ushort>();
            ushort address = ((ModbusReadCommandParameters)CommandParameters).StartAddress;
            int byteCount = response[8];
            for (int i = 0; i < byteCount; i += 2)
            {
                Tuple<PointType, ushort> temp1 = new Tuple<PointType, ushort>(PointType.ANALOG_OUTPUT, address++);
                ushort temp2 = (ushort)IPAddress.NetworkToHostOrder((short)BitConverter.ToUInt16(response, 9 + i));
                dictionary.Add(temp1, temp2);
            }
            return dictionary;
        }
    }
}