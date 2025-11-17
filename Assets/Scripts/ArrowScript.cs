using UnityEngine;
using UnityEngine.U2D;

public class ArrowScript : MonoBehaviour
{
    private SpriteShapeRenderer daColor;
    private AudioSource daSound;
    private Color baseColor;
    private int fadeTime;
    private float hightLocation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        daColor = GetComponent<SpriteShapeRenderer>();
        daSound = GetComponent<AudioSource>();
        daSound.SetScheduledStartTime(0.15);
        GameManager.Instance.ArrowConnector(gameObject);
        GameManager.Instance.InputAction += OnClick;
        hightLocation = gameObject.transform.position.y;
        baseColor = daColor.color;
    }

    private void OnClick(GameObject arrowName)
    {
        if (arrowName == gameObject)
        {
            daColor.color = new Color(1.0f,1.0f,1.0f,1.0f);
            fadeTime = 15;
            daSound.Play();
            Glow();
        }
    }

    private void Glow()
    {
        daColor.color = daColor.color/1.1f + baseColor/11.0f;

        if(fadeTime != 0)
        {
            fadeTime--;
            Invoke("Glow", 0.015f);
        }
        else
        {
            daColor.color = baseColor;
        }
    }
}
