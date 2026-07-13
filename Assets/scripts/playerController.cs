using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.UI;

public class playerController : MonoBehaviour
{
    private Rigidbody rb;
    private GameObject focalPoint;
    public GameObject Indicator;
    private float verticalInput;
    public float speed = 8f;
    public bool hasPowerup = false;
    private float strength = 20.0f; 

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
    }

    // Update is called once per frame
    void Update()
    {  //for front back movement
        verticalInput = Input.GetAxis("Vertical");
        rb.AddForce(focalPoint.transform.forward * speed * verticalInput);
        Indicator.transform.position = transform.position + new Vector3(0, -0.5f, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        //when we pick power
        if (other.CompareTag("Powerup"))
        {
            hasPowerup = true;
            Destroy(other.gameObject);
            StartCoroutine(PowerUpTimer());
            Indicator.gameObject.SetActive(true);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && hasPowerup)
        {
            Rigidbody enemyRigidBody = collision.gameObject.GetComponent<Rigidbody>();
            //to calculate opposite direction from player
            Vector3 awayFromPlayer = collision.gameObject.transform.position - transform.position;
            enemyRigidBody.AddForce(awayFromPlayer * strength , ForceMode.Impulse);
            //to check if collision is happening
            Debug.Log("Collided with " + collision.gameObject.name + "has powerup " + hasPowerup);
        }
    }

    //function for powerup countdown
    IEnumerator PowerUpTimer()
    {
        yield return new WaitForSeconds(5);
        hasPowerup = false;   
        Indicator.gameObject.SetActive(false);
    }
}
