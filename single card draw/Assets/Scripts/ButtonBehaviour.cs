using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ButtonBehaviour : MonoBehaviour
{

    public void ButtonGetPressed()
    {
        Debug.Log(message: "Get Pressed");
        ButtonReset();
    }

    public void ButtonReset()
    {
        Debug.Log(message: "Button Reset");
    }

}
