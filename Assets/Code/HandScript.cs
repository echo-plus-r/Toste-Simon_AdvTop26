using UnityEngine;

public class HandScript : MonoBehaviour
{
    // stores how many cards the player draws at the start of their turn
    public int handSize;

    // stores how many cards are currently in the hand
    public int cardCount;

    // an array holding card gameObjects
    GameObject[] cards;

    // a reference to the gameObjects own RectTransfrom
    RectTransform rectTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CardPosUpdate()
    {
        float difference = rectTransform.localScale.x / cardCount;
        foreach (GameObject i in cards)
        {
            
        }
    }
}
