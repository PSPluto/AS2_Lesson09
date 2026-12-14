using UnityEngine;
using UnityEngine.InputSystem;

public class DroneCamera : MonoBehaviour
{
    [SerializeField] private Camera camera;
    private float sensitivity = 0.1f;
    private float yRotation;
    private float xRotation;

    void Start()
    {
        
    }
    void Update()
    {
        if (Keyboard.current.leftShiftKey.isPressed)
        {
            transform.Translate(0,-1f * Time.deltaTime,0);
        }

        if (Keyboard.current.spaceKey.isPressed)
        {
            transform.Translate(0,1f * Time.deltaTime,0);
        }
        if (Mouse.current == null) return;

        Vector2 mouseAxis = Mouse.current.delta.ReadValue();

        yRotation += mouseAxis.x * sensitivity;
        xRotation -= mouseAxis.y * sensitivity;

        xRotation = Mathf.Clamp(xRotation, -89f, 89f);

        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
        var rayblock = GetBlockLookAt();
        if (rayblock == null) return;
        Debug.Log($"{rayblock.name} {rayblock._blockType}");
    }

    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        transform.Translate(input.x, 0, input.y);
    }

    public BoxelBlock GetBlockLookAt()
    {
        var ray = Physics.Raycast(camera.transform.position, camera.transform.forward, out RaycastHit hit, 30f  );
        if (hit.collider is not null)
        {
            var com = hit.collider.GetComponent<BoxelBlock>();
            return com;
        }
        return null;
    }
}
