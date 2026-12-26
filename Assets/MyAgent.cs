using System.Collections;
using System.Collections.Generic;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class MyAgent : Agent
{
    [Header("Movement Settings")]
    public float speed = 8f;              // Agent movement speed
    private float boundXLeft = -20f;      // Floor width = 50 units
    private float boundXRight = 20f;

    [Header("Spawn Settings")]
    public GameObject spawner;            // Spawner parent for bullets
    private Vector3 startingPosition = new Vector3(0f, 1f, 0f);

    private enum ACTIONS { LEFT = 0, NOTHING = 1, RIGHT = 2 }

    public override void OnEpisodeBegin()
    {
        // Reset agent position
        transform.localPosition = startingPosition;

        // Destroy all remaining balls
        foreach (Transform child in spawner.transform)
        {
            if (child.CompareTag("Ball"))
                Destroy(child.gameObject);
        }
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Optional: add agent X position
        sensor.AddObservation(transform.localPosition.x);
        // All bullet observations are handled by Ray Perception sensors in Inspector
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var discreteActions = actionsOut.DiscreteActions;
        float horizontal = Input.GetAxisRaw("Horizontal");

        if (horizontal < 0)
            discreteActions[0] = (int)ACTIONS.LEFT;
        else if (horizontal > 0)
            discreteActions[0] = (int)ACTIONS.RIGHT;
        else
            discreteActions[0] = (int)ACTIONS.NOTHING;
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        int action = actions.DiscreteActions[0];

        switch (action)
        {
            case (int)ACTIONS.LEFT:
                if (transform.localPosition.x > boundXLeft)
                    transform.Translate(Vector3.left * speed * Time.deltaTime);
                break;

            case (int)ACTIONS.RIGHT:
                if (transform.localPosition.x < boundXRight)
                    transform.Translate(Vector3.right * speed * Time.deltaTime);
                break;

            case (int)ACTIONS.NOTHING:
                break;
        }

        // Reward for surviving each step
        AddReward(0.05f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            // Negative reward for hitting a bullet
            AddReward(-1f);

            // Destroy all remaining bullets
            foreach (Transform child in spawner.transform)
            {
                if (child.CompareTag("Ball"))
                    Destroy(child.gameObject);
            }

            // End episode
            EndEpisode();
        }
    }
}
