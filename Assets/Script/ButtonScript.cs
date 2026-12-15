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
        gauge.ModifierSatisfaction(addedAmount);
    }
    
    
    
    





}
