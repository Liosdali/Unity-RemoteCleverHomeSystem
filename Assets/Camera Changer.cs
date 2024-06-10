using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraChanger : MonoBehaviour
{
    public Camera[] cameras;  // Sahnedeki tüm kameralarýnýzý bu diziye ekleyin
    private int currentCameraIndex = 0;

    void Start()
    {
        // Tüm kameralarý kapat, sadece ilk kamerayý aç
        for (int i = 0; i < cameras.Length; i++)
        {
            cameras[i].gameObject.SetActive(i == currentCameraIndex);
        }
    }

    void Update()
    {
        // Bir sonraki kameraya geç (D tuþu)
        if (Input.GetKeyDown(KeyCode.D))
        {
            cameras[currentCameraIndex].gameObject.SetActive(false);
            currentCameraIndex = (currentCameraIndex + 1) % cameras.Length;
            cameras[currentCameraIndex].gameObject.SetActive(true);
        }

        // Bir önceki kameraya geç (A tuþu)
        if (Input.GetKeyDown(KeyCode.A))
        {
            cameras[currentCameraIndex].gameObject.SetActive(false);
            currentCameraIndex = (currentCameraIndex - 1 + cameras.Length) % cameras.Length;
            cameras[currentCameraIndex].gameObject.SetActive(true);
        }
    }
}
