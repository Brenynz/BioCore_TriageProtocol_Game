using UnityEngine;

public class BacteriaEnemy : MonoBehaviour
{
    public float speed = 3.5f;

    void Update()
    {
        // Se mueve continuamente hacia la izquierda rumbo al jugador
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        // Si cruza toda la pantalla a la izquierda, se destruye
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}
