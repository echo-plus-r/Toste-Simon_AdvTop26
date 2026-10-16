using UnityEngine;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class CardMovementScript : MonoBehaviour
{

    // "mousePos" is short for "mouse position"
    public Vector2 mousePos;

    #region Passed By Card Manager
    // make this a get set if causing issues
    // should be passed by CardManager script
    public Card cardData;

    // should be passed to by the card manager
    public CardManager cardManager;

    public GameObject parentGameObject;
    #endregion

    [SerializeField]
    private Transform parentTransform;
    
    // this was private and serialized before
    // make this a get set if issues arise
    // buffer is used to determine wether a card is played or sent back to the hand, depending on it's height in relation to the buffer.
    public Transform buffer; // this should be passed to this script
    
    // "pos" is short for "position"
    // pos temporarily holds transform.position values so that they may be more easily worked with
    Vector3 pos;

    SpriteRenderer spriteRenderer;

    [Header("Visuals")]
    public SpriteRenderer artwork;
    public TMP_Text title, mana, description, type;
    
    

    // used for when the card is being dragged around by the mouse
    bool selected;

    private void Start()
    {
        parentTransform = GetComponentInParent<Transform>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnMouseEnter()
    {
        Debug.Log("mouse enter");
        spriteRenderer.sortingOrder = 10;
        pos = transform.localPosition;
        pos.y += 1f; // maybe not hard code this value?
        transform.localPosition = pos;
    }

    // the card should return to as it was here
    private void OnMouseExit() 
    {
        Debug.Log("mouse exit");


        if (!selected)
        {
            transform.localPosition = Vector3.zero;
            spriteRenderer.sortingOrder = 1;
        }

        
    }

    // the card should move to the cursor's position
    private void OnMouseDrag()
    {
        // getting the mouse's position
        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);

        transform.position = mousePos;

    }

    private void OnMouseUp()
    {
        Debug.Log("mouse up");

        // this is checking if the card has been released above a certain height
        // if it is above a certain height, then play it
        if (buffer.position.y < transform.position.y) 
        {
            Debug.Log("the card has been played");
            cardManager.discardFromHand(parentGameObject);
        }
        // return to hand if released too low
        else
        {
            transform.localPosition = Vector3.zero;
            spriteRenderer.sortingOrder = 1;
        }
            selected = false;
    }

    private void OnMouseDown()
    {
        Debug.Log("mouse down");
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
        artwork.sprite = card.artwork;
    }
}
