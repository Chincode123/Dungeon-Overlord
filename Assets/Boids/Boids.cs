using System;
using System.Xml;
using UnityEngine;
using UnityEngine.Analytics;
// heefowfjoewj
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

    Vector3 targetPosition = Vector3.zero;
    float targetPositionFactor;
    float targetPositionRange;

    /// <summary>Initialization method for the boid component-class</summary>
    /// <param name="movement">The inital movement vector of the boid</param>
    /// <param name="protectedRangeFactor">The percentage (value between 0.0 and 1.0) of the visual range where the boid should avoid other boids</param>
    /// <param name="group">The group that the boid aligns to</param>
    /// <param name="targetPositionRange">How close the boid has to be to its target position to stop targeting it</param>
    /// <returns>Self</returns>
    public Boid Initialize(Vector2 movement, float speed, float accelerationFactor, float visualRange, float centeringFactor, float alignmentFactor, float separationFactor, float protectedRangeFactor, float targetPositionFactor, float targetPositionRange, int group)
    {
        this.movement = movement;
        this.speed = speed;
        this.accelerationFactor = accelerationFactor;
        this.visualRange = visualRange;
        this.centeringFactor = centeringFactor;
        this.alignmentFactor = alignmentFactor;
        this.separationFactor = separationFactor;
        protectedRange = protectedRangeFactor * visualRange;
        this.targetPositionFactor = targetPositionFactor;
        this.targetPositionRange = targetPositionRange;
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
            Vector3 averagePositonVector = ((positionSum / numberOfNeighbours) - transform.position) * centeringFactor;
            movement += averagePositonVector;

            if (targetPosition != Vector3.zero)
            {
                Vector3 targetPositionVector = (targetPosition - transform.position) * targetPositionFactor;
                movement += targetPositionVector;

                if ((transform.position - targetPosition).magnitude < targetPositionRange)
                {
                    targetPosition = Vector3.zero;
                    foreach (RaycastHit2D boidObject in Physics2D.CircleCastAll(transform.position, visualRange, Vector2.zero, 0))
                    {
                        Boid neighbour = boidObject.transform.GetComponent<Boid>();
                        if (neighbour == null) continue;

                        if (neighbour.GetGroup() == this.GetGroup())
                            neighbour.SetTargetPosition(Vector3.zero);
                    }
                }
            }

            // alignment
            Vector3 alignmentVector = ((movementSum / numberOfNeighbours) - movement) * alignmentFactor;
            movement += alignmentVector;

            // separation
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

    public void SetTargetPosition(Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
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

        // target position
        Gizmos.color = Color.white;
        Gizmos.DrawSphere(targetPosition, 1);
    }
}