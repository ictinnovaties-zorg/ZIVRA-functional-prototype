using WebSocketSharp;
using WebSocketSharp.Server;

namespace APITestAplication.Hub
{
    public class MyWebSocketService : WebSocketBehavior
    {
        // Handle incoming messages
        protected override void OnMessage(MessageEventArgs e)
        {
            if (e.IsText)
            {
                    Console.WriteLine("\n\n\n\n\n\n\n\n\n\n\n");
                    Console.WriteLine("---------------------------NIEUW BERICHT");
                Console.WriteLine("Ontvangen bericht: " + e.Data);
            }
        }

        // When the connection is opened
        protected override void OnOpen()
        {
            Console.WriteLine("WebSocket client verbonden.", this.ID);
        }

        // When the connection is closed
        protected override void OnClose(CloseEventArgs e)
        {
            Console.WriteLine("WebSocket client gesloten: " + e.Reason);
        }
    }
}
