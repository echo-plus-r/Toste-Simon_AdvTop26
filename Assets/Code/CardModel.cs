
using System;
using UnityEngine;

// model is used furing runtime to store all data from card data objects
[Serializable]
public class CardModel 
{
    public string name;
    public string description;
    public string type;
    public int id;

    public Sprite artwork;

    // the amount of mana used to play the card
    public int mana;

    public BaseEffect effect;
}
