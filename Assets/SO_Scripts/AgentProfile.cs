using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public struct AreaCost
{
    public string areaName;
    public float cost;
}

[CreateAssetMenu(fileName = "AgentProfile", menuName = "Scriptable Objects/AgentProfile")]
public class AgentProfile : ScriptableObject
{
    public string agentName;
    public float speed;
    public float acceleration;
    public float angularSpeed;
    public List<AreaCost> areaCosts =  new List<AreaCost>();
}
