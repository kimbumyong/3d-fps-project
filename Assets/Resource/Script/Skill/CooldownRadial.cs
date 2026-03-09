using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CooldownRadial : MonoBehaviour
{
    public HealSkill skill;
    public Image radial;

    private void Update()
    {
        if (!skill || !radial) return;

        radial.fillAmount = skill.CoolDownRatio;

        radial.enabled = !skill.IsReady;    
    }
}
