using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialModule : MonoBehaviour
{
    public Material material1; // Ýlk materyal
    public Material material2; // Ýkinci materyal
    private Renderer objectRenderer; // GameObject'in Renderer bileþeni
    private bool isUsingMaterial1 = true; // Hangi materyalin kullanýldýðýný takip eden deðiþken

    void Start()
    {
        // GameObject'in Renderer bileþenini al
        objectRenderer = GetComponent<Renderer>();

        // Baþlangýçta ilk materyali kullan
        if (objectRenderer != null && material1 != null)
        {
            objectRenderer.material = material1;
        }
    }

    void Update()
    {
        // L tuþuna basýldýðýnda materyal deðiþtir
        if (Input.GetKeyDown(KeyCode.L))
        {
            if (objectRenderer != null)
            {
                if (isUsingMaterial1 && material2 != null)
                {
                    objectRenderer.material = material2;
                    isUsingMaterial1 = false;
                }
                else if (!isUsingMaterial1 && material1 != null)
                {
                    objectRenderer.material = material1;
                    isUsingMaterial1 = true;
                }
            }
        }
    }
}
