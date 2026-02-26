using UnityEngine;
using UnityEngine.InputSystem;

public class CubeSpinnerAnimController : MonoBehaviour
{
    private Animator animController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animController = GetComponent<Animator>();
    }

    public void ToggleSpin(InputAction.CallbackContext context) 
    {
        if (context.started) 
        {
            animController.SetBool("IsRotating", !animController.GetBool("IsRotating"));
        }
    }
}
