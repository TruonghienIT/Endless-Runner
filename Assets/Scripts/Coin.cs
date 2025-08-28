using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public float roatationSpeed = 200f;

    void Update()
    {
        transform.Rotate(0, roatationSpeed * Time.deltaTime, 0);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            GameManager.instance.scores++;
            Destroy(gameObject);
        }
        if (other.gameObject.tag == "RaoChan")
        {       
            Destroy(gameObject);
        }
    }
}
