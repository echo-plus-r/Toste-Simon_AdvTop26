using TMPro;
using UnityEngine;

public class CardRewardBehaviour : MonoBehaviour
{
    CardReward cardReward;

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
        cardReward = GetComponentInParent<CardReward>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnMouseUp()
    {
        cardReward.addCardToDeck(cardModel);
    }

    public void refreshVisuals(CardModel cardModel)
    {
        artworkSpriteRenderer.sprite = cardModel.artwork;
        title.text = cardModel.name;
        mana.text = cardModel.mana.ToString();
        description.text = cardModel.description;
        type.text = cardModel.type;

    }
}
