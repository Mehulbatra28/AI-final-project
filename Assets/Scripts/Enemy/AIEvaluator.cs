using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public enum AIState
{
    Idle,
    Patrol,
    Investigate,
    Alarm,
    Chase,
    Shoot,
    Scavenge
}
public class GuardTrackData
{
    public EnemyBt bt;
    public Blackboard blackboard;
    public AIState currentState = AIState.Idle;
    public bool currentlySeesPlayer;
    public float pendingSpotTime = -1f;

    public GuardTrackData(EnemyBt bt,Blackboard blackboard)
    {
        this.bt = bt;
        this.blackboard=blackboard;
    }
}
public class AIEvaluator : MonoBehaviour
{
    public static AIEvaluator instance;
    public string reportFolderName = "AI_Evaluation";
    public bool logReportPath = true;

    private readonly List<GuardTrackData> guards = new List<GuardTrackData>();
    private readonly Dictionary<Blackboard, GuardTrackData> guardLookUp = new Dictionary<Blackboard, GuardTrackData>();
    private readonly List<float> reactionTimes = new List<float>();

    private int timesPlayerSpotted;
    private float chaseTime;
    private int shotsFired;
    private int scavengeCompleted;
    private int alarmsRaised;
    private int reinforcmentsSpawned;
    private int distractionsResponded;
    private int investigationsCompleted;
    private int waypointsReached;

    private string levelName;
    private float levelStartTime;
    private float levelElapsedTime;
    private DateTime sessionTimeStamp;
    private bool reportGenerated;

    public static AIEvaluator EnsureInstance()
    {
        if (instance != null)
            return instance;
        AIEvaluator existing = FindFirstObjectByType<AIEvaluator>();
        if (existing != null)
        {
            instance = existing;
            return instance;
        }
        GameObject obj = new GameObject("AIEvaluator");
        instance = obj.AddComponent<AIEvaluator>();
        return instance;
    }
    private void Awake()
    {
        instance = this;
        levelName = SceneManager.GetActiveScene().name;
        levelStartTime = Time.time;
        sessionTimeStamp = DateTime.Now;
    }
    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }
    private void Update()
    {
        if (reportGenerated || Time.timeScale <= 0f)
            return;
        levelElapsedTime += Time.deltaTime;
    }
    public void RegisterGuard(EnemyBt bt, Blackboard blackboard)
    {
        if (blackboard == null || guardLookUp.ContainsKey(blackboard)) return;
        GuardTrackData data = new GuardTrackData(bt, blackboard);
        guards.Add(data);
        guardLookUp[blackboard] = data;
    }
    private GuardTrackData GetOrCreate(Blackboard blackboard)
    {
        if (!guardLookUp.TryGetValue(blackboard, out GuardTrackData data))
        {
            RegisterGuard(blackboard.GetComponent<EnemyBt>(), blackboard);
            guardLookUp.TryGetValue(blackboard, out data);
        }
        return data;
    }
    public void RecordTick(Blackboard blackboard, AIState newState, bool canSeePlayer, float deltaTime)
    {
        if (reportGenerated) return;
        GuardTrackData g = GetOrCreate(blackboard);
        if (g == null) return;

        if (newState == AIState.Chase)
        {
            chaseTime += deltaTime;
        }
        if (canSeePlayer && !g.currentlySeesPlayer)
        {
            g.currentlySeesPlayer = true;
            timesPlayerSpotted++;
            g.pendingSpotTime = Time.time;
        }
        else if (!canSeePlayer && g.currentlySeesPlayer)
        {
            g.currentlySeesPlayer = false;
            g.pendingSpotTime = -1f;
        }
        if (newState != g.currentState)
        {
            if ((newState == AIState.Chase || newState == AIState.Shoot) && g.pendingSpotTime >= 0f)
            {
                reactionTimes.Add(Mathf.Max(0f, Time.time - g.pendingSpotTime));
                g.pendingSpotTime = -1f;
            }
            g.currentState = newState;
        }
    }
    public void RecordShotFired(Blackboard blackboard)
    {

        shotsFired++;
    }
    public void RecordScavengeCompleted(Blackboard blackboard, int bulletsRefilled)
    {
        scavengeCompleted++;
    }
    public void RecordAlarmRaised(Blackboard blackboard)
    {
        alarmsRaised++;
    }
    public void RecordReinforcementSpawned(Blackboard blackboard)
    {
        reinforcmentsSpawned++;
    }
    public void RecordDistractionTriggered(Blackboard blackboard)
    {
        distractionsResponded++;
    }
    public void RecordInvestigationCompleted(Blackboard blackboard)
    {
        investigationsCompleted++;
    }
    public void RecordWaypointReached(Blackboard blackboard)
    {
        waypointsReached++;
    }

    public void GenerateReport(string outcome)
    {
        if (reportGenerated) return;
        reportGenerated = true;

        float duration = Mathf.Max(levelElapsedTime, Time.time - levelStartTime, 0.01f);
        float avgReactionTime = 0f;
        if (reactionTimes.Count > 0)
        {
            float sum = 0f;
            foreach (float r in reactionTimes) sum += r;
            avgReactionTime = sum / reactionTimes.Count;
        }
        float score = 0f;
        score += Mathf.Clamp01(timesPlayerSpotted / 2f) * 10f;
        score += (reactionTimes.Count > 0 ? Mathf.Clamp01(1f - avgReactionTime / 2f) : 0.5f) * 10f;
        score += Mathf.Clamp01(chaseTime / Mathf.Max(duration * 0.2f, 1f)) * 10f;
        score += Mathf.Clamp01(shotsFired / 1f) * 10f;
        score += Mathf.Clamp01(scavengeCompleted / 1f) * 10f;
        score += Mathf.Clamp01(alarmsRaised / 1f) * 10f;
        score += Mathf.Clamp01(reinforcmentsSpawned / 2f) * 10f;
        score += Mathf.Clamp01(distractionsResponded / 1f) * 10f;
        score += Mathf.Clamp01(investigationsCompleted / 1f) * 10f;
        score += Mathf.Clamp01(waypointsReached / 3f) * 10f;

        bool aiWon = string.Equals(outcome, "LOSE", StringComparison.OrdinalIgnoreCase);

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("ENEMY UI EVALUATION");
        sb.AppendLine($"Level:{levelName}");
        sb.AppendLine($"outcome :{outcome}(AI{(aiWon ? "victory" : "Defeat")})");
        sb.AppendLine($"1)Times players spotted:{timesPlayerSpotted}");
        sb.AppendLine($"2) avg reaction time:{(reactionTimes.Count > 0 ? $"{avgReactionTime:F3} s" : "N/A")}");
        sb.AppendLine($"3)Times spent chasing:{chaseTime:F2} s");
        sb.AppendLine($"4)Shots fired:{shotsFired}");
        sb.AppendLine($"5)scavenge refills completed:{scavengeCompleted}");
        sb.AppendLine($"6)alarms raised:{alarmsRaised}");
        sb.AppendLine($"7)reinforcements spawned:{reinforcmentsSpawned}");
        sb.AppendLine($"8)distraction responded to:{distractionsResponded}");
        sb.AppendLine($"9)investigation Completed:{investigationsCompleted}");
        sb.AppendLine($"10)waypoint reached:{waypointsReached}");
        WriteReportToFile(sb.ToString());
    }
    private void WriteReportToFile(string content)
    {
        string folderPath;
#if UNITY_EDITOR
        {
            DirectoryInfo projectRoot = Directory.GetParent(Application.dataPath);
            folderPath = projectRoot != null
            ? Path.Combine(projectRoot.FullName, reportFolderName)
            : Path.Combine(Application.persistentDataPath, reportFolderName);
        }
#else
    folderPath=Path.Combine(Application.persistentDataPath,reportFolderName);
#endif
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        string safeName = levelName;
        foreach (char c in Path.GetInvalidFileNameChars())
            safeName = safeName.Replace(c, '_');
        safeName = safeName.Replace(' ', '_');

        string filePath = Path.Combine(folderPath, $"AI_EVALUATION_REPORT.txt");
        try
        {
            File.WriteAllText(filePath, content, Encoding.UTF8);
            if (logReportPath)
            {
                Debug.Log("report created");
            }
        }
        catch (Exception ex)
        {
            Debug.Log("report not created");
        }
    }
}