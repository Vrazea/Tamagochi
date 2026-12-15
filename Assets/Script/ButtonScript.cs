using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ButtonScript : MonoBehaviour
{
    [SerializeField] private Button eatButton;
    [SerializeField] private Button sleepButton;
    [SerializeField] private Button washButton;
    public GaugeController gauge;
    [SerializeField] private int addedAmount;
    
    void Start()
    {
        eatButton.interactable = true;
        sleepButton.interactable = true;
        washButton.interactable = true;
        
    } 
    public void OnEatButton()
    {
        gauge.gaugeChosen = 0;
        gauge.ModifierSatisfaction(addedAmount);
    }

    public void OnSleepButton()
    {
        gauge.gaugeChosen = 1;
        gauge.ModifierSatisfaction(addedAmount);
        
    }

    public void OnWashButton()
    {
        gauge.gaugeChosen = 2;
        gauge.ModifierSatisfaction(addedAmount);
        
    }








}
