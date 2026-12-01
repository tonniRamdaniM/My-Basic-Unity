using UnityEngine;


public class SpawnObject : MonoBehaviour
{

    private GameObject _sphere;

    private MeshRenderer _sphereMesh;

    [SerializeField]
    private GameObject _ground;

    private void Start()
    {
        _sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);

        _sphere.transform.position = new Vector3(0, 0, 0);

        _sphereMesh = _sphere.GetComponent<MeshRenderer>();

        _sphereMesh.material.color = Color.red;

        Instantiate(_ground, new Vector3(0, 0, 0), Quaternion.Euler(0, 0, 0));


        Destroy(_sphere);
        
    }
}
