using UnityEngine;

public class HitArrowScript : MonoBehaviour
{
    private Vector3 pos;

    public float arrowSpeed;

    private void Start()
    {
        pos = transform.position;
        arrowSpeed = 0.18f;
    }
    private void FixedUpdate()
    {

        // Move arrow downwards a bit
        pos.y -= arrowSpeed;
        transform.position = pos;

        if(transform.position.y < -7)
        {
            HitArrowManager.Instance.ArrowWasHit(gameObject);
        }
    }
}
