using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NavCharacter : MonoBehaviour, ISelectable
{
    [SerializeField] private AgentProfile profile;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private GameObject selectionHighlight;
    public static event Action<NavCharacter> OnDestinationReached; //raised once on arrival. UI subscribe to this.
    private bool arrived = true;
    
    public NavMeshAgent Agent => agent;
    public AgentProfile Profile => profile;
    

    private void Awake()
    {
        if (profile == null)
        {
            Debug.LogError("No AgentProfile assigned", this); 
            enabled = false; 
            return;
        }
        if(agent == null)
            agent = GetComponent<NavMeshAgent>();
        ApplyValues();
    }
    
    void Update()
    {
        if (!arrived && agent.remainingDistance <= agent.stoppingDistance && !agent.pathPending)
        {
            Debug.Log("Arrived");
            arrived = true;
            OnDestinationReached?.Invoke(this);
        }
    }

    private void ApplyValues()
    {
        agent.speed = profile.speed;
        agent.angularSpeed = profile.angularSpeed;
        agent.acceleration = profile.acceleration;
        foreach (var areaCost in profile.areaCosts)
        {
            int areaCostIndex = NavMesh.GetAreaFromName(areaCost.areaName);
            
            if (areaCostIndex == -1)
            {
                Debug.LogWarning($"Area '{areaCost.areaName}' doesn't exist", this);
                continue;
            }
            agent.SetAreaCost(areaCostIndex, areaCost.cost);
            //Debug.Log($"Area '{areaCost.areaName}' : {agent.GetAreaCost(areaCostIndex)}");
        }
    }

    public void MoveTo(Vector3 destination) //Send the character to a world position. Input calls this
    {
        agent.SetDestination(destination);
        arrived = false;
    }

    public void Select()
    {
        Debug.Log("Selected");
        selectionHighlight.SetActive(true);
    }

    public void Deselect()
    {
        Debug.Log("Deselected");
        selectionHighlight.SetActive(false);
    }
}
