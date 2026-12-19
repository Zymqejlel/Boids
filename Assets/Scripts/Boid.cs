using UnityEngine;

public class Boid : MonoBehaviour
{
    public Vector3 velocity;
    public float maxSpeed = 4f;
    public float minSpeed = 2f;

    private BoidManager manager;

    public void Init(BoidManager m, Vector3 startPos)
    {
        manager = m;
        transform.position = startPos;

        velocity = Random.insideUnitSphere * maxSpeed;
        velocity.y = Mathf.Abs(velocity.y) * 0.5f + 1f;
    }

    void Update()
    {
        if (manager == null) return;

        Vector3 separation = Vector3.zero;
        Vector3 alignment = Vector3.zero;
        Vector3 cohesion = Vector3.zero;
        int neighbors = 0;

        foreach (Boid other in manager.boids)
        {
            if (other == this) continue;

            float dist = Vector3.Distance(transform.position, other.transform.position);

            if (dist < manager.perceptionRadius)
            {
                neighbors++;

                // 凝聚：朝邻居平均位置
                cohesion += other.transform.position;

                // 对齐：邻居速度
                alignment += other.velocity;

                // 分离：越近排斥越强
                if (dist > 0.001f && dist < manager.separationRadius)
                {
                    separation += (transform.position - other.transform.position) / dist;
                }
            }
        }

        if (neighbors > 0)
        {
            cohesion /= neighbors;
            cohesion = (cohesion - transform.position).normalized;

            alignment /= neighbors;
            alignment = alignment.normalized;
        }

        // 边界：往场景中心拉
        Vector3 toCenter = manager.center - transform.position;
        if (toCenter.magnitude > manager.boundsRadius)
        {
            toCenter = toCenter.normalized;
        }
        else
        {
            toCenter = Vector3.zero;
        }

        // 合成加速度
        Vector3 acceleration = Vector3.zero;
        acceleration += separation * manager.separationWeight;
        acceleration += alignment * manager.alignmentWeight;
        acceleration += cohesion * manager.cohesionWeight;
        acceleration += toCenter * manager.boundsWeight;

        velocity += acceleration * Time.deltaTime;

        // 限制速度
        if (velocity.magnitude > maxSpeed)
        {
            velocity = velocity.normalized * maxSpeed;
        }
        else if (velocity.magnitude < minSpeed)
        {
            velocity = velocity.normalized * minSpeed;
        }

        transform.position += velocity * Time.deltaTime;

        // 让小球朝向移动方向
        if (velocity.magnitude > 0.01f)
        {
            transform.forward = velocity.normalized;
        }
    }
}
