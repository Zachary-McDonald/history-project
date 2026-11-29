
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Animator animator;

    [Header("Detection")]
    public float chaseRadius = 10f;
    public float attackRadius = 2f;

    [Header("Combat")]
    public float attackCooldown = 2f;
    public float chargeDuration = 0.8f;
    public float attackDuration = 0.7f;

    private NavMeshAgent agent;

    private bool isAttacking = false;
    
    private float nextAttackTime;
    public float stationDistance;

    public GameObject weapon;

    public string enemyType;
    public string enemySubType;

    public GameObject bulletprefab;
    public Transform firePoint;

    public Transform attackPoint;
    public float damageRadius = 1.5f;
    public int damage = 20;
    public LayerMask playerLayer;

    public float dashSpeed = 8f;
    public float dashDuration = 0.15f;

    private bool isDashing = false;
    public GameObject muzzleFlash;
    public Transform muzzlePosition;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
        if (player == null)
        {
            GameObject obj = GameObject.FindGameObjectWithTag("Player");

            if (obj != null)
                player = obj.transform;
        }
        
        if(enemyType.Equals("CannonGuy") && weapon != null)
        {
            animator.SetBool("stationed", true);
            weapon.SetActive(false);
        }
        
        
    }

    void Update()
    {
        if (player == null || !agent.isOnNavMesh)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        if (enemyType.Equals("SwordGuy"))
        {
            if (isAttacking)
            {
                FacePlayer();
                return;
            }

            // Outside detection range
            if (distance > chaseRadius)
            {
                StopMoving();
                return;
            }

            // Inside attack range
            if (distance <= attackRadius)
            {
                StopMoving();

                if (Time.time >= nextAttackTime)
                    StartCoroutine(AttackSequence());

                return;
            }
            Chase();
        }
        else if(enemyType.Equals("CannonGuy"))
        {
            if(distance <= stationDistance)
            {
               
                animator.SetBool("stationed", false);
                enemyType = enemySubType;
                if(weapon != null)
                {
                    weapon.SetActive(true);
                }
            }
        }
        else if(enemyType.Equals("GunGuy"))
        {
            if(distance < chaseRadius)
            {
                FacePlayer();
                animator.SetBool("ShootCharge",true);
                
                chargeDuration += Time.deltaTime;
                if(chargeDuration >= attackCooldown)
                {
                    shoot();
                    chargeDuration = 0;
                }
                
            }
            else
            {
                animator.SetBool("ShootCharge", false);
            }
        }
       
       
        

      
        
    }

    void Chase()
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);

        animator.SetBool("IsMoving", true);
    }

    void StopMoving()
    {
        agent.isStopped = true;
        animator.SetBool("IsMoving", false);
    }

    IEnumerator AttackSequence()
    {
        isAttacking = true;

        nextAttackTime = Time.time + attackCooldown;

        StopMoving();

        // Charge animation
        animator.ResetTrigger("Attack");
        animator.SetTrigger("AttackCharge");

        yield return new WaitForSeconds(chargeDuration);

        // Attack animation
        animator.SetTrigger("Attack");

        yield return new WaitForSeconds(attackDuration);

        // End attack
        animator.ResetTrigger("AttackCharge");
        animator.ResetTrigger("Attack");

        isAttacking = false;

        // Let Update decide whether to chase or attack again
        if (player != null)
        {
            float distance = Vector3.Distance(
                transform.position,
                player.position
            );

            if (distance > attackRadius && distance <= chaseRadius)
                Chase();
            else
                StopMoving();
        }
    }
    public void DealDamage()
    {
        
        Collider[] hits = Physics.OverlapSphere(
            attackPoint.position,
            damageRadius,
            playerLayer
        );

        foreach (Collider hit in hits)
        {
          
            playerHealth player = hit.GetComponentInParent<playerHealth>();

            if (player != null)
            {
                player.TakeDamage(damage);
                break;
            }
        }
    }
    public void Dash()
    {
        if (!isDashing)
            StartCoroutine(DashForward());
    }

    private IEnumerator DashForward()
    {
        isDashing = true;
        agent.isStopped = true;

        float timer = 0f;

        Vector3 direction = transform.forward;
        direction.y = 0;
        direction.Normalize();

        while (timer < dashDuration)
        {
            agent.Move(direction * dashSpeed * Time.deltaTime);

            timer += Time.deltaTime;
            yield return null;
        }

        agent.isStopped = false;
        isDashing = false;
    }


    void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                10f * Time.deltaTime
            );
        }
    }
    void shoot()
    {
        animator.SetTrigger("Shoot");
        Vector3 direction = (player.position - firePoint.position);
        direction.y = 0;
        direction = direction.normalized;

        GameObject bullet = Instantiate( bulletprefab, firePoint.position,Quaternion.LookRotation(direction));
        GameObject flash = Instantiate(muzzleFlash, muzzlePosition);
        Destroy(flash, 0.1f);

    }
    

}
