using UnityEngine;

public class HandScript : MonoBehaviour
{
    // stores how many cards the player draws at the start of their turn
    public int handSize;

    // stores how many cards are currently in the hand
    public int cardCount;

    // an array holding card gameObjects
    // this should maybe be a list, idk
    public GameObject[] cards;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // remove later
        cardCount = cards.Length;
        CardPosUpdate();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CardPosUpdate()
    {
        float baseDifference = transform.localScale.x / cardCount;
        float centerDifference = baseDifference / 2;

        for (int i = 0; i < cards.Length; i++)
        {
            Vector3 pos = cards[i].transform.position;
            pos.x = ((baseDifference * i) + centerDifference) - (transform.localScale.x / 2);
            cards[i].transform.position = pos;
        }
    }
}
