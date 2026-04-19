using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class Quests
{
    public string questID;
    public string questDescription;
    public int currentAmount;
    public int targetAmount;
    public bool isActive;
    public bool isComplete;

    public Quests(string id, string description, int target)
    {
        questID = id;
        questDescription = description;
        targetAmount = target;
        currentAmount = 0;
        isActive = false;
        isComplete = false;
    }
}

public class QuestManager : MonoBehaviour
{
    public GameObject questPanel;
    public TMP_Text questPanelText;

    List<Quests> quests = new List<Quests>();

    public void UpdateQuestUI(string questDescription)
    {
        questPanelText.text = questDescription;
        questPanel.SetActive(true);
    }
}