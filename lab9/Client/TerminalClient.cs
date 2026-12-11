using System;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using PowerShellTerminal.Lab9.Shared;

namespace PowerShellTerminal.Lab9.Client
{
    public class TerminalClient : IDisposable
    {
        private readonly TcpClient _tcpClient = new TcpClient();
        private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);
        private NetworkStream _stream;

        public string SessionId { get; }

        public TerminalClient(string sessionId)
        {
            SessionId = sessionId;
        }

        public async Task ConnectAsync(string host, int port)
        {
            await _tcpClient.ConnectAsync(host, port);
            _stream = _tcpClient.GetStream();
        }

        public Task<TerminalResponse> ExecuteAsync(string commandText) =>
            SendAsync(new TerminalRequest { SessionId = SessionId, Type = RequestType.Execute, CommandText = commandText });

        public Task<TerminalResponse> GetHistoryAsync() =>
            SendAsync(new TerminalRequest { SessionId = SessionId, Type = RequestType.GetHistory });

        public Task<TerminalResponse> PingAsync() =>
            SendAsync(new TerminalRequest { SessionId = SessionId, Type = RequestType.Ping });

        private async Task<TerminalResponse> SendAsync(TerminalRequest request)
        {
            if (_stream == null)
            {
                throw new InvalidOperationException("Клієнт не підключено до сервера");
            }

            await _sendLock.WaitAsync();
            try
            {
                await MessageProtocol.WriteAsync(_stream, request);
                TerminalResponse response = await MessageProtocol.ReadAsync<TerminalResponse>(_stream);
                if (response == null || response.RequestId != request.RequestId)
                {
                    throw new InvalidOperationException("Сервер повернув некоректну відповідь");
                }

                return response;
            }
            finally
            {
                _sendLock.Release();
            }
        }

        public void Dispose()
        {
            _stream?.Dispose();
            _tcpClient.Dispose();
            _sendLock.Dispose();
        }
    }
}
