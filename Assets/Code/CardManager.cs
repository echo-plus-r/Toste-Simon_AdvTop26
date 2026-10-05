using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    // the deck lists
    public List<Card> deck = new List<Card>();
    public List<Card> draw = new List<Card>();
    public List<Card> discard = new List<Card>();
    public List<Card> hand = new List<Card>();
    public List<Card> graveyard = new List<Card>();

    // refrences to the text on the view buttons
    public TMP_Text viewDeckText, viewDrawText, viewDiscardText, viewHandText, viewGraveyardText;

    // determines how many cards the player draws when their turn starts
    public int baseDraw;

    Card newCard;

    private void Start()
    {
        // remove later
        removeStart();
        
    }

    // used for testing, remove later
    private void removeStart()
    {
        newCard = new Card();
        for (int i = 0; i < 12; i++)
        {
            deck.Add(newCard);
        }
        roundStart();
        turnStart();
        Debug.Log(draw[0]);
        Debug.Log(draw[1]);
        updateUI();
    }

    // this is a quick and dirty method that could likely be opiomized
    // this only needs to be used by this script, it has been made public temporaraly for testing purposes
    public void updateUI()
    {
        viewDeckText.text = "View Deck: " + deck.Count;
        viewDrawText.text = "View Draw: " + draw.Count;
        viewDiscardText.text = "View Discard: " + discard.Count;
        viewHandText.text = "View Hand: " + hand.Count;
        viewGraveyardText.text = "View Graveyard: " + graveyard.Count;
    }

    public void roundStart()
    {

        foreach (Card i in deck)
        {
            draw.Add(i);
        }

        // the draw array should be randomized here
    }
    public void turnStart()
    {
        for (int i = 0; i < baseDraw; i++) 
        {
            moveTopCard(draw, hand);
        }
    }

    public void turnEnd()
    {
        //for (int i = 0; i < hand.Count; i++)
        //{
        //    moveTopCard(hand, discard);
        //}

        foreach (Card i in hand)
        {
            // note this has no nuance for StS keywords like "Retain" or "Etherial"
            // ^ presumably this should be held as a bool in the card C# object. if not then it will be stored somewhere accesable by the C# card object
            discard.Add(i);
        }
        
        hand.Clear();
    }
    
    // esentally a "draw" 
    public void moveTopCard(List<Card> source, List<Card> destination)
    {
        destination.Add(source[0]);
        source.Remove(source[0]);
    }

}
