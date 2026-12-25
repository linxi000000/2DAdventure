using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerStatBar : MonoBehaviour
{
    public Image healthImage;
    public Image healthDelayImage;
    public Image powerImage;
    private void Update()
    {
        if (healthDelayImage.fillAmount > healthImage.fillAmount)
        {
            healthDelayImage.fillAmount -= Time.deltaTime;
        }

        if (healthDelayImage.fillAmount < healthImage.fillAmount && Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            healthImage.fillAmount -= Time.deltaTime;
        }
    }
    /// <summary>   
    /// 接受的血量百分比
    /// </summary>
    /// <param name="persentage">百分比: Current/Max</param>
    public void OnHealthChange(float persentage)
    {
        healthImage.fillAmount = persentage;
    }


    public void OnPowerChange(float persentage)
    {
        powerImage.fillAmount = persentage;
    }
}
