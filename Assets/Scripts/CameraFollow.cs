
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    void Update()
    {
        Vector3 newPos = transform.position;
        newPos.x = player.position.x;
        transform.position = newPos;
    }
}