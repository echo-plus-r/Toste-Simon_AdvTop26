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

    List<Card> tempHolder = new List<Card>(); // this is used to temporarily store cards. this is used for shuffling


    [Header("UI Text")]

    // refrences to the text on the view buttons
    public TMP_Text viewDeckText;
    public TMP_Text  viewDrawText, viewDiscardText, viewHandText, viewGraveyardText;

    // determines how many cards the player draws when their turn starts
    public int baseDraw;

    // this is used to temporaraly store card data until it can be added to a list
    Card newCard;

    public GameObject cardPrefab;

    // should be passed to an instantiated card prefab
    // see CardMovementScript for how the buffer works
    public Transform buffer;

    // a reference to the hand script on the hand object in the scene
    public HandScript handScript;

    // remove later
    public Sprite testArtwork;

    // remove later
    EffectDraw effectDraw = new();
    private void Start()
    {
        // remove later
        removeStart();
        
    }

    // used for testing, remove later
    private void removeStart()
    {
        

        // adding some test cards to the deck
        // remove later
        for (int i = 0; i < 10; i++)
        {
            newCard = new Card();

            //defining test variables for the new card
            // remove later
            newCard.mana = 1;
            newCard.name = "TESTING NAME ";
            newCard.type = "Skill";
            newCard.description = "A testing card for testing purposes. if you are seeing this in the final game, something has gone wrong.";
            newCard.artwork = testArtwork;

            // you wouldn't normally have to assign this constantly, but this is getting removed later so whatever
            effectDraw.cardManager = this;

            newCard.effects.Add(effectDraw);

            // remove later
            newCard.name = newCard.name + i;

            deck.Add(newCard);
        }

        combatStart();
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


    // runs at the start of combat
    // combat is defined as a sub gameplay loop which players play cards
    public void combatStart()
    {
        // i don't actually know if you need to clear the list, since we're making it point to a reference anyway
        // ^ better safe than sorry i guess
        tempHolder.Clear();

        foreach (Card i in deck)
        {
            tempHolder.Add(i);
        }

        tempHolder = shuffleCardList(deck);

        draw.Clear();
        foreach (Card i in tempHolder)
        {
            draw.Add(i);
        }
        
    }

    // runs at the end of combat
    // combat is defined as a sub gameplay loop which players play cards
    public void combatEnd()
    {
        draw.Clear();
        hand.Clear();
        discard.Clear();
        graveyard.Clear();
    }

    // runs at the start of the player's turn
    // a turn is typically when the player draws a new hand of cards, and all refreshing resources are refreshed
    public void turnStart()
    {
        // drawing the inital hand of cards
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

    // should run at the end of the player's turn
    // player input should trigger the end of a turn
    // a turn is typically when the player draws a new hand of cards, and all refreshing resources are refreshed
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

    // moves a given card from one list to another
    // DEV: this is untested, be weary...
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

    /// <summary>
    /// moves the top card from the draw pile into the player's hand
    /// </summary>
    public void drawToHand()
    {
        if (draw.Count <= 0)
        {
            drawRefresh();
        }
        moveTopCard(draw, hand, true);
        updateUI();
        
    }

    // this is used when a card in the game scene (in the player's hand) is discarded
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

        handScript.cardPosUpdate();

        updateUI();

        // change this to de-activate the card if you decide to do something fancy
        GameObject.Destroy(cardGameObject);
    }

    /// <summary>
    /// shuffles the discard pile into the draw pile.
    /// should only be called if the discard pile has more than 1 card in it
    /// </summary>
    public void drawRefresh()
    {
        // unsure if this needs to be done, more of a percaution than anything
        tempHolder.Clear();

        // moving each card in the discard to the temporary holder
        foreach (Card i in discard)
        {
            tempHolder.Add(i);
        }
        discard.Clear();

        tempHolder = shuffleCardList(tempHolder);

        // adding the cards from the temporary holder into the draw pile
        foreach (Card i in tempHolder)
        {
            draw.Add(i);
        }

        updateUI();
    }

    // this creates a prefab linked to a card object, it is not creating cards.
    public void createCardPrefab(Card card)
    {
        GameObject justSpawned;
        CardMovementScript cardMovementScript;

        justSpawned = Instantiate(cardPrefab);

        cardMovementScript = justSpawned.GetComponentInChildren<CardMovementScript>();

        // passing needed variables
        cardMovementScript.buffer = buffer;
        cardMovementScript.cardData = card;
        cardMovementScript.cardManager = gameObject.GetComponent<CardManager>();
        cardMovementScript.parentGameObject = justSpawned;

        // this can maybe be done in the card movement script's start?
        cardMovementScript.refreshDataVisuals(card);

        handScript.cards.Add(justSpawned);
        handScript.cardPosUpdate();

    }

    ///<summary>
    /// takes an unshuffled list and returns a shuffled list using the Fisher-Yates shuffle algorithm
    ///</summary>
    public List<Card> shuffleCardList(List<Card> _unshuffled)
    {
        // this is the list that holds the shuffled cards, it's returned at the end of the method
        List<Card> shuffled = new List<Card>();

        List<Card> unshuffled = new List<Card>();

        foreach (Card i in _unshuffled)
        {
            unshuffled.Add(i);
        }

        // holds the position in the unshuffled list of the randomly slected card
        int selectedCard;

        // stores the inital number of cards in the unshuffled list
        int cardAmount = unshuffled.Count;

        for (int i = 0; i < cardAmount; i++)
        {
            selectedCard = Random.Range(0, unshuffled.Count - 1);
            shuffled.Add(unshuffled[selectedCard]);
            unshuffled.RemoveAt(selectedCard);
        }
        
        return shuffled;
    }
}
