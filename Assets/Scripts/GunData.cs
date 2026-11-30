using UnityEngine;

[CreateAssetMenu(fileName = "GunData", menuName = "Scriptable Objects/GunData")]
public class GunData : ScriptableObject
{   
    [SerializeField] private string gunName;
    [SerializeField] private string gunDescription;
    [SerializeField] private Sprite gunSprite;
    [SerializeField] private float fireRate;
    [SerializeField] private float damage;
    [SerializeField] private float range;
    [SerializeField] private int totalBullets;
    [SerializeField] private GunType gunType;

    public string GunName => gunName;
    public string GunDescription => gunDescription;
    public Sprite GunSprite => gunSprite;
    public float FireRate => fireRate;
    public float Damage => damage;
    public float Range => range;
    public int TotalBullets => totalBullets;
    public GunType GunType => gunType;
}
