using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public class Server : MonoBehaviour
{
    private TcpListener server;
    private Thread listenerThread;

    void Start()
    {
        listenerThread = new Thread(new ThreadStart(ListenForClients));
        listenerThread.IsBackground = true;
        listenerThread.Start();
    }

    void ListenForClients()
    {
        server = new TcpListener(IPAddress.Any, 5000);
        server.Start();

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClientComm));
            clientThread.IsBackground = true;
            clientThread.Start(client);
        }
    }

    void HandleClientComm(object clientObj)
    {
        TcpClient client = (TcpClient)clientObj;
        NetworkStream stream = client.GetStream();
        byte[] message = new byte[4096];
        int bytesRead;

        while ((bytesRead = stream.Read(message, 0, 4096)) != 0)
        {
            string msg = Encoding.ASCII.GetString(message, 0, bytesRead);
            // Mesajý iþle
            Debug.Log("Mesaj Alýndý: " + msg);
        }
        client.Close();
    }

    void OnApplicationQuit()
    {
        server.Stop();
    }
}
