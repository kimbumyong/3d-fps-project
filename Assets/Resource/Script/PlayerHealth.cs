using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Stats")]
    public float maxHp = 200f;
    public float hp;

    [Header("UI References")]
    public Image hpFill;
    public Text hpText;

    private void Awake()
    {
        Mathf.Clamp(hp <= 0 ? maxHp : hp, 0, maxHp);
        UpdateUI();
    }

    public void TakeDamage(float amount)
    {
        hp = Mathf.Clamp(hp - amount, 0, maxHp);
        UpdateUI();

        if (hp <= 0) Die();
    }

    public void Heal(float amount)
    {
        if (amount <= 0) return;
        hp = Mathf.Clamp(hp + amount, 0, maxHp);
        UpdateUI();
    }

    void UpdateUI()
    {
        if (hpFill != null)
        {
            float percent = hp / maxHp;
            hpFill.fillAmount = percent;
        }

        if (hpText != null)
        {
            hpText.text = $"{hp:0} / {maxHp:0}";
        }
    }

    void Die()
    {
        Debug.Log("Palyer Dead");
    }
}
