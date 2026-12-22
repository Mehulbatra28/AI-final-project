using System.Collections.Generic;
using System.Text;

public class Sequence : Node
{
    protected List<Node> nodes = new List<Node>();

    public Sequence():base("Sequence")
    {

    }
    public Sequence(List<Node> nodes, string nodeName = "Sequence") : base(nodeName)
    {
        if (nodes != null) this.nodes = nodes;
    }
    protected override NodeState OnEvaluate()
    {
        foreach (var node in nodes)
        {
            if (node == null)
                continue;
            switch (node.Evaluate())
            {
                case NodeState.RUNNING: return NodeState.RUNNING;
                case NodeState.FAILURE: return NodeState.FAILURE;
                case NodeState.SUCCESS: continue;
            }
        }
        return NodeState.SUCCESS;
    }
  public override string FormatTree(int indent = 0)
    {
        StringBuilder sb = new StringBuilder();
        string prefix = new string(' ', indent * 2);
        sb.Append($"{prefix}+[Selector]{NodeName}[S:{SuccessCount}|F:{FailureCount}|R:{RunningCount}]\n");
            foreach(var child in nodes)
        {
            if (child != null)
            {
                sb.Append(child.FormatTree(indent + 1));
               
            }
        }
         return sb.ToString();
    }

}