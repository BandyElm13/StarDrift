using TMPro;
using UnityEngine;

public class shoot : MonoBehaviour
{
    [SerializeField] GameObject bullet;
    [SerializeField] Transform firePoint;
    [SerializeField] float bulletSpeed = 30f;
    [SerializeField] AudioSource shootAudio;
    [SerializeField] AudioSource reloadAudio;
    [SerializeField] TextMeshProUGUI ammountAmount;

    [SerializeField] float shootDelay = 0.2f;
    [SerializeField] int totalBullets = 15;
    [SerializeField] float reloadTime = 3.5f;

    float shootTime;
    int currentBullets;
    bool isReloading;
    float reloadTimer;
    WeaponData weapon;
    Transform gun;
    Vector3 gunRest;
    Quaternion gunRestRot;
    Vector3 gunKick;

    public TextMeshProUGUI AmmoLabel => ammountAmount;
    public bool IsReloading => isReloading;
    public bool LowAmmo => !isReloading && currentBullets <= Mathf.CeilToInt(Magazine * 0.25f);
    public float Reload01 => reloadTime <= 0f ? 1f : 1f - Mathf.Clamp01(reloadTimer / reloadTime);
    public int Magazine => Mathf.Max(1, (weapon != null ? weapon.magazineSize : totalBullets) + SaveGame.Data.bonusMagazine);

    void Start()
    {
        weapon = Resources.Load<WeaponData>("StarDrift/DefaultGun");
        if (weapon != null)
        {
            if (shootDelay <= 0f)
                shootDelay = weapon.fireDelay;
            if (reloadTime <= 0f)
                reloadTime = weapon.reloadTime;
        }
        currentBullets = Magazine;
        if (firePoint != null)
        {
            gun = firePoint.parent != null ? firePoint.parent : firePoint;
            gunRest = gun.localPosition;
            gunRestRot = gun.localRotation;
        }
        UpdateAmmoUI();
    }

    void Update()
    {
        if (PauseMenu.IsOpen)
            return;

        shootTime -= Time.deltaTime;
        RecoverGun();

        if (isReloading)
        {
            reloadTimer -= Time.deltaTime;
            if (reloadTimer <= 0f)
            {
                currentBullets = Magazine;
                isReloading = false;
                UpdateAmmoUI();
            }
            return;
        }

        if (StarDriftInput.ReloadPressed && currentBullets < Magazine)
        {
            StartReload();
            return;
        }

        bool fire = SaveGame.Data.holdToFire ? StarDriftInput.AttackHeld : StarDriftInput.AttackPressed;
        if (!fire || shootTime > 0f)
            return;
        if (currentBullets <= 0)
        {
            StartReload();
            return;
        }

        Fire();
        currentBullets--;
        UpdateAmmoUI();
        shootTime = weapon != null ? weapon.fireDelay : shootDelay;
        if (shootAudio != null && shootAudio.clip != null)
        {
            shootAudio.timeSamples = (int)(0.2f * shootAudio.clip.frequency);
            shootAudio.Play();
        }
    }

    void Fire()
    {
        if (bullet == null || firePoint == null)
            return;
        float spread = weapon != null ? weapon.spreadDegrees : 1.15f;
        Vector3 direction = Quaternion.Euler(Random.Range(-spread, spread), Random.Range(-spread, spread), 0f) * firePoint.forward;
        GameObject spawn = Instantiate(bullet, firePoint.position, Quaternion.LookRotation(direction));
        var shot = spawn.GetComponent<bullet>();
        float damage = (weapon != null ? weapon.damage : 10f) + SaveGame.Data.bonusDamage;
        if (shot != null)
            shot.Configure(global::bullet.Affiliation.Player, damage, 2.5f);
        var body = spawn.GetComponent<Rigidbody>();
        if (body != null)
            body.linearVelocity = direction * bulletSpeed;

        float kick = weapon != null ? weapon.recoilKick : 0.035f;
        float pitch = weapon != null ? weapon.recoilPitch : 1.5f;
        gunKick = new Vector3(0f, 0f, -kick);
        CameraFeel.AddRecoil(pitch);
        CameraFeel.AddShake(0.12f);
        StarDriftVFX.Muzzle(firePoint.position, firePoint.forward);
    }

    void RecoverGun()
    {
        if (gun == null)
            return;
        gunKick = Vector3.Lerp(gunKick, Vector3.zero, Time.deltaTime * 12f);
        gun.localPosition = gunRest + gunKick;
        gun.localRotation = Quaternion.Slerp(gun.localRotation, gunRestRot, Time.deltaTime * 12f);
    }

    void StartReload()
    {
        if (isReloading)
            return;
        isReloading = true;
        reloadTimer = weapon != null ? weapon.reloadTime : reloadTime;
        if (reloadAudio != null)
            reloadAudio.Play();
    }

    void UpdateAmmoUI()
    {
        if (ammountAmount != null)
            ammountAmount.text = currentBullets + " / " + Magazine;
    }
}
