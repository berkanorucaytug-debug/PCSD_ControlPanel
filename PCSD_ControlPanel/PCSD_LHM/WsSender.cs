using System;
using System.Text.Json;
using WebSocketSharp;

namespace PCSD_LHM
{
    public class WsSender : IDisposable
    {
        private WebSocket ws;

        public bool IsConnected => ws?.IsAlive == true;

        public WsSender(string url)
        {
            ws = new WebSocket(url);
        }

        public void Connect()
        {
            ws.Connect();
        }

        public void SendJson(object data)
        {
            if (!ws.IsAlive)
                return;

            string json = JsonSerializer.Serialize(data);
            ws.Send(json); // ESP’ye TEXT FRAME gönderir
        }

        public void Dispose()
        {
            try { ws?.Close(); } catch { }
        }
    }
}
