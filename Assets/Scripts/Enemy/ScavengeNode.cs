using UnityEngine;
using UnityEngine.AI;

public class ScavengeNode : Node
{
    private Blackboard blackboard;

    private enum ScavengeState
    {
        None,
        GoingToRefill,
        Refilling,
        Returning
    }
    private ScavengeState currentState = ScavengeState.None;
    private float refillTimer = 0f;

    public ScavengeNode(Blackboard blackboard)
    {
        this.blackboard = blackboard;
    }
    protected override NodeState OnEvaluate()
    {
        if (blackboard.bullets > 0 && !blackboard.isScavenging)
        {
            currentState = ScavengeState.None;
            return NodeState.FAILURE;
        }
        if (!blackboard.isScavenging)
        {
            blackboard.isScavenging = true;
         
            blackboard.scavengeReturnPosition = blackboard.transform.position;
            currentState = ScavengeState.GoingToRefill;
            refillTimer = 0f;

            blackboard.isWaiting = false;
            blackboard.waitTimer = 0f;
            blackboard.isDistracted = false;
        }
        switch (currentState)
        {
            case ScavengeState.GoingToRefill:
                return HandleGoingToRefill();

            case ScavengeState.Refilling:
                return HandleRefilling();

            case ScavengeState.Returning:
                return HandleReturning();
            default:
                return NodeState.FAILURE;
        }
    }
    private NodeState HandleGoingToRefill()
    {
        Vector3 refillPos = GetRefillPosition();
        blackboard.agent.speed = blackboard.patrolSpeed;

        if (!blackboard.agent.hasPath || Vector3.Distance(blackboard.agent.destination, refillPos) > 1.5f)
            {
            blackboard.agent.SetDestination(refillPos);
        }
        UpdateAnimation(1f);

        float arrivalDistance = Mathf.Max(blackboard.agent.stoppingDistance, 1.2f);
        if (!blackboard.agent.pathPending && blackboard.agent.remainingDistance <= arrivalDistance)
        {
            currentState = ScavengeState.Refilling;
            refillTimer = 0f;
            blackboard.agent.ResetPath();
            UpdateAnimation(0f);
        }
        return NodeState.RUNNING;
    }

    private NodeState HandleRefilling()
    {
        blackboard.agent.ResetPath();
        UpdateAnimation(0f);

        refillTimer += Time.deltaTime;
        if (refillTimer >= blackboard.refillDuration)
        {
            blackboard.bullets = blackboard.maxBullets;
       
            refillTimer = 0f;
            currentState = ScavengeState.Returning;
        }
        return NodeState.RUNNING;
    }

    private NodeState HandleReturning()
    {
        Vector3 returnTarget = blackboard.scavengeReturnPosition;

        if (NavMesh.SamplePosition(returnTarget, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            returnTarget = hit.position;
        }
        blackboard.agent.speed = blackboard.patrolSpeed;
        if (!blackboard.agent.hasPath || Vector3.Distance(blackboard.agent.destination, returnTarget) > 1.5f)
        {
            blackboard.agent.SetDestination(returnTarget);
        }
        UpdateAnimation(1f);
        float arrivalDistance = Mathf.Max(blackboard.agent.stoppingDistance, 1.2f);
        if (!blackboard.agent.pathPending && blackboard.agent.remainingDistance <= arrivalDistance)
        {
            blackboard.isScavenging = false;
            currentState = ScavengeState.None;
            blackboard.agent.ResetPath();
            UpdateAnimation(0f);
            return NodeState.SUCCESS;
        }
        return NodeState.RUNNING;
    }

    private Vector3 GetRefillPosition()
    {
        if (blackboard.refillPoint != null)
        {
            return blackboard.refillPoint.position;
        }
        if (blackboard.waypoints != null && blackboard.waypoints.Count > 0 && blackboard.waypoints[0] != null)
        {
            return blackboard.waypoints[0].position;
        }
        return blackboard.transform.position;
    }
    private void UpdateAnimation(float speed)
    {
        if(blackboard.animator!=null && !string.IsNullOrEmpty(blackboard.speedFloatParam))
        {
            blackboard.animator.SetFloat(blackboard.speedFloatParam,speed);
        }
    }

}
