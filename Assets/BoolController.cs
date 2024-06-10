using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoolController : MonoBehaviour
{
    [SerializeField]
    public Animator animator;

    public string boolParameterName;

    public bool activeboolparameter = false;

   void Start()
    {
        animator = this.GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            activeboolparameter = !activeboolparameter;

            animator.SetBool(boolParameterName, activeboolparameter);
        }
    }
}

    

