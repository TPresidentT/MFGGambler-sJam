using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMouseFollow : MonoBehaviour
{
    private float mouseInfluence = 0.65f; //Higher number moves camera closer to mouse and further from player
    private float smoothSpeed = 3.75f; //Higher number makes camera snappier
    private float clampX = 2.5f;
    private float clampY = 0.75f;
    new private Camera camera;
    [SerializeField] private Transform playerTransform;

    private void Awake()
    {
        //Set variables
        camera = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        //Get desired camera position
        Vector3 mousePosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPosition = camera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, -10));
        Vector3 desiredCameraPosition = playerTransform.position + (mouseWorldPosition * mouseInfluence);
        desiredCameraPosition.x = Mathf.Clamp(desiredCameraPosition.x, -clampX, clampX);
        desiredCameraPosition.y = Mathf.Clamp(desiredCameraPosition.y, -clampY, clampY);

        //Smoothly move camera to position
        transform.position = Vector3.Lerp(transform.position, desiredCameraPosition, 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime));
    }
}