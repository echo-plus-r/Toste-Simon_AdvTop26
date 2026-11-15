using UnityEngine;
//using UnityEngine.EventSystems;
using Unity.VisualScripting;
//using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using SerializeReferenceEditor;
//using System;


public class CardMovementScript : MonoBehaviour
{

    // "mousePos" is short for "mouse position"
    // DEV: this used to be public, make it public again if there are issues
    Vector3 mousePos;

    #region Passed By Card Manager
    // make this a get set if causing issues
    // should be passed by CardManager script
    [SerializeReference]
    [SR]
    public Card cardData;

    // should be passed to by the card manager
    public CardManager cardManager;

    public GameObject parentGameObject;
    #endregion

    // should be passed by the hand script
    public int sortingOrder;
    
    // this was private and serialized before
    // make this a get set if issues arise
    // buffer is used to determine wether a card is played or sent back to the hand, depending on it's height in relation to the buffer.
    public Transform buffer; // this should be passed to this script
    
    // "pos" is short for "position"
    // pos temporarily holds transform.position values so that they may be more easily worked with
    Vector3 pos;

    [Header("Visuals")]
    public SpriteRenderer artworkSpriteRenderer;
    public SpriteRenderer baseSpriteRenderer;
    public TMP_Text title, mana, description, type;
    
    

    // used for when the card is being dragged around by the mouse
    bool selected;

    private void Start()
    {
        
    }

    // this runs when the mouse hover overs the card
    private void OnMouseEnter()
    {
        Debug.Log("mouse enter");
        pos = transform.localPosition;

        // moving the card upwards
        // DEV: maybe not hard code this value?
        pos.y += 1f; 

        // bringing the card to the top of the sorting order
        pos.z = -5;

        transform.localPosition = pos;
    }

    // the card should return to as it was here
    private void OnMouseExit() 
    {
        Debug.Log("mouse exit");

        // this prevents the player from mistakenly releasing the card when moving the mouse quickly
        if (!selected)
        {
            // because the object we're moving is parented to it's base position, we can just set the position to zero
            transform.localPosition = Vector3.zero;
        }

        
    }

    // runs when the player clicks on the card and drags it around
    // currently follows the mouse
    private void OnMouseDrag()
    {
        // getting the mouse's position
        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);

        // this position (and any higher) are reserved for cards being hovered over or dragged around
        mousePos.z = -9f;

        // setting the card's position as the mouse's position
        transform.position = mousePos;

    }

    // runs when the player releases the mouse button after pressing the mouse button down on a card
    private void OnMouseUp()
    {
        Debug.Log("mouse up");

        // this is checking if the card has been released above a certain height
        // if it is above a certain height, then play it
        // said hight is determined by the buffer game object
        if (buffer.position.y < transform.position.y) 
        {
            Debug.Log("the card has been played");
            foreach (EffectBase i in cardData.effects)
            {
                i.effect();
            }
            cardManager.discardFromHand(parentGameObject);
        }
        // return to hand if released too low
        else
        {
            transform.localPosition = Vector3.zero;
        }
            selected = false;
    }

    private void OnMouseDown()
    {
        Debug.Log("mouse down");

        // the selected variable is used to track if the mouse button is down or not
        // this is used to determine if the player is really releacing a card, or if the mouse has left the bounds of the card by moving quick enough
        selected = true;
    }

    // this updates the visuals of the card (name, art, etc.)
    // this should be called whenever a card is created.
    public void refreshDataVisuals(Card card)
    {
        title.text = card.name;
        mana.text = card.mana.ToString();
        description.text = card.description;
        type.text = card.type;
        artworkSpriteRenderer.sprite = card.artwork;
    }
}
