using UnityEngine;
using UnityEngine.InputSystem;

public class Walk : MonoBehaviour
{
    float speedY;
    Vector3 home;

    void Start() => home = transform.position;

    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;
        float dt = Time.deltaTime;
        Vector3 p = transform.position;
        Vector3 input = new Vector3(
            k.dKey.ReadValue() - k.aKey.ReadValue(), 0,
            k.wKey.ReadValue() - k.sKey.ReadValue());
        p += input.normalized * (1.5f * dt);
        if (k.spaceKey.wasPressedThisFrame && p.y <= home.y)
            speedY = 4.5f;
        speedY -= 10f * dt;
        p.y += speedY * dt;
        if (p.y <= home.y)
        {
            p.y = home.y;
            speedY = 0;
        }
        transform.position = k.rKey.wasPressedThisFrame ? home : p;
    }
}
