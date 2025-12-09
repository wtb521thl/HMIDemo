using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class RotateScene : MonoBehaviour
{

    public Transform rotateTrans;

    public float dragSpeed = 10f;

    Vector3 lastPos = Vector3.zero;
    Vector3 curPos = Vector3.zero;

    float offsetX = 0f;

    float lastRotateY = 0f;

    bool isTap = false;


    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            curPos = Input.mousePosition;
            lastPos = curPos;
            lastRotateY = rotateTrans.transform.localEulerAngles.y;

            isTap = true;
        }
        if (Input.GetMouseButton(0))
        {
            curPos = Input.mousePosition;
            Vector3 tempOffset = curPos - lastPos;

            offsetX = -tempOffset.x * dragSpeed * Time.deltaTime;

            lastRotateY += offsetX;
            lastPos = curPos;
        }

        if (Input.GetMouseButtonUp(0))
        {
            lastPos = curPos;
            isTap = false;
        }

#else
        if (Input.touchCount == 1)
        {
            if (Input.GetTouch(0).phase == TouchPhase.Began)
            {
                curPos = Input.mousePosition;
                lastPos = curPos;
                lastRotateY = rotateTrans.transform.localEulerAngles.y;

                isTap = true;
            }
            if (Input.GetTouch(0).phase == TouchPhase.Moved)
            {
                curPos = Input.mousePosition;
                var tempOffset = curPos - lastPos;

                offsetX = -tempOffset.x;

                lastRotateY += offsetX;
                lastPos = curPos;
            }

            if (Input.GetTouch(0).phase == TouchPhase.Canceled)
            {
                lastPos = curPos;
                isTap = false;
            }

        }


#endif



        if (!isTap)
        {
            if (math.abs(offsetX) > 0.00001f)
            {
                offsetX = math.lerp(offsetX, 0, Time.deltaTime * 10);

                lastRotateY += offsetX;


            }

        }
        rotateTrans.transform.localEulerAngles = new Vector3(0, lastRotateY, 0);

    }
}
