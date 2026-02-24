using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private TextMeshPro textMesh;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float lifetime = 1.2f;

    private Color startColor;

    private void Awake()
    {
        if (!textMesh)
            textMesh = GetComponentInChildren<TextMeshPro>();

        startColor = textMesh.color;
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // Yukarı doğru kaydır
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        // Hafifçe solsun
        Color c = textMesh.color;
        c.a = Mathf.Lerp(c.a, 0f, Time.deltaTime * 2f);
        textMesh.color = c;

        // Kamera'ya dönük kalsın
        if (Camera.main)
            transform.rotation = Quaternion.LookRotation(Camera.main.transform.forward);
    }

    public void SetText(string message, Color color)
    {
        textMesh.text = message;
        textMesh.color = color;
    }
}
