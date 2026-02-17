using UnityEngine;

public class BillboardToCamera : MonoBehaviour
{
    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    private void LateUpdate()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        // ÌŒ·¯Ì «·‰’ ÌÊ«ÃÂ «·ﬂ«„Ì—«
        Vector3 forward = cam.transform.forward;
        transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
    }
}