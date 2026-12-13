using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class CharacterAnimator : MonoBehaviour
{
    
    private static readonly int Speed = Animator.StringToHash("Speed");
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;
    private float speed;

    private void Awake()
    {
        if(animator == null) animator = GetComponent<Animator>();
        if(agent == null) agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        speed = agent.velocity.magnitude;
        animator.SetFloat(Speed, speed,0.1f, Time.deltaTime);
    }
}
