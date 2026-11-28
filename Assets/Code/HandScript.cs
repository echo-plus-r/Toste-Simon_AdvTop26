using System.Collections.Generic;
using UnityEngine;

public class HandScript : MonoBehaviour
{
    // stores how many cards the player draws at the start of their turn
    public int handSize;

    // stores how many cards are currently in the hand
    public int cardCount;

    // a list that holds all the card game objects in the player's hand
    public List<GameObject> cards = new List<GameObject>();



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // remove later
        cardPosUpdate();
    }


    // calculates where each card game object should be and moves it there
    public void cardPosUpdate()
    {
        CardMovementScript cardMovementScript;

        // this finds how the hand's space can be divided amoung the cards in hand
        float baseDifference = transform.localScale.x / cards.Count;

        // this determines the amount that cards should be offset so that they appear centered
        float centerDifference = baseDifference / 2;

        for (int i = 0; i < cards.Count; i++)
        {
            cardMovementScript = cards[i].GetComponentInChildren<CardMovementScript>();

            cardMovementScript.sortingOrder = i;

            Vector3 pos = cards[i].transform.position;
            pos.x = ((baseDifference * i) + centerDifference) - (transform.localScale.x / 2);
            pos.y = transform.position.y;

            // the z position is changes so that cards may appear above/below eachother properly
            // with this formula, there is a chance that cards may start to appear out of the camera's view, but that happens at like 1000 cards
            pos.z = (1 - (i / 10f)) + 5;
            

            cards[i].transform.position = pos;
        }
    }

    // call this before rewards have been given, and before combat starts
    public void toggleCardDisplay(bool state)
    {
        foreach (GameObject gameObject in cards)
        {
            gameObject.SetActive(state);
        }
    }
}
