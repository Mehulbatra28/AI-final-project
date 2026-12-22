using System.Collections.Generic;
using System.Text;

public class Selector : Node
{
    protected List<Node> nodes = new List<Node>();
    public Selector() : base("Selector") { }

    public Selector(List<Node>nodes,string nodeName="Selector"):base(nodeName)
    {
        if(nodes!=null)
            this.nodes = nodes;
    }
    protected override NodeState OnEvaluate()
    {
        foreach (var node in nodes)
        {
            if (node == null)
            {
                continue;
            }
            switch (node.Evaluate())
            {
                case NodeState.RUNNING: return NodeState.RUNNING;
                case NodeState.SUCCESS: return NodeState.SUCCESS;
                case NodeState.FAILURE: continue;
            }

        }
        return NodeState.FAILURE;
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