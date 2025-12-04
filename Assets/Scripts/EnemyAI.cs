

using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public class EnemyAI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public NavMeshAgent agent;
    public Transform player;
    public LayerMask whatIsPlayer, whatIsGround;

    public float viewAngle = 72f;



    //patrolling
    public Vector3 walkPoint;
    bool walkPointSet;
    public float walkPointRange;

    public List<Transform> walkPoints;

    //attaking
    public float timeBetweenAttackes;
    bool alreadyAttacked;
    public GameObject projectile;
    public GameObject bossProjectile;
    public int bossNormalAttackCount;
    public GameObject spawnpoint;

    //states
    public float sightRange;
    public float attackRange;
    public bool isHit = false;
    public bool playerInSightRange;
    public bool playerInAttackRange;

    //animations
    [SerializeField] private Animator animator;


    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        //tjekker syn og attack range
        //playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);

        RaycastHit hit;
        Debug.DrawLine(transform.position, player.position, Color.blue);
        Vector3 rightSide = Quaternion.AngleAxis(viewAngle, Vector3.up) * transform.forward;
        Vector3 leftSide = Quaternion.AngleAxis(-viewAngle, Vector3.up) * transform.forward;
        Debug.DrawLine(transform.position, transform.position + (rightSide * sightRange), Color.red);
        Debug.DrawLine(transform.position, transform.position + (leftSide * sightRange), Color.red);
        if (Physics.Raycast(transform.position, player.position - transform.position, out hit, sightRange))
        {
            
            if (hit.transform == player)
            {
                
                
                if (Vector3.Dot((player.position - transform.position), transform.forward) >= Mathf.Cos(viewAngle))//*Mathf.Deg2Rad))
                {
                    
                    playerInSightRange = true;
                }
            }
            else if(!isHit)
            {
                playerInSightRange = false;
            }
        }

        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

        if (!playerInSightRange && !playerInAttackRange) Patrolling();
        if (playerInSightRange && !playerInAttackRange) ChasePlayer();
        if (playerInSightRange && playerInAttackRange) AttackPlayer();
    }

    private void Patrolling()
    {
        if (!walkPointSet) SearchWalkPoint();

        if (walkPointSet)
            agent.SetDestination(walkPoint);


        //walkpoint nået
        if (agent.remainingDistance < 1f)
        {
            
            walkPointSet = false;
        }
    }
    private void SearchWalkPoint()
    {
        //float randomZ = Random.Range(-walkPointRange, walkPointRange);
       // float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = walkPoints[Random.Range(0, walkPoints.Count)].position;
       
        walkPointSet = true;

        //walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        
    }
    private void ChasePlayer()
    {
        agent.SetDestination(player.position);
        //Debug.Log("Jagter Spiller");
    }

    //funktion som kaldes hvis enemy tager skade uden spiller er i syns felt
    public void TookDamage()
    {
        Debug.Log("TookDamage");
        isHit = true;
        playerInSightRange = true;
       

    }

    private void AttackPlayer()
    {
        agent.SetDestination(transform.position);
        transform.LookAt(player);

        // Boss attack logic
        if (CompareTag("Boss") && !alreadyAttacked)
        {
            alreadyAttacked = true;

            // Boss laver 3 normale attacks før special attack
            if (bossNormalAttackCount < 3)
            {
                Debug.Log("Boss normal attack");
                NormalAttack();
                bossNormalAttackCount++;
            }
            else
            {
                Debug.Log("Boss SPECIAL attack!");
                BossAttack();
                bossNormalAttackCount = 0; // reset counter
            }
        }
        // Normal enemy logic
        else if (!alreadyAttacked)
        {
            alreadyAttacked = true;
            NormalAttack();
        }
    }

    private void NormalAttack()
    {
        Rigidbody rb = Instantiate(projectile, spawnpoint.transform.position, Quaternion.identity).GetComponent<Rigidbody>();

        rb.AddForce(transform.forward * 10f, ForceMode.Impulse);
        rb.AddForce(transform.up * 3f, ForceMode.Impulse);

        Invoke(nameof(ResetAttack), timeBetweenAttackes);
    }

    private void BossAttack()
    {
        Rigidbody rb = Instantiate(bossProjectile, spawnpoint.transform.position, Quaternion.identity).GetComponent<Rigidbody>();

        rb.AddForce(transform.forward * 10f, ForceMode.Impulse);
        rb.AddForce(transform.up * 3f, ForceMode.Impulse);

        Invoke(nameof(ResetAttack), timeBetweenAttackes);
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
    }
}
