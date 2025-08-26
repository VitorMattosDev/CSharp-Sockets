using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SocketClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            try
            {
                IPEndPoint endPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 1234);

                socket.Connect(endPoint);

                Console.WriteLine("Conectado com exito...");
                Console.WriteLine("Insira a informação para enviar:");
                Console.WriteLine();

                string info = Console.ReadLine();

                byte[] inforEnviar = Encoding.Default.GetBytes(info);

                socket.Send(inforEnviar, 0, inforEnviar.Length, SocketFlags.None);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Não foi possível conectar ao servidor");
            }
        }
    }
}
