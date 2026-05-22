using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem; // --- НОВЕ: Підключаємо нову систему вводу ---

public class BuildMenuManager : MonoBehaviour
{
    public static BuildMenuManager instance;

    [Header("UI Меню")]
    public GameObject menuUI;
    private Node currentNode;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (!menuUI.activeSelf) return;

        // 1. Закриття на ПРАВУ кнопку миші (Нова система)
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            CloseMenu();
            return;
        }

        // 2. Закриття на ЛІВУ кнопку миші по траві (Нова система)
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            // Читаємо позицію миші по-новому
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider == null || hit.collider.GetComponent<Node>() == null)
            {
                CloseMenu();
            }
        }
    }

    public void OpenMenu(Node node)
    {
        currentNode = node;
        menuUI.SetActive(true);

        Vector3 screenPos = Camera.main.WorldToScreenPoint(node.transform.position);

        float shiftX = 120f; float shiftY = 120f;
        float left = Screen.width * 0.15f; float right = Screen.width * 0.85f;
        float bottom = Screen.height * 0.15f; float top = Screen.height * 0.85f;

        if (screenPos.x < left) screenPos.x += shiftX;
        else if (screenPos.x > right) screenPos.x -= shiftX;

        if (screenPos.y < bottom) screenPos.y += shiftY;
        else if (screenPos.y > top) screenPos.y -= shiftY;

        menuUI.transform.position = screenPos;
    }

    public void CloseMenu()
    {
        menuUI.SetActive(false);
        currentNode = null;
    }

    public void SelectArcher()
    {
        if (currentNode != null && BuildManager.instance.BuildArcher(currentNode)) CloseMenu();
    }

    public void SelectCannon()
    {
        if (currentNode != null && BuildManager.instance.BuildCannon(currentNode)) CloseMenu();
    }

    public void SelectMage()
    {
        if (currentNode != null && BuildManager.instance.BuildMage(currentNode)) CloseMenu();
    }

    public void SelectFreezer()
    {
        if (currentNode != null && BuildManager.instance.BuildFreezer(currentNode)) CloseMenu();
    }
}