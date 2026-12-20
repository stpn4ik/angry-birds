using UnityEngine;

public class StopCamera : MonoBehaviour
{
    public CameraController cam;
    public Transform center;

    void Start()
    {
        cam = Camera.main.GetComponent<CameraController>();
        center = GameObject.Find("Fixating camera center").transform;
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            cam.isFree = true;
            cam.obj = center.gameObject;
            cam.isStopped = true;
        }
    }
}
