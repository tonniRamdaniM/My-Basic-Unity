using System.Collections;
using UnityEngine;

public class Coroutine : MonoBehaviour
{


    [SerializeField]
    private bool _flag;


    private void Awake()
    {
        _flag = true;
    }

    private void Start()
    {
        Debug.Log("A");

        StartCoroutine(WaitFiveSecond());

        Debug.Log("B");

        StartCoroutine(HelloWorld());

    }

    private IEnumerator WaitFiveSecond()
    {
        Debug.Log("C");

        yield return null;

        Debug.Log("D");
       
    }

    private void Update()
    {
        Debug.Log("Hai from Update()");
    }



    private IEnumerator HelloWorld()
    {
        while (_flag == true)
        {
            Debug.Log("Hai from HelloWorld");
            yield return null;
        }

        
    }
}
