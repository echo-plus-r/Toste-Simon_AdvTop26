
using System;
using UnityEngine;

// model is used furing runtime to store all data from card data objects
[Serializable]
public class CardModel 
{
    public string name;
    public string description;
    public string type;

    // i forget what this variable is for :/, i assume it's for an Binding of Isaac style id system
    public int id;

    public Sprite artwork;

    // the amount of mana used to play the card
    public int mana;

    public BaseEffect effect;
}
