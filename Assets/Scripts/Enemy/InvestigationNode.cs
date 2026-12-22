using System.Collections.Generic;
using UnityEngine;

public class InvestigationNode : Node
{
    private readonly Blackboard blackboard;

    public InvestigationNode(Blackboard blackboard) : base("InvestigationNode")
    {
        this.blackboard = blackboard;
    }
    public static Node CreateSubTree(Blackboard blackboard)
    {
        InvestigationNode helper = new InvestigationNode(blackboard);
        return new Sequence(new List<Node>
        {
             new ConditionNode(()=>blackboard.isDistracted,"IsDistracted"),
             new Selector(new List<Node>
             {
                 new Sequence(new List<Node>
                 {
                     new ConditionNode(()=>!blackboard.hasReachedDistraction,"NotReachedDistraction"),
                     new ActionNode(helper.MoveToDistraction,"MoveToDistraction") },"MoveToDistractionBranch"),
                 helper
             },"InvestigateSteps")
        }, "InvestigateBranch");
    }
    private NodeState MoveToDistraction()
    {
        blackboard.agent.speed = blackboard.patrolSpeed;
        if (!blackboard.agent.hasPath || blackboard.agent.destination != blackboard.distractionpoint)
        {
            blackboard.agent.SetDestination(blackboard.distractionpoint);
        }
        blackboard.UpdateAnimation(1f);
        if (!blackboard.agent.pathPending && blackboard.agent.remainingDistance <= blackboard.agent.stoppingDistance + 0.5f)
        {
            blackboard.hasReachedDistraction = true;
            blackboard.InvestigateTimer = 0f;
            blackboard.agent.ResetPath();
            blackboard.UpdateAnimation(3f);
        }
        return NodeState.RUNNING;
    }
    protected override NodeState OnEvaluate()
    {
        if (!blackboard.isDistracted)
        {
            return NodeState.FAILURE;
        }
        blackboard.InvestigateTimer += Time.deltaTime;
        blackboard.UpdateAnimation(3f);

        if (blackboard.InvestigateTimer >= blackboard.InvestigationDuration)
        {
            blackboard.isDistracted = false;
            blackboard.hasReachedDistraction = false;
            blackboard.InvestigateTimer = 0f;
            blackboard.UpdateAnimation(0f);

            if (AIEvaluator.instance != null)
            {
                AIEvaluator.instance.RecordInvestigationCompleted(blackboard);
            }
            return NodeState.SUCCESS;
        }
        return NodeState.RUNNING;
    }
}