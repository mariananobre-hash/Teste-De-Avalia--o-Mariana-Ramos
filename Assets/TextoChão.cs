using UnityEngine;
using TMPro; // se estiveres a usar TextMeshPro

public class TextoChão : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI groundText; // arrasta aqui o teu Text do Canvas
    private string currentGround = "";

    private void OnCollisionEnter(Collision collision)
    {
        string tag = collision.collider.tag;

        // Muda o texto apenas se o chão for diferente
        if (tag != currentGround)
        {
            currentGround = tag;
            groundText.text = tag;
        }
    }
}

