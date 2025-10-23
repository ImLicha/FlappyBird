using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    
    public TMP_Text points;
    public int Points = 0;
    Rigidbody2D rb;
    InputAction jumpAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        jumpAction = InputSystem.actions.FindAction("Jump");
        points.text = Points.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (jumpAction.IsPressed()) rb.AddForceY(3f);

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Points++;
        Debug.Log(Points);
        points.text = Points.ToString();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        SceneManager.LoadScene( SceneManager.GetActiveScene().name );
    }
}
