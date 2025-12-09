using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ClickDoorBtn : MonoBehaviour
{

    public Button door1Btn;
    public Button door2Btn;

    public Transform door1;
    public Transform door2;

    bool openDoor1=false;
    bool openDoor2=false;
    void Start()
    {
        door1Btn.onClick.AddListener(Door1BtbClick);
        door2Btn.onClick.AddListener(Door2BtbClick);
    }

    private void Door1BtbClick()
    {
        Debug.Log("Door1BtbClick");
        openDoor1 = !openDoor1;
        if (!openDoor1)
        {
            door1.localEulerAngles = new Vector3(0, -108f, 0);
        }
        else
        {
            door1.localEulerAngles = new Vector3(0, -138f, 0);
        }
       
    }

    private void Door2BtbClick()
    {
        Debug.Log("Door2BtbClick");
       
        openDoor2 = !openDoor2;
        if (!openDoor2)
        {
            door2.localEulerAngles = new Vector3(0, -20f, 0);
        }
        else
        {
            door2.localEulerAngles = new Vector3(0, -68f, 0);
        }
    }


    //private void Update()
    //{
    //    door1Btn.transform.parent.LookAt(Camera.main.transform);
    //    door2Btn.transform.parent.LookAt(Camera.main.transform);
    //}
}
