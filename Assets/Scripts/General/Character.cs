using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Character : MonoBehaviour
{
    [Header("事件监听")]
    public VoidEventSO newGameEvent;
    [Header("基本属性")]
    public float maxHealth;
    public float currentHealth;
    public float maxPower;
    public float currentPower;
    [Header("受伤无敌")]
    public float invulnerableDuration;
    public float invulnerableCounter;
    public bool invulnerable;
    public UnityEvent<Character> OnHealthChange;
    public UnityEvent<Character> OnPowerChange;

    public UnityEvent<Transform> OnTakeDamage;
    public UnityEvent OnDie;
   
    public void NewGame()
    {
        currentHealth = maxHealth;
        currentPower = maxPower;
        OnHealthChange?.Invoke(this);
        OnPowerChange?.Invoke(this);
        
    }


    public void Start()
    {
        currentHealth = maxHealth;
        currentPower = maxPower;
       
    }


    private void OnEnable()
    {
        newGameEvent.OnEventRaised += NewGame;
    }

    private void OnDisable()
    {
        newGameEvent.OnEventRaised -= NewGame;
    }


    private void Update()
    {
        if (invulnerable)
        {
            invulnerableCounter -= Time.deltaTime;
            if (invulnerableCounter <= 0)
            {
                invulnerable = false;
            }
        }

        //回血
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            DoSomething(); // 这里放你要执行的代码
            OnHealthChange?.Invoke(this);
        }

       
    }


    private void DoSomething()
    {
        if (currentPower == 0) return;
        Debug.Log("Q键被按下了！");
        // 例如：触发无敌、使用道具、放技能等
        if (currentHealth > 80)
        {
            currentHealth = 100;
        }else
        {
            currentHealth = currentHealth +20;
        }
        
        currentPower = currentPower - 10;
        OnPowerChange?.Invoke(this);
    }


    private void OnTriggerStay2D(Collider2D other)
    {
        if (currentHealth <= 0)
        {
            return;
        }

        if (other.CompareTag("Water"))
        {
            
                currentHealth = 0;
                OnHealthChange?.Invoke(this);
                OnDie?.Invoke();
            
            
        }
    }

    

    public void TakeDamage(Attack attacker)
    {
        if (invulnerable)
        {
            return;
        }
        if (currentHealth - attacker.damage > 0)
        {
            currentHealth -= attacker.damage;
            TriggerInvulnerable();
            //执行受伤
            OnTakeDamage?.Invoke(attacker.transform);
        }
        else
        {
            currentHealth = 0;
            //触发死亡
            OnDie?.Invoke();
        }

        
        OnHealthChange?.Invoke(this);
    }


    /// <summary>
    /// 触发受伤无敌
    /// </summary>
    private void TriggerInvulnerable()
    {
        if (!invulnerable)
        {
            invulnerable = true;
            invulnerableCounter = invulnerableDuration;
        }
    }
}
