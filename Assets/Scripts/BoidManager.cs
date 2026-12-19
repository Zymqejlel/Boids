using UnityEngine;
using System.Collections.Generic;

public class BoidManager : MonoBehaviour
{
    public GameObject boidPrefab;
    public Transform boidRoot;

    public int boidCount = 80;
    public float perceptionRadius = 3f;
    public float separationRadius = 1.2f;

    public float separationWeight = 2f;
    public float alignmentWeight = 1.2f;
    public float cohesionWeight = 1f;
    public float boundsWeight = 1.5f;

    public Vector3 center = Vector3.zero;
    public float boundsRadius = 8f;

    public List<Boid> boids = new List<Boid>();

    void Start()
    {
        for (int i = 0; i < boidCount; i++)
        {
            Vector3 pos = new Vector3(
                Random.Range(-3f, 3f),
                Random.Range(2f, 5f),
                Random.Range(-3f, 3f)
            );

            GameObject go = Instantiate(boidPrefab, pos, Quaternion.identity, boidRoot);
            Boid b = go.GetComponent<Boid>();
            b.Init(this, pos);
            boids.Add(b);
        }
    }
}
