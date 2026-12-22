using UnityEngine;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
public class EnemyBt : MonoBehaviour
{
    private Blackboard blackboard;
    private Node rootNode;

    private Node scavengeNode;
    private Node shootNode;
    private Node chaseBranch;
    private Node alarmNode;
    private Node investigateBranch;
    private Node patrolBranch;

    public Node RootNode => rootNode;
    public AIState CurrentState { get; private set; } = AIState.Idle;

    private void Awake()
    {
        blackboard=GetComponent<Blackboard>();
    }
    private void Start()
    {
        BuildTree();
        AIEvaluator.EnsureInstance().RegisterGuard(this,blackboard);
    }
    private void Update()
    {

        if (rootNode != null)
        {
            rootNode.Evaluate();
        }
        CurrentState = DetermineActiveState();

        if(AIEvaluator.instance!=null)
        {
            AIEvaluator.instance.RecordTick(blackboard,CurrentState,blackboard.CanSeePlayer(),Time.deltaTime);
        }
    }
    private void BuildTree()
    {
        scavengeNode = new ScavengeNode(blackboard);
       shootNode = new ShootNode(blackboard);
        chaseBranch = ChaseNode.CreateSubTree(blackboard);
         alarmNode = new AlarmNode(blackboard);
        investigateBranch = InvestigationNode.CreateSubTree(blackboard);
        patrolBranch = PatrolNode.CreateSubTree(blackboard);


        rootNode = new Selector(new List<Node>
        {
            scavengeNode,
            shootNode,
            chaseBranch,
            alarmNode,
            investigateBranch,
            patrolBranch
        }, "Root");
    }
    private AIState DetermineActiveState()
    {
        if(scavengeNode.LastState==NodeState.RUNNING)return AIState.Scavenge;
        if(shootNode.LastState==NodeState.RUNNING) return AIState.Shoot;
        if (chaseBranch.LastState == NodeState.RUNNING) return AIState.Chase;
        if (alarmNode.LastState == NodeState.RUNNING) return AIState.Alarm;
        if (investigateBranch.LastState == NodeState.RUNNING) return AIState.Investigate;
        if (patrolBranch.LastState == NodeState.RUNNING) return AIState.Patrol;
        return AIState.Idle;




    }
}
