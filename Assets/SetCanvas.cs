using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetCanvas : MonoBehaviour
{

    public Canvas canvas;
   

    void Start()
    {
        CheckPlatform();

    }

    void CheckPlatform()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            Debug.Log("Uygulama Android'de çalýþýyor.");
         
        }
        else
        {
            Debug.Log("Uygulama Bilgisayarda Çalýþýyor.");
             canvas.gameObject.SetActive(false);
        }
    }


}
