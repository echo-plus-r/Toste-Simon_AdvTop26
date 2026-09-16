using UnityEngine;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CardMovementScript : MonoBehaviour
{

    // "mousePos" is short for "mouse position"
    public Vector2 mousePos;


    [SerializeField]
    private Transform parentTransform;
    [SerializeField]
    private Transform buffer; // this should be passed to this script
    
    // "pos" is short for "position"
    // pos temporarily holds transform.position values so that they may be more easily worked with
    Vector3 pos;

    SpriteRenderer spriteRenderer;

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
        pos.y += 3.5f; // maybe not hard code this value?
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

    // the card should check if it's over or under the buffer, and react accordingly
    private void OnMouseUp()
    {
        Debug.Log("mouse up");
        if (buffer.position.y < transform.position.y) 
        {
            Debug.Log("the card has been played");
        }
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

}
