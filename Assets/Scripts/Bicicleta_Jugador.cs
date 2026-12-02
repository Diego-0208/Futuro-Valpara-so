using UnityEngine;
public class Bicicleta_Jugador : MonoBehaviour
{
    public Bicicleta script;
    void OnTriggerEnter2D(Collider2D col)
    {   script.Lost();   }
}
