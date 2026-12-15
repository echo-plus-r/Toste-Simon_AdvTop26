using TMPro;
using UnityEngine;

public class CardRewardBehaviourScript : MonoBehaviour
{
    CardRewardScript cardReward;

    [SerializeField]
    private CardModel _cardModel;

    
    public CardModel cardModel
    {
        get
        {
            return _cardModel;
        }
        set
        {
            _cardModel = value;
        }
    }

    [Header("Visuals")]
    public SpriteRenderer artworkSpriteRenderer;
    public SpriteRenderer baseSpriteRenderer;
    public TMP_Text title, mana, description, type;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cardReward = GetComponentInParent<CardRewardScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // runs when the player releaces the mouse while hovering over the card
    private void OnMouseUp()
    {
        cardReward.addCardToDeck(_cardModel);
    }

    // updates the card game object with the given card model
    public void refreshVisuals(CardModel cardModel)
    {
        artworkSpriteRenderer.sprite = cardModel.artwork;
        title.text = cardModel.name;
        mana.text = cardModel.mana.ToString();
        description.text = cardModel.description;
        type.text = cardModel.type;

    }
}
