using UnityEngine;

class Boid
{
    Vector2 position;
    Vector2 movement;

    float centeringFactor;
    float alignmentFactor;
    float separationFactor;

    float visualRange;
    float protectedRange;

    int group;

    public Boid(Vector2 position, Vector2 movement, float visualRange, float centeringFactor, float alignmentFactor, float separationFactor, float protectedRangeFactor, int group)
    {
        this.position = position;
        this.movement = movement;
        this.visualRange = visualRange;
        this.centeringFactor = centeringFactor;
        this.alignmentFactor = alignmentFactor;
        this.separationFactor = separationFactor;
        protectedRange = protectedRangeFactor * visualRange;
        this.group = group;
    }

    public Vector2 CalculateMovementVector(Vector2 position)
    {
        this.position = position;
        
        int numberOfNeighbours = 0;
        Vector2 positionSum = new();
        Vector2 movementSum = new();
        Vector2 deltaClose = new();

        foreach (RaycastHit2D boidObject in Physics2D.CircleCastAll(position, visualRange, Vector2.zero))
        {
            Boid neighbour = boidObject.transform.GetComponent<Boid>();
            if (neighbour == null) continue;

            if ((neighbour.position - position).magnitude < protectedRange)
                deltaClose += position - neighbour.GetPoisition();

            if (neighbour.GetGroup() != group) continue;

            positionSum += neighbour.GetPoisition();
            movementSum += neighbour.GetMovementVector();
            numberOfNeighbours++;
        }

        if (numberOfNeighbours > 0)
        {
            movement += ((positionSum / numberOfNeighbours) - position) * centeringFactor;
            movement += ((movementSum / numberOfNeighbours) - movement) * alignmentFactor;
            movement += deltaClose * separationFactor;
        }

        return movement;
    }

    public Vector2 GetPoisition()
    {
        return position;
    }

    public Vector2 GetMovementVector()
    {
        return movement;
    }

    public int GetGroup()
    {
        return group;
    }
}