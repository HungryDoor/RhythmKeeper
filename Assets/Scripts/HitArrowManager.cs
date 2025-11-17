using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class HitArrowManager : MonoBehaviour
{
    // keep track of the fixed update interval and the manager instance
    int currentFixedUpdate;
    private static HitArrowManager _instance;

    // list of all hit arrows to click and their starting height
    private List<GameObject> LeftList;
    private List<GameObject> RightList;
    private List<GameObject> UpList;
    private List<GameObject> DownList;
    private Vector3 startPos;

    // position of arrowObject to compare to hit arrow and if the game has ended
    int difficultySpeed;
    private float arrowLocation;
    bool GameOverYeah;

    // hold info on spawnable prefab arrows to hit
    public GameObject HitArrowLeft, HitArrowRight, HitArrowUp, HitArrowDown;

    // Create singleton hit arrow manager
    public static HitArrowManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject obj = new GameObject("HitArrowManager");
                _instance = obj.AddComponent<HitArrowManager>();
                DontDestroyOnLoad(obj);
            }

            return _instance;
        }
    }

    // destroy any non-singleton hit arrow managers
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    // assign variable values and observer connections
    private void Start()
    {
        LeftList = new List<GameObject>();
        RightList = new List<GameObject>();
        UpList = new List<GameObject>();
        DownList = new List<GameObject>();

        arrowLocation = 0f;
        difficultySpeed = 0;
        currentFixedUpdate = 0;
        GameOverYeah = false;
        startPos = gameObject.transform.position;

        GameManager.Instance.InputAction += ArrowWasHit;
    }

    public Action<float> percentOffAlarm;

    /*
    void DropApple()
    {
        GameObject apple = Instantiate<GameObject>(applePrefab);
    apple.transform.position = transform.position;
        Invoke("DropApple", appleDropDelay);
    }
    */


    // create new arrows for the user to hit
    private void FixedUpdate()
    {
        currentFixedUpdate = (currentFixedUpdate + 1) % 32;

        if(currentFixedUpdate == 0 && !GameOverYeah)
        {
            GameObject newArrow = null;
            switch (Random.Range(0, 4))
            {
                case 0:
                    newArrow = Instantiate<GameObject>(HitArrowLeft);
                    LeftList.Add(newArrow);
                    break;
                case 1:
                    newArrow = Instantiate<GameObject>(HitArrowRight);
                    RightList.Add(newArrow);
                    break;
                case 2:
                    newArrow = Instantiate<GameObject>(HitArrowUp);
                    UpList.Add(newArrow);
                    break;
                case 3:
                    newArrow = Instantiate<GameObject>(HitArrowDown);
                    DownList.Add(newArrow);
                    break;
            }
                newArrow.transform.position = startPos + newArrow.transform.position;

            difficultySpeed++;
            if(difficultySpeed >= 16)
            {
                difficultySpeed = 0;
                Time.timeScale += 0.05f;
            }
        }
    }

    // establish which arrow should be hit and remove it
    public void ArrowWasHit(GameObject arrowObject)
    {
        GameObject hitArrow = null;
        try
        {
            if (arrowObject.name == "LeftArrow")
            {
                hitArrow = LeftList.First();
                LeftList.RemoveAt(0);
            }

            else if (arrowObject.name == "RightArrow")
            {
                hitArrow = RightList.First();
                RightList.RemoveAt(0);
            }

            else if (arrowObject.name == "UpArrow")
            {
                hitArrow = UpList.First();
                UpList.RemoveAt(0);
            }

            else if (arrowObject.name == "DownArrow")
            {
                hitArrow = DownList.First();
                DownList.RemoveAt(0);
            }

            percentOffAlarm?.Invoke(arrowLocation - hitArrow.transform.position.y);

            Destroy(hitArrow);
        }
        catch { percentOffAlarm?.Invoke(1000.0f); }
    }

    public void GiveArrowDistance(float arrowDistance)
    {
        arrowLocation = arrowDistance;
    }

    public void EndGameClear()
    {
        GameOverYeah = true;
        LeftList.ForEach(GameObject => Destroy(GameObject));
        RightList.ForEach(GameObject => Destroy(GameObject));
        DownList.ForEach(GameObject => Destroy(GameObject));
        UpList.ForEach(GameObject => Destroy(GameObject));

    }

}
