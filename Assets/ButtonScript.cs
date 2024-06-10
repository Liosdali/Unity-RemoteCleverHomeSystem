using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Net.Sockets;
using System.Text;
using UnityEngine.UI;
using System.Net;

public class ButtonScript : MonoBehaviour
{
    public IPAddress IP = IPAddress.Parse("192.168.0.15");
   // public Button lightButton;
    private TcpClient tcpClient;



    void Start()
    {
       // lightButton.onClick.AddListener(SendLightCommand);
    }

    public void ConnectToServer() { 
        try
        {
            tcpClient = new TcpClient("192.168.0.15", 5000);
        }
        catch(System.Exception e) { 
            Debug.LogError("Sunucuya baðlanýrken hata oluþtu:" +e.Message);
        }
    }

   public void DoorCommand()
    {
        if(tcpClient == null || !tcpClient.Connected) {
            Debug.LogError("Sunucuya baðlantý yok.");
            return;
        }
        try
        {
            NetworkStream stream = tcpClient.GetStream();
            byte[] message = Encoding.ASCII.GetBytes("Kapi");
            stream.Write(message, 0, message.Length);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Mesaj gönderilirken hata oluþtu: " + e.Message);
        }
    }

    public void CurtainCommand()
    {
        if (tcpClient == null || !tcpClient.Connected)
        {
            Debug.LogError("Sunucuya baðlantý yok.");
            return;
        }
        try
        {
            NetworkStream stream = tcpClient.GetStream();
            byte[] message = Encoding.ASCII.GetBytes("Perde");
            stream.Write(message, 0, message.Length);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Mesaj gönderilirken hata oluþtu: " + e.Message);
        }
    }

    public void WindowCommand()
    {
        if (tcpClient == null || !tcpClient.Connected)
        {
            Debug.LogError("Sunucuya baðlantý yok.");
            return;
        }
        try
        {
            NetworkStream stream = tcpClient.GetStream();
            byte[] message = Encoding.ASCII.GetBytes("Cam");
            stream.Write(message, 0, message.Length);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Mesaj gönderilirken hata oluþtu: " + e.Message);
        }
    }

    public void LightUpCommand()
    {
        if (tcpClient == null || !tcpClient.Connected)
        {
            Debug.LogError("Sunucuya baðlantý yok.");
            return;
        }
        try
        {
            NetworkStream stream = tcpClient.GetStream();
            byte[] message = Encoding.ASCII.GetBytes("LightUp");
            stream.Write(message, 0, message.Length);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Mesaj gönderilirken hata oluþtu: " + e.Message);
        }
    }

    public void LightdownCommand()
    {
        if (tcpClient == null || !tcpClient.Connected)
        {
            Debug.LogError("Sunucuya baðlantý yok.");
            return;
        }
        try
        {
            NetworkStream stream = tcpClient.GetStream();
            byte[] message = Encoding.ASCII.GetBytes("LightDown");
            stream.Write(message, 0, message.Length);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Mesaj gönderilirken hata oluþtu: " + e.Message);
        }
    }

    public void ScreenCommand()
    {
        if (tcpClient == null || !tcpClient.Connected)
        {
            Debug.LogError("Sunucuya baðlantý yok.");
            return;
        }
        try
        {
            NetworkStream stream = tcpClient.GetStream();
            byte[] message = Encoding.ASCII.GetBytes("MetarialChange");
            stream.Write(message, 0, message.Length);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Mesaj gönderilirken hata oluþtu: " + e.Message);
        }
    }

    public void CameraCommand()
    {
        if (tcpClient == null || !tcpClient.Connected)
        {
            Debug.LogError("Sunucuya baðlantý yok.");
            return;
        }
        try
        {
            NetworkStream stream = tcpClient.GetStream();
            byte[] message = Encoding.ASCII.GetBytes("ChangeCamera");
            stream.Write(message, 0, message.Length);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Mesaj gönderilirken hata oluþtu: " + e.Message);
        }
    }


    void OnApplicationQuit()
    {
        if (tcpClient != null)
        {
            tcpClient.Close();
        }
    }
}
