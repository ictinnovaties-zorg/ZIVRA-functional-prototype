using System.Net.WebSockets;
using System.Text;

namespace APITestAplication.Services
{
    public class WebSocketHandler
    {
        // Method for WebSocket processing
        public async Task HandleWebSocket(WebSocket webSocket)
        {
            var buffer = new byte[1024 * 32]; // Vergroot de buffer als nodig
            var receivedData = new List<byte>(); // Voor het samenvoegen van fragmenten

            while (webSocket.State == WebSocketState.Open)
            {
                WebSocketReceiveResult result;

                do
                {
                    // Ontvang een fragment van het bericht
                    result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

                    // Voeg het fragment toe aan de lijst
                    receivedData.AddRange(buffer.Take(result.Count));
                }
                while (!result.EndOfMessage); // Blijf fragmenten ontvangen totdat het bericht compleet is

                if (result.MessageType == WebSocketMessageType.Text)
                {
                    // Decodeer het complete bericht
                    var message = Encoding.UTF8.GetString(receivedData.ToArray());
 
                     Console.WriteLine("\n\n\n\n\n\n\n\n\n\n\n");
                     Console.WriteLine("---------------------------NIEUW BERICHT");
                     Console.WriteLine("Ontvangen bericht: " + message);

                    // Stuur een reactie naar de client
                    var response = Encoding.UTF8.GetBytes("Bevestiging: " + message);
                    await webSocket.SendAsync(new ArraySegment<byte>(response), WebSocketMessageType.Text, true, CancellationToken.None);

                    // Maak de lijst leeg voor het volgende bericht
                    receivedData.Clear();
                }
                else if (result.MessageType == WebSocketMessageType.Close)
                {
                    await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Connection closed", CancellationToken.None);
                    Console.WriteLine("WebSocket gesloten.");
                }
            }
        }
    }
}
