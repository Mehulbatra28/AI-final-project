using System;

public class ConditionNode : Node
{
    private readonly Func<bool> condition;

    public ConditionNode(Func<bool>condition,string nodeName="Condition"):base(nodeName)
    {
        this.condition = condition;
    }
    protected override NodeState OnEvaluate()
    {
        return condition!=null&& condition()?NodeState.SUCCESS:NodeState.FAILURE;
    }
}