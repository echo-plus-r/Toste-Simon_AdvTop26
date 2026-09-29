using UnityEngine;

public class swordEnemyScript : enemyScript
{
    private void Start()
    {
        
    }
    private void Update()
    {
        attack();
        movement();
    }

    void movement()
    {
        Debug.Log("smoved");
    }
}
