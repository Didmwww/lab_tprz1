using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using PowerShellTerminal.Lab9.Shared;

namespace PowerShellTerminal.Lab9.Server
{
    public class TerminalServer : IDisposable
    {
        private readonly TcpListener _listener;
        private readonly CommandProcessor _processor;
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();
        private Task _acceptLoop;

        public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

        public TerminalServer(IPAddress address, int port, CommandProcessor processor)
        {
            _listener = new TcpListener(address, port);
            _processor = processor ?? throw new ArgumentNullException(nameof(processor));
        }

        public void Start()
        {
            _listener.Start();
            Console.WriteLine($"[SERVER] Слухаю {_listener.LocalEndpoint}");
            _acceptLoop = AcceptClientsAsync(_cts.Token);
        }

        private async Task AcceptClientsAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                TcpClient client;
                try
                {
                    client = await _listener.AcceptTcpClientAsync(token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                _ = HandleClientAsync(client, token);
            }
        }

        private async Task HandleClientAsync(TcpClient client, CancellationToken token)
        {
            EndPoint remote = client.Client.RemoteEndPoint;
            Console.WriteLine($"[SERVER] Підключено клієнта {remote}");

            using (client)
            {
                NetworkStream stream = client.GetStream();
                try
                {
                    while (!token.IsCancellationRequested)
                    {
                        TerminalRequest request = await MessageProtocol.ReadAsync<TerminalRequest>(stream, token);
                        if (request == null)
                        {
                            break;
                        }

                        TerminalResponse response = _processor.Process(request);
                        await MessageProtocol.WriteAsync(stream, response, token);
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is OperationCanceledException)
                {
                }
            }

            Console.WriteLine($"[SERVER] Клієнт {remote} відключився");
        }

        public async Task StopAsync()
        {
            _cts.Cancel();
            _listener.Stop();
            if (_acceptLoop != null)
            {
                await _acceptLoop;
            }

            Console.WriteLine("[SERVER] Зупинено");
        }

        public void Dispose()
        {
            _cts.Cancel();
            _listener.Stop();
            _cts.Dispose();
        }
    }
}
