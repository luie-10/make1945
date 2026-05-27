using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 1f;
    public float rotSpeed = 300f; // 유도탄의 회전 속도 (추가)
    public bool isEnemyBullet = false;
    public int direction;
    public int special;
    bool boom = false;
     


    // Update is called once per frame
    void Update()
    {
        if (isEnemyBullet)
        {
            transform.Translate(Vector2.up * speed * Time.deltaTime);
        }
        else // !isEnemyBullet 인 경우
        {
            switch (special)
            {
                case 0:
                    switch (direction)
                    {
                        case 0:
                            // ⭐ [유도탄 로직 추가] 가장 가까운 enemy 태그 탐색
                            Transform target = FindClosestEnemy();

                            if (target != null)
                            {
                                // 타겟이 있다면 타겟 방향으로 부드럽게 회전
                                Vector2 directionToTarget = (target.position - transform.position).normalized;
                                float targetAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg - 90f;

                                Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
                                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotSpeed * Time.deltaTime);
                            }

                            // 정면(위쪽 방향 기점으로 회전된 방향)으로 전진
                            transform.Translate(Vector2.up * speed * Time.deltaTime);
                            break;

                        case 1:
                            Transform target1 = FindClosestEnemy();

                            if (target1 != null)
                            {
                                // 타겟이 있다면 타겟 방향으로 부드럽게 회전
                                Vector2 directionToTarget = (target1.position - transform.position).normalized;
                                float targetAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg - 90f;

                                Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
                                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotSpeed * Time.deltaTime);
                            }
                            transform.Translate(Vector2.down * speed * Time.deltaTime);
                            break;

                        case 2:
                            Transform target2 = FindClosestEnemy();

                            if (target2 != null)
                            {
                                // 타겟이 있다면 타겟 방향으로 부드럽게 회전
                                Vector2 directionToTarget = (target2.position - transform.position).normalized;
                                float targetAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg - 90f;

                                Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
                                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotSpeed * Time.deltaTime);
                            }
                            transform.Translate(Vector2.left * speed * Time.deltaTime);
                            break;

                        case 3:
                            Transform target3 = FindClosestEnemy();

                            if (target3 != null)
                            {
                                // 타겟이 있다면 타겟 방향으로 부드럽게 회전
                                Vector2 directionToTarget = (target3.position - transform.position).normalized;
                                float targetAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg - 90f;

                                Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
                                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotSpeed * Time.deltaTime);
                            }
                            transform.Translate(Vector2.right * speed * Time.deltaTime);
                            break;
                    }
                    break;

                case 1:
                    transform.Translate(Vector2.up * speed * Time.deltaTime);
                    if (boom == false)
                    {
                        InvokeRepeating("Boom", 0.2f, 0.001f);
                        boom = true;
                    }
                    break;
                case 2:
                    switch (direction)
                    {
                        case 0:
                            


                            // 정면(위쪽 방향 기점으로 회전된 방향)으로 전진
                            transform.Translate(Vector2.up * speed * Time.deltaTime);
                            break;

                        case 1:

                            
                            transform.Translate(Vector2.down * speed * Time.deltaTime);
                            break;

                        case 2:
                          

                      
                            transform.Translate(Vector2.left * speed * Time.deltaTime);
                            break;

                        case 3:

                            transform.Translate(Vector2.right * speed * Time.deltaTime);
                            break;
                    }
                    break;
            }

            // ⚠️ 기존에 하단에 중복 배치되어 있던 switch(direction) 이동 문은 
            // special 구조와 충돌 및 중복 이동을 방지하기 위해 제거했습니다.
        }
    }

    // ⭐ 가장 가까운 적을 찾는 헬퍼 함수
    Transform FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy"); // 대소문자 확인 필수 (인스펙터 창 태그 이름과 매칭)
        GameObject closestEnemy = null;
        float closestDistance = Mathf.Infinity;
        Vector3 currentPosition = transform.position;

        foreach (GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector3.Distance(currentPosition, enemy.transform.position);
            if (distanceToEnemy < closestDistance)
            {
                closestDistance = distanceToEnemy;
                closestEnemy = enemy;
            }
        }

        return closestEnemy != null ? closestEnemy.transform : null;
    }

    void Boom()
    {
        // FindObjectOfType은 씬에 있는 첫 번째 Bullet을 가져오므로 오작동 위험이 있어 개선의 여지가 있으나, 기존 로직 유지
        Bullet targetBullet = FindObjectOfType<Bullet>();
        if (targetBullet != null && targetBullet.isEnemyBullet == true)
        {
            Destroy(targetBullet.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            if (special == 1)
            {
                CancelInvoke("Boom");
            }
            Destroy(gameObject);
        }

        if (collision.gameObject.tag == "Enemy")
        {
            if (isEnemyBullet)
            {
                return;
            }
            else if (!isEnemyBullet)
            {
                Destroy(this.gameObject);
                
                collision.gameObject.GetComponent<Enemy>().life--;
                if (collision.gameObject.GetComponent<Enemy>().life <= 0)
                {
                    Destroy(collision.gameObject);
                    Score.score += 100;
                }
                
            }
        }

        if (collision.gameObject.tag == "Player")
        {
            if (!isEnemyBullet)
            {
                return;
            }
            else if (isEnemyBullet)
            {
                Destroy(this.gameObject);
                collision.gameObject.GetComponent<Player_Fire_Move_Life>().life--;
                if (collision.gameObject.GetComponent<Player_Fire_Move_Life>().life <= 0)
                {
                    return;
                }
            }
        }
    }
}