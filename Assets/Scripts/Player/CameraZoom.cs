using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoom : MonoBehaviour
{
    CinemachineThirdPersonFollow follow;

    public float maxZoom = 5f;
    public float minZoom = 1.5f;

    void Start()
    {
        follow = GetComponent<CinemachineThirdPersonFollow>();
    }

    void Update()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll < 0) follow.CameraDistance += 0.5f;
        else if (scroll > 0) follow.CameraDistance -= 0.5f;

        follow.CameraDistance = Mathf.Clamp(follow.CameraDistance, minZoom, maxZoom);
    }
}
