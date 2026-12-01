using UnityEngine;

public class RotateCube : MonoBehaviour
{
    private GameObject _cube;


    private Transform _cubeTranform;

    private MeshRenderer _cubeMeshRenderer;

    private Rigidbody _cubeRigidBody;

    private float num;


    private void Start()
    {
        _cube = GameObject.Find("Cube");

        _cubeTranform = _cube.GetComponent<Transform>();

        _cubeMeshRenderer = _cube.GetComponent<MeshRenderer>();


        num = 1;
        
    }

    private void Update()
    {
        _cubeTranform.Rotate(0, 0, 10);
        num = num + 1 * Time.deltaTime;

        int numRound = (int)num;
        if(numRound % 2 == 0)
        {
            _cubeMeshRenderer.material.color = Color.red;
            _cubeTranform.Translate(0, 1, 0);
        }
        else
        {
            _cubeMeshRenderer.material.color = Color.green;
           
        }
    }
}
