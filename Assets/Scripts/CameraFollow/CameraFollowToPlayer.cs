using UnityEngine;

public class CameraFollowToPlayer : MonoBehaviour
{
    public Transform Player;
    public float cameraSpeed = 0.5f;

    void LateUpdate()
    {
        if (Player == null) return;

        Vector3 targetPosition = new Vector3
            (Player.position.x,
            Player.position.y,
            transform.position.z);

        transform.position = Vector3.Lerp
            (transform.position,
            targetPosition,
            cameraSpeed * Time.deltaTime);
    }
}
