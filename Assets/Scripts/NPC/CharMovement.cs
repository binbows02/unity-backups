using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CharMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private Vector3 targetPosition;
    private bool isWaiting = false;
    private Transform player;
    private bool wasFollowing;
    private Animator animator;

    public Vector3 destination1 = new Vector3(3, 0, 10);
    public Vector3 destination2 = new Vector3(1, 0, 20);
    public float waitingTime = 5f;
    public bool isFollowingPlayer = false;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        animator.SetBool("Grounded", true);
        animator.SetFloat("MotionSpeed", 1f);

        targetPosition = destination1;
        agent = GetComponent<NavMeshAgent>();
        agent.SetDestination(targetPosition);

        player = GameObject.Find("PlayerMesh").GetComponent<Transform>();
    }

    void Update()
    {
        animator.SetFloat("Speed", agent.velocity.magnitude, 0.1f, Time.deltaTime);

        if (isFollowingPlayer) FollowingPlayer();
        else if (!isFollowingPlayer) Walking();
    }

    void FollowingPlayer()
    {
        wasFollowing = true;
        targetPosition = player.position;
        agent.stoppingDistance = 3f;
        agent.SetDestination(targetPosition);
    }

    void Walking()
    {
        if (wasFollowing)
        {
            wasFollowing = false;
            agent.stoppingDistance = 0f;
            targetPosition = destination1;
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= 0.1f && !isWaiting)
        {
            StartCoroutine(WaitThenGo());
        }
    }

    IEnumerator WaitThenGo()
    {
        isWaiting = true;

        // if the agent is at destination1, then go to destination 2 after x seconds & vice versa
        yield return new WaitForSeconds(waitingTime);

        if (targetPosition == destination1) targetPosition = destination2;
        else targetPosition = destination1;

        agent.SetDestination(targetPosition);
        isWaiting = false;
    }

}
