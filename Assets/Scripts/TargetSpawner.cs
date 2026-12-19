using System;
using System.Collections.Generic;
using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [SerializeField] private float spawnInterval = 1.1f;
    [SerializeField] private float bonusOrbInterval = 6f;
    [SerializeField] private int maxActiveTargets = 6;
    [SerializeField] private float minX = -4.5f;
    [SerializeField] private float maxX = 4.5f;
    [SerializeField] private float minY = -1.5f;
    [SerializeField] private float maxY = 3.5f;

    private List<TargetBase> activeTargets = new List<TargetBase>();
    private List<BonusOrb> activeOrbs = new List<BonusOrb>();
    private Action<int> onTargetDestroyedCallback;
    private Action<float> onBonusCollectedCallback;
    private float spawnTimer;
    private float orbTimer;

    public void Configure(Action<int> onTargetDestroyed, Action<float> onBonusCollected)
    {
        onTargetDestroyedCallback = onTargetDestroyed;
        onBonusCollectedCallback = onBonusCollected;
    }

    public void ResetSpawner()
    {
        ClearAll();
        spawnTimer = 0f;
        orbTimer = 0f;

        for (int i = 0; i < 3; i++)
        {
            SpawnRandomTarget();
        }
    }

    public void UpdateSpawner(float deltaTime)
    {
        spawnTimer += deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            if (activeTargets.Count < maxActiveTargets)
            {
                SpawnRandomTarget();
            }
        }

        orbTimer += deltaTime;
        if (orbTimer >= bonusOrbInterval)
        {
            orbTimer = 0f;
            SpawnBonusOrb();
        }

        for (int i = activeTargets.Count - 1; i >= 0; i--)
        {
            if (activeTargets[i] == null)
            {
                activeTargets.RemoveAt(i);
                continue;
            }

            activeTargets[i].MoveTarget(deltaTime);
        }
    }

    private void SpawnRandomTarget()
    {
        int typeIndex = UnityEngine.Random.Range(0, 3);
        GameObject targetObject;
        TargetBase targetScript;

        if (typeIndex == 0)
        {
            targetObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            targetObject.name = "NormalTarget";
            targetScript = targetObject.AddComponent<NormalTarget>();
        }
        else if (typeIndex == 1)
        {
            targetObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            targetObject.name = "MovingTarget";
            targetScript = targetObject.AddComponent<MovingTarget>();
        }
        else
        {
            targetObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            targetObject.name = "ArmoredTarget";
            targetScript = targetObject.AddComponent<ArmoredTarget>();
        }

        targetObject.transform.position = GetRandomSpawnPosition();
        targetScript.Initialize(HandleTargetRemoved);
        activeTargets.Add(targetScript);
    }

    private void SpawnBonusOrb()
    {
        GameObject orbObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        orbObject.name = "BonusOrb";
        orbObject.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
        orbObject.transform.position = GetRandomSpawnPosition();

        BonusOrb orb = orbObject.AddComponent<BonusOrb>();
        orb.Initialize(HandleOrbFinished);
        activeOrbs.Add(orb);
    }

    private Vector3 GetRandomSpawnPosition()
    {
        float x = UnityEngine.Random.Range(minX, maxX);
        float y = UnityEngine.Random.Range(minY, maxY);
        return new Vector3(x, y, 0f);
    }

    private void HandleTargetRemoved(TargetBase target, int scoreReward)
    {
        activeTargets.Remove(target);
        onTargetDestroyedCallback?.Invoke(scoreReward);
    }

    private void HandleOrbFinished(BonusOrb orb, float bonusSeconds)
    {
        activeOrbs.Remove(orb);
        if (bonusSeconds > 0f)
        {
            onBonusCollectedCallback?.Invoke(bonusSeconds);
        }
    }

    public void ClearAll()
    {
        for (int i = 0; i < activeTargets.Count; i++)
        {
            if (activeTargets[i] != null)
            {
                Destroy(activeTargets[i].gameObject);
            }
        }
        activeTargets.Clear();

        for (int i = 0; i < activeOrbs.Count; i++)
        {
            if (activeOrbs[i] != null)
            {
                Destroy(activeOrbs[i].gameObject);
            }
        }
        activeOrbs.Clear();
    }
}