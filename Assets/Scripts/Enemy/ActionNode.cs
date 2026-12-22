using System;
public class ActionNode : Node
{
    private readonly Func<NodeState> action;

    public ActionNode(Func<NodeState> action, string nodeName = "Action") : base(nodeName)
    {
        this.action = action;
    }
    protected override NodeState OnEvaluate()
    {
        return action != null ? action() : NodeState.FAILURE;
    }
}