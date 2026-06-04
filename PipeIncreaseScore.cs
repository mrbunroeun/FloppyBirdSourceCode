using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeIncreaseScore : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Checks if the object passing through the trigger has the "Player" tag
        if (collision.gameObject.CompareTag("Player"))
        {
            // Calls the public method from our Score singleton to add a point
            Score.instance.UpdateScore();
        }
    }
}   