using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private TMP_Text dialogueTMP;
    [SerializeField] private TMP_Text dialogueTMP2;

    [SerializeField] private TMP_Text choice1TMP;
    [SerializeField] private TMP_Text choice2TMP;

    [SerializeField] private TMP_Text resultTMP;

    [SerializeField] private TMP_Text titleTMP;

    [SerializeField] private Image encounterIMG;

    [SerializeField] private int level;

    [SerializeField] private List<Dialogue> dialogues = new List<Dialogue>();

    private void Start()
    {
        CreateDialogue();
    }

    public bool IsFirstChoiceNobel()
    {
        return dialogues[level].choice1IsNobel;
    }

    public void CreateResult(int index)
    {
        if (index == 1)
        {
            resultTMP.text = dialogues[level].result_1;
            return;
        }

        if (index == 2)
        {
            resultTMP.text = dialogues[level].result_2;
            return;
        }

        Debug.Log("ERROR: Wrong RESULT Index");
    }

    public void CreateDialogue()
    {
        // Reset result
        resultTMP.text = "";

        Dialogue currentDialogue = dialogues[level];

        // Icon
        encounterIMG.sprite = dialogues[level].encounterSprite;

        // title
        titleTMP.text = currentDialogue.title;

        // dialogue
        dialogueTMP.text = currentDialogue.dialogue_1;
        dialogueTMP2.text = currentDialogue.dialogue_2;

        // player choices
        choice1TMP.text = currentDialogue.choice_1;
        choice2TMP.text = currentDialogue.choice_2;

        // level up
        level++;
    }

}

[System.Serializable]
public class Dialogue
{
    public string title;

    [Header("Encounter")]
    public string dialogue_1;
    public string dialogue_2;
    public Sprite encounterSprite;

    [Header("Player Choices")]
    public string choice_1;
    public string choice_2;

    [Header("Result")]
    public string result_1;
    public string result_2;

    [Header("Stats")]
    public bool choice1IsNobel;

}


