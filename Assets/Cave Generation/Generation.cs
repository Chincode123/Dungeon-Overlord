using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Generation : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}

public class CaveGeneration
{
    System.Random random = new();

    void GenerateCave()
    {

    }

    HashSet<Vector2> RandomWalk(Vector2 initialDirection, float turnChance, int step)
    {
        HashSet<Vector2> positions = new();
        Vector2 position = new();
        Vector2 direction = initialDirection;

        while (!positions.Contains(position))
        {
            for (int i = 0; i < step; i++)
            {
                positions.Add(position);
                position += direction;
            }

            if (turnChance >= random.NextDouble())
            {
                if (random.NextDouble() > 0.5)
                {
                    direction.x = direction.y;
                    direction.y = direction.x;
                }
                else
                {
                    direction.x = -direction.y;
                    direction.y = -direction.x;
                }
            }
        }

        return positions;
    }
}