using UnityEngine;
using UnityEngine.InputSystem; 

public class MoverJogador : MonoBehaviour
{
    public Rigidbody Jogador;

    void Update()
    {
       
        Jogador.AddForce(0, 0, 1);

        
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            Jogador.AddForce(-4, 0, 0);
        }

        
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            Jogador.AddForce(4, 0, 0);
        }
    }
}
