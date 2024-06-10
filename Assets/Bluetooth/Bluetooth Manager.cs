using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BluetoothManager : MonoBehaviour
{
    private AndroidJavaObject bluetoothManager;

    void Start()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            using (AndroidJavaClass pluginClass = new AndroidJavaClass("com.yourcompany.yourplugin.BluetoothManager"))
            {
                bluetoothManager = pluginClass.CallStatic<AndroidJavaObject>("instance");
            }
        }
    }

    public void InitializeBluetooth(string deviceAddress)
    {
        if (bluetoothManager != null)
        {
            bluetoothManager.Call("initialize", deviceAddress);
        }
    }

    public void SendBluetoothData(string data)
    {
        if (bluetoothManager != null)
        {
            bluetoothManager.Call("sendData", data);
        }
    }

    void OnDestroy()
    {
        if (bluetoothManager != null)
        {
            bluetoothManager.Call("close");
        }
    }
}
