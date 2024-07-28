using System;
using UnityEngine;
using UnityEngine.Analytics;

public class Boid : MonoBehaviour
{
    Vector3 movement;
    float speed;
    float accelerationFactor;

    float centeringFactor;
    float alignmentFactor;
    float separationFactor;

    float visualRange;
    float protectedRange;

    int group;

    /// <summary>Initialization method for the boid component-class</summary>
    /// <param name="movement">The inital movement vector of the boid</param>
    /// <param name="protectedRangeFactor">The percentage (value between 0.0 and 1.0) of the visual range where the boid should avoid other boids</param>
    /// <param name="group">The group that the boid aligns to</param>
    /// <returns>Self</returns>
    public Boid Initialize(Vector2 movement, float speed, float accelerationFactor, float visualRange, float centeringFactor, float alignmentFactor, float separationFactor, float protectedRangeFactor, int group)
    {
        this.movement = movement;
        this.speed = speed;
        this.accelerationFactor = accelerationFactor;
        this.visualRange = visualRange;
        this.centeringFactor = centeringFactor;
        this.alignmentFactor = alignmentFactor;
        this.separationFactor = separationFactor;
        protectedRange = protectedRangeFactor * visualRange;
        this.group = group;

        return this;
    }

    public Vector3 CalculateMovementVector()
    {
        int numberOfNeighbours = 0;
        Vector3 positionSum = new();
        Vector3 movementSum = new();
        Vector3 deltaClose = new();


        foreach (RaycastHit2D boidObject in Physics2D.CircleCastAll(transform.position, visualRange, Vector2.zero, 0))
        {
            Boid neighbour = boidObject.transform.GetComponent<Boid>();
            if (neighbour == null) continue;


            if (neighbour.GetGroup() != group) {
                if ((neighbour.GetPoisition() - transform.position).magnitude < (protectedRange / 0.75f))
                    deltaClose += (transform.position - neighbour.GetPoisition()) * 0.25f;
                continue;
            }

            if ((neighbour.GetPoisition() - transform.position).magnitude < protectedRange)
                deltaClose += transform.position - neighbour.GetPoisition();
            positionSum += neighbour.GetPoisition();
            movementSum += neighbour.GetMovementVector();
            numberOfNeighbours++;
        }

        if (numberOfNeighbours > 0)
        {
            movement += ((positionSum / numberOfNeighbours) - transform.position) * centeringFactor;
            movement += ((movementSum / numberOfNeighbours) - movement) * alignmentFactor;
            movement += deltaClose * separationFactor;
        }

        if (movement.magnitude > speed)
            movement *= 1 - accelerationFactor;
        else
            movement *= 1 + accelerationFactor;

        return movement;
    }

    Vector3 GetPoisition()
    {
        return transform.position;
    }

    Vector3 GetMovementVector()
    {
        return movement;
    }

    int GetGroup()
    {
        return group;
    }

    void OnDrawGizmos()
    {
        // Movement vector
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + movement);

        // Visual range
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, visualRange);

        // Protected range
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, protectedRange);

        // Protected range other groups
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, protectedRange / 0.75f);
    }
}