using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;

public class BoidsTest : MonoBehaviour
{
    Boid boid;

    [SerializeField] Vector2 initialMovement = new();
    [SerializeField] float speed;
    [SerializeField] float accelerationFactor;
    [SerializeField] float visualRange = 0;
    [SerializeField] float centeringFactor = 0;
    [SerializeField] float alignmentFactor = 0;
    [SerializeField] float separationFactor = 0;
    [SerializeField] float protectedRangeFactor = 0;
    [SerializeField] float targetPostitionFactor = 0;
    [SerializeField] float targetPositionRange = 0;


    [SerializeField] int group = 1;

    void Start()
    {
        System.Random random = new();
        group = random.Next(0, group);
        boid = gameObject.AddComponent<Boid>().Initialize(
            (initialMovement == Vector2.zero) ? new Vector2(UnityEngine.Random.value, UnityEngine.Random.value) : initialMovement, 
            speed, 
            accelerationFactor, 
            visualRange, 
            centeringFactor, 
            alignmentFactor, 
            separationFactor, 
            protectedRangeFactor, 
            targetPostitionFactor, 
            targetPositionRange,
            group
            );
    }

    void Update()
    {
        Vector3 movement = boid.CalculateMovementVector();
        transform.Translate(movement * Time.deltaTime);

        if (Input.GetMouseButtonDown(1))
            boid.SetTargetPosition(Camera.main.ScreenToWorldPoint(Input.mousePosition) - new Vector3(0, 0, Camera.main.transform.position.z));
    }
}
