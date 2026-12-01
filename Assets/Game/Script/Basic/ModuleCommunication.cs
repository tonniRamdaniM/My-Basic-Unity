using UnityEngine;
using UnityEngine.Events;

public class ModuleCommunication : MonoBehaviour
{


    public UnityEvent<int> OnSpaceInput;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Space detected: " + GetInstanceID());
            OnSpaceInput?.Invoke(10);
;        }
    }
}
