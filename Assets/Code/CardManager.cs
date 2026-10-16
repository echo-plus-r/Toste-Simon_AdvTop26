using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    // the deck lists
    public List<Card> deck = new List<Card>(); // this contains a copy of every card the player has. never changed during a round
    public List<Card> draw = new List<Card>(); // the player draws cards from here during a round
    public List<Card> discard = new List<Card>(); // the player discards cards here
    public List<Card> hand = new List<Card>(); // this is the player's hand
    public List<Card> graveyard = new List<Card>(); // cards that enter here are not shuffled into any other pile


    [Header("UI Text")]

    // refrences to the text on the view buttons
    public TMP_Text viewDeckText;
    public TMP_Text  viewDrawText, viewDiscardText, viewHandText, viewGraveyardText;

    // determines how many cards the player draws when their turn starts
    public int baseDraw;

    Card newCard;

    public GameObject cardPrefab;

    // should be passed to an instantiated card prefab
    public Transform buffer;

    // a reference to the hand script on the hand object in the scene
    public HandScript handScript;

    // remove later
    public Sprite testArtwork;

    private void Start()
    {
        // remove later
        removeStart();
        
    }

    // used for testing, remove later
    private void removeStart()
    {
        newCard = new Card();

        //defining test variables for the new card
        // remove later
        newCard.mana = 1;
        newCard.name = "TESTING NAME";
        newCard.type = "Skill";
        newCard.description = "A testing card for testing purposes. if you are seeing this in the final game, something has gone wrong.";
        newCard.artwork = testArtwork;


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
    // to hand is true if the card is being moved to the hand
    public void moveTopCard(List<Card> source, List<Card> destination, bool toHand)
    {
        if (toHand)
        {
            createCardPrefab(source[0]);
        }
        destination.Add(source[0]);
        source.Remove(source[0]);
        
    }

    // this is untested, be weary...
    // to hand should be true if the card is being moved to the hand
    public void moveGivenCard(Card card, List<Card> source, List<Card> destinition, bool toHand)
    {
        if (source.Contains(card))
        {
            source.Remove(card);
            destinition.Add(card);

            if (toHand)
            {
                createCardPrefab(card);
            }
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
        moveTopCard(draw, hand, true);
        updateUI();
        
    }

    public void discardFromHand(GameObject cardGameObject)
    {
        CardMovementScript cardMovementScript = cardGameObject.GetComponentInChildren<CardMovementScript>();
        Card cardData = cardMovementScript.cardData; 
        moveGivenCard(cardData, hand, discard, false);

        

        try
        {
            handScript.cards.Remove(cardGameObject);
            Debug.Log("removed card from list");
        }
        catch
        {
            Debug.LogError("ERROR: " + cardGameObject + " not found in hand list");
        }

        handScript.CardPosUpdate();


        updateUI();

        // change this to de-activate the card if you decide to do something fancy
        GameObject.Destroy(cardGameObject);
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

    // this creates a prefab linked to a card object, it is not creating cards.
    public void createCardPrefab(Card card)
    {
        GameObject justSpawned;
        CardMovementScript cardMovementScript;
        justSpawned = Instantiate(cardPrefab);

        cardMovementScript = justSpawned.GetComponentInChildren<CardMovementScript>();
        cardMovementScript.buffer = buffer;
        cardMovementScript.cardData = card;
        cardMovementScript.cardManager = gameObject.GetComponent<CardManager>();
        cardMovementScript.parentGameObject = justSpawned;

        // this can maybe be done in the card movement script's start?
        cardMovementScript.refreshDataVisuals(card);

        handScript.cards.Add(justSpawned);
        handScript.CardPosUpdate();

    }
}
