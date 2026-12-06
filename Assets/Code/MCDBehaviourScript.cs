using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class MCDBehaviourScript : MonoBehaviour
{
    [Header("Visuals")]
    public SpriteRenderer artworkSpriteRenderer;
    public SpriteRenderer baseSpriteRenderer;
    public TMP_Text title, mana, description, type;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void refreshDataVisuals(CardModel card)
    {
        title.text = card.name;
        mana.text = card.mana.ToString();
        description.text = card.description;
        type.text = card.type;
        artworkSpriteRenderer.sprite = card.artwork;
    }
}
