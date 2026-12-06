using System.Collections.Generic;
using UnityEngine;

public class MCDManagerScript : MonoBehaviour
{
    // the list of card models currently being viewed
    public List<CardModel> activeDeck;

    public MCDBehaviourScript[] displayCard;

    public Vector2 displayed = new Vector2(0, 7);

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
            displayed.x += 8;
            displayed.y += 8;
        }
        else 
        {
            displayed.x -= 8;
            displayed.y -= 8;
        }
        refreshVisuals();
    }

    public void setActiveDeck(List<CardModel> inputDeck)
    {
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
    }

    void refreshVisuals()
    {
        CardModel[] cardArray = activeDeck.ToArray();
        for(int i = (int)displayed.x; i < displayed.y; i++)
        {
            if (cardArray[i] != null)
            {
                displayCard[i].gameObject.SetActive(true);
                displayCard[i].refreshDataVisuals(cardArray[i]);
            }
            else
            {
                displayCard[i].gameObject.SetActive(false);
            }
        }
    }

    

}
