
using UnityEngine;
using UnityEngine.UI;
using Random = System.Random;

public class GaugeController : MonoBehaviour
{
    public int gaugeChosen = 0;
    
    public Image[] fillingGauge = { fillingGauge1, fillingGauge2, fillingGauge3 };
    public static Image fillingGauge1;
    public static Image fillingGauge2;
    public static Image fillingGauge3;
    
    [SerializeField] private float satisfactionMax = 100f;
    [SerializeField] private float speedMax = 5f;
    [SerializeField] private float satisfactionMin = 0;
    
    
    
    float currentSatisfaction;
    float targetFill;
    
    private bool isGameOver = false;

    private int Timer = 0;

    
    void Start()
    {
        for (int a = 0; a == 3; a++)
        {
            currentSatisfaction = satisfactionMax * 1.0f;
            targetFill = currentSatisfaction / satisfactionMax;

            fillingGauge[a].fillAmount = targetFill;
            isGameOver = false;
            
        }
    }

    void Update()
    {
        for (int i = 0; i == 3; i++)
        {
            if (fillingGauge[i].fillAmount < 0.01f && !isGameOver)
            {
                isGameOver = true;
                GameManager.GameOver();
            }
            if(!Mathf.Approximately(fillingGauge[i].fillAmount, targetFill))
            {
                fillingGauge[i].fillAmount = Mathf.Lerp(fillingGauge[i].fillAmount, targetFill, Time.deltaTime * speedMax);
            }
        }
    }

    void FixedUpdate()
    {
        Gaugeminus();
    }
    
    public void Gaugeminus()
    {
        if (Timer >= 200 )
        {
            gaugeChosen = UnityEngine.Random.Range(0, 3);
            ModifierSatisfaction(-50);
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
        targetFill = currentSatisfaction / satisfactionMax ;
        fillingGauge[gaugeChosen].fillAmount = targetFill;
    }
    
    
    
    
    
}
