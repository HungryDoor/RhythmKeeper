using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class HitArrowManager : MonoBehaviour
{
    int currentFixedUpdate;
    private static HitArrowManager _instance;
    private List<GameObject> LeftList;
    private List<GameObject> RightList;
    private List<GameObject> UpList;
    private List<GameObject> DownList;
    private Vector3 startPos;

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

    private void Start()
    {
        LeftList = new List<GameObject>();
        RightList = new List<GameObject>();
        UpList = new List<GameObject>();
        DownList = new List<GameObject>();

        currentFixedUpdate = 0;
        startPos = gameObject.transform.position;

        GameManager.Instance.InputAction += ArrowWasHit;
    }

    /*
    void DropApple()
    {
        GameObject apple = Instantiate<GameObject>(applePrefab);
    apple.transform.position = transform.position;
        Invoke("DropApple", appleDropDelay);
    }
    */

    private void FixedUpdate()
    {
        currentFixedUpdate = (currentFixedUpdate + 1) % 32;

        if(currentFixedUpdate == 0)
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
            
        }
    }

    private void ArrowWasHit(GameObject arrowObject)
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

            //.transform.position.y
            Destroy(hitArrow);
        }
        catch { print("-1000"); }
    }

}
