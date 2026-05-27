using Unity.VisualScripting;
using UnityEngine;

public class Player_Fire_Move_Life : Fire
{
    public float speed = 1f;
    Rigidbody2D rigid;
    public GameObject bullet;
    public float bulletSpeed = 1;
    public Transform[] firePoint;
    public int life = 99;
    public GameObject GuidedMissile;
    public GameObject boomva;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        rigid.freezeRotation = true;
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        rigid.velocity = new Vector2(h * speed, rigid.velocity.y);
        FireBullet();
    }
    void FireBullet()
    {

        if (Input.GetKey(KeyCode.Space))
        {
            if (isfire == false)
            {
                StartCoroutine(fireBullet());
                Instantiate(bullet, firePoint[0].position, firePoint[0].rotation);
                Instantiate(bullet, firePoint[2].position, firePoint[2].rotation);
            }

        }
        if (Input.GetKey(KeyCode.C))
        {
            if (isGuidedfire == false)
            {
                StartCoroutine(FireGuidedMissile());
                
                Instantiate(GuidedMissile, firePoint[1].position, firePoint[1].rotation);

            }

        }
        if (Input.GetKey(KeyCode.V))
        {
            if (isBommva == false)
            {
                StartCoroutine(FireBoomva());

                Instantiate(boomva, firePoint[1].position, firePoint[1].rotation);

            }

        }
    }
}
