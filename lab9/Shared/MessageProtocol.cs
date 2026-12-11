using System;
using System.Buffers.Binary;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace PowerShellTerminal.Lab9.Shared
{
    public static class MessageProtocol
    {
        private const int MaxMessageBytes = 1024 * 1024;

        public static async Task WriteAsync<T>(Stream stream, T message, CancellationToken token = default)
        {
            byte[] payload = JsonSerializer.SerializeToUtf8Bytes(message);
            byte[] header = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(header, payload.Length);

            await stream.WriteAsync(header, token);
            await stream.WriteAsync(payload, token);
            await stream.FlushAsync(token);
        }

        public static async Task<T> ReadAsync<T>(Stream stream, CancellationToken token = default)
        {
            byte[] header = new byte[4];
            if (!await ReadExactAsync(stream, header, token))
            {
                return default;
            }

            int length = BinaryPrimitives.ReadInt32BigEndian(header);
            if (length <= 0 || length > MaxMessageBytes)
            {
                throw new InvalidDataException($"Некоректна довжина повідомлення: {length} байт");
            }

            byte[] payload = new byte[length];
            if (!await ReadExactAsync(stream, payload, token))
            {
                throw new EndOfStreamException("З'єднання розірвано під час читання повідомлення");
            }

            return JsonSerializer.Deserialize<T>(Encoding.UTF8.GetString(payload));
        }

        private static async Task<bool> ReadExactAsync(Stream stream, byte[] buffer, CancellationToken token)
        {
            int offset = 0;
            while (offset < buffer.Length)
            {
                int read = await stream.ReadAsync(buffer.AsMemory(offset), token);
                if (read == 0)
                {
                    return false;
                }

                offset += read;
            }

            return true;
        }
    }
}
