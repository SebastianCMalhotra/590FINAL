
using UnityEngine;

public class SnowFollow : MonoBehaviour
{
    public Transform player;

    void LateUpdate()
    {
        transform.position = player.position;
        transform.rotation = Quaternion.identity;
    }
}
