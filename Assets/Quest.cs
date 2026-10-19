using UnityEngine;

public enum QuestState
{
    NotStated,
    InPrgress,
    ReedyToComplete,
    Completed,

}
[System.Serializable]

public class Quest
{
    public string questName = "아이템 수집";
    public string targetltemName = "사과";
    public int targetQmount = 3;

    [HideInInspector] public int currentAmount;
    [HideInInspector] public QuestState state = QuestState.NotStated;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
