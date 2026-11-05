using UnityEngine;

public class ControleurRobot3D : MonoBehaviour
{
    public float speed = 5f;

    private CharacterController controller;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move =
            transform.right * x +
            transform.forward * z;

        move.y = 0f; // Important

        controller.Move(move.normalized * speed * Time.deltaTime);
    }
}