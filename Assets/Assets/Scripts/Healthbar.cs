using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Healthbar : MonoBehaviour
{
    public Health playerHealth;
    public Image Totalhealthbar;
     public Image CurrentHealthbar; 
    private void Start()
    {
        Totalhealthbar.fillAmount = playerHealth.currentHealth/6f;
        
    }
    private void Update()
    {
        CurrentHealthbar.fillAmount = playerHealth.currentHealth/6f;
    }
}
