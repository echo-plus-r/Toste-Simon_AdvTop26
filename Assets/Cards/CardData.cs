using UnityEngine;

// card data stores information about every unique card, one card data object should exist for each unique card you want in the game

[CreateAssetMenu(fileName = "New Card", menuName = "Scriptable Objects/Card")]
public class CardData : ScriptableObject
{
    public new string name;
    public string description;
    public string type;
    public int id;

    public Sprite artwork;

    // the amount of mana used to play the card
    public int mana;

    public BaseEffect effect;
}
