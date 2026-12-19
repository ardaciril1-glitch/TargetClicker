using System;
using UnityEngine;

public abstract class TargetBase : MonoBehaviour, IClickable
{
    [SerializeField] private int maxHealth = 1;
    [SerializeField] private int basePoints = 10;

    private int currentHealth;
    private Action<TargetBase, int> onRemovedCallback;

    public int CurrentHealth
    {
        get { return currentHealth; }
        protected set
        {
            if (value < 0)
            {
                currentHealth = 0;
            }
            else if (value > maxHealth)
            {
                currentHealth = maxHealth;
            }
            else
            {
                currentHealth = value;
            }
        }
    }

    protected int BasePoints
    {
        get { return basePoints; }
        set
        {
            basePoints = value < 0 ? 0 : value;
        }
    }

    public virtual void Initialize(Action<TargetBase, int> onRemoved)
    {
        onRemovedCallback = onRemoved;
        SetupStats();
        CurrentHealth = maxHealth;
    }

    protected void ConfigureStats(int healthValue, int pointsValue, Color color)
    {
        maxHealth = healthValue < 1 ? 1 : healthValue;
        BasePoints = pointsValue;
        SetColor(color);
    }

    protected void SetColor(Color color)
    {
        Renderer meshRenderer = GetComponent<Renderer>();
        if (meshRenderer != null)
        {
            meshRenderer.material.color = color;
        }
    }

    protected abstract void SetupStats();

    public abstract int GetScoreReward();

    public virtual void MoveTarget(float deltaTime)
    {
        transform.Rotate(0f, 30f * deltaTime, 0f);
    }

    public virtual void OnClicked()
    {
        CurrentHealth -= 1;

        if (CurrentHealth <= 0)
        {
            int reward = GetScoreReward();
            onRemovedCallback?.Invoke(this, reward);
            Destroy(gameObject);
        }
    }
}