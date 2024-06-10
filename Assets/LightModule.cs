using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightModule : MonoBehaviour
{
    public Light lightSource; // Iþýk kaynaðýný atamak için

    private float intensityStep = 1.0f; // Her basýþta artacak/azalacak deðer
    private float maxIntensity = 5.0f; // Maksimum yoðunluk
    private float minIntensity = 0.0f; // Minimum yoðunluk

    void Update()
    {
        // U tuþuna basýldýðýnda ýþýk yoðunluðunu arttýr
        if (Input.GetKeyDown(KeyCode.U))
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

        // I tuþuna basýldýðýnda ýþýk yoðunluðunu azalt
        if (Input.GetKeyDown(KeyCode.I))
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
}
