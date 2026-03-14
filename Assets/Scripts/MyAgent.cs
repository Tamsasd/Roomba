using System.Collections;
using System.Collections.Generic;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class MyAgent : Agent
{
    public float moveSpeed = 2f;
    public float turnSpeed = 120f;
    float lastCleaned = 0; //legutóbbi actionnél hány százalék volt kitakarítva

    public Floor floor;

    Rigidbody rb;

    float boundMax = 5.127094f / 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void OnEpisodeBegin()
    {
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = Vector3.zero;

        rb.transform.localPosition = new Vector3(Random.Range(-1, -1.7f), 0.045f, Random.Range(-2.4f, 0.4f)); //train
        //rb.transform.localPosition = new Vector3(Random.Range(-2.4f, 2.4f), 0.045f, Random.Range(-2.4f, 2.4f)); //pretrain
        rb.transform.localRotation = Quaternion.Euler(0f, Random.Range(0, 360), 0);

        floor.ResetAllTilesToDirty();

        lastCleaned = 0;
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // pozíció
        sensor.AddObservation(transform.localPosition.x / boundMax);
        sensor.AddObservation(transform.localPosition.z / boundMax);

        float yawRad = transform.eulerAngles.y * Mathf.Deg2Rad;
        sensor.AddObservation(Mathf.Sin(yawRad));
        sensor.AddObservation(Mathf.Cos(yawRad));

        // hány százalék tiszta
        sensor.AddObservation(floor.GetCleanPercentage());

        // sebesség
        sensor.AddObservation(rb.linearVelocity.x);
        sensor.AddObservation(rb.linearVelocity.z);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        // mozgás
        float moveInput = Mathf.Clamp(actions.ContinuousActions[0], -1, 1);
        float turnInput = Mathf.Clamp(actions.ContinuousActions[1], -1, 1);

        rb.linearVelocity = transform.forward * (moveInput * moveSpeed);
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0, turnInput * turnSpeed * Time.fixedDeltaTime, 0));

        // pici motiváció hogy haladjon
        AddReward(-0.00005f);

        // jutalom a frissen kitakarított csempékért
        float currentlyCleaned = floor.GetCleanPercentage();
        float delta = currentlyCleaned - lastCleaned;
        if (delta > 0f)
        {
            AddReward(delta * 5f);
        }
        lastCleaned = currentlyCleaned;

        // Teljesen kitakarított gigawin
        if (currentlyCleaned > 0.8f)
        {
            AddReward(0.5f);
            EndEpisode();
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Prop"))
        {
            // ütközéskor pici bünti
            AddReward(-0.0005f);
        }
    }


    public override void Heuristic(in ActionBuffers actions)
    {
        var c = actions.ContinuousActions;
        c[0] = Input.GetAxis("Vertical");
        c[1] = Input.GetAxis("Horizontal");
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("DirtyTile"))
        {
            collision.gameObject.GetComponent<Tile>().SetClean();
        }
    }
}