using UnityEngine;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using UnityEngine.UI;

public class CardMovementScript : MonoBehaviour
{
    //public GameObject baseCard;

    //Selectable selectable;

    [SerializeField]
    private Transform parentTransform;

    Vector3 basePos;

    Button button;

    private void Start()
    {
        parentTransform = GetComponentInParent<Transform>();
    }

    private void OnMouseEnter()
    {
        Debug.Log("mouse enter");
        basePos = transform.localPosition;
        basePos.y += 4.37f;
        transform.localPosition = basePos;
    }

    // the card should get "inspected" here (enlarged and moved)
    private void CardInspect()
    {
        Debug.Log("mouse enter");
        basePos = parentTransform.position;
        basePos.y += transform.localScale.y / 10;
        transform.position = basePos;
    }

    // the card should return to as it was here
    private void OnMouseExit() 
    {
        Debug.Log("mouse exit");
        transform.localPosition = Vector3.zero;
    }

    // the card should move to the cursor's position
    private void OnMouseDrag()
    {
        
    }

    // the card should check if it's over or under the buffer, and react accordingly
    private void OnMouseUp()
    {
        
    }

    private void OnMouseDown()
    {
        Debug.Log("mouse down");
    }
}
