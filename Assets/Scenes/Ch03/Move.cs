using UnityEngine;

public class Move : MonoBehaviour
{
    private Vector3[] positions;
    [SerializeField] private float speed;

    private int currentIndex = 0;
    private bool isFinished = false;

    void Awake()
    {
        positions = new Vector3[]
        {
            new Vector3(-2, -3, 0),
            new Vector3(-2, 2, 0),
            new Vector3(-2, -3, 0)
        };
    }

    void Update()
    {
        if (isFinished) return;

        Vector3 target = positions[currentIndex];
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) <= 0.01f)
        {
            ++currentIndex;
            if (currentIndex >= positions.Length) isFinished = true;
        }
    }
}
