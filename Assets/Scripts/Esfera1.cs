using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Esfera1 : MonoBehaviour
{
    public Rigidbody rb;
    public Vector2 movimiento;
    public float velocidad;
    private float movX;
    private float movY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        
    }

    // Update is called once per frame
    void Update()
    {
        
        
    }

    void OnMove(InputValue movi)
    {
        movimiento = movi.Get<Vector2>();
        movX = movimiento.x;
        movY = movimiento.y;

    }
    private void FixedUpdate()
    {
        Vector3 movimiento = new Vector3(movX, -0.5f, movY);
        rb.linearVelocity = movimiento * velocidad;

        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Muerte") || collision.gameObject.CompareTag("Enemigo"))
        {
            SceneManager.LoadScene("Nivel1");
        }
    }
}
