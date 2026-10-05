using UnityEngine;
using UnityEngine.InputSystem;

public class DEV_CardManager : MonoBehaviour
{
    CardManager cardManager;

    // input variables
    float f1, f2, f3, f4;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cardManager = GetComponent<CardManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnF1(InputValue iv) 
    {
        //f1 = iv.Get<float>();

        Debug.Log(cardManager.deck);
        Debug.Log(cardManager.hand);
        cardManager.moveTopCard(cardManager.draw, cardManager.hand);
        cardManager.updateUI();
    }

    void OnF2(InputValue iv) { f2 = iv.Get<float>(); }

    void OnF3(InputValue iv) { f3 = iv.Get<float>(); }

    void OnF4(InputValue iv) { f4 = iv.Get<float>(); }
}
