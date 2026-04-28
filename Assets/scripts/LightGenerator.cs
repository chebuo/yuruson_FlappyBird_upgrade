using UnityEngine;
using UnityEngine.InputSystem;

public class LightGenerator : MonoBehaviour
{
    [SerializeField] GameObject lightPrefab;
    InputAction pressAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        pressAction = InputSystem.actions.FindAction("Jump");
        if (pressAction != null)
        {
            pressAction.performed += PressAction;
        }
    }
    private void OnDestroy()=>pressAction.performed -= PressAction;
    private void OnEnable()=>pressAction.Enable();
    private void OnDisable()=>pressAction.Disable();

    private void PressAction(InputAction.CallbackContext context)
    {
        var pointer=Pointer.current;
        if(pointer==null)return;
        var position=pointer.position.ReadValue();
        position=Camera.main.ScreenToWorldPoint(position);
        Instantiate(lightPrefab, position, Quaternion.identity);
    }
}
