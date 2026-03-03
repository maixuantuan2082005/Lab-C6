using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Animator anim;
    float speed;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        float move = Keyboard.current.aKey.isPressed ? -1 :
                     Keyboard.current.dKey.isPressed ? 1 : 0;

        transform.Translate(move * 5f * Time.deltaTime, 0, 0);

        speed = Mathf.Abs(move);
        anim.SetFloat("Speed", speed);

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            anim.SetTrigger("Attack");
        }
    }
}