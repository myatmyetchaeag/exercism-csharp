using System.Buffers.Binary;

public static class TelemetryBuffer
{
    public static byte[] ToBuffer(long reading)
    {
        byte[] buffer = new byte[9];
        var payload = buffer.AsSpan(1);

        if (reading >= 0 && reading <= ushort.MaxValue)
        {
            buffer[0] = 2;
            BinaryPrimitives.WriteUInt16LittleEndian(payload, (ushort)reading);
        }
        else if (reading >= short.MinValue && reading < 0)
        {
            buffer[0] = 254;
            BinaryPrimitives.WriteInt16LittleEndian(payload, (short)reading);
        }
        else if (reading >= int.MinValue && reading <= int.MaxValue)
        {
            buffer[0] = 252;
            BinaryPrimitives.WriteInt32LittleEndian(payload, (int)reading);
        }
        else if (reading >= 0 && reading <= uint.MaxValue)
        {
            buffer[0] = 4;
            BinaryPrimitives.WriteUInt32LittleEndian(payload, (uint)reading);
        }
        else
        {
            buffer[0] = 248;
            BinaryPrimitives.WriteInt64LittleEndian(payload, reading);
        }

        return buffer;
    }

    public static long FromBuffer(byte[] buffer)
    {
        var payload = buffer.AsSpan(1);

        return buffer[0] switch
        {
            2   => BinaryPrimitives.ReadUInt16LittleEndian(payload),
            254 => BinaryPrimitives.ReadInt16LittleEndian(payload),
            252 => BinaryPrimitives.ReadInt32LittleEndian(payload),
            4   => BinaryPrimitives.ReadUInt32LittleEndian(payload),
            248 => BinaryPrimitives.ReadInt64LittleEndian(payload),
            _   => 0
        };
    }
}
