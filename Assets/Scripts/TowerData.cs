using UnityEngine;
[CreateAssetMenu(fileName = "NewTowerData", menuName = "Tower Defense/Tower Data")]
public class TowerData : ScriptableObject
{
    public string towerName;
    public int cost;
    public int damage;
    public float range;
    public float fireRate;
    
    [Header("Audio")]
    public AudioClip shootSound;
}
