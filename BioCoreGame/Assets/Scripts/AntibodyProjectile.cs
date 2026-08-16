using UnityEngine;

public class AntibodyProjectile : MonoBehaviour
{
    public float speed = 12f;

    void Update()
    {
        // Se mueve en línea recta hacia la derecha
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        // Si sale de la pantalla, se destruye para no gastar memoria
        if (transform.position.x > 15f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Si choca con una bacteria enemiga
        if (collision.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject); // Destruye al enemigo
            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.SumarBaja(); // Suma al contador de victoria
            }
            Destroy(gameObject); // Destruye la bala
        }
    }
}
