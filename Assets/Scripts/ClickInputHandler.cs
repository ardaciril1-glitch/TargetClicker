using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ClickInputHandler : MonoBehaviour
{
    private Camera mainCamera;
    private bool inputEnabled;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
    }

    private void Update()
    {
        if (!inputEnabled)
        {
            return;
        }

        if (WasLeftMousePressed(out Vector2 mousePosition))
        {
            HandleClick(mousePosition);
        }
    }

    private bool WasLeftMousePressed(out Vector2 mousePosition)
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            mousePosition = Mouse.current.position.ReadValue();
            return true;
        }
        mousePosition = Vector2.zero;
        return false;
#else
        if (Input.GetMouseButtonDown(0))
        {
            mousePosition = Input.mousePosition;
            return true;
        }
        mousePosition = Vector2.zero;
        return false;
#endif
    }

    public bool IsRestartPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.R);
#endif
    }

    private void HandleClick(Vector2 screenPosition)
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                return;
            }
        }

        Ray ray = mainCamera.ScreenPointToRay(screenPosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            IClickable clickable = hit.collider.GetComponent<IClickable>();
            if (clickable != null)
            {
                clickable.OnClicked();
            }
        }
    }
}