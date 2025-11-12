using UnityEngine;

public class HitArrowScript : MonoBehaviour
{
    private Vector3 pos;

    public float arrowSpeed;

    private void Start()
    {
        pos = transform.position;
        arrowSpeed = 0.05f;
    }
    private void FixedUpdate()
    {
        /*
        Vector3 pos = transform.position;
        pos.x += speed * Time.deltaTime;
        transform.position = pos;
         */

        // Move arrow downwards a bit
        pos.y -= arrowSpeed;
        transform.position = pos;

    }
}
