using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    private Vector3 offset;

    void Start()
    {
        if (target == null)
        {
            var playerObj = GameObject.Find("Player");
            if (playerObj != null) target = playerObj.transform;
        }
        if (target != null) offset = transform.position - target.position;
    }

    void LateUpdate()
    {
        if (target != null) transform.position = target.position + offset;
    }
}
