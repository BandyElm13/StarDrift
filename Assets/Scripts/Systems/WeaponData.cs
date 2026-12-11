using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "StarDrift/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName = "StarDrift Gun";
    public int magazineSize = 15;
    public float fireDelay = 0.2f;
    public float reloadTime = 3.5f;
    public float bulletSpeed = 30f;
    public float damage = 10f;
    public float spreadDegrees = 1.15f;
    public float recoilPitch = 1.5f;
    public float recoilKick = 0.035f;
}
