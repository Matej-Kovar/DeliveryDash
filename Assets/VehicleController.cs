using System;
using TMPro;
using UnityEngine;

public class VehicleController : MonoBehaviour
{
    public Rigidbody2D rb;
    public int moveSpeed = 1;
    public float turnSpeed = 0.5f;
    public int maxDeliveryTime = 30; // seconds
    bool hasIceCream = false;
    DateTime? iceCreamCollectedAt = null;
    public TextMeshProUGUI text;
    public TextMeshProUGUI score;
    int scoreValue = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text.text = "Ice cream not collected";
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(hasIceCream && iceCreamCollectedAt.HasValue)
        {
            TimeSpan elapsed = DateTime.Now - iceCreamCollectedAt.Value;
            int remainingTime = maxDeliveryTime - (int)elapsed.TotalSeconds;
            text.text = $"{remainingTime / 60}:{remainingTime % 60}";
            if (elapsed.TotalSeconds > maxDeliveryTime)
            {
                text.text = "Delivery time exceeded! You lose!";
                hasIceCream = false;
                iceCreamCollectedAt = null;
            }
        }

        float moveInput = Input.GetAxis("Vertical");
        float turnInput = Input.GetAxis("Horizontal");

        Vector2 move = transform.up * moveInput * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + move);

        float turn = -turnInput * turnSpeed * Time.fixedDeltaTime * moveInput;
        rb.MoveRotation(rb.rotation + turn);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("IceCream"))
        {
            hasIceCream = true;
            iceCreamCollectedAt = DateTime.Now;
        }

        if (collision.CompareTag("Customer") && hasIceCream)
        {
            TimeSpan deliveryTime = DateTime.Now - iceCreamCollectedAt.Value;
            int pointsEarned = Math.Max(0, maxDeliveryTime - (int)deliveryTime.TotalSeconds);
            scoreValue += pointsEarned;
            score.text = $"Score: {scoreValue}";
            text.text = $"Ice cream delivered in {deliveryTime.TotalSeconds:F1} seconds!";
            hasIceCream = false;
            iceCreamCollectedAt = null;
        }
    }
}
