using UnityEngine;

public abstract class Node
{
   public string NodeName{get; set;}
   public int SuccessCount{get; private set;}
   public int FailureCount{get; private set;}
   public int RunningCount{get; private set;}
   public NodeState LastState{get; private set;}=NodeState.FAILURE;

   protected Node(string nodeName=null)
   {
      NodeName=string.IsNullOrEmpty(nodeName)?GetType().Name:nodeName;
   }
   public NodeState Evaluate()
   {
      NodeState state=OnEvaluate();
      LastState=state;

      switch(state)
      {
         case NodeState.RUNNING:RunningCount++; break;
         case NodeState.SUCCESS:SuccessCount++;break;
         case NodeState.FAILURE:FailureCount++;break;
      }
      return state;
   }
   protected abstract NodeState OnEvaluate();

   public virtual string FormatTree(int indent=0)
   {
      string prefix=new string(' ',indent*2);
      return $"{prefix}-{NodeName}[S:{SuccessCount}|F:{FailureCount}|R:{RunningCount}]\n";
   }
}
