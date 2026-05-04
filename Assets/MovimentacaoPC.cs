using UnityEngine;

public class MovimentacaoPC : MonoBehaviour
{
    public float velocidade = 5f;
    public float sensibilidade = 2f;
    float rotacaoX = 0f;

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidade;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidade;
        rotacaoX -= mouseY;
        rotacaoX = Mathf.Clamp(rotacaoX, -90f, 90f);
        transform.localRotation = Quaternion.Euler(rotacaoX, 0f, 0f);
        transform.parent.Rotate(Vector3.up * mouseX);

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 movimento = transform.right * x + transform.forward * z;
        transform.parent.position += movimento * velocidade * Time.deltaTime;
    }
}