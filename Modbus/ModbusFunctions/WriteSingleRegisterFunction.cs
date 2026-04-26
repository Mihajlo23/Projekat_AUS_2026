using Common;
using Modbus.FunctionParameters;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace Modbus.ModbusFunctions
{
    /// <summary>
    /// Class containing logic for parsing and packing modbus write single register functions/requests.
    /// </summary>
    public class WriteSingleRegisterFunction : ModbusFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WriteSingleRegisterFunction"/> class.
        /// </summary>
        /// <param name="commandParameters">The modbus command parameters.</param>
        public WriteSingleRegisterFunction(ModbusCommandParameters commandParameters) : base(commandParameters)
        {
            CheckArguments(MethodBase.GetCurrentMethod(), typeof(ModbusWriteCommandParameters));
        }

        /// <inheritdoc />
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
            ushort address = BitConverter.ToUInt16(response, 8);
            address = (ushort)IPAddress.NetworkToHostOrder((short)address);
            Tuple<PointType, ushort> temp1 = new Tuple<PointType, ushort>(PointType.ANALOG_OUTPUT, address);
            ushort temp2 = BitConverter.ToUInt16(response, 10);
            temp2 = (ushort)IPAddress.NetworkToHostOrder((short)temp2);
            dictionary.Add(temp1, temp2);
            return dictionary;
        }
    }
}