using UnityEngine;
using UnityEngine.UI;

public class DecisionManager : MonoBehaviour
{
    [SerializeField] private Button choice1Btn;
    [SerializeField] private Button choice2Btn;

    [SerializeField] private Button continueBtn;

    private DialogueManager dialogueManager;
    private PlayerStats stats;

    private void Start()
    {
        stats = GetComponent<PlayerStats>();
        dialogueManager = GetComponent<DialogueManager>();

        // click on choice btn
        choice1Btn.onClick.AddListener(() => Decide(dialogueManager.IsFirstChoiceNobel(), 1));
        choice2Btn.onClick.AddListener(() => Decide(!dialogueManager.IsFirstChoiceNobel(), 2));

        // click on continue btn
        continueBtn.onClick.AddListener(() => ContinueEncounter());
    }

    private void ToggleVisibility(bool toggle)
    {
        if (toggle)
        {
            continueBtn.gameObject.SetActive(false);
            choice1Btn.gameObject.SetActive(true);
            choice2Btn.gameObject.SetActive(true);
        }
        else
        {
            continueBtn.gameObject.SetActive(true);
            choice1Btn.gameObject.SetActive(false);
            choice2Btn.gameObject.SetActive(false);
        }
    }


    public void ContinueEncounter()
    {
        // activate choice btn,
        // deactivate create btn

        ToggleVisibility(true);

        dialogueManager.CreateDialogue();
    }

    public void Decide(bool isNobel, int choiceIndex)
    {
        // activate create btn, 
        // deactivate choice btns

        ToggleVisibility(false);

        dialogueManager.CreateResult(choiceIndex);


        if (isNobel)
        {
            stats.AddNoble(.25f);
        }
        else
        {
            stats.AddJustice(.25f);
        }


    }
}
