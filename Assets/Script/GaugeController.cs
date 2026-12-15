using System;
using UnityEngine;
using UnityEngine.UI;
public class GaugeController : MonoBehaviour
{
    [SerializeField] private Image fillingGauge;
    
    [SerializeField] private float satisfactionMax = 100f;
    [SerializeField] private float speedMax = 5f;
    [SerializeField] private float satisfactionMin = 0;
    
    
    
    float currentSatisfaction;
    float targetSatisfaction;
    
    private bool isGameOver = false;

    private int Timer = 0;
    
    void Start()
    {
        currentSatisfaction = satisfactionMax * 0.50f;
        targetSatisfaction = currentSatisfaction / satisfactionMax;

        fillingGauge.fillAmount = targetSatisfaction;
        isGameOver = false;
    }

    void Update()
    {
        if (fillingGauge.fillAmount < 0.01f && !isGameOver)
        {
            isGameOver = true;
            GameManager.GameOver();
        }
        if(!Mathf.Approximately(fillingGauge.fillAmount, targetSatisfaction))
        {
            fillingGauge.fillAmount = Mathf.Lerp(fillingGauge.fillAmount, targetSatisfaction, Time.deltaTime * speedMax);
        }
        
    }

    void FixedUpdate()
    {
        
        
        
        
        
        
        
    }


    public void Gaugeminus()
    {
        if (Timer >= 150 )
        {
            ModifierSatisfaction(-5);
            Timer = 0;
        }
        else
        {
            Timer++;
        }
    }
    
    
    public void ModifierSatisfaction(float amount)
    {
        currentSatisfaction = Mathf.Clamp(currentSatisfaction + amount, 0f, satisfactionMax);
        targetSatisfaction = currentSatisfaction / satisfactionMax;
        Debug.Log(fillingGauge.fillAmount);
    }
    
    
    
    
    
}
