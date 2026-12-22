using System.Collections.Generic;
using UnityEngine;

public class PatrolNode : Node
{
    private readonly Blackboard blackboard;

    public PatrolNode(Blackboard blackboard) : base("PatrolNode")
    {
        this.blackboard = blackboard;
    }
    public static Node CreateSubTree(Blackboard blackboard)
    {
        PatrolNode helper = new PatrolNode(blackboard);

        return new Sequence(new List<Node>
        {
            new ConditionNode(
                ()=>blackboard.waypoints!=null&&blackboard.waypoints.Count>0,"HasWaypoints"),
            new Selector(new List<Node>
            {
                new Sequence(new List<Node>
                {
                    new ConditionNode(()=>blackboard.isWaiting,"IsWaitingWaypoint"),
                    new ActionNode(helper.WaitAtWaypoint,"waitAtWaypoint")
                },"WaitAtWaypointBranch"),
                helper
            },"PatrolSteps")
        },"PatrolBranch");
    }

private NodeState WaitAtWaypoint()
{
    blackboard.waitTimer += Time.deltaTime;
    blackboard.UpdateAnimation(0f);

    if (blackboard.waitTimer >= blackboard.waitAtwaypoints)
    {
        blackboard.isWaiting = false;
        blackboard.waitTimer = 0f;
        blackboard.currentWayPointIndex = (blackboard.currentWayPointIndex + 1) % blackboard.waypoints.Count;
        Transform nextWaypoint = blackboard.waypoints[blackboard.currentWayPointIndex];
        if (nextWaypoint != null)
        {
            blackboard.agent.SetDestination(nextWaypoint.position);
        }
    }
    return NodeState.RUNNING;

}
protected override NodeState OnEvaluate()
{
    if (blackboard.waypoints == null || blackboard.waypoints.Count == 0)
    {
        blackboard.UpdateAnimation(0f);
        return NodeState.FAILURE;
    }
    Transform targetWaypoint = blackboard.waypoints[blackboard.currentWayPointIndex];
    if (targetWaypoint == null)
    {
        blackboard.UpdateAnimation(0f);
        return NodeState.FAILURE;
    }
    blackboard.agent.speed = blackboard.patrolSpeed;

    if (!blackboard.agent.hasPath || blackboard.agent.destination != targetWaypoint.position)
    {
        blackboard.agent.SetDestination(targetWaypoint.position);
    }
    if (!blackboard.agent.pathPending && blackboard.agent.remainingDistance <= blackboard.agent.stoppingDistance)
    {
        blackboard.isWaiting = true;
        blackboard.waitTimer = 0f;
        blackboard.agent.ResetPath();
        blackboard.UpdateAnimation(0f);

     
            AIEvaluator.instance.RecordWaypointReached(blackboard);
        
        return NodeState.RUNNING;
    }
    float normalizedSpeed = blackboard.agent.velocity.magnitude / Mathf.Max(blackboard.patrolSpeed, 0.01f);
    blackboard.UpdateAnimation(Mathf.Clamp01(normalizedSpeed));
    return NodeState.RUNNING;
}
}