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
        updateUI();
    }

    // this is a quick and dirty method that could likely be opiomized
    // this only needs to be used by this script, it has been made public temporaraly for testing purposes
    // should probably call this whenever another card moving method runs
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

    public void roundEnd()
    {
        draw.Clear();
        hand.Clear();
        discard.Clear();
        graveyard.Clear();
    }
    public void turnStart()
    {
        if ((draw.Count + discard.Count) >= baseDraw)
        {
            for (int i = 0; i < baseDraw; i++)
            {
                drawToHand();
            }
        }
        else // should trigger if there are less cards in discard and draw then cards that need to be drawn
        {
            for (int i = 0; i < draw.Count + discard.Count; i++)
            {
                drawToHand();
            }
        }

            updateUI();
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

        updateUI();
    }
    
    // esentally a "draw" 
    public void moveTopCard(List<Card> source, List<Card> destination)
    {
        destination.Add(source[0]);
        source.Remove(source[0]);
    }

    // this is untested, be weary...
    public void moveGivenCard(Card card, List<Card> source, List<Card> destinition)
    {
        if (source.Contains(card))
        {
            source.Remove(card);
            destinition.Add(card);
        }
        else 
        {
            Debug.LogWarning("Given card is not in given source");
        }
        
    }

    public void drawToHand()
    {
        if (draw.Count <= 0)
        {
            drawRefresh();
        }
        moveTopCard(draw, hand);
        updateUI();
        
    }

    // should only be called if discard has more than 1 card in it
    public void drawRefresh()
    {

        foreach (Card i in discard)
        {
            draw.Add(i);
        }
        discard.Clear();

        // the draw pile should be shuffled here

        updateUI();
    }

}
