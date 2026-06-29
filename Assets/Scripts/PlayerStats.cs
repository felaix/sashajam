using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private Image theEmperiorFillIMG;
    [SerializeField] private Image justiceFillIMG;

    [SerializeField] private TMP_Text theEmperiorAmountTMP;
    [SerializeField] private TMP_Text justiceAmountTMP;

    private float emperiorAmount;
    private float justiceAmount;

    private float emperiorMaxAmount;
    private float justiceMaxAmount;

    private void Start()
    {
        emperiorMaxAmount = theEmperiorFillIMG.fillAmount;
        justiceMaxAmount = justiceFillIMG.fillAmount;

        theEmperiorFillIMG.fillAmount = 0;
        justiceFillIMG.fillAmount = 0;
        emperiorAmount = 0;
        justiceAmount = 0;
    }

    public void AddNoble(float amount)
    {

        if (emperiorAmount >= emperiorMaxAmount) return;

        emperiorAmount += amount;
        theEmperiorFillIMG.fillAmount = emperiorAmount;
        theEmperiorAmountTMP.text = (emperiorAmount * 10f).ToString();
    }

    public void AddJustice(float amount)
    {

        if (justiceAmount >= justiceMaxAmount) return;

        justiceAmount += amount;
        justiceFillIMG.fillAmount = justiceAmount;
        justiceAmountTMP.text = (justiceAmount * 10f).ToString();
    }



}
