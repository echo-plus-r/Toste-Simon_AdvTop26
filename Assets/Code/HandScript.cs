using System.Collections.Generic;
using UnityEngine;

public class HandScript : MonoBehaviour
{
    // stores how many cards the player draws at the start of their turn
    public int handSize;

    // stores how many cards are currently in the hand
    public int cardCount;

    // an array holding card gameObjects
    // this should maybe be a list, idk
    //public GameObject[] cards;
    public List<GameObject> cards = new List<GameObject>();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // remove later
        CardPosUpdate();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CardPosUpdate()
    {
        float baseDifference = transform.localScale.x / cards.Count;
        float centerDifference = baseDifference / 2;

        for (int i = 0; i < cards.Count; i++)
        {
            Vector3 pos = cards[i].transform.position;
            pos.x = ((baseDifference * i) + centerDifference) - (transform.localScale.x / 2);
            pos.y = transform.position.y;
            cards[i].transform.position = pos;
        }
    }
}
