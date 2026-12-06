using System.Collections.Generic;
using UnityEngine;

public class MCDManagerScript : MonoBehaviour
{
    // the list of card models currently being viewed
    public List<CardModel> activeDeck;

    public MCDBehaviourScript[] displayCard;

    public Vector2 displayed = new Vector2(0, 7);

    public CardManagerScript cardManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void moveDisplay(bool nextPage)
    {
        if (nextPage)
        {
            displayed.x += 7;
            displayed.y += 7;
        }
        else 
        {
            displayed.x -= 7;
            displayed.y -= 7;
        }
        refreshVisuals();
    }

    // normally i wouldn't want this as a string, but i'm working with buttons and i can't really see another way to do this
    public void setActiveDeck(string deckName)
    {
        List<CardModel> inputDeck = new List<CardModel>();
        bool shuffleDeck = false;
        switch (deckName)
        {
            case "deck":
                inputDeck = cardManager.deck;
                break;
            case "draw":
                inputDeck = cardManager.draw;
                shuffleDeck = true;
                break;
            case "discard":
                inputDeck = cardManager.discard;
                break;
            case "graveyard":
                inputDeck = cardManager.graveyard;
                break;
            default:
                Debug.LogError("Invalid Deck Name " + '"' + deckName + '"' );
                break;
        }
        // note that lists are copied this way to make actual copies instead of pointing to the same object

        // removinge each card from the active deck
        foreach (CardModel i in activeDeck)
        {
            activeDeck.Remove(i);
        }

        // adding the cards from the new deck
        foreach (CardModel i in inputDeck)
        {
            activeDeck.Add(i);
        }

        // this is so player's can't cheat and see the order of their draw pile.
        if (shuffleDeck)
        {
            activeDeck = cardManager.shuffleCardList(activeDeck);
        }

        refreshVisuals();
    }

    void refreshVisuals()
    {
        CardModel[] cardArray = activeDeck.ToArray();
        for(int i = 0; i < 8; i++)
        {
            if (cardArray.Length > i + 1)
            {
                displayCard[i].gameObject.SetActive(true);
                Debug.Log("displayed: " + displayed.x);
                Debug.Log("i: " + i);
                displayCard[i].refreshDataVisuals(cardArray[((int)displayed.x + i) - 1]);
            }
            else
            {
                displayCard[i].gameObject.SetActive(false);
            }
        }
    }

    

}
