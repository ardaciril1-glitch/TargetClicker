using UnityEngine;

public class ArmoredTarget : TargetBase
{
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.4f;

    private Vector3 startPosition;
    private float elapsedTime;

    protected override void SetupStats()
    {
        ConfigureStats(2, 40, Color.red);
        startPosition = transform.position;
    }

    public override void MoveTarget(float deltaTime)
    {
        elapsedTime += deltaTime * bobSpeed;
        float offsetY = Mathf.Sin(elapsedTime) * bobHeight;
        transform.position = new Vector3(startPosition.x, startPosition.y + offsetY, startPosition.z);
        transform.Rotate(0f, 60f * deltaTime, 0f);
    }

    public override void OnClicked()
    {
        base.OnClicked();

        if (CurrentHealth == 1)
        {
            SetColor(Color.yellow);
        }
    }

    public override int GetScoreReward()
    {
        return BasePoints * 2;
    }
}