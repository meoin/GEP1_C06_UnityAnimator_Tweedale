using UnityEngine;
using UnityEngine.InputSystem;

public class MegamanAnimController : MonoBehaviour
{
    private Animator animController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animController = GetComponent<Animator>();
    }

    public void TryMove(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Vector2 moveVector = context.ReadValue<Vector2>();

            if (moveVector.x != 0) animController.SetBool("IsRunning", true);

            animController.SetInteger("Direction", (int)moveVector.x);
        }

        else if (context.canceled) 
        {
            animController.SetBool("IsRunning", false);
        }
    }
}
