using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimasyonMaster : MonoBehaviour
{
    [System.Serializable]
    public class BooleanTarget
    {
        public GameObject obj;
        public string boolFieldName;
    }

    public BooleanTarget[] targets;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ChangeBooleanValue(0, true);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ChangeBooleanValue(1, true);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            ChangeBooleanValue(2, true);
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            ChangeBooleanValue(0, false);
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            ChangeBooleanValue(1, false);
        }

        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            ChangeBooleanValue(2, false);
        }
    }

    public void ChangeBooleanValue(int index, bool value)
    {
        if (index >= 0 && index < targets.Length)
        {
            BoolController boolController = targets[index].obj.GetComponent<BoolController>();
            if (boolController != null)
            {
                boolController.GetType().GetField(targets[index].boolFieldName).SetValue(boolController, value);
                Debug.Log(targets[index].obj.name + " boolean value set to " + value);
            }
            else
            {
                Debug.LogWarning("BoolController component not found on " + targets[index].obj.name);
            }
        }
    }
}
    
