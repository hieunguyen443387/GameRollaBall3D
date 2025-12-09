using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerControl : MonoBehaviour
{
    public float speed = 8.0f;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    public EndGameUI endGameUI; // Tham chiếu tới script EndGameUI

    private Rigidbody rb;
    private int count;
    private float movementX;
    private float movementY;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        endGameUI.endGamePanel.SetActive(false); // Ẩn panel khi bắt đầu game

        if (winTextObject != null)
        {
            winTextObject.SetActive(false);
        }

        Time.timeScale = 1f; // Game chạy bình thường
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void SetCountText()
    {
        countText.text = "Count: " + count;
        if (count >= 8)
        {
            WinGame();
        }
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            LoseGame();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Pickup"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
        }
    }

    void WinGame()
    {
        if (winTextObject != null)
        {
            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Win!";
        }
        Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        endGameUI.endGamePanel.SetActive(true); // Ẩn panel khi bắt đầu game
        if (endGameUI != null) endGameUI.Show();
    }

    void LoseGame()
    {
        if (winTextObject != null)
        {
            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
        }
        Destroy(gameObject);
        if (endGameUI != null) endGameUI.Show();
        endGameUI.endGamePanel.SetActive(true); // Ẩn panel khi bắt đầu game
    }
}
