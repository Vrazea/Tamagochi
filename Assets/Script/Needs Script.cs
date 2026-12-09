using UnityEngine;
using UnityEngine.PlayerLoop;

public class NeedsScript : MonoBehaviour
{
    [SerializeField] private GameObject needsText;
    

    void FixedUpdate()
    {
        float time = Time.fixedDeltaTime;

        if (time > 5)
        {
            int rando = Random.Range(1,3);
            if (rando == 1)
            {
                
            }else if (rando == 2)
            {
                
            }
            else
            {
                
            }
        }
    }

    void Start()
    {
        if (needsText.activeInHierarchy)
        {
            needsText.SetActive(false);
                
        }
        
        
        
        
        
    }
    
}
