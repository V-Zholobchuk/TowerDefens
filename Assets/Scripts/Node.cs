using UnityEngine;
using UnityEngine.EventSystems;
public class Node : MonoBehaviour
{
    public GameObject tower;
    void OnMouseDown()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        if (tower != null)
        {
            Debug.Log("Це місце вже зайняте!");
            return;
        }
        if (BuildMenuManager.instance != null)
        {
            BuildMenuManager.instance.OpenMenu(this);
        }
    }
}