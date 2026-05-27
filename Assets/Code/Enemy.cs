using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Fire
{
    public float speed = 1f;
    public float bulletFireSpeed = 1f;
    public GameObject bullet;
    public Transform firePoint;
    public int life = 0;
    // Start is called before the first frame update
    void Start()
    {
        FireDelay = bulletFireSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        this.gameObject.gameObject.transform.Translate(Vector2.up * speed * Time.deltaTime);


        InvokeRepeating("FIre", 0, bulletFireSpeed);

    }
    void FIre()
    {
        if (isfire == false)
        {
            StartCoroutine(fireBullet()); //적이 총알을 발사하는 코루틴을 시작
            Instantiate(bullet, firePoint.position, firePoint.rotation);

        }
    }

}