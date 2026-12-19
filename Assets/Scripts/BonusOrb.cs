using System;
using UnityEngine;

public class BonusOrb : MonoBehaviour, IClickable
{
    [SerializeField] private float bonusSeconds = 3f;
    [SerializeField] private float lifeTime = 4f;

    private Action<BonusOrb, float> onFinishedCallback;
    private float elapsedTime;
    private bool isCollected;

    public void Initialize(Action<BonusOrb, float> onFinished)
    {
        onFinishedCallback = onFinished;
        elapsedTime = 0f;
        isCollected = false;

        Renderer meshRenderer = GetComponent<Renderer>();
        if (meshRenderer != null)
        {
            meshRenderer.material.color = Color.magenta;
        }
    }

    private void Update()
    {
        transform.Rotate(45f * Time.deltaTime, 90f * Time.deltaTime, 0f);
        elapsedTime += Time.deltaTime;

        if (elapsedTime >= lifeTime && !isCollected)
        {
            isCollected = true;
            onFinishedCallback?.Invoke(this, 0f);
            Destroy(gameObject);
        }
    }

    public void OnClicked()
    {
        if (isCollected)
        {
            return;
        }

        isCollected = true;
        onFinishedCallback?.Invoke(this, bonusSeconds);
        Destroy(gameObject);
    }
}