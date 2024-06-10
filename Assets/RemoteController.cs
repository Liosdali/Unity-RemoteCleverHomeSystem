using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Concurrent;

public class RemoteController : MonoBehaviour
{

    //Cams
    public Camera[] cameras;  // Sahnedeki tüm kameralarýnýzý bu diziye ekleyin
    private int currentCameraIndex = 0;

    //MetarialChanger
    public Material material1; // Ýlk materyal
    public Material material2; // Ýkinci materyal
    public GameObject targetObject; // Materyali deðiþtirilecek hedef GameObject
    private Renderer targetRenderer; // Hedef GameObject'in Renderer bileþeni
    private bool isUsingMaterial1 = true; // Hangi materyalin kullanýldýðýný takip eden deðiþken


    //Light Soruce
    public Light lightSource; // Iþýk kaynaðýný atamak için

    private float intensityStep = 1.0f; // Her basýþta artacak/azalacak deðer
    private float maxIntensity = 5.0f; // Maksimum yoðunluk
    private float minIntensity = 0.0f; // Minimum yoðunluk


    // Player
    public GameObject player;
    [SerializeField]

    //Animators
    public Animator animator1;
    [SerializeField]
    public Animator animator2;
    [SerializeField]
    public Animator animator3;
    public string boolParameterName;
    public bool activeboolparameter = false;


    //Connection Protocol
    private TcpListener server;
    private Thread listenerThread;
    private ConcurrentQueue<System.Action> actionQueue = new ConcurrentQueue<System.Action>();

    void Start()
    {
        listenerThread = new Thread(new ThreadStart(ListenForClients));
        listenerThread.IsBackground = true;
        listenerThread.Start();

        // Tüm kameralarý kapat, sadece ilk kamerayý aç
        for (int i = 0; i < cameras.Length; i++)
        {
            cameras[i].gameObject.SetActive(i == currentCameraIndex);
        }

        // Hedef GameObject'in Renderer bileþenini al
        if (targetObject != null)
        {
            targetRenderer = targetObject.GetComponent<Renderer>();
        }

        // Baþlangýçta ilk materyali kullan
        if (targetRenderer != null && material1 != null)
        {
            targetRenderer.material = material1;
        }
    }

    void ListenForClients()
    {
        // Set up the TcpListener to reuse the address
        server = new TcpListener(new IPEndPoint(IPAddress.Any, 5000));
        server.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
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
            ProcessMessage(msg);
        }
        client.Close();
    }

    void ProcessMessage(string message)
    {
        Debug.Log("Mesaj Alýndý: " + message);
        if (message == "Kapi")
        {
            // Enqueue the action to be executed on the main thread
            actionQueue.Enqueue(Kapi);
        }
        else if (message == "Perde")
        {
            // Enqueue the action to be executed on the main thread
            actionQueue.Enqueue(Perde);
        }
        else if (message == "Cam")
        {
            // Enqueue the action to be executed on the main thread
            actionQueue.Enqueue(Cam);
        }
        else if (message == "LightUp")
        {
            // Enqueue the action to be executed on the main thread
            actionQueue.Enqueue(LightUp);
        }
        else if (message == "LightDown")
        {
            // Enqueue the action to be executed on the main thread
            actionQueue.Enqueue(LightDown);
        }
        else if (message == "MetarialChange")
        {
            // Enqueue the action to be executed on the main thread
            actionQueue.Enqueue(MetarialChange);
        }
        else if (message == "ChangeCamera")
        {
            // Enqueue the action to be executed on the main thread
            actionQueue.Enqueue(ChangeCamera);
        }
    }

    void Kapi()
    {
        activeboolparameter = !activeboolparameter;
        animator1.SetBool(boolParameterName, activeboolparameter);
    }

    void Perde()
    {
        activeboolparameter = !activeboolparameter;
        animator2.SetBool(boolParameterName, activeboolparameter);
    }
    void Cam()
    {
        activeboolparameter = !activeboolparameter;
        animator3.SetBool(boolParameterName, activeboolparameter);
    }  

    void LightUp()
    {
        if (lightSource != null)
        {
            if (lightSource.intensity < maxIntensity)
            {
                lightSource.intensity += intensityStep;
                if (lightSource.intensity > maxIntensity)
                {
                    lightSource.intensity = maxIntensity;
                }
            }
        }
    }

    void LightDown()
    {
        if (lightSource != null)
        {
            if (lightSource.intensity > minIntensity)
            {
                lightSource.intensity -= intensityStep;
                if (lightSource.intensity < minIntensity)
                {
                    lightSource.intensity = minIntensity;
                }
            }
        }
        
    }

    void MetarialChange()
    {

        if (targetRenderer != null)
        {
            if (isUsingMaterial1 && material2 != null)
            {
                targetRenderer.material = material2;
                isUsingMaterial1 = false;
            }
            else if (!isUsingMaterial1 && material1 != null)
            {
                targetRenderer.material = material1;
                isUsingMaterial1 = true;
            }
        }

    }

    void ChangeCamera()
    {
        cameras[currentCameraIndex].gameObject.SetActive(false);
        currentCameraIndex = (currentCameraIndex + 1) % cameras.Length;
        cameras[currentCameraIndex].gameObject.SetActive(true);
    }
  

    void Update()
    {
        // Execute all actions queued for the main thread
        while (actionQueue.TryDequeue(out System.Action action))
        {
            action();
        }
    }

    void OnApplicationQuit()
    {
        if (server != null)
        {
            server.Stop();
        }
    }
}
