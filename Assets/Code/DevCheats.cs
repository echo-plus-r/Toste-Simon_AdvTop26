using UnityEngine;
using UnityEngine.InputSystem;

public class DevCheats : MonoBehaviour
{
    CardManagerScript cardManager;

    // the reward screen ui object
    public GameObject rewardScreen;

    

    // input variables
    float f1, f2, f3, f4;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cardManager = GetComponent<CardManagerScript>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    // draw top card from draw pile into hand
    void OnF1(InputValue iv) 
    {
        //f1 = iv.Get<float>();

        cardManager.drawToHand();
    }

    // discard top card from hand into discard pile
    // note this is for testing purposes, it will cause errors if used when hand is empty
    void OnF2(InputValue iv) 
    {
        //f2 = iv.Get<float>();

        //cardManager.moveTopCard(cardManager.hand, cardManager.discard, false);
        cardManager.discardFromHand(cardManager.handScript.cards[0]);
        //cardManager.updateUI();
    }

    // move every card from the discard pile to the draw pile
    void OnF3(InputValue iv) 
    {
        cardManager.drawRefresh();
    }

    // pause the game in the editor
    void OnF4(InputValue iv) 
    {
        f4 = iv.Get<float>();
        Debug.Break();
    }

    void OnF5(InputValue iv) 
    {
        rewardScreen.SetActive(true);
        cardManager.handScript.toggleCardDisplay(false);
    }

    void OnF6(InputValue iv)
    {

    }
}
