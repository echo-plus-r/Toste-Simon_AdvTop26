using UnityEngine;

public class enemyScript : MonoBehaviour
{
    //// Stats ////
    public float health, damage, range;
    public Vector2 attackCD; // CD is short for "cool down"
    public GameObject projectile;

    //// references ////
    public GameObject player;

    //// Used by script - hands off ////
    GameObject justSpawned;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void attack() 
    {
        if (attackCD.x < 0)
        {
            justSpawned = Instantiate(projectile, transform.position, Quaternion.identity);
            justSpawned.transform.up = transform.position - player.transform.position;
            attackCD.x = attackCD.y;
        }
        else
        {
            attackCD.x -= 1 * Time.deltaTime;
        }
    }
}
