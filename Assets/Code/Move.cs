using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 1f;
    Rigidbody2D rigid;
    public Sprite bullet;
  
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
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Fire fire = GetComponent<Fire>();
            StartCoroutine(fire.fireBullet(bulle));
        }
    }
}
