using System.Collections.Generic;
using UnityEngine;

public class ChaseNode : Node
{
    private readonly Blackboard blackboard;
    private bool hasTriggeredLose = false;

    public ChaseNode(Blackboard blackboard) : base("ChaseNode")
    {
        this.blackboard = blackboard;
    }
    public static Node CreateSubTree(Blackboard blackboard)
    {
        return new Sequence(new List<Node>
        {
            new ConditionNode(()=>blackboard.player!=null,"HasPlayerTarget"),
            new ConditionNode(()=>
            {
                bool canSee=blackboard.CanSeePlayer();
                if(canSee)
                    {
                    blackboard.LoseSightTimer=blackboard.LoseSightCooldown;
                    blackboard.wasChasingPlayer=true;
                    return true;
             }
                if(blackboard.LoseSightTimer>0f)
                {
                    blackboard.LoseSightTimer-=Time.deltaTime;
                    return true;
                }
                if(blackboard.wasChasingPlayer)
                {
                    blackboard.wasChasingPlayer = false;
                    blackboard.RaiseAlarm();
                }
                return false;

            },"canSeeOrRememberPlayer"),
            new ChaseNode(blackboard)
        }, "ChaseBranch");

    }
    protected override NodeState OnEvaluate()
    {
        if (blackboard.player == null)
        {
            return NodeState.FAILURE;
        }
        blackboard.isWaiting = false;
        blackboard.waitTimer = 0f;
        blackboard.isDistracted = false;
        blackboard.hasReachedDistraction = false;
        blackboard.agent.speed = blackboard.chaseSpeed;
        blackboard.agent.SetDestination(blackboard.player.position);

        blackboard.UpdateAnimation(2f);

        float distanceToPlayer = blackboard.DistanceToPlayer();
        if (!hasTriggeredLose && distanceToPlayer <= blackboard.catchDistance)
        {
            hasTriggeredLose = true;
           
             
            if (GameUIManager.instance != null)
            {
                GameUIManager.instance.ShowLosescreen();
            }
        }
        return NodeState.RUNNING;
    }
}