using UnityEngine;

public class Skill_BombThrow : MonoBehaviour
{
    private Transform[] dots;
    [SerializeField] private int numberOfDots = 20;
    [SerializeField] private GameObject predictionDot;
    [SerializeField] private float spaceBetweenDots = .05f;
    public float swordGravity = 1f;
    public float currentThrowPower = 10f;

    [Header("Bomb Settings")]
    [SerializeField] private GameObject bombPrefab; // Prefab của bomb (PHẢI GÁN TRONG INSPECTOR)
    
    private Vector2 confirmedDirection;

    public void Awake()
    {
        dots = GenerateDots();
    }

    private Transform[] GenerateDots()
    {
        Transform[] newDots = new Transform[numberOfDots];

        for (int i = 0; i < numberOfDots; i++)
        {
            newDots[i] = Instantiate(predictionDot, transform.position, Quaternion.identity, transform).transform;
            newDots[i].gameObject.SetActive(false);
        }

        return newDots;
    }

    public void EnableDots(bool enable) // Bật/tắt hiệu ứng đường dẫn
    {
        if (dots == null) return;
        
        foreach (Transform t in dots)
        {
            if (t != null)
                t.gameObject.SetActive(enable);
        }
    }

    public void PredictTrajectory(Vector2 direction)
    {
        if (dots == null) return;
        
        for (int i = 0; i < dots.Length; i++)
        {
            dots[i].position = GetTrajectoryPoint(direction, i * spaceBetweenDots);
        }
    }

    private Vector2 GetTrajectoryPoint(Vector2 direction, float t)
    {
        float scaledThrowPower = currentThrowPower * 10;

        // Vận tốc ban đầu - tốc độ và hướng ném
        Vector2 initialVelocity = direction * scaledThrowPower;

        // Trọng lực kéo bomb xuống theo thời gian
        Vector2 gravityEffect = 0.5f * Physics2D.gravity * swordGravity * (t * t);

        // Tính toán vị trí dự đoán sau thời gian 't'
        Vector2 predictedPoint = (initialVelocity * t) + gravityEffect;

        Vector2 playerPosition = transform.root.position;

        return playerPosition + predictedPoint;
    }

    // THROW BOMB
    public void ConfirmTrajectory(Vector2 direction)
    {
        confirmedDirection = direction;
        Debug.Log("Trajectory confirmed with direction: " + direction);
    }

    public void ThrowBomb()
    {
        Vector3 spawnPosition = dots[1].position;
        GameObject newBomb = Instantiate(bombPrefab, spawnPosition, Quaternion.identity);
        newBomb.SetActive(true);
        Vector2 targetPosition = dots[dots.Length - 1].position;

        Rigidbody2D bombRb = newBomb.GetComponent<Rigidbody2D>();

        Vector2 throwVelocity = GetThrowVelocity();
        bombRb.linearVelocity = throwVelocity; 
        bombRb.gravityScale = swordGravity;

        Destroy(newBomb, 2f); 
    }

    private Vector2 GetThrowVelocity()
    {
        Vector2 velocity = confirmedDirection * (currentThrowPower * 10);
        Debug.Log($"Calculated velocity: {velocity} (direction: {confirmedDirection}, power: {currentThrowPower})");
        return velocity;
    }

}
