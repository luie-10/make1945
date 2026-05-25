using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire : MonoBehaviour
{
    bool end = false;
    bool fire = false;
    public IEnumerator fireBullet(int FireDelay)
    {
        fire = true;
        yield return new WaitForSeconds(FireDelay);
        fire = false;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Enemy" || collision.gameObject.tag== "Wall")
        {
            end = true;
        }
    }
}
