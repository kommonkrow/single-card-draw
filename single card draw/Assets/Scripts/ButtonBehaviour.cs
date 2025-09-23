using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ButtonBehaviour : MonoBehaviour
{

    public TextMeshProUGUI cardTitle;
    public Button DrawButton;

    private string[] cards =
    {
        "Ace of Swords", "Two of Swords", "Three of Swords", "Four of Swords", "Five of Swords", "Six of Swords", "Seven of Swords", "Eight of Swords", "Nine of Swords", "Ten of Swords", "Page of Swords", "Knight of Swords", "Queen of Swords", "King of Swords",
        "Ace of Cups", "Two of Cups", "Three of Cups", "Four of Cups", "Five of Cups", "Six of Cups", "Seven of Cups", "Eight of Cups", "Nine of Cups", "Ten of Cups", "Page of Cups", "Knight of Cups", "Queen of Cups","King of Cups",
        "Ace of Wands", "Two of Wands", "Three of Wands", "Four of Wands", "Five of Wands", "Six of Wands", "Seven of Wands", "Eight of Wands", "Nine of Wands", "Ten of Wands", "Page of Wands", "Knight of Wands", "Queen of Wands", "King of Wands",
        "Ace of Pentacles", "Two of Pentacles", "Three of Pentacles", "Four of Pentacles", "Five of Pentacles", "Six of Pentacles", "Seven of Pentacles", "Eight of Pentacles", "Nine of Pentacles", "Ten of Pentacles", "Page of Pentacles", "Knight of Pentacles", "Queen of Pentacles", "King of Pentacles"

    };

    private void Start()
    {
        DrawButton.onClick.AddListener(DrawOneCard);
        //DrawButton.onClick.AddListener(ResetDrawButton);

    }

    //public IEnumerator WaitForButtonReset()
    //{
    //    yield return new WaitForSeconds(3.0f);
    //    ResetDrawButton();
    //}
    //private void OnDestroy()
    //{
    //    DrawButton.onClick.RemoveListener(DrawOneCard);
    //}

    public void DrawOneCard()
    {
        Debug.Log(message: "Draw One Card");
        int index = Random.Range(0, cards.Length);
        cardTitle.text = cards[index];
    }

    //public void ResetDrawButton()
    //{
    //    WaitForButtonReset();
    //    DrawButton.onClick.RemoveAllListeners();
    //    Debug.Log(message: "Button Reset");
    //}

}
