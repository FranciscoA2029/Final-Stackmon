using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textMesh;
    
    [SerializeField] private float upwardPopSpeed = 250f;
    [SerializeField] private float horizontalSpread = 100f;
    [SerializeField] private float gravity = 800f;
    [SerializeField] private float lifetime = 1f;

    private RectTransform rectTransform;
    private Vector2 velocity;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void Setup(int damageAmount)
    {
        textMesh.text = damageAmount.ToString();

        // Give it a slight random left/right push and an upward pop
        float randomX = Random.Range(-horizontalSpread, horizontalSpread);
        velocity = new Vector2(randomX, upwardPopSpeed);

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // Pull the velocity downward over time
        velocity.y -= gravity * Time.deltaTime;

        // Move the UI element in screen space
        rectTransform.anchoredPosition += velocity * Time.deltaTime;
    }
}