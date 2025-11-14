using System;
using Unity.VisualScripting.InputSystem;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{

    private static GameManager _instance;
    private GameObject aLeft, aRight, aDown, aUp;

    // Create singleton game manager
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject obj = new GameObject("GameManager");
                _instance = obj.AddComponent<GameManager>();
                DontDestroyOnLoad(obj);
            }

            return _instance;
        }
    }

    // destroy any non-singleton game managers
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

    // declare action for lights and sounds
    public Action<GameObject> InputAction;

    // allow arrow objects to connect to game manager for distance checking in points
    public void ArrowConnector(GameObject arrowObj)
    {
        if (arrowObj.name == "LeftArrow")
        {
            aLeft = arrowObj;
        }

        else if (arrowObj.name == "RightArrow")
        {
            aRight = arrowObj;
        }

        else if (arrowObj.name == "DownArrow")
        {
            aDown = arrowObj;
        }

        else if (arrowObj.name == "UpArrow")
        {
            aUp = arrowObj;
        }
    }

    // register input and inform others
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) == true)
        {
            InputAction?.Invoke(aLeft);
        }

        else if (Input.GetKeyDown(KeyCode.RightArrow) == true)
        {
            InputAction?.Invoke(aRight);
        }

        else if (Input.GetKeyDown(KeyCode.DownArrow) == true)
        {
            InputAction?.Invoke(aDown);
        }

        else if (Input.GetKeyDown(KeyCode.UpArrow) == true)
        {
            InputAction?.Invoke(aUp);
        }

    }

}
