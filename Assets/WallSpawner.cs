using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallSpawner : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform frontSpawner;
    public Transform backSpawner;
    public Transform spawnerParent;   // assign this to Agent's spawner field

    public int spawnTime = 120;
    public float wallWidth = 50f;     // match your wall scale.x
    public float shootForce = 15f;

    private int counter = 0;

    void FixedUpdate()
    {
        counter++;

        if (counter > spawnTime)
        {
            // choose front or back
            Transform spawner = (Random.value < 0.5f) ? frontSpawner : backSpawner;

            // random spawn along wall width
            float randomX = Random.Range(-wallWidth / 2f, wallWidth / 2f);

            // final spawn position
            Vector3 spawnPos = spawner.position;
            spawnPos.x += randomX;

            // create bullet
            GameObject bullet = Instantiate(bulletPrefab, spawnPos, spawner.rotation, spawnerParent);

            // push bullet
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            rb.velocity = spawner.forward * shootForce;
            rb.freezeRotation = true;

            // destroy after 3 seconds
            Destroy(bullet, 3);

            counter = 0;
        }
    }
}
