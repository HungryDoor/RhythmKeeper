using System;
using System.Collections.Generic;
using System.Linq;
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

    // keep track of if the player has failed or not and the rate of which the next note appears
    bool GameOverYeah;
    int nextNoteRate, speedUp;
    float noteSpeed;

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

        currentFixedUpdate = -4;
        nextNoteRate = 1;
        speedUp = 0;
        noteSpeed = 0.2f;
        GameOverYeah = false;
        startPos = gameObject.transform.position;

        GameManager.Instance.InputAction += ArrowWasHit;
    }

    public Action<float> percentOffAlarm;


    // create new arrows for the user to hit
    private void FixedUpdate()
    {
        currentFixedUpdate = (currentFixedUpdate + nextNoteRate) % 30;

        if(currentFixedUpdate == 0 && !GameOverYeah)
        {
            int doublesChance = Random.Range(0,7);
            int arrowPosition = Random.Range(0, 4);
            for(int u = 0; u < 2; u++)
            {
                GameObject newArrow = null;
                switch (arrowPosition % 4)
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

                if(doublesChance != 6) { u = 4; }
                else { arrowPosition += Random.Range(1,3); }
            }
            nextNoteRate = Random.Range((int)(5.0 * noteSpeed), 5);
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

            percentOffAlarm?.Invoke(arrowObject.transform.position.y - hitArrow.transform.position.y);

            Destroy(hitArrow);
        }
        catch { percentOffAlarm?.Invoke(1000.0f); }
    }

    public float GetSpeed()
    {
        speedUp++;
        if(speedUp >= 8)
        {
            speedUp = 0;
            noteSpeed += 0.01f;
        }
        return noteSpeed;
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
