using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public GameObject antibodyPrefab;
    public Transform firePoint;

    void Update()
    {
        // 1. Control táctil para pantalla de celular Android
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector3 touchPos = Camera.main.ScreenToWorldPoint(touch.position);
            Vector3 targetPos = new Vector3(transform.position.x, touchPos.y, 0);
            transform.position = Vector3.Lerp(transform.position, targetPos, speed * Time.deltaTime);

            if (touch.phase == TouchPhase.Began)
            {
                Disparar();
            }
        }

        // 2. Control con mouse para probar en tu computadora
        if (Input.GetMouseButton(0))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3 targetPos = new Vector3(transform.position.x, mousePos.y, 0);
            transform.position = Vector3.Lerp(transform.position, targetPos, speed * Time.deltaTime);
        }

        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Space))
        {
            Disparar();
        }
    }

    void Disparar()
    {
        if (antibodyPrefab != null && firePoint != null)
        {
            Instantiate(antibodyPrefab, firePoint.position, Quaternion.identity);
        }
    }
}
