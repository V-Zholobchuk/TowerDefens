using UnityEngine;
using UnityEngine.EventSystems;

public class Node : MonoBehaviour
{
    public GameObject tower;

    void OnMouseDown()
    {
        // Захист від кліку крізь інтерфейс
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        if (tower != null)
        {
            Debug.Log("Це місце вже зайняте!");
            return;
        }

        // Кличемо Менеджер Меню і передаємо йому цю платформу (this)
        if (BuildMenuManager.instance != null)
        {
            BuildMenuManager.instance.OpenMenu(this);
        }
    }
}