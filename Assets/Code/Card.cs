
using SerializeReferenceEditor;
using System;
using System.Collections.Generic;

using UnityEngine;

public class Card
{
    public string name;
    public string description;
    public string type;
    public int id;

    public Sprite artwork;

    // the amount of mana used to play the card
    public int mana;

    [SerializeReference]
    [SR]
    public List<EffectBase> effects = new List<EffectBase>();

    [SerializeReference]
    [SR]
    public EffectBase[] effectsArray;
}
