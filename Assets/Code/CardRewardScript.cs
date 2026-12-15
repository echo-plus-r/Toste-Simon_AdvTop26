using System.Collections.Generic;
using UnityEngine;

public class CardRewardScript : MonoBehaviour
{
    public CardManagerScript cardManager;

    // an array of card data that the script draws from to get random rewards
    public CardData[] testPool;

    // holds the cardRewardBehaviour scripts of each of the card game objects in the reward screen
    // there should be 3 game objects here, make it higher/lower at your own risk
    public CardRewardBehaviourScript[] rewardSlots;

    public GameObject rewardSkipButton;


    // selects a random card from a card pool
    // currently it's just the testing card pool, but this may change later
    public void randomizeCards()
    {
        // maybe rename this local variable, idk, might be clear enough
        foreach (CardRewardBehaviourScript behaviourScript in rewardSlots)
        {
            // this random selection needs to prevent having the same card appear twice
            CardData selectedCard = testPool[Random.Range(0, testPool.Length)];

            CardModel cardModel = behaviourScript.cardModel;

            cardModel.name = selectedCard.name;
            cardModel.description = selectedCard.description;
            cardModel.type = selectedCard.type;
            cardModel.artwork = selectedCard.artwork;
            cardModel.mana = selectedCard.mana;
            cardModel.effect = selectedCard.effect;

            behaviourScript.refreshVisuals(cardModel);
        }
    }

    // adds a card to the deck
    public void addCardToDeck(CardModel cardModel)
    {
        cardManager.deck.Add(cardModel);
        cardManager.updateUI();
        gameObject.SetActive(false);
        rewardSkipButton.SetActive(true);
    }
}
