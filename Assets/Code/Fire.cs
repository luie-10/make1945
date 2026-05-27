using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire : MonoBehaviour
{
    
    protected bool isfire = false;
    protected float FireDelay = 0.2f;

    protected bool isGuidedfire = false;
    protected float FireGuidedDelay = 4f;
    protected bool isBommva = false;
    protected float FireBoomba = 40f;
    public IEnumerator fireBullet()
    {
        isfire = true;
        yield return new WaitForSeconds(FireDelay);
        isfire = false;
    }
    public IEnumerator FireGuidedMissile()
    {
        isGuidedfire = true;
        yield return new WaitForSeconds(FireGuidedDelay);
        isGuidedfire = false;
    }
    public IEnumerator FireBoomva()
    {
        isBommva = true;
        yield return new WaitForSeconds(FireBoomba);
        isBommva = false;
    }


}
