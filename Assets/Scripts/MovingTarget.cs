using UnityEngine;

public class MovingTarget : TargetBase
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float moveRange = 2.5f;

    private Vector3 startPosition;
    private float elapsedTime;

    protected override void SetupStats()
    {
        ConfigureStats(1, 25, Color.cyan);
        startPosition = transform.position;
        elapsedTime = Random.Range(0f, 6f);
    }

    public override void MoveTarget(float deltaTime)
    {
        elapsedTime += deltaTime * moveSpeed;
        float offsetX = Mathf.Sin(elapsedTime) * moveRange;
        transform.position = new Vector3(startPosition.x + offsetX, startPosition.y, startPosition.z);
    }

    public override int GetScoreReward()
    {
        return BasePoints + 5;
    }
}