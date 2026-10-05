using System.Collections.Generic;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    List<Card> deck = new List<Card>();
    List<Card> draw = new List<Card>();
    List<Card> discard = new List<Card>();
    List<Card> hand = new List<Card>();
    List<Card> Graveyard = new List<Card>();

    // determines how many cards the player draws when their turn starts
    public int initalDraw;

    public void roundStart()
    {
        draw = deck;
    }
    public void turnStart()
    {
        for (int i = 0; i < initalDraw; i++) 
        {
            drawCard(draw, hand);
        }
    }

    
    public void drawCard(List<Card> source, List<Card> destination)
    {
        destination.Add(source[0]);
        source.Remove(source[0]);
    }
}
