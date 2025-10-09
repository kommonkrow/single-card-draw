using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.UIElements;

public class ButtonBehaviour : MonoBehaviour
{

    public TextMeshProUGUI cardTitleDisplay;
    public UnityEngine.UI.Button drawButton;
    public UnityEngine.UI.Image cardImageDisplay;
    public TextMeshProUGUI cardDescDisplay;

    public string[] cardTitle;
    public Sprite[] cardImage;
    public string[] cardDesc;

    public Vector3[] cardVector;

    private void Start()
    {

        drawButton.onClick.AddListener(DrawOneCard);
    }

    public void DrawOneCard()
    {
        //choose a Vector3 from cardVector list
        Debug.Log(message: "Draw One Card");
        Vector3 fKey = cardVector[Random.Range(0, cardVector.Length)];
        int iKeyX = (int)fKey.x;
        int iKeyY = (int)fKey.y;
        int iKeyZ = (int)fKey.z;

        //assign cardTitleDisplay.text to cardTitle[cardVector.x]
        cardTitleDisplay.text = cardTitle[iKeyX];

        //assign cardDescDisplay.text to cardDesc[cardVector.y]
        cardDescDisplay.text = (cardDesc[iKeyY] + " Lorem ipsum dolor sit amet consectetur adipiscing elit. Quisque faucibus ex sapien vitae pellentesque sem placerat. In id cursus mi pretium tellus duis convallis. Tempus leo eu aenean sed diam urna tempor. Pulvinar vivamus fringilla lacus nec metus bibendum egestas. Iaculis massa nisl malesuada lacinia integer nunc posuere. Ut hendrerit semper vel class aptent taciti sociosqu. Ad litora torquent per conubia nostra inceptos himenaeos.");

        //assign cardImageDisplay to cardImage[cardVector.z]
        cardImageDisplay.sprite = cardImage[iKeyZ];

    }

}
