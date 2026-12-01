using UnityEngine;

public class PlayerCharacterMovement : MonoBehaviour
{
    private Vector3 _moveDirection;

    private float _currentSpeed = 1f;

    private Vector3 _velocityXZ;

    [SerializeField]
    private CharacterController _characterController;


    public void SetMoveDirection(Vector2 inputDirection)
    {
        _moveDirection = new Vector3(inputDirection.x, 0, inputDirection.y);
    }


    public void Move()
    {
        CalculateVelocityXZ();

        _characterController.Move(_velocityXZ);
    }

    private void Update()
    {
        Move();
    }

    private void CalculateVelocityXZ() 
    {
        Transform cameraTransform = Camera.main.transform;

        Vector3 xDirection = _moveDirection.x * cameraTransform.right;

        

        Vector3 zDirection = _moveDirection.z * cameraTransform.forward;

        Vector3 direction = xDirection + zDirection;

        direction.y = 0;


        if (_moveDirection.magnitude > 0)
        {
            _velocityXZ = direction.normalized * _currentSpeed * Time.deltaTime;
        }
        else
        {
            _velocityXZ = Vector3.zero;
        }

    }
}
