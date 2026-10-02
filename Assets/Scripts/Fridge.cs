using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fridge : MonoBehaviour
{
    [SerializeField]
    private float replenishValue = 0.25f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Interact(Sim inSim)
    {
        if (inSim.IsNeedLow(NeedData.NeedType.hunger))
        {
            inSim.IncreaseNeed(NeedData.NeedType.hunger, replenishValue);
        }
    }
}
