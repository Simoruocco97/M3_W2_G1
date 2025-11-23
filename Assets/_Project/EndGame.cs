using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndGame : MonoBehaviour
{
    private bool P1Check = false;
    private bool P2Check = false;



    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.name == "Player") P1Check = true;

        if (other.name == "Player2") P2Check = true;

        if (P1Check && P2Check) Debug.Log("Livello completato");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.name == "Player") P1Check = false;

        if (other.name == "Player2") P2Check = false;
    }
}
