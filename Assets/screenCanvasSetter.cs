using ScreenOrientation = MarksAssets.ScreenOrientationWebGL.ScreenOrientationWebGL.ScreenOrientation;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;


public class screenCanvasSetter : MonoBehaviour
{
    public static screenCanvasSetter Instance ;
    public OrientationEnum orientation = OrientationEnum.Patroit;
    public bool isLand;
    public GameObject[] ThingsToOff;
    private void Start()
    {
        if (Instance == null)
            Instance = this;
    }
    private bool CheckOrientation()
    {
        if (Screen.width >= Screen.height)
        {
            isLand = true;
            return true;
            // Perform landscape mode-specific actions here
        }
        else
        {
            isLand = false;
            return false;
            // Perform portrait mode-specific actions here
        }
    }

    void Update()
    {
            if (CheckOrientation())
            {
                orientation = OrientationEnum.Landscape;
                isLand = true;
                onLand();
            }
            else if (!CheckOrientation())
            {
                isLand = false;
                orientation = OrientationEnum.Patroit;
                OnPatroit();
            }
        
    }
    /*ScreenOrientation screenOrientationWebGL;
     void Start()
     {

     }

     // Update is called once per frame
     void Update()
     {

     }
     public void setText(int orient)
     {
         screenOrientationWebGL = (ScreenOrientation)orient;

             if ( screenOrientationWebGL == ScreenOrientation.LandscapeLeft || screenOrientationWebGL == ScreenOrientation.LandscapeRight) 
         {
             orientation = OrientationEnum.Landscape;
         }
         else
         {
             orientation = OrientationEnum.Patroit;
         }
     }*/
    public void OnPatroit()
    {
        foreach (var item in ThingsToOff)
        {
            item.SetActive(false);
        }
    }
    public void onLand()
    {
        foreach (var item in ThingsToOff)
        {
            item.SetActive(true);
        }
    }
}
public enum OrientationEnum
{
    Patroit = 0,
    Landscape = 1,
}
